using SQLite;

namespace Okey101Hesapla.Models;

public class History
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }
    
    [NotNull]
    public string Title { get; set; } = string.Empty;
    
    public string? Note { get; set; }
    
    public long Timestamp { get; set; }
}
