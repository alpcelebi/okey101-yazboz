using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Okey101Hesapla.Data;
using Okey101Hesapla.Helpers;
using Okey101Hesapla.Models;
using Okey101Hesapla.Services;
using Okey101Hesapla.Views;
using System.Linq;
using System.Text.Json;

namespace Okey101Hesapla.ViewModels;

public class ScoreRow : ObservableObject
{
    public int RoundNumber { get; set; }
    public ObservableCollection<ScoreCell> Scores { get; } = new();
    public RoundDetail? Detail { get; set; }
    public bool HasDetail => Detail?.HasContent == true;

    private bool _isCompleted;
    public bool IsCompleted
    {
        get => _isCompleted;
        set
        {
            SetProperty(ref _isCompleted, value);
            OnPropertyChanged(nameof(StatusIcon));
        }
    }

    private bool _isNextRound;
    public bool IsNextRound
    {
        get => _isNextRound;
        set => SetProperty(ref _isNextRound, value);
    }

    /// <summary>
    /// Tamamlanmış el: ✅, Sıradaki el: ▶, Boş el: boş
    /// </summary>
    public string StatusIcon => !IsCompleted
        ? (IsNextRound ? "▶" : string.Empty)
        : Detail?.WinnerParticipantId.HasValue == true
            ? "🏆"
            : !string.IsNullOrWhiteSpace(Detail?.Note)
                ? "📝"
                : "✓";

    public string DetailSummary
    {
        get
        {
            if (!HasDetail) return "Bu elde ek bilgi yok.";
            var parts = new List<string>();
            if (!string.IsNullOrWhiteSpace(Detail?.WinnerName))
                parts.Add($"🏆 Eli bitiren: {Detail.WinnerName}");
            if (!string.IsNullOrWhiteSpace(Detail?.FinishType))
                parts.Add($"Bitiş: {Detail.FinishType}");
            if (!string.IsNullOrWhiteSpace(Detail?.Note))
                parts.Add($"Not: {Detail.Note}");
            return string.Join("\n", parts);
        }
    }
}

/// <summary>
/// Bir el hücresinin sayı, işaret ve renk durumunu birlikte taşır.
/// Renkten bağımsız olarak + / − işareti de skoru anlaşılır kılar.
/// </summary>
public sealed class ScoreCell : ObservableObject
{
    public ScoreCell(int? value)
    {
        Value = value;
    }

    public int? Value { get; }

    public string DisplayValue => Value switch
    {
        null => "-",
        > 0 => $"+{Value}",
        _ => Value.Value.ToString()
    };

    public string Tone => Value switch
    {
        null => "Empty",
        < 0 => "Negative",
        > 0 => "Positive",
        _ => "Zero"
    };

    public Color TextColor
    {
        get
        {
            var darkTheme = ThemeService.IsDarkTheme();
            return Tone switch
            {
                "Negative" => Color.FromArgb(darkTheme ? "#4ADE80" : "#15803D"),
                "Positive" => Color.FromArgb(darkTheme ? "#FB7185" : "#BE123C"),
                "Zero" or "Empty" => Color.FromArgb(darkTheme ? "#9EB9B3" : "#64748B"),
                _ => Color.FromArgb(darkTheme ? "#EDF7F5" : "#14201E")
            };
        }
    }

    public void NotifyThemeChanged() => OnPropertyChanged(nameof(TextColor));
}

public partial class MainViewModel : ObservableObject
{
    private readonly DatabaseService _databaseService;
    private readonly AdService _adService;
    private readonly ShareService _shareService;

    public MainViewModel(DatabaseService databaseService, AdService adService, ShareService shareService)
    {
        _databaseService = databaseService;
        _adService = adService;
        _shareService = shareService;
        EnsureParticipantSlots("player");
        _areTotalsVisible = Preferences.Get("ShowTotals", false);
    }

    private static Page? CurrentPage =>
        Application.Current?.Windows.FirstOrDefault()?.Page;

    [ObservableProperty]
    private int _totalRounds = 11;

    [ObservableProperty]
    private GameMode _currentGameMode = GameMode.Single;

    partial void OnCurrentGameModeChanged(GameMode value)
    {
        OnPropertyChanged(nameof(IsSingleMode));
        OnPropertyChanged(nameof(IsPairMode));
        OnPropertyChanged(nameof(GameModeText));
    }

    public bool IsSingleMode => CurrentGameMode == GameMode.Single;
    public bool IsPairMode => CurrentGameMode == GameMode.Pair;

    /// <summary>
    /// Header'da gösterilecek oyun modu metni: "🃏 Tekli · 11 El"
    /// </summary>
    public string GameModeText =>
        $"{(CurrentGameMode == GameMode.Pair ? "👥 Eşli" : "🃏 Tekli")} · {TotalRounds} El";

    partial void OnTotalRoundsChanged(int value)
    {
        OnPropertyChanged(nameof(GameModeText));
    }

    [ObservableProperty]
    private bool _isLoading;

    /// <summary>
    /// Toplam skorların görünürlüğü — varsayılan gizli
    /// </summary>
    [ObservableProperty]
    private bool _areTotalsVisible;

    partial void OnAreTotalsVisibleChanged(bool value)
    {
        Preferences.Set("ShowTotals", value);
        OnPropertyChanged(nameof(TotalsToggleText));
        OnPropertyChanged(nameof(IsTotalsVisible));
    }

    public string TotalsToggleText => AreTotalsVisible ? "🙈 Toplamı Gizle" : "👁️ Toplamı Göster";

    /// <summary>
    /// Toplamlar tek dokunuşla kalıcı olarak gösterilir veya gizlenir.
    /// </summary>
    public bool IsTotalsVisible => AreTotalsVisible;

    /// <summary>
    /// Tema toggle ikonu
    /// </summary>
    public string ThemeIcon => ThemeService.IsDarkTheme() ? "☀️" : "🌙";

    public string AccessibilityIcon => AccessibilitySettings.Current.IsLargeText ? "A−" : "A+";

    /// <summary>
    /// Lider oyuncunun indeksi (en düşük skor)
    /// </summary>
    [ObservableProperty]
    private int _leaderIndex = -1;

    /// <summary>
    /// Geri alınabilecek el var mı?
    /// </summary>
    [ObservableProperty]
    private bool _canUndo;

    [ObservableProperty]
    private bool _isTournamentMode;

