using SQLite;

namespace Okey101Hesapla.Models;

public class Participant
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }
    
    [NotNull]
    public string Name { get; set; } = string.Empty;
    
    [NotNull]
    public string Kind { get; set; } = "player"; // "player" or "team"
    
    public int Ordering { get; set; }
}
