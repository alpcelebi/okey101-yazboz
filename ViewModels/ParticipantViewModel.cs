using CommunityToolkit.Mvvm.ComponentModel;
using Okey101Hesapla.Models;

namespace Okey101Hesapla.ViewModels;

public partial class ParticipantViewModel : ObservableObject
{
    private Participant _participant;
    
    public int Id => _participant.Id;
    public string Kind => _participant.Kind;
    public int Ordering => _participant.Ordering;

    public ParticipantViewModel(Participant participant, int score)
    {
        _participant = participant;
        Name = participant.Name;
        Score = score;
    }

    public void UpdateFrom(Participant participant, int score)
    {
        _participant = participant;
        Name = participant.Name;
        Score = score;
        OnPropertyChanged(nameof(Id));
        OnPropertyChanged(nameof(Kind));
        OnPropertyChanged(nameof(Ordering));
        OnPropertyChanged(nameof(AvatarInitial));
        OnPropertyChanged(nameof(ScoreColor));
    }

    [ObservableProperty]
    private string _name = string.Empty;

    partial void OnNameChanged(string value)
    {
        _participant.Name = value;
        OnPropertyChanged(nameof(AvatarInitial));
    }

    [ObservableProperty]
    private int _score;

    partial void OnScoreChanged(int value)
    {
        OnPropertyChanged(nameof(ScoreColor));
        OnPropertyChanged(nameof(FormattedScore));
    }

    /// <summary>
    /// Renge ihtiyaç duymadan pozitif ve negatif skorların ayırt edilmesini sağlar.
    /// </summary>
    public string FormattedScore => Score > 0 ? $"+{Score}" : Score.ToString();

    /// <summary>
    /// Avatar dairesi için ilk harf
    /// </summary>
    public string AvatarInitial => string.IsNullOrEmpty(Name) ? "?" : Name[..1].ToUpperInvariant();

    /// <summary>
    /// Avatar renk indeksi (0-5 arası)
    /// </summary>
    [ObservableProperty]
    private int _avatarColorIndex;

    /// <summary>
    /// Bu oyuncu lider mi? (en düşük skor)
    /// </summary>
    [ObservableProperty]
    private bool _isLeader;

    /// <summary>
    /// Skor rengi: negatif=yeşil (iyi), pozitif=kırmızı (kötü), sıfır=gri
    /// ScoreColor, tema bağımlı renkleri kullanmak için View tarafında AppThemeBinding ile handle edilir.
    /// Bu property sadece renk durumunu belirtir: "negative", "positive", "zero"
    /// </summary>
    public string ScoreColor
    {
        get
        {
            if (Score < 0) return "negative";
            if (Score > 0) return "positive";
            return "zero";
        }
    }
}
