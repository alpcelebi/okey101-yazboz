using SQLite;

namespace Okey101Hesapla.Models;

/// <summary>
/// Bitmiş bir oyunun özetini saklar. Aktif oyunun el skorlarından bağımsızdır;
/// yeni oyuna geçildiğinde geçmiş korunur.
/// </summary>
public class CompletedGame
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    [Indexed]
    [NotNull]
    public string GameKey { get; set; } = string.Empty;

    public long CompletedAt { get; set; }

    [NotNull]
    public string GameMode { get; set; } = "Single";

    public int TotalRounds { get; set; }

    [NotNull]
    public string WinnerName { get; set; } = string.Empty;

    /// <summary>Skora göre sıralı sonuçların JSON karşılığı.</summary>
    [NotNull]
    public string ResultsJson { get; set; } = "[]";

    /// <summary>Tamamlanan oyundaki kazanan/bitiş/not bilgilerinin JSON karşılığı.</summary>
    // Nullable bırakılması, eski canlı veritabanlarına ALTER TABLE ile güvenli eklenmesini sağlar.
    public string? RoundDetailsJson { get; set; } = "[]";
}

public sealed class CompletedGameResult
{
    public string Name { get; set; } = string.Empty;
    public int Score { get; set; }
}

public sealed class CompletedGameRoundDetail
{
    public int RoundNumber { get; set; }
    public string WinnerName { get; set; } = string.Empty;
    public string FinishType { get; set; } = string.Empty;
    public string Note { get; set; } = string.Empty;
}

public sealed class GameBackup
{
    public int SchemaVersion { get; set; } = 2;
    public DateTimeOffset ExportedAt { get; set; } = DateTimeOffset.Now;
    public string GameMode { get; set; } = "Single";
    public int TotalRounds { get; set; }
    public List<GameBackupParticipant> Participants { get; set; } = [];
    public List<GameBackupRound> Rounds { get; set; } = [];
}

public sealed class GameBackupParticipant
{
    public string Name { get; set; } = string.Empty;
    public string Kind { get; set; } = string.Empty;
    public int Ordering { get; set; }
    public int TotalScore { get; set; }
}

public sealed class GameBackupRound
{
    public int RoundNumber { get; set; }
    public string WinnerName { get; set; } = string.Empty;
    public string FinishType { get; set; } = string.Empty;
    public string Note { get; set; } = string.Empty;
    public List<GameBackupScore> Scores { get; set; } = [];
}

public sealed class GameBackupScore
{
    public string ParticipantName { get; set; } = string.Empty;
    public int Score { get; set; }
}
