using SQLite;

namespace Okey101Hesapla.Models;

/// <summary>
/// Aktif oyundaki bir ele ait isteğe bağlı kazanan, bitiş türü ve not bilgisi.
/// Skorlardan ayrı tutulduğu için eski kurulumlarla geriye dönük uyumludur.
/// </summary>
public sealed class RoundDetail
{
    [PrimaryKey]
    public int RoundNumber { get; set; }

    public int? WinnerParticipantId { get; set; }

    [NotNull]
    public string WinnerName { get; set; } = string.Empty;

    [NotNull]
    public string FinishType { get; set; } = string.Empty;

    [NotNull]
    public string Note { get; set; } = string.Empty;

    [Ignore]
    public bool HasContent =>
        WinnerParticipantId.HasValue ||
        !string.IsNullOrWhiteSpace(WinnerName) ||
        !string.IsNullOrWhiteSpace(FinishType) ||
        !string.IsNullOrWhiteSpace(Note);
}