    [ObservableProperty]
    private bool _canStartNextTournamentGame;

    [ObservableProperty]
    private int _tournamentBestOf = 3;

    [ObservableProperty]
    private int _tournamentGamesPlayed;

    [ObservableProperty]
    private bool _isTournamentCompleted;

    [ObservableProperty]
    private string _tournamentStatusText = string.Empty;

    [ObservableProperty]
    private string _tournamentStandingsText = string.Empty;

    public int TournamentWinsNeeded => TournamentBestOf / 2 + 1;
    public string TournamentTitleText => $"🏆 {TournamentBestOf} oyunluk seri · {TournamentWinsNeeded} galibiyet alan kazanır";

    public ObservableCollection<ParticipantViewModel> Participants { get; } = new();
    public ObservableCollection<ScoreRow> RoundRows { get; } = new();

    private int _participantCount = 4;
    private const int StandardPlayerCount = 4;
    private const int MaxManualRoundScore = 808;
    private string _currentGameKey = string.Empty;
    private Dictionary<int, int> _tournamentWins = [];

    partial void OnTournamentBestOfChanged(int value)
    {
        OnPropertyChanged(nameof(TournamentWinsNeeded));
        OnPropertyChanged(nameof(TournamentTitleText));
    }

    private static Participant CreatePlaceholderParticipantModel(int slot, string kind)
    {
        return new Participant
        {
            Id = -1 - slot,
            Name = kind == "team" ? $"Takım {slot + 1}" : $"Oyuncu {slot + 1}",
            Kind = kind,
            Ordering = slot + 1
        };
    }

    private static ParticipantViewModel CreatePlaceholderParticipant(int slot, string kind) =>
        new ParticipantViewModel(CreatePlaceholderParticipantModel(slot, kind), 0);

    private void EnsureParticipantSlots(string placeholderKind)
    {
        while (Participants.Count < _participantCount)
        {
            Participants.Add(CreatePlaceholderParticipant(Participants.Count, placeholderKind));
        }
        while (Participants.Count > _participantCount)
        {
            Participants.RemoveAt(Participants.Count - 1);
        }
    }

    private static string GetExistingRowScore(ScoreRow row, int index)
    {
        if (index < 0 || index >= row.Scores.Count) return "0";
        return row.Scores[index].Value?.ToString() ?? "0";
    }

    private List<Participant> GetActiveParticipants(List<Participant> allParticipants)
    {
        if (CurrentGameMode == GameMode.Pair)
        {
            return allParticipants
                .Where(x => x.Kind == "team")
                .OrderBy(x => x.Ordering)
                .Take(2)
                .ToList();
        }

        return allParticipants
            .Where(x => x.Kind == "player")
            .OrderBy(x => x.Ordering)
            .Take(_participantCount)
            .ToList();
    }

    /// <summary>
    /// Lider indeksini günceller (en düşük skor = lider)
    /// </summary>
    private void UpdateLeaderIndex()
    {
        if (Participants.Count == 0)
        {
            LeaderIndex = -1;
            return;
        }

        // Sadece geçerli katılımcıları kontrol et (skor 0 değilse veya en az bir el oynandıysa)
        bool anyScoresExist = RoundRows.Any(r => r.IsCompleted);
        if (!anyScoresExist)
        {
            LeaderIndex = -1;
            return;
        }

        int minScore = int.MaxValue;
        int minIndex = 0;
        for (int i = 0; i < Participants.Count; i++)
        {
            if (Participants[i].Score < minScore)
            {
                minScore = Participants[i].Score;
                minIndex = i;
            }
        }
        LeaderIndex = minIndex;

        // Her katılımcıya lider durumunu bildir
        for (int i = 0; i < Participants.Count; i++)
        {
            Participants[i].IsLeader = (i == minIndex);
        }
    }

    [RelayCommand]
    public async Task LoadDataAsync()
    {
        IsLoading = true;
        try
        {
            IsTournamentMode = await _databaseService.GetSettingAsync("PlayMode", "Normal") == "Tournament";
            if (int.TryParse(await _databaseService.GetSettingAsync("TournamentBestOf", "3"), out var bestOf))
                TournamentBestOf = Math.Max(3, bestOf);
            if (int.TryParse(await _databaseService.GetSettingAsync("TournamentGamesPlayed", "0"), out var gamesPlayed))
                TournamentGamesPlayed = Math.Max(0, gamesPlayed);
            IsTournamentCompleted = await _databaseService.GetSettingAsync("TournamentCompleted", "false") == "true";
            try
            {
                _tournamentWins = JsonSerializer.Deserialize<Dictionary<int, int>>(
                    await _databaseService.GetSettingAsync("TournamentWins", "{}")) ?? [];
            }
            catch (JsonException)
            {
                _tournamentWins = [];
            }

            var trStr = await _databaseService.GetSettingAsync("TotalRounds", "11");
            if (int.TryParse(trStr, out int tr)) TotalRounds = tr;

            var modeStr = await _databaseService.GetSettingAsync("GameMode", "Single");
            CurrentGameMode = modeStr == "Pair" ? GameMode.Pair : GameMode.Single;

            _currentGameKey = await _databaseService.GetSettingAsync("CurrentGameKey");
            if (string.IsNullOrWhiteSpace(_currentGameKey))
            {
                _currentGameKey = Guid.NewGuid().ToString("N");
                await _databaseService.SetSettingAsync("CurrentGameKey", _currentGameKey);
            }

            // Okey 101, uygulamada sabit dört oyuncu ile oynanır.
            _participantCount = CurrentGameMode == GameMode.Pair ? 2 : StandardPlayerCount;

            var dbParticipants = await _databaseService.GetParticipantsAsync();
            var scores = await _databaseService.GetScoresAsync();
            var roundScores = await _databaseService.GetRoundScoresAsync();
            var roundDetails = await _databaseService.GetRoundDetailsAsync();

            var placeholderKind = CurrentGameMode == GameMode.Pair ? "team" : "player";
            EnsureParticipantSlots(placeholderKind);

            var activeParticipants = GetActiveParticipants(dbParticipants);

            for (int i = 0; i < _participantCount; i++)
            {
                if (i < activeParticipants.Count)
                {
                    var p = activeParticipants[i];
                    var s = scores.FirstOrDefault(x => x.ParticipantId == p.Id)?.Value ?? 0;
                    Participants[i].UpdateFrom(p, s);
                    Participants[i].AvatarColorIndex = i;
                }
                else
                {
                    var placeholder = CreatePlaceholderParticipantModel(i, placeholderKind);
                    Participants[i].UpdateFrom(placeholder, 0);
                    Participants[i].AvatarColorIndex = i;
                }
            }

            var activeIds = activeParticipants.Select(p => p.Id).ToHashSet();
            bool foundNextRound = false;

            RoundRows.Clear();
            for (int i = 1; i <= TotalRounds; i++)
            {
                var row = new ScoreRow
                {
                    RoundNumber = i,
                    Detail = roundDetails.FirstOrDefault(x => x.RoundNumber == i)
                };
                var rScores = roundScores
                    .Where(x => x.RoundNumber == i && activeIds.Contains(x.ParticipantId))
                    .ToList();

                row.IsCompleted = rScores.Any();

                // Sıradaki eli belirle
                if (!row.IsCompleted && !foundNextRound)
                {
                    row.IsNextRound = true;
                    foundNextRound = true;
                }

                for (int slot = 0; slot < _participantCount; slot++)
                {
                    if (slot < activeParticipants.Count)
                    {
                        var pid = activeParticipants[slot].Id;
                        var sc = rScores.FirstOrDefault(x => x.ParticipantId == pid);
                        row.Scores.Add(new ScoreCell(sc?.Score ?? (row.IsCompleted ? 0 : null)));
                    }
                    else
                    {
                        row.Scores.Add(new ScoreCell(null));
                    }
                }

                RoundRows.Add(row);
            }

            // Geri alınabilecek el var mı?
            CanUndo = RoundRows.Any(r => r.IsCompleted);

            var completedGameSaved = await _databaseService.GetSettingAsync("CompletedGameSaved", "false") == "true";
            CanStartNextTournamentGame = IsTournamentMode &&
                                         !IsTournamentCompleted &&
                                         completedGameSaved &&
                                         RoundRows.Count > 0 &&
                                         RoundRows.All(r => r.IsCompleted);
            UpdateTournamentPresentation(activeParticipants);

            UpdateLeaderIndex();
        }
        finally
        {
            IsLoading = false;
        }
    }

