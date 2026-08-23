using Okey101Hesapla.Data;
using Okey101Hesapla.Models;

namespace Okey101Hesapla.Services;

public enum FinishType { Normal, Okey, Double, DoubleOkey }

public class GameService
{
    private readonly DatabaseService _databaseService;

    public GameService(DatabaseService databaseService)
    {
        _databaseService = databaseService;
    }

    public async Task FinishHandAsync(int winnerId, FinishType type, string note)
    {
        int delta = -101;
        switch (type)
        {
            case FinishType.Okey: delta = -202; break;
            case FinishType.Double: delta = -202; break;
            case FinishType.DoubleOkey: delta = -404; break;
        }

        var changes = new List<(int, int)> { (winnerId, delta) };
        string title = $"Bitirme: {type}";
        await _databaseService.ApplyTransactionAsync(title, note, changes);
    }

    public async Task HandFinishAsync(int winnerId, List<Participant> allParticipants, GameMode mode, bool isOkey, bool extra51, string note)
    {
        var changes = new List<(int, int)>();

        int winnerScore = -101;
        if (extra51) winnerScore -= 101;
        changes.Add((winnerId, winnerScore));

        int penalty;
        if (mode == GameMode.Single)
        {
            penalty = isOkey ? 800 : 400;
            foreach (var p in allParticipants)
            {
                if (p.Id != winnerId && p.Kind == "player")
                {
                    changes.Add((p.Id, penalty));
                }
            }
        }
        else
        {
            penalty = isOkey ? 1600 : 800;
            foreach (var p in allParticipants)
            {
                if (p.Id != winnerId && p.Kind == "team")
                {
                    changes.Add((p.Id, penalty));
                }
            }
        }

        string title = $"Elden Bitirme{(isOkey ? " (Okey)" : "")}";
        await _databaseService.ApplyTransactionAsync(title, note, changes);
    }

    public async Task OpeningAsync(int participantId, string note)
    {
        var changes = new List<(int, int)> { (participantId, -101) };
        await _databaseService.ApplyTransactionAsync("A\u00E7\u0131l\u0131\u015F", note, changes);
    }

    public async Task PenaltyAsync(int participantId, int count, string note)
    {
        int delta = 101 * count;
        var changes = new List<(int, int)> { (participantId, delta) };
        await _databaseService.ApplyTransactionAsync($"Ceza ({count}x)", note, changes);
    }

    public async Task ManualEntryAsync(int participantId, int delta, string note)
    {
        var changes = new List<(int, int)> { (participantId, delta) };
        await _databaseService.ApplyTransactionAsync($"Manuel: {delta}", note, changes);
    }
}
