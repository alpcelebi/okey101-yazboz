using SQLite;
using Okey101Hesapla.Models;
using System.Text.Json;

namespace Okey101Hesapla.Data;

public class DatabaseService
{
    private SQLiteAsyncConnection _database = null!;

    private async Task Init()
    {
        if (_database is not null)
            return;

        var dbPath = Path.Combine(FileSystem.AppDataDirectory, "okey101.db3");

        _database = new SQLiteAsyncConnection(dbPath);

        await _database.CreateTableAsync<Participant>();
        await _database.CreateTableAsync<Score>(); // Cache for total score
        await _database.CreateTableAsync<History>();
        await _database.CreateTableAsync<Models.Effect>();
        await _database.CreateTableAsync<RoundScore>(); // Round Scores
        await _database.CreateTableAsync<RoundDetail>(); // Optional winner/note for each round
        await _database.CreateTableAsync<GameSetting>(); // Settings
        await _database.CreateTableAsync<CompletedGame>(); // Completed game history

        var count = await _database.Table<Participant>().CountAsync();
        if (count == 0)
        {
            await SeedData();
        }
    }

    private async Task SeedData()
    {
        var participants = new List<Participant>
        {
            new() { Name = "Oyuncu 1", Kind = "player", Ordering = 1 },
            new() { Name = "Oyuncu 2", Kind = "player", Ordering = 2 },
            new() { Name = "Oyuncu 3", Kind = "player", Ordering = 3 },
            new() { Name = "Oyuncu 4", Kind = "player", Ordering = 4 },
            new() { Name = "Takım 1", Kind = "team", Ordering = 1 },
            new() { Name = "Takım 2", Kind = "team", Ordering = 2 }
        };

        foreach (var p in participants)
        {
            await _database.InsertAsync(p);
            await _database.InsertAsync(new Score { ParticipantId = p.Id, Value = 0 });
        }

        await _database.InsertAsync(new GameSetting { Key = "TotalRounds", Value = "11" });
    }

    public async Task<List<Participant>> GetParticipantsAsync()
    {
        await Init();
        return await _database.Table<Participant>().OrderBy(x => x.Ordering).ToListAsync();
    }

    public async Task<List<Score>> GetScoresAsync()
    {
        await Init();
        return await _database.Table<Score>().ToListAsync();
    }

    public async Task<List<History>> GetHistoryAsync()
    {
        await Init();
        return await _database.Table<History>().OrderByDescending(x => x.Timestamp).Take(50).ToListAsync();
    }

    public async Task<List<RoundScore>> GetRoundScoresAsync()
    {
        await Init();
        return await _database.Table<RoundScore>().OrderBy(x => x.RoundNumber).ToListAsync();
    }

    public async Task<List<RoundDetail>> GetRoundDetailsAsync()
    {
        await Init();
        return await _database.Table<RoundDetail>().OrderBy(x => x.RoundNumber).ToListAsync();
    }

    public async Task<RoundDetail?> GetRoundDetailAsync(int roundNumber)
    {
        await Init();
        return await _database.Table<RoundDetail>()
            .Where(x => x.RoundNumber == roundNumber)
            .FirstOrDefaultAsync();
    }

    public async Task<bool> HasRoundScoresAsync()
    {
        await Init();
        return await _database.Table<RoundScore>().CountAsync() > 0;
    }

    public async Task<List<CompletedGame>> GetCompletedGamesAsync()
    {
        await Init();
        return await _database.Table<CompletedGame>()
            .OrderByDescending(x => x.CompletedAt)
            .ToListAsync();
    }

