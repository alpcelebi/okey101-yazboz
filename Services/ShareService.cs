namespace Okey101Hesapla.Services;

/// <summary>
/// Oyun sonuçlarını paylaşmayı sağlayan servis.
/// MAUI Share API kullanarak native paylaşım yapar.
/// </summary>
public class ShareService
{
    /// <summary>
    /// Skor tablosunu metin formatında paylaşır (WhatsApp, SMS vb.)
    /// </summary>
    public async Task ShareResultsAsync(
        string gameMode,
        int totalRounds,
        List<(string name, int score)> participants)
    {
        if (participants == null || participants.Count == 0) return;

        // Skorlara göre sırala (en düşük = en iyi)
        var sorted = participants.OrderBy(p => p.score).ToList();
        var winner = sorted.First();

        var lines = new List<string>
        {
            "🎴 Okey 101 Sonuçları",
            "━━━━━━━━━━━━━━━━━"
        };

        foreach (var p in sorted)
        {
            var prefix = p.name == winner.name ? "👑 " : "   ";
            lines.Add($"{prefix}{p.name}: {p.score}");
        }

        lines.Add("━━━━━━━━━━━━━━━━━");
        lines.Add($"{(gameMode == "Pair" ? "👥 Eşli" : "🃏 Tekli")} · {totalRounds} El");

        var text = string.Join("\n", lines);

        await Share.Default.RequestAsync(new ShareTextRequest
        {
            Text = text,
            Title = "Okey 101 Sonuçları"
        });
    }

    /// <summary>
    /// Android'de WhatsApp ve benzeri uygulamalarda paylaşılabilen PNG sonuç kartı üretir.
    /// Diğer platformlarda paylaşım metin biçimine güvenli olarak geri döner.
    /// </summary>
    public async Task ShareResultsCardAsync(
        string gameMode,
        int totalRounds,
        List<(string name, int score)> participants)
    {
        if (participants == null || participants.Count == 0) return;

#if ANDROID
        var sorted = participants.OrderBy(p => p.score).ToList();
        var filePath = Path.Combine(
            FileSystem.CacheDirectory,
            $"okey101-sonuc-{DateTimeOffset.Now.ToUnixTimeMilliseconds()}.png");

        using var bitmap = Android.Graphics.Bitmap.CreateBitmap(
            1080,
            1350,
            Android.Graphics.Bitmap.Config.Argb8888!);
        using var canvas = new Android.Graphics.Canvas(bitmap);
        using var paint = new Android.Graphics.Paint(Android.Graphics.PaintFlags.AntiAlias);

        canvas.DrawColor(Android.Graphics.Color.Rgb(13, 17, 23));

        paint.Color = Android.Graphics.Color.Rgb(22, 163, 74);
        canvas.DrawRoundRect(56, 56, 1024, 1294, 42, 42, paint);

        paint.Color = Android.Graphics.Color.Rgb(18, 26, 34);
        canvas.DrawRoundRect(64, 64, 1016, 1286, 36, 36, paint);

        paint.Color = Android.Graphics.Color.Rgb(74, 222, 128);
        paint.TextSize = 34;
        paint.SetTypeface(Android.Graphics.Typeface.Create(Android.Graphics.Typeface.Default, Android.Graphics.TypefaceStyle.Bold));
        canvas.DrawText("OKEY 101", 112, 158, paint);

        paint.Color = Android.Graphics.Color.White;
        paint.TextSize = 68;
        canvas.DrawText("OYUN SONUÇLARI", 112, 248, paint);

        paint.Color = Android.Graphics.Color.Rgb(148, 163, 184);
        paint.SetTypeface(Android.Graphics.Typeface.Default);
        paint.TextSize = 32;
        canvas.DrawText($"{(gameMode == "Pair" ? "Eşli" : "Tekli")}  •  {totalRounds} El", 112, 308, paint);

        var rowTop = 370;
        const int rowHeight = 142;
        for (var index = 0; index < sorted.Count; index++)
        {
            var result = sorted[index];
            var y = rowTop + index * rowHeight;

            paint.Color = index == 0
                ? Android.Graphics.Color.Rgb(36, 64, 45)
                : Android.Graphics.Color.Rgb(30, 41, 53);
            canvas.DrawRoundRect(96, y, 984, y + 112, 24, 24, paint);

            paint.Color = index == 0
                ? Android.Graphics.Color.Rgb(250, 204, 21)
                : Android.Graphics.Color.Rgb(148, 163, 184);
            paint.TextSize = 32;
            paint.SetTypeface(Android.Graphics.Typeface.Create(Android.Graphics.Typeface.Default, Android.Graphics.TypefaceStyle.Bold));
            canvas.DrawText(index == 0 ? "1.  KAZANAN" : $"{index + 1}.", 126, y + 67, paint);

            paint.Color = Android.Graphics.Color.White;
            paint.TextSize = 40;
            canvas.DrawText(result.name, 350, y + 67, paint);

            paint.Color = result.score > 0
                ? Android.Graphics.Color.Rgb(248, 113, 113)
                : Android.Graphics.Color.Rgb(74, 222, 128);
            paint.TextSize = 42;
            paint.TextAlign = Android.Graphics.Paint.Align.Right;
            canvas.DrawText(result.score > 0 ? $"+{result.score}" : result.score.ToString(), 946, y + 67, paint);
            paint.TextAlign = Android.Graphics.Paint.Align.Left;
        }

        paint.Color = Android.Graphics.Color.Rgb(148, 163, 184);
        paint.SetTypeface(Android.Graphics.Typeface.Default);
        paint.TextSize = 28;
        canvas.DrawText("Okey 101 Hesapla ile oluşturuldu", 112, 1215, paint);

        await using (var stream = File.Create(filePath))
        {
            bitmap.Compress(Android.Graphics.Bitmap.CompressFormat.Png!, 100, stream);
        }

        await Share.Default.RequestAsync(new ShareFileRequest
        {
            Title = "Okey 101 Sonuç Kartı",
            File = new ShareFile(filePath)
        });
#else
        await ShareResultsAsync(gameMode, totalRounds, participants);
#endif
    }

    /// <summary>Aktif oyunun dışarı aktarılabilir JSON yedeğini paylaşır.</summary>
    public async Task ShareBackupAsync(string backupJson)
    {
        var filePath = Path.Combine(
            FileSystem.CacheDirectory,
            $"okey101-yedek-{DateTimeOffset.Now:yyyyMMdd-HHmmss}.json");
        await File.WriteAllTextAsync(filePath, backupJson);

        await Share.Default.RequestAsync(new ShareFileRequest
        {
            Title = "Okey 101 Oyun Yedeği",
            File = new ShareFile(filePath)
        });
    }
}