    private void UpdateTournamentPresentation(IReadOnlyList<Participant> activeParticipants)
    {
        if (!IsTournamentMode)
        {
            TournamentStatusText = string.Empty;
            TournamentStandingsText = string.Empty;
            return;
        }

        TournamentStandingsText = string.Join("  ·  ", activeParticipants.Select(participant =>
            $"{participant.Name} {_tournamentWins.GetValueOrDefault(participant.Id)}"));

        if (IsTournamentCompleted)
        {
            var champion = activeParticipants
                .OrderByDescending(x => _tournamentWins.GetValueOrDefault(x.Id))
                .FirstOrDefault();
            TournamentStatusText = champion == null
                ? "Seri tamamlandı"
                : $"Şampiyon: {champion.Name} · {TournamentGamesPlayed} oyun";
        }
        else if (CanStartNextTournamentGame)
        {
            TournamentStatusText = $"{TournamentGamesPlayed}. oyun tamamlandı · sıradaki oyun hazır";
        }
        else
        {
            TournamentStatusText = $"{TournamentGamesPlayed + 1}. oyun oynanıyor";
        }
    }

    [RelayCommand]
    public async Task NewGameAsync()
    {
        await ConfigureNewGameAsync(confirmExistingGame: true);
    }

    /// <summary>
    /// İlk temiz açılışta normal oyun / turnuva seçimini bir kez gösterir.
    /// Devam eden eski bir oyunu güncelleme sonrasında zorla sıfırlamaz.
    /// </summary>
    public async Task EnsureOpeningModeSelectedAsync()
    {
        if (await _databaseService.GetSettingAsync("GameTypeConfigured", "false") == "true")
            return;

        if (await _databaseService.HasRoundScoresAsync())
        {
            await _databaseService.SetSettingAsync("PlayMode", "Normal");
            await _databaseService.SetSettingAsync("GameTypeConfigured", "true");
            IsTournamentMode = false;
            return;
        }

        await ConfigureNewGameAsync(confirmExistingGame: false);
    }

