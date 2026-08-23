using SQLite;

namespace Okey101Hesapla.Models;

public class GameSetting
{
    [PrimaryKey]
    public string Key { get; set; } = string.Empty;
    public string Value { get; set; } = string.Empty;
}
