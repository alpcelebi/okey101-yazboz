using SQLite;

namespace Okey101Hesapla.Models;

public class Score
{
    [PrimaryKey]
    public int ParticipantId { get; set; }
    
    public int Value { get; set; }

    // No foreign key enforcement in standard sqlite-net-pcl without extensions, 
    // but we will manage integrity in logic.
}
