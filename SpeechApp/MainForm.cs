namespace SpeechApp;

/// <summary>
/// Ana pencere: solda metni seslendirme (TTS), sağda konuşmayı yazıya çevirme (STT).
/// Üstteki durum etiketi o an hangi işlemin yapıldığını gösterir.
/// </summary>
public partial class MainForm : Form
{
    public MainForm()
    {
        InitializeComponent();
        ShowStatus("● HAZIR", Color.DimGray);
    }

    /// <summary>Üstteki durum etiketini değiştirir.</summary>
    private void ShowStatus(string text, Color color)
    {
        lblStatus.Text = text;
        lblStatus.ForeColor = color;
    }
}