    private async Task ConfigureNewGameAsync(bool confirmExistingGame)
    {
        var page = CurrentPage;
        if (page == null) return;

        if (confirmExistingGame && await _databaseService.HasRoundScoresAsync())
        {
            var confirm = await page.DisplayAlert(
                "Yeni oyuna geçilsin mi?",
                "Mevcut oyunun el skorları temizlenecek. Tamamlanan oyunlar tarihçede kalır.",
                "Yeni Oyuna Başla",
                "Vazgeç");
            if (!confirm) return;
        }

        const string cancel = "İptal";
        const string normalGame = "Normal Oyun";
        const string tournament = "Maç Serisi / Turnuva";
        const string single = "Tekli";
        const string pair = "Eşli";

        var playModeAction = await page.DisplayActionSheet(
            "Nasıl oynayacaksınız?",
            cancel,
            null,
            normalGame,
            tournament);
        if (string.IsNullOrEmpty(playModeAction) || playModeAction == cancel) return;

        var isTournament = playModeAction == tournament;
        var bestOf = 3;
        if (isTournament)
        {
            var seriesAction = await page.DisplayActionSheet(
                "Turnuva Kaç Oyunluk?",
                cancel,
                null,
                "3 Oyun · 2 Alan Kazanır",
                "5 Oyun · 3 Alan Kazanır",
                "7 Oyun · 4 Alan Kazanır",
                "Manuel");
            if (string.IsNullOrEmpty(seriesAction) || seriesAction == cancel) return;

            bestOf = seriesAction.StartsWith("3 ", StringComparison.Ordinal) ? 3
                : seriesAction.StartsWith("5 ", StringComparison.Ordinal) ? 5
                : seriesAction.StartsWith("7 ", StringComparison.Ordinal) ? 7
                : 0;

            if (bestOf == 0)
            {
                var bestOfText = await page.DisplayPromptAsync(
                    "Turnuva Oyun Sayısı",
                    "Tek sayı girin (3, 5, 7…):",
                    initialValue: "3",
                    keyboard: Keyboard.Numeric);
                if (!int.TryParse(bestOfText, out bestOf) || bestOf < 3 || bestOf % 2 == 0)
                {
                    await page.DisplayAlert("Geçersiz Oyun Sayısı", "Turnuva için 3 veya daha büyük tek sayı girin.", "Tamam");
                    return;
                }
            }
        }

        string modeAction = await page.DisplayActionSheet("Oyun Modu", cancel, null, single, pair);
        if (string.IsNullOrEmpty(modeAction) || modeAction == cancel) return;

        GameMode mode = modeAction == pair ? GameMode.Pair : GameMode.Single;

        // Okey 101 için tekli mod daima dört oyuncu ile başlar.
        const int playerCount = StandardPlayerCount;

        var action = await page.DisplayActionSheet(
            $"Yeni {(mode == GameMode.Pair ? pair : single)} Oyun - El Sayısı",
            cancel,
            null,
            "5 El",
            "7 El",
            "11 El",
            "Manuel");
        if (string.IsNullOrEmpty(action) || action == cancel) return;

        int rounds = 11;
        if (action == "5 El") rounds = 5;
        else if (action == "7 El") rounds = 7;
        else if (action == "11 El") rounds = 11;
        else if (action == "Manuel")
        {
            var rStr = await page.DisplayPromptAsync("El Sayısı", "Kaç el?", keyboard: Keyboard.Numeric);
            if (int.TryParse(rStr, out int r) && r > 0) rounds = r;
            else return;
        }

        await _databaseService.ResetAllAsync();
        await _databaseService.EnsureDefaultParticipantsAsync(playerCount);
        await _databaseService.SetSettingAsync("TotalRounds", rounds.ToString());
        await _databaseService.SetSettingAsync("GameMode", mode == GameMode.Pair ? "Pair" : "Single");
        await _databaseService.SetSettingAsync("ParticipantCount", playerCount.ToString());
        _currentGameKey = Guid.NewGuid().ToString("N");
        await _databaseService.SetSettingAsync("CurrentGameKey", _currentGameKey);
        await _databaseService.SetSettingAsync("CompletedGameSaved", "false");
        await _databaseService.SetSettingAsync("GameTypeConfigured", "true");
        await _databaseService.SetSettingAsync("PlayMode", isTournament ? "Tournament" : "Normal");
        await _databaseService.SetSettingAsync("TournamentBestOf", bestOf.ToString());
        await _databaseService.SetSettingAsync("TournamentGamesPlayed", "0");
        await _databaseService.SetSettingAsync("TournamentWins", "{}");
        await _databaseService.SetSettingAsync("TournamentCompleted", "false");

        // Yeni oyun başladığında reklam sayacını sıfırla
        _adService.ResetRoundCounter();

        _participantCount = mode == GameMode.Pair ? 2 : playerCount;

        await LoadDataAsync();
    }

    [RelayCommand]
    public async Task AdjustRoundsAsync()
    {
        var page = CurrentPage;
        if (page == null) return;

        var input = await page.DisplayPromptAsync(
            "El Sayısı",
            "Toplam el kaç olsun?",
            initialValue: TotalRounds.ToString(),
            keyboard: Keyboard.Numeric);
        if (input == null) return;

        if (!int.TryParse(input, out int newTotal) || newTotal <= 0) return;
        if (newTotal == TotalRounds) return;

        if (newTotal < TotalRounds)
        {
            bool ok = await page.DisplayAlert(
                "Onay",
                $"{TotalRounds} elden {newTotal} ele düşürülecek. {newTotal}. elden sonraki skorlar silinecek. Devam?",
                "Evet",
                "Hayır");
            if (!ok) return;

            await _databaseService.DeleteRoundsAfterAsync(newTotal);
            await _databaseService.SetSettingAsync("CompletedGameSaved", "false");
        }

        TotalRounds = newTotal;
        await _databaseService.SetSettingAsync("TotalRounds", newTotal.ToString());
        await LoadDataAsync();
    }

