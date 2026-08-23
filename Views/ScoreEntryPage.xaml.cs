using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using Okey101Hesapla.Models;

namespace Okey101Hesapla.Views;

/// <summary>Skor şablonlarını, tüm puanları ve isteğe bağlı el bilgisini tek ekranda alır.</summary>
public partial class ScoreEntryPage : ContentPage
{
    private const int MaximumManualScore = 808;
    private readonly TaskCompletionSource<RoundEntryResult?> _completion = new();
    private bool _resultSet;
    private WinnerOption? _selectedWinner;
    private string _selectedFinishType = "Belirtilmedi";
    private string _noteText = string.Empty;

    public ObservableCollection<QuickScoreItem> Items { get; } = [];
    public ObservableCollection<WinnerOption> WinnerOptions { get; } = [];
    public IReadOnlyList<string> FinishTypes { get; } =
        ["Belirtilmedi", "Normal", "Okeyle Bitti", "Elden", "Elden Okey", "Çift", "Çift Okey"];

    public string Subtitle { get; }
    public Task<RoundEntryResult?> ResultTask => _completion.Task;

    public WinnerOption? SelectedWinner
    {
        get => _selectedWinner;
        set
        {
            if (_selectedWinner == value) return;
            _selectedWinner = value;
            OnPropertyChanged();
        }
    }

    public string SelectedFinishType
    {
        get => _selectedFinishType;
        set
        {
            if (_selectedFinishType == value) return;
            _selectedFinishType = value;
            OnPropertyChanged();
        }
    }

    public string NoteText
    {
        get => _noteText;
        set
        {
            if (_noteText == value) return;
            _noteText = value;
            OnPropertyChanged();
        }
    }

    public ScoreEntryPage(int roundNumber, IEnumerable<QuickScoreItem> items, RoundDetail? existingDetail = null)
    {
        InitializeComponent();
        Subtitle = $"{roundNumber}. el · Şablona dokunun veya puanı elle yazın.";

        WinnerOptions.Add(new WinnerOption(null, "Kazanan belirtilmedi"));
        foreach (var item in items)
        {
            Items.Add(item);
            WinnerOptions.Add(new WinnerOption(item.ParticipantId, item.Name));
        }

        SelectedWinner = existingDetail?.WinnerParticipantId is int winnerId
            ? WinnerOptions.FirstOrDefault(x => x.ParticipantId == winnerId) ?? WinnerOptions[0]
            : WinnerOptions[0];
        SelectedFinishType = FinishTypes.Contains(existingDetail?.FinishType ?? string.Empty)
            ? existingDetail!.FinishType
            : "Belirtilmedi";
        NoteText = existingDetail?.Note ?? string.Empty;
        BindingContext = this;
    }

    public static async Task<RoundEntryResult?> ShowAsync(
        Page sourcePage,
        int roundNumber,
        IEnumerable<QuickScoreItem> items,
        RoundDetail? existingDetail = null)
    {
        var page = new ScoreEntryPage(roundNumber, items, existingDetail);
        await sourcePage.Navigation.PushModalAsync(new NavigationPage(page));
        return await page.ResultTask;
    }

    private static void ApplyScore(object? sender, int score)
    {
        if (sender is Button { CommandParameter: QuickScoreItem item })
            item.ScoreText = score.ToString();
    }

    private void Plus101Button_Clicked(object? sender, EventArgs e) => ApplyScore(sender, 101);
    private void Plus202Button_Clicked(object? sender, EventArgs e) => ApplyScore(sender, 202);
    private void Minus101Button_Clicked(object? sender, EventArgs e) => ApplyScore(sender, -101);

    private void OkeyFinishButton_Clicked(object? sender, EventArgs e)
    {
        if (sender is not Button { CommandParameter: QuickScoreItem item }) return;
        item.ScoreText = "-202";
        SelectedWinner = WinnerOptions.FirstOrDefault(x => x.ParticipantId == item.ParticipantId);
        SelectedFinishType = "Okeyle Bitti";
        try
        {
            HapticFeedback.Default.Perform(HapticFeedbackType.Click);
        }
        catch
        {
            // Cihaz titreşimi desteklemiyorsa giriş akışı devam eder.
        }
    }

    private async void SaveButton_Clicked(object? sender, EventArgs e)
    {
        var scores = new List<RoundScoreInput>();
        foreach (var item in Items)
        {
            if (!int.TryParse(item.ScoreText?.Trim(), out var score) || score is < -MaximumManualScore or > MaximumManualScore)
            {
                await DisplayAlert(
                    "Geçersiz Puan",
                    $"{item.Name} için −{MaximumManualScore} ile +{MaximumManualScore} arasında tam sayı girin.",
                    "Tamam");
                return;
            }

            scores.Add(new RoundScoreInput { ParticipantId = item.ParticipantId, Score = score });
        }

        var winner = SelectedWinner?.ParticipantId is int
            ? SelectedWinner
            : null;
        var finishType = SelectedFinishType == "Belirtilmedi" ? string.Empty : SelectedFinishType;

        _resultSet = true;
        _completion.TrySetResult(new RoundEntryResult
        {
            Scores = scores,
            Detail = new RoundDetail
            {
                WinnerParticipantId = winner?.ParticipantId,
                WinnerName = winner?.Name ?? string.Empty,
                FinishType = finishType,
                Note = NoteText?.Trim() ?? string.Empty
            }
        });
        await Navigation.PopModalAsync();
    }

    private async void CancelButton_Clicked(object? sender, EventArgs e)
    {
        _resultSet = true;
        _completion.TrySetResult(null);
        await Navigation.PopModalAsync();
    }

    protected override void OnDisappearing()
    {
        base.OnDisappearing();
        if (!_resultSet)
            _completion.TrySetResult(null);
    }
}

public sealed class QuickScoreItem : ObservableObject
{
    private string _scoreText = "0";

    public int ParticipantId { get; init; }
    public string Name { get; init; } = string.Empty;

    public string ScoreText
    {
        get => _scoreText;
        set => SetProperty(ref _scoreText, value);
    }
}

public sealed record WinnerOption(int? ParticipantId, string Name);

public sealed class RoundEntryResult
{
    public IReadOnlyList<RoundScoreInput> Scores { get; init; } = [];
    public RoundDetail Detail { get; init; } = new();
}