    /// <summary>
    /// Aynı aktif oyun yeniden düzenlenip bitirilirse yeni bir kayıt üretmek yerine
    /// geçmiş özetini günceller.
    /// </summary>
    public async Task SaveCompletedGameAsync(
        string gameKey,
        string gameMode,
        int totalRounds,
        List<(string name, int score)> participants,
        IReadOnlyList<RoundDetail>? roundDetails = null)
    {
        await Init();
        var results = participants
            .OrderBy(x => x.score)
            .Select(x => new CompletedGameResult { Name = x.name, Score = x.score })
            .ToList();

        if (results.Count == 0) return;

        var item = await _database.Table<CompletedGame>()
            .Where(x => x.GameKey == gameKey)
            .FirstOrDefaultAsync();

        if (item == null)
        {
            item = new CompletedGame { GameKey = gameKey };
            await _database.InsertAsync(item);
        }

        item.CompletedAt = DateTimeOffset.Now.ToUnixTimeMilliseconds();
        item.GameMode = gameMode;
        item.TotalRounds = totalRounds;
        item.WinnerName = results.Count > 1 && results[0].Score == results[1].Score
            ? "Berabere"
            : results[0].Name;
        item.ResultsJson = JsonSerializer.Serialize(results);
        item.RoundDetailsJson = JsonSerializer.Serialize((roundDetails ?? [])
            .Where(x => x.HasContent)
            .OrderBy(x => x.RoundNumber)
            .Select(x => new CompletedGameRoundDetail
            {
                RoundNumber = x.RoundNumber,
                WinnerName = x.WinnerName,
                FinishType = x.FinishType,
                Note = x.Note
            }));
        await _database.UpdateAsync(item);
    }

    public async Task<string> GetCurrentGameBackupJsonAsync(string gameMode, int totalRounds)
    {
        await Init();
        var participants = await GetParticipantsAsync();
        var scores = await GetScoresAsync();
        var roundScores = await GetRoundScoresAsync();
        var roundDetails = await GetRoundDetailsAsync();

        var activeKind = gameMode == "Pair" ? "team" : "player";
        var activeCount = gameMode == "Pair" ? 2 : 4;
        var activeParticipants = participants
            .Where(x => x.Kind == activeKind)
            .OrderBy(x => x.Ordering)
            .Take(activeCount)
            .ToList();

        var namesById = activeParticipants.ToDictionary(x => x.Id, x => x.Name);
        var backup = new GameBackup
        {
            GameMode = gameMode,
            TotalRounds = totalRounds,
            Participants = activeParticipants.Select(p => new GameBackupParticipant
            {
                Name = p.Name,
                Kind = p.Kind,
                Ordering = p.Ordering,
                TotalScore = scores.FirstOrDefault(s => s.ParticipantId == p.Id)?.Value ?? 0
            }).ToList(),
            Rounds = roundScores
                .Where(r => namesById.ContainsKey(r.ParticipantId))
                .GroupBy(r => r.RoundNumber)
                .OrderBy(g => g.Key)
                .Select(g => new GameBackupRound
                {
                    RoundNumber = g.Key,
                    WinnerName = roundDetails.FirstOrDefault(d => d.RoundNumber == g.Key)?.WinnerName ?? string.Empty,
                    FinishType = roundDetails.FirstOrDefault(d => d.RoundNumber == g.Key)?.FinishType ?? string.Empty,
                    Note = roundDetails.FirstOrDefault(d => d.RoundNumber == g.Key)?.Note ?? string.Empty,
                    Scores = g.Select(r => new GameBackupScore
                    {
                        ParticipantName = namesById[r.ParticipantId],
                        Score = r.Score
                    }).ToList()
                }).ToList()
        };

        return JsonSerializer.Serialize(backup, new JsonSerializerOptions { WriteIndented = true });
    }

    public async Task AddParticipantAsync(string name)
    {
        await Init();
        var players = await _database.Table<Participant>().Where(x => x.Kind == "player").ToListAsync();
        int maxOrder = players.Any() ? players.Max(x => x.Ordering) : 0;

        var p = new Participant { Name = name, Kind = "player", Ordering = maxOrder + 1 };
        await _database.InsertAsync(p);
        await _database.InsertAsync(new Score { ParticipantId = p.Id, Value = 0 });
    }

    public async Task RemoveParticipantAsync(int id)
    {
        await Init();
        await _database.RunInTransactionAsync(tran =>
        {
            tran.Execute("DELETE FROM Participant WHERE Id = ?", id);
            tran.Execute("DELETE FROM Score WHERE ParticipantId = ?", id);
            tran.Execute("DELETE FROM RoundScore WHERE ParticipantId = ?", id);
        });
    }

    public async Task UpdateParticipantNameAsync(int id, string name)
    {
        await Init();
        var p = await _database.Table<Participant>().Where(x => x.Id == id).FirstOrDefaultAsync();
        if (p != null)
        {
            p.Name = name;
            await _database.UpdateAsync(p);
        }
    }