    [RelayCommand]
    public async Task EnterRoundScoreAsync(ScoreRow row)
    {
        if (row == null) return;

        var page = CurrentPage;
        if (page == null) return;

        const string cancel = "İptal";

        var allParticipants = await _databaseService.GetParticipantsAsync();
        var players = allParticipants.Where(x => x.Kind == "player").OrderBy(x => x.Ordering).ToList();

        // Dört oyunculu tekli oyun kontrolü
        if (CurrentGameMode == GameMode.Single && players.Count < _participantCount)
        {
            await page.DisplayAlert("Hata", "Yeterli oyuncu yok.", "Tamam");
            return;
        }

        var activeParticipants = GetActiveParticipants(allParticipants);
        var isNewRound = !row.IsCompleted;

        // ========================================
        // YENİ AKIŞ: Düzenle vs Yeni Giriş ayrımı
        // ========================================
        int nextRoundNumber = GetNextRoundNumber();

        if (row.IsCompleted)
        {
            // Önceki (dolu) bir ele tıklandı → Düzenle/Sıfırla seç
            var detailActionText = row.HasDetail ? "📋 El Bilgisini Gör / Düzenle" : "📝 Kazanan / Not Ekle";
            var editAction = await page.DisplayActionSheet(
                $"{row.RoundNumber}. El (Tamamlanmış)",
                cancel,
                null,
                "✏️ Düzenle",
                detailActionText,
                "🗑️ Sıfırla");
            if (string.IsNullOrEmpty(editAction) || editAction == cancel) return;

            if (editAction == detailActionText)
            {
                await EditRoundDetailAsync(page, row, activeParticipants);
                return;
            }

            if (editAction == "🗑️ Sıfırla")
            {
                bool confirm = await page.DisplayAlert(
                    "Onay",
                    $"{row.RoundNumber}. elin skorları silinecek. Devam?",
                    "Evet",
                    "Hayır");
                if (!confirm) return;

                await _databaseService.DeleteRoundAsync(row.RoundNumber);
                await _databaseService.SetSettingAsync("CompletedGameSaved", "false");
                PerformHaptic();
                await LoadDataAsync();
                return;
            }
            // "Düzenle" seçildiyse aşağıdaki normal akışa devam
        }
        else if (row.RoundNumber > nextRoundNumber && nextRoundNumber > 0)
        {
            // İlerideki boş bir el — uyar
            await page.DisplayAlert(
                "Sıra Hatası",
                $"Önce {nextRoundNumber}. eli tamamlayın.",
                "Tamam");
            return;
        }

        // Skor giriş modu seç
        if (CurrentGameMode == GameMode.Pair && activeParticipants.Count < 2)
        {
            await page.DisplayAlert("Hata", "Yeterli takım yok.", "Tamam");
            return;
        }

        var entryMode = await page.DisplayActionSheet(
            $"{row.RoundNumber}. El",
            cancel,
            null,
            "Hızlı Skor Girişi",
            "Bitiren Seç",
            "Ceza Ekle",
            "Manuel Skor Gir");
        if (string.IsNullOrEmpty(entryMode) || entryMode == cancel) return;

        // Tüm oyuncuların puanını aynı ekranda girme akışı.
        if (entryMode == "Hızlı Skor Girişi")
        {
            var inputs = activeParticipants.Select((participant, index) => new QuickScoreItem
            {
                ParticipantId = participant.Id,
                Name = participant.Name,
                ScoreText = GetExistingRowScore(row, index)
            });
            var quickResults = await ScoreEntryPage.ShowAsync(page, row.RoundNumber, inputs, row.Detail);
            if (quickResults == null) return;

            await SaveRoundAndRefreshAsync(
                row.RoundNumber,
                quickResults.Scores.Select(x => (x.ParticipantId, x.Score)).ToList(),
                isNewRound,
                quickResults.Detail);
            return;
        }

        // Manuel Skor Gir
        if (entryMode == "Manuel Skor Gir")
        {
            var manualResults = new List<(int pid, int score)>();
            for (int i = 0; i < activeParticipants.Count; i++)
            {
                var p = activeParticipants[i];
                var existing = GetExistingRowScore(row, i);
                var score = await PromptForScoreAsync(
                    page,
                    p.Name,
                    "Bu el için skor (-808 ile +808 arası):",
                    existing,
                    -MaxManualRoundScore,
                    MaxManualRoundScore);
                if (!score.HasValue) return;
                manualResults.Add((p.Id, score.Value));
            }

            await SaveRoundAndRefreshAsync(row.RoundNumber, manualResults, isNewRound, row.Detail);
            return;
        }

        // Ceza Ekle
        if (entryMode == "Ceza Ekle")
        {
            var penaltyResults = new List<(int pid, int score)>();

            foreach (var p in activeParticipants)
            {
                bool addPenalty = await page.DisplayAlert(
                    p.Name,
                    $"Bu {(CurrentGameMode == GameMode.Pair ? "takıma" : "oyuncuya")} ceza eklensin mi?",
                    "Evet",
                    "Hayır");

                if (addPenalty)
                {
                    var penaltyType = await page.DisplayActionSheet(
                        $"{p.Name} - Ceza Türü",
                        cancel,
                        null,
                        "101 Ceza",
                        "202 Ceza",
                        "404 Ceza",
                        "808 Ceza",
                        "Manuel Ceza");

                    if (string.IsNullOrEmpty(penaltyType) || penaltyType == cancel)
                    {
                        penaltyResults.Add((p.Id, 0));
                        continue;
                    }

                    int penaltyScore;
                    if (penaltyType == "Manuel Ceza")
                    {
                        var score = await PromptForScoreAsync(
                            page,
                            "Ceza Puanı",
                            "Ceza puanı (0 ile 808 arası):",
                            "0",
                            0,
                            MaxManualRoundScore);
                        if (!score.HasValue) return;
                        penaltyScore = score.Value;
                    }
                    else
                    {
                        penaltyScore = penaltyType switch
                        {
                            "101 Ceza" => 101,
                            "202 Ceza" => 202,
                            "404 Ceza" => 404,
                            "808 Ceza" => 808,
                            _ => 0
                        };
                    }
                    penaltyResults.Add((p.Id, penaltyScore));
                    PerformHaptic(HapticFeedbackType.LongPress); // Ceza titreşimi
                }
                else
                {
                    penaltyResults.Add((p.Id, 0));
                }
            }

            await SaveRoundAndRefreshAsync(row.RoundNumber, penaltyResults, isNewRound, row.Detail);
            return;
        }

        // Bitiren Seç - Winner-based entry
        var pNames = players.Take(CurrentGameMode == GameMode.Pair ? StandardPlayerCount : _participantCount)
            .Select(p => p.Name)
            .ToList();
        var buttons = new List<string>(pNames) { "Kimse Açmadı" };

        string winnerName = await page.DisplayActionSheet(
            $"{row.RoundNumber}. El - Kim Bitti?",
            cancel,
            null,
            buttons.ToArray());
        if (string.IsNullOrEmpty(winnerName) || winnerName == cancel) return;

        bool nobodyOpened = winnerName == "Kimse Açmadı";

        // Bitiş türü seç
        string finishType = "Normal";
        int winnerScore = -101;
        int baseMultiplier = 1;
        int unopenedPenalty = 202;
        int ciftMultiplier = 2;

        if (!nobodyOpened)
        {
            finishType = await page.DisplayActionSheet(
                "Nasıl Bitti?",
                cancel,
                null,
                "Normal (-101)",
                "Elden (-202)",
                "Okey (-202)",
                "Elden Okey (-404)",
                "Çift (-202)",
                "Çift Okey (-404)");
            if (string.IsNullOrEmpty(finishType) || finishType == cancel) return;

            switch (finishType)
            {
                case "Normal (-101)":
                    winnerScore = -101; baseMultiplier = 1; unopenedPenalty = 202; ciftMultiplier = 2;
                    break;
                case "Elden (-202)":
                    winnerScore = -202; baseMultiplier = 2; unopenedPenalty = 404; ciftMultiplier = 4;
                    break;
                case "Okey (-202)":
                    winnerScore = -202; baseMultiplier = 2; unopenedPenalty = 404; ciftMultiplier = 4;
                    break;
                case "Elden Okey (-404)":
                    winnerScore = -404; baseMultiplier = 4; unopenedPenalty = 808; ciftMultiplier = 8;
                    break;
                case "Çift (-202)":
                    winnerScore = -202; baseMultiplier = 2; unopenedPenalty = 404; ciftMultiplier = 4;
                    break;
                case "Çift Okey (-404)":
                    winnerScore = -404; baseMultiplier = 4; unopenedPenalty = 808; ciftMultiplier = 8;
                    break;
            }
        }

        var results = new List<(int pid, int score)>();

        if (CurrentGameMode == GameMode.Single)
        {
            foreach (var p in activeParticipants)
            {
                if (nobodyOpened)
                {
                    results.Add((p.Id, 202));
                }
                else if (p.Name == winnerName)
                {
                    results.Add((p.Id, winnerScore));
                }
                else
                {
                    var playerScore = await CalculateLoserScore(page, p.Name, baseMultiplier, unopenedPenalty, ciftMultiplier, cancel);
                    if (!playerScore.HasValue) return;
                    results.Add((p.Id, playerScore.Value));
                }
            }
        }
        else
        {
            var activeTeams = activeParticipants;
            var winnerPlayer = players.FirstOrDefault(x => x.Name == winnerName);
            int winnerTeamId = 0;

            if (!nobodyOpened && winnerPlayer != null)
            {
                if (winnerPlayer.Ordering == 1 || winnerPlayer.Ordering == 3)
                    winnerTeamId = activeTeams[0].Id;
                else
                    winnerTeamId = activeTeams[1].Id;
            }

            if (nobodyOpened)
            {
                results.Add((activeTeams[0].Id, 404));
                results.Add((activeTeams[1].Id, 404));
            }
            else
            {
                if (winnerTeamId == 0)
                {
                    await page.DisplayAlert("Hata", "Kazanan takım belirlenemedi.", "Tamam");
                    return;
                }

                results.Add((winnerTeamId, winnerScore));

                var loserTeam = activeTeams.FirstOrDefault(x => x.Id != winnerTeamId);
                if (loserTeam != null)
                {
                    List<Participant> loserPlayers;
                    if (winnerTeamId == activeTeams[0].Id)
                        loserPlayers = players.Where(x => x.Ordering == 2 || x.Ordering == 4).ToList();
                    else
                        loserPlayers = players.Where(x => x.Ordering == 1 || x.Ordering == 3).ToList();

                    int totalLoserScore = 0;

                    foreach (var lp in loserPlayers)
                    {
                        var playerScore = await CalculateLoserScore(page, lp.Name, baseMultiplier, unopenedPenalty, ciftMultiplier, cancel);
                        if (!playerScore.HasValue) return;
                        totalLoserScore += playerScore.Value;
                    }

                    results.Add((loserTeam.Id, totalLoserScore));
                }
            }
        }

        int? winnerParticipantId = null;
        if (!nobodyOpened)
        {
            if (CurrentGameMode == GameMode.Single)
                winnerParticipantId = activeParticipants.FirstOrDefault(x => x.Name == winnerName)?.Id;
            else
            {
                var winnerPlayer = players.FirstOrDefault(x => x.Name == winnerName);
                winnerParticipantId = winnerPlayer?.Ordering is 1 or 3
                    ? activeParticipants.ElementAtOrDefault(0)?.Id
                    : activeParticipants.ElementAtOrDefault(1)?.Id;
            }
        }

        var detail = new RoundDetail
        {
            WinnerParticipantId = winnerParticipantId,
            WinnerName = nobodyOpened ? string.Empty : winnerName,
            FinishType = nobodyOpened
                ? "Kimse Açmadı"
                : finishType.Split(" (", StringSplitOptions.None)[0]
        };

        await SaveRoundAndRefreshAsync(row.RoundNumber, results, isNewRound, detail);
    }

