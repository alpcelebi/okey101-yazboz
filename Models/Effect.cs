using SQLite;

namespace Okey101Hesapla.Models;

public class Effect
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }
    
    [Indexed]
    public int HistoryId { get; set; }
    
    public int ParticipantId { get; set; }
    
    public int Delta { get; set; }
}