    public async Task SaveRoundAsync(
        int roundNumber,
        List<(int participantId, int score)> roundScores,
        RoundDetail? detail = null)
    {
        await Init();
        await _database.RunInTransactionAsync(tran =>
        {
            tran.Execute("DELETE FROM RoundScore WHERE RoundNumber = ?", roundNumber);
            tran.Execute("DELETE FROM RoundDetail WHERE RoundNumber = ?", roundNumber);

            foreach (var item in roundScores)
            {
                tran.Insert(new RoundScore
                {
                    RoundNumber = roundNumber,
                    ParticipantId = item.participantId,
                    Score = item.score
                });
            }

            if (detail?.HasContent == true)
            {
                detail.RoundNumber = roundNumber;
                detail.WinnerName = detail.WinnerName.Trim();
                detail.FinishType = detail.FinishType.Trim();
                detail.Note = detail.Note.Trim();
                tran.Insert(detail);
            }

            RecalculateTotals(tran);
        });
    }

    /// <summary>
    /// Belirli bir elin skorlarını siler ve toplamları yeniden hesaplar.
    /// Geri al (undo) ve sıfırla işlemleri için kullanılır.
    /// </summary>
    public async Task DeleteRoundAsync(int roundNumber)
    {
        await Init();
        await _database.RunInTransactionAsync(tran =>
        {
            tran.Execute("DELETE FROM RoundScore WHERE RoundNumber = ?", roundNumber);
            tran.Execute("DELETE FROM RoundDetail WHERE RoundNumber = ?", roundNumber);
            RecalculateTotals(tran);
        });
    }

    public async Task DeleteRoundsAfterAsync(int maxRoundNumber)
    {
        await Init();
        await _database.RunInTransactionAsync(tran =>
        {
            tran.Execute("DELETE FROM RoundScore WHERE RoundNumber > ?", maxRoundNumber);
            tran.Execute("DELETE FROM RoundDetail WHERE RoundNumber > ?", maxRoundNumber);
            RecalculateTotals(tran);
        });
    }

    /// <summary>
    /// Tüm katılımcıların toplam skorlarını RoundScore tablosundan yeniden hesaplar.
    /// Transaction içinde çağrılmalıdır.
    /// </summary>
    private static void RecalculateTotals(SQLiteConnection tran)
    {
        var allRoundScores = tran.Table<RoundScore>().ToList();
        var participants = tran.Table<Participant>().ToList();
        foreach (var p in participants)
        {
            var total = allRoundScores.Where(x => x.ParticipantId == p.Id).Sum(x => x.Score);
            var scoreEntry = tran.Find<Score>(p.Id);
            if (scoreEntry != null)
            {
                scoreEntry.Value = total;
                tran.Update(scoreEntry);
            }
            else
            {
                tran.Insert(new Score { ParticipantId = p.Id, Value = total });
            }
        }
    }

    public async Task ApplyTransactionAsync(string title, string note, List<(int participantId, int delta)> changes)
    {
        await Init();
        await _database.RunInTransactionAsync(tran =>
        {
            var history = new History
            {
                Title = title,
                Note = note,
                Timestamp = DateTimeOffset.Now.ToUnixTimeMilliseconds()
            };
            tran.Insert(history);

            foreach (var change in changes)
            {
                var effect = new Models.Effect
                {
                    HistoryId = history.Id,
                    ParticipantId = change.participantId,
                    Delta = change.delta
                };
                tran.Insert(effect);

                var score = tran.Find<Score>(change.participantId);
                if (score != null)
                {
                    score.Value += change.delta;
                    tran.Update(score);
                }
            }
        });
    }

    public async Task UndoLastActionAsync(History historyItem)
    {
        await Init();
        var effects = await _database.Table<Models.Effect>().Where(x => x.HistoryId == historyItem.Id).ToListAsync();

        await _database.RunInTransactionAsync(tran =>
        {
            foreach (var effect in effects)
            {
                var score = tran.Find<Score>(effect.ParticipantId);
                if (score != null)
                {
                    score.Value -= effect.Delta;
                    tran.Update(score);
                }
            }

            tran.Execute("DELETE FROM Effect WHERE HistoryId = ?", historyItem.Id);
            tran.Execute("DELETE FROM History WHERE Id = ?", historyItem.Id);
        });
    }

