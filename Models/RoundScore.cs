using SQLite;

namespace Okey101Hesapla.Models;

public class RoundScore
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }
    
    [Indexed]
    public int RoundNumber { get; set; }
    
    [Indexed]
    public int ParticipantId { get; set; }
    
    public int Score { get; set; }
}