    private async Task EditRoundDetailAsync(
        Page page,
        ScoreRow row,
        IReadOnlyList<Participant> activeParticipants)
    {
        const string cancel = "İptal";
        const string noWinner = "Kazanan belirtilmedi";
        var winnerActions = activeParticipants.Select(x => x.Name).Append(noWinner).ToArray();
        var winnerTitle = row.HasDetail
            ? $"{row.RoundNumber}. El Bilgisi\n{row.DetailSummary}"
            : $"{row.RoundNumber}. El · Eli bitiren";
        var winnerName = await page.DisplayActionSheet(winnerTitle, cancel, null, winnerActions);
        if (string.IsNullOrEmpty(winnerName) || winnerName == cancel) return;

        var winner = winnerName == noWinner
            ? null
            : activeParticipants.FirstOrDefault(x => x.Name == winnerName);
        var finishType = await page.DisplayActionSheet(
            "Bitiş Türü",
            cancel,
            null,
            "Belirtilmedi",
            "Normal",
            "Okeyle Bitti",
            "Elden",
            "Elden Okey",
            "Çift",
            "Çift Okey",
            "Kimse Açmadı");
        if (string.IsNullOrEmpty(finishType) || finishType == cancel) return;

        var note = await page.DisplayPromptAsync(
            "El Notu",
            "İsteğe bağlı kısa not (boş bırakabilirsiniz):",
            initialValue: row.Detail?.Note ?? string.Empty,
            maxLength: 120,
            keyboard: Keyboard.Text);
        if (note is null) return;

        var scores = row.Scores
            .Select((cell, index) => (activeParticipants[index].Id, cell.Value ?? 0))
            .ToList();
        var detail = new RoundDetail
        {
            WinnerParticipantId = winner?.Id,
            WinnerName = winner?.Name ?? string.Empty,
            FinishType = finishType == "Belirtilmedi" ? string.Empty : finishType,
            Note = note.Trim()
        };

        await SaveRoundAndRefreshAsync(row.RoundNumber, scores, false, detail);
    }

    /// <summary>
    /// Kaybeden oyuncunun skorunu hesaplar
    /// </summary>
    private async Task<int?> CalculateLoserScore(Page page, string playerName, int baseMultiplier, int unopenedPenalty, int ciftMultiplier, string cancel)
    {
        string openStatus = await page.DisplayActionSheet(
            $"{playerName} - El Durumu",
            cancel,
            null,
            "Açmadı",
            "Açtı",
            "Çift Açtı");

        if (string.IsNullOrEmpty(openStatus) || openStatus == cancel)
        {
            return null;
        }
        else if (openStatus == "Açmadı")
        {
            return unopenedPenalty;
        }
        else if (openStatus == "Açtı")
        {
            var tileSum = await PromptForScoreAsync(
                page,
                playerName,
                $"Elindeki taş toplamı (0 ile {MaxManualRoundScore / baseMultiplier} arası, x{baseMultiplier}):",
                "0",
                0,
                MaxManualRoundScore / baseMultiplier);
            return tileSum.HasValue ? tileSum.Value * baseMultiplier : null;
        }
        else // "Çift Açtı"
        {
            var tileSum = await PromptForScoreAsync(
                page,
                playerName,
                $"Elindeki taş toplamı (0 ile {MaxManualRoundScore / ciftMultiplier} arası, x{ciftMultiplier}):",
                "0",
                0,
                MaxManualRoundScore / ciftMultiplier);
            return tileSum.HasValue ? tileSum.Value * ciftMultiplier : null;
        }
    }