    /// <summary>
    /// Varsayılan katılımcıları oluşturur veya ayarlar.
    /// playerCount parametresi ile esnek oyuncu sayısı desteklenir (2-6).
    /// </summary>
    public async Task EnsureDefaultParticipantsAsync(int playerCount = 4)
    {
        await Init();
        await _database.RunInTransactionAsync(tran =>
        {
            const int defaultTeams = 2;

            var players = tran.Table<Participant>()
                .Where(x => x.Kind == "player")
                .OrderBy(x => x.Ordering)
                .ToList();
            var teams = tran.Table<Participant>()
                .Where(x => x.Kind == "team")
                .OrderBy(x => x.Ordering)
                .ToList();

            // Fazla oyuncuları sil
            foreach (var extra in players.Skip(playerCount).Concat(teams.Skip(defaultTeams)))
            {
                tran.Execute("DELETE FROM Participant WHERE Id = ?", extra.Id);
                tran.Execute("DELETE FROM Score WHERE ParticipantId = ?", extra.Id);
                tran.Execute("DELETE FROM RoundScore WHERE ParticipantId = ?", extra.Id);
                tran.Execute("UPDATE RoundDetail SET WinnerParticipantId = NULL WHERE WinnerParticipantId = ?", extra.Id);
            }

            // Yeniden oku
            players = tran.Table<Participant>()
                .Where(x => x.Kind == "player")
                .OrderBy(x => x.Ordering)
                .ToList();
            teams = tran.Table<Participant>()
                .Where(x => x.Kind == "team")
                .OrderBy(x => x.Ordering)
                .ToList();

            // Mevcut oyuncuların sırasını düzelt
            for (int i = 0; i < players.Count; i++)
            {
                if (players[i].Ordering != i + 1)
                {
                    players[i].Ordering = i + 1;
                    tran.Update(players[i]);
                }

                if (tran.Find<Score>(players[i].Id) == null)
                {
                    tran.Insert(new Score { ParticipantId = players[i].Id, Value = 0 });
                }
            }

            for (int i = 0; i < teams.Count; i++)
            {
                if (teams[i].Ordering != i + 1)
                {
                    teams[i].Ordering = i + 1;
                    tran.Update(teams[i]);
                }

                if (tran.Find<Score>(teams[i].Id) == null)
                {
                    tran.Insert(new Score { ParticipantId = teams[i].Id, Value = 0 });
                }
            }

            // Eksik oyuncuları oluştur
            for (int i = players.Count; i < playerCount; i++)
            {
                var p = new Participant
                {
                    Name = $"Oyuncu {i + 1}",
                    Kind = "player",
                    Ordering = i + 1
                };
                tran.Insert(p);
                tran.Insert(new Score { ParticipantId = p.Id, Value = 0 });
            }

            for (int i = teams.Count; i < defaultTeams; i++)
            {
                var t = new Participant
                {
                    Name = $"Takım {i + 1}",
                    Kind = "team",
                    Ordering = i + 1
                };
                tran.Insert(t);
                tran.Insert(new Score { ParticipantId = t.Id, Value = 0 });
            }
        });
    }

    public async Task ResetAllAsync()
    {
        await Init();
        await _database.RunInTransactionAsync(tran =>
        {
            tran.Execute("UPDATE Score SET Value = 0");
            tran.Execute("DELETE FROM History");
            tran.Execute("DELETE FROM Effect");
            tran.Execute("DELETE FROM RoundScore");
            tran.Execute("DELETE FROM RoundDetail");
        });
    }

    public async Task ResetParticipantNamesAsync()
    {
        await Init();
        var participants = await _database.Table<Participant>().ToListAsync();
        foreach (var participant in participants)
        {
            participant.Name = participant.Kind == "team"
                ? $"Takım {participant.Ordering}"
                : $"Oyuncu {participant.Ordering}";
            await _database.UpdateAsync(participant);
        }
    }

    public async Task SetSettingAsync(string key, string value)
    {
        await Init();
        var setting = await _database.Table<GameSetting>().Where(x => x.Key == key).FirstOrDefaultAsync();
        if (setting == null)
        {
            await _database.InsertAsync(new GameSetting { Key = key, Value = value });
        }
        else
        {
            setting.Value = value;
            await _database.UpdateAsync(setting);
        }
    }

    public async Task<string> GetSettingAsync(string key, string defaultValue = "")
    {
        await Init();
        var setting = await _database.Table<GameSetting>().Where(x => x.Key == key).FirstOrDefaultAsync();
        return setting?.Value ?? defaultValue;
    }
}
