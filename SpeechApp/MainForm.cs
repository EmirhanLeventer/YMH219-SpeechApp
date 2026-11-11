namespace SpeechApp;

/// <summary>
/// Ana pencere: solda metni seslendirme (TTS), sağda konuşmayı yazıya çevirme (STT).
/// Üstteki durum etiketi o an hangi işlemin yapıldığını gösterir.
/// Asıl işler TextToSpeechService sınıfındadır; form yalnızca arayüzü yönetir.
/// </summary>
public partial class MainForm : Form
{
    private readonly TextToSpeechService _tts = new TextToSpeechService();

    public MainForm()
    {
        InitializeComponent();

        _tts.StateChanged += UpdateStatus;
        FormClosed += (s, e) => _tts.Dispose();
        UpdateStatus();
    }

    private async void btnSpeak_Click(object? sender, EventArgs e)
    {
        string text = txtSpeak.Text.Trim();
        if (text == "")
        {
            MessageBox.Show("Seslendirilecek bir metin yazın.", "Metin boş",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
            txtSpeak.Focus();
            return;
        }

        await _tts.SpeakAsync(text);
    }

    private void btnStop_Click(object? sender, EventArgs e)
    {
        _tts.Stop();
    }

    private void btnClearTts_Click(object? sender, EventArgs e)
    {
        _tts.Stop();
        txtSpeak.Clear();
        txtSpeak.Focus();
    }

    /// <summary>Durum etiketini ve butonları o anki işleme göre ayarlar.</summary>
    private void UpdateStatus()
    {
        btnSpeak.Enabled = _tts.State == SpeechState.Idle;
        btnStop.Enabled = _tts.State != SpeechState.Idle;

        if (_tts.State == SpeechState.Speaking)
            ShowStatus("● SESLENDİRİLİYOR...", Color.ForestGreen);
        else
            ShowStatus("● HAZIR", Color.DimGray);
    }

    /// <summary>Üstteki durum etiketini değiştirir.</summary>
    private void ShowStatus(string text, Color color)
    {
        lblStatus.Text = text;
        lblStatus.ForeColor = color;
    }
}
