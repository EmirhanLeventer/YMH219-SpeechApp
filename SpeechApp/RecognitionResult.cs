namespace SpeechApp;

/// <summary>
/// Yazıya çevrilmiş tek bir cümle ve tanındığı zaman.
/// </summary>
public class RecognitionResult
{
    public DateTime Time { get; }
    public string Text { get; }

    public RecognitionResult(string text)
    {
        Text = text;
        Time = DateTime.Now;
    }

    /// <summary>Listede görünecek hâli, ör: [14:05:12] merhaba dünya</summary>
    public override string ToString()
    {
        return $"[{Time:HH:mm:ss}] {Text}";
    }
}