    /// <summary>
    /// Sıradaki (ilk boş) elin numarasını döndürür. Hepsi doluysa 0.
    /// </summary>
    private int GetNextRoundNumber()
    {
        var nextRow = RoundRows.FirstOrDefault(r => !r.IsCompleted);
        return nextRow?.RoundNumber ?? 0;
    }

    [RelayCommand]
    public async Task EditParticipantAsync(ParticipantViewModel participant)
    {
        if (participant == null) return;

        var page = CurrentPage;
        if (page == null) return;

        string result = await page.DisplayPromptAsync("Düzenle", "Yeni isim:", initialValue: participant.Name);
        if (!string.IsNullOrWhiteSpace(result))
        {
            await _databaseService.UpdateParticipantNameAsync(participant.Id, result.Trim());
            await LoadDataAsync();
        }
    }

    /// <summary>
    /// Son tamamlanan eli geri alır
    /// </summary>
    [RelayCommand]
    public async Task UndoLastRoundAsync()
    {
        var page = CurrentPage;
        if (page == null) return;

        var lastCompleted = RoundRows.LastOrDefault(r => r.IsCompleted);
        if (lastCompleted == null)
        {
            await page.DisplayAlert("Bilgi", "Geri alınacak el yok.", "Tamam");
            return;
        }

        bool confirm = await page.DisplayAlert(
            "Geri Al",
            $"{lastCompleted.RoundNumber}. elin skorları geri alınacak. Devam?",
            "Evet",
            "Hayır");
        if (!confirm) return;

        await _databaseService.DeleteRoundAsync(lastCompleted.RoundNumber);
        await _databaseService.SetSettingAsync("CompletedGameSaved", "false");
        PerformHaptic();
        await LoadDataAsync();
    }

    /// <summary>
    /// Toplam skoru göster/gizle toggle
    /// </summary>
    [RelayCommand]
    public void ToggleTotals()
    {
        AreTotalsVisible = !AreTotalsVisible;
    }

    /// <summary>
    /// Tema değiştir (Light ↔ Dark)
    /// </summary>
    [RelayCommand]
    public void ToggleTheme()
    {
        ThemeService.ToggleTheme();
        foreach (var scoreCell in RoundRows.SelectMany(row => row.Scores))
            scoreCell.NotifyThemeChanged();
        OnPropertyChanged(nameof(ThemeIcon));
    }

    [RelayCommand]
    public void ToggleAccessibility()
    {
        AccessibilitySettings.Current.ToggleLargeText();
        OnPropertyChanged(nameof(AccessibilityIcon));
    }

    /// <summary>Ayarlar için sade, tek ekranda erişilebilen işlem menüsü.</summary>
    [RelayCommand]
    public async Task ShowSettingsAsync()
    {
        var page = CurrentPage;
        if (page == null) return;

        var action = await page.DisplayActionSheet(
            "Ayarlar",
            "İptal",
            null,
            "Tema",
            "Büyük Yazı Modu",
            "El Sayısını Ayarla",
            "Oyun Geçmişi",
            "Oyunu Yedekle",
            "Oyuncu İsimlerini Sıfırla");

        switch (action)
        {
            case "Tema":
                await SelectThemeAsync(page);
                break;
            case "Büyük Yazı Modu":
                ToggleAccessibility();
                break;
            case "El Sayısını Ayarla":
                await AdjustRoundsAsync();
                break;
            case "Oyun Geçmişi":
                await Shell.Current.GoToAsync(nameof(HistoryPage));
                break;
            case "Oyunu Yedekle":
                var backup = await _databaseService.GetCurrentGameBackupJsonAsync(
                    CurrentGameMode == GameMode.Pair ? "Pair" : "Single",
                    TotalRounds);
                await _shareService.ShareBackupAsync(backup);
                break;
            case "Oyuncu İsimlerini Sıfırla":
                var reset = await page.DisplayAlert(
                    "İsimleri sıfırla?",
                    "Oyuncu ve takım adları varsayılan adlarına döner. Skorlar korunur.",
                    "Sıfırla",
                    "Vazgeç");
                if (reset)
                {
                    await _databaseService.ResetParticipantNamesAsync();
                    await LoadDataAsync();
                }
                break;
        }
    }

    private async Task SelectThemeAsync(Page page)
    {
        var selection = await page.DisplayActionSheet(
            "Tema",
            "İptal",
            null,
            "Açık Tema",
            "Koyu Tema",
            "Sistem Varsayılanı");

        var theme = selection switch
        {
            "Açık Tema" => ThemeService.ThemeOption.Light,
            "Koyu Tema" => ThemeService.ThemeOption.Dark,
            "Sistem Varsayılanı" => ThemeService.ThemeOption.System,
            _ => (ThemeService.ThemeOption?)null
        };

        if (!theme.HasValue) return;
        ThemeService.SetTheme(theme.Value);
        foreach (var scoreCell in RoundRows.SelectMany(row => row.Scores))
            scoreCell.NotifyThemeChanged();
        OnPropertyChanged(nameof(ThemeIcon));
    }

    /// <summary>
    /// Sonuçları paylaş (WhatsApp, SMS vb.)
    /// </summary>
    [RelayCommand]
    public async Task ShareResultsAsync()
    {
        var participantData = Participants
            .Where(p => p.Id > 0)
            .Select(p => (p.Name, p.Score))
            .ToList();

        if (participantData.Count == 0) return;

        var page = CurrentPage;
        if (page == null) return;

        var option = await page.DisplayActionSheet(
            "Sonuçları Paylaş",
            "İptal",
            null,
            "Metin olarak",
            "Görsel sonuç kartı");

        if (option == "Görsel sonuç kartı")
        {
            await _shareService.ShareResultsCardAsync(
                CurrentGameMode == GameMode.Pair ? "Pair" : "Single",
                TotalRounds,
                participantData);
        }
        else if (option == "Metin olarak")
        {
            await _shareService.ShareResultsAsync(
                CurrentGameMode == GameMode.Pair ? "Pair" : "Single",
                TotalRounds,
                participantData);
        }
    }

