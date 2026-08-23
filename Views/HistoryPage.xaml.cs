using System.Collections.ObjectModel;
using System.Globalization;
using System.Text.Json;
using Okey101Hesapla.Data;
using Okey101Hesapla.Models;

namespace Okey101Hesapla.Views;

public partial class HistoryPage : ContentPage
{
    private readonly DatabaseService _databaseService;

    public ObservableCollection<CompletedGameDisplay> Games { get; } = [];
    public bool HasGames => Games.Count > 0;
    public bool IsEmpty => !HasGames;

    public HistoryPage(DatabaseService databaseService)
    {
        InitializeComponent();
        _databaseService = databaseService;
        BindingContext = this;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await ReloadAsync();
    }

    private async Task ReloadAsync()
    {
        var games = await _databaseService.GetCompletedGamesAsync();
        Games.Clear();
        foreach (var game in games)
            Games.Add(CompletedGameDisplay.From(game));

        OnPropertyChanged(nameof(HasGames));
        OnPropertyChanged(nameof(IsEmpty));
    }

    private async void BackButton_Clicked(object? sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("..");
    }

    private async void Games_SelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.FirstOrDefault() is not CompletedGameDisplay item) return;
        if (sender is CollectionView collectionView)
            collectionView.SelectedItem = null;

        await DisplayAlert("Oyun Detayı", item.DetailText, "Tamam");
    }
}

public sealed class CompletedGameDisplay
{
    public string DateText { get; init; } = string.Empty;
    public string ModeText { get; init; } = string.Empty;
    public string WinnerText { get; init; } = string.Empty;
    public string ResultsText { get; init; } = string.Empty;
    public string DetailText { get; init; } = string.Empty;

    public static CompletedGameDisplay From(CompletedGame game)
    {
        var results = JsonSerializer.Deserialize<List<CompletedGameResult>>(game.ResultsJson) ?? [];
        List<CompletedGameRoundDetail> roundDetails;
        try
        {
            roundDetails = JsonSerializer.Deserialize<List<CompletedGameRoundDetail>>(game.RoundDetailsJson ?? "[]") ?? [];
        }
        catch (JsonException)
        {
            roundDetails = [];
        }
        var rows = results.Select((result, index) =>
            $"{index + 1}. {result.Name}: {(result.Score > 0 ? "+" : string.Empty)}{result.Score}").ToList();
        var detailRows = roundDetails.Select(detail =>
        {
            var values = new List<string>();
            if (!string.IsNullOrWhiteSpace(detail.WinnerName)) values.Add($"🏆 {detail.WinnerName}");
            if (!string.IsNullOrWhiteSpace(detail.FinishType)) values.Add(detail.FinishType);
            if (!string.IsNullOrWhiteSpace(detail.Note)) values.Add(detail.Note);
            return $"{detail.RoundNumber}. el: {string.Join(" · ", values)}";
        }).ToList();
        var timestamp = DateTimeOffset.FromUnixTimeMilliseconds(game.CompletedAt)
            .ToLocalTime()
            .ToString("dd MMMM yyyy, HH:mm", CultureInfo.GetCultureInfo("tr-TR"));
        var mode = game.GameMode == "Pair" ? "Eşli" : "Tekli";

        return new CompletedGameDisplay
        {
            DateText = timestamp,
            ModeText = $"{mode} · {game.TotalRounds} El",
            WinnerText = $"🏆 {game.WinnerName}",
            ResultsText = string.Join("  ·  ", rows),
            DetailText = $"{mode} · {game.TotalRounds} El\n{timestamp}\n\n" +
                         string.Join("\n", rows) +
                         (detailRows.Count == 0 ? string.Empty : "\n\nEl Notları\n" + string.Join("\n", detailRows))
        };
    }
}