    private async Task SaveRoundAndRefreshAsync(
        int roundNumber,
        List<(int pid, int score)> scores,
        bool countAsCompletedRound,
        RoundDetail? detail = null)
    {
        await _databaseService.SaveRoundAsync(roundNumber, scores, detail);
        await _databaseService.SetSettingAsync("CompletedGameSaved", "false");
        if (countAsCompletedRound)
            _adService.OnRoundCompleted();

        PerformHaptic();
        await LoadDataAsync();
        await HandleGameCompletionAsync();
    }

    private async Task HandleGameCompletionAsync()
    {
        if (RoundRows.Count == 0 || RoundRows.Any(row => !row.IsCompleted)) return;
        if (await _databaseService.GetSettingAsync("CompletedGameSaved", "false") == "true") return;

        var participantResults = Participants
            .Where(p => p.Id > 0)
            .Select(p => (p.Id, p.Name, p.Score))
            .ToList();
        if (participantResults.Count == 0) return;

        var participants = participantResults.Select(x => (x.Name, x.Score)).ToList();
        var minimumScore = participantResults.Min(x => x.Score);
        var gameWinners = participantResults.Where(x => x.Score == minimumScore).ToList();
        var isTie = gameWinners.Count != 1;

        var completedRoundDetails = await _databaseService.GetRoundDetailsAsync();
        await _databaseService.SaveCompletedGameAsync(
            _currentGameKey,
            CurrentGameMode == GameMode.Pair ? "Pair" : "Single",
            TotalRounds,
            participants,
            completedRoundDetails);
        await _databaseService.SetSettingAsync("CompletedGameSaved", "true");

        var page = CurrentPage;
        if (page == null) return;

        var winnerText = isTie ? "Berabere" : gameWinners[0].Name;

        if (IsTournamentMode)
        {
            TournamentGamesPlayed++;
            if (!isTie)
            {
                var winnerId = gameWinners[0].Id;
                _tournamentWins[winnerId] = _tournamentWins.GetValueOrDefault(winnerId) + 1;
            }

            var champion = participantResults.FirstOrDefault(x =>
                _tournamentWins.GetValueOrDefault(x.Id) >= TournamentWinsNeeded);
            IsTournamentCompleted = champion != default;

            await _databaseService.SetSettingAsync("TournamentGamesPlayed", TournamentGamesPlayed.ToString());
            await _databaseService.SetSettingAsync("TournamentWins", JsonSerializer.Serialize(_tournamentWins));
            await _databaseService.SetSettingAsync("TournamentCompleted", IsTournamentCompleted ? "true" : "false");
            await LoadDataAsync();

            if (IsTournamentCompleted)
            {
                await page.DisplayAlert(
                    "Turnuva Bitti!",
                    $"🏆 Şampiyon: {champion.Name}\n\n{TournamentStandingsText}",
                    "Tamam");
                var tournamentAction = await page.DisplayActionSheet(
                    "Turnuva Tamamlandı",
                    "Kapat",
                    null,
                    "Son Oyunu Paylaş",
                    "Yeni Oyun / Turnuva Başlat");
                if (tournamentAction == "Son Oyunu Paylaş")
                    await ShareResultsAsync();
                else if (tournamentAction == "Yeni Oyun / Turnuva Başlat")
                    await NewGameAsync();
                return;
            }

            var gameAction = await page.DisplayActionSheet(
                isTie
                    ? $"Oyun Berabere · {TournamentStandingsText}"
                    : $"{winnerText} Kazandı · {TournamentStandingsText}",
                "Kapat",
                null,
                "Sıradaki Oyunu Başlat",
                "Son Oyunu Paylaş");
            if (gameAction == "Sıradaki Oyunu Başlat")
                await StartNextTournamentGameAsync();
            else if (gameAction == "Son Oyunu Paylaş")
                await ShareResultsAsync();
            return;
        }

        var action = await page.DisplayActionSheet(
            "Oyun Bitti!",
            "Kapat",
            null,
            isTie ? "🤝 Sonuç: Berabere" : $"🏆 Kazanan: {winnerText}",
            "Sonuçları Paylaş",
            "Yeni Oyun Başlat");

        if (action == "Sonuçları Paylaş")
            await ShareResultsAsync();
        else if (action == "Yeni Oyun Başlat")
            await NewGameAsync();
    }

    [RelayCommand]
    public async Task StartNextTournamentGameAsync()
    {
        if (!IsTournamentMode || IsTournamentCompleted) return;

        var completedGameSaved = await _databaseService.GetSettingAsync("CompletedGameSaved", "false") == "true";
        if (!completedGameSaved || RoundRows.Any(row => !row.IsCompleted))
        {
            var page = CurrentPage;
            if (page != null)
                await page.DisplayAlert("Oyun Devam Ediyor", "Önce mevcut oyunun tüm ellerini tamamlayın.", "Tamam");
            return;
        }

        await _databaseService.ResetAllAsync();
        _currentGameKey = Guid.NewGuid().ToString("N");
        await _databaseService.SetSettingAsync("CurrentGameKey", _currentGameKey);
        await _databaseService.SetSettingAsync("CompletedGameSaved", "false");
        _adService.ResetRoundCounter();
        await LoadDataAsync();
    }

    /// <summary>
    /// Haptic/titreşim feedback
    /// </summary>
    private static void PerformHaptic(HapticFeedbackType type = HapticFeedbackType.Click)
    {
        try
        {
            HapticFeedback.Default.Perform(type);
        }
        catch
        {
            // Titreşim desteklenmiyorsa sessizce devam et
        }
    }

    private static async Task<int?> PromptForScoreAsync(
        Page page,
        string title,
        string message,
        string initialValue,
        int minimum,
        int maximum)
    {
        while (true)
        {
            var input = await page.DisplayPromptAsync(title, message, initialValue: initialValue, keyboard: Keyboard.Text);
            if (input is null) return null;

            if (int.TryParse(input.Trim(), out var score) && score >= minimum && score <= maximum)
                return score;

            await page.DisplayAlert(
                "Geçersiz Puan",
                $"{minimum} ile {maximum} arasında tam sayı girin.",
                "Tekrar Dene");
        }
    }
}
