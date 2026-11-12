namespace SpeechApp;

/// <summary>
/// Ana pencere: solda metni seslendirme (TTS), sağda konuşmayı yazıya çevirme (STT).
/// Üstteki durum etiketi o an hangi işlemin yapıldığını gösterir.
/// Asıl işler TextToSpeechService sınıfındadır; form yalnızca arayüzü yönetir.
/// </summary>
public partial class MainForm : Form
{
    private readonly TextToSpeechService _tts;

    public MainForm()
    {
        InitializeComponent();

        // Servis burada (InitializeComponent'ten sonra) oluşturulur: o anda pencerenin
        // SynchronizationContext'i hazırdır ve servis olayları arayüz iş parçacığına gönderebilir.
        // Alan tanımında "= new ..." yazılsaydı form daha oluşmadan çalışır ve bağlam null olurdu.
        _tts = new TextToSpeechService();
        _tts.StateChanged += UpdateStatus;
        FormClosed += (s, e) => _tts.Dispose();

        LoadVoices();
        UpdateRateLabel();
        UpdateStatus();
    }

    /// <summary>Kurulu sesleri listeye doldurur; varsa Türkçe ses seçili gelir.</summary>
    private void LoadVoices()
    {
        cmbVoice.Items.Clear();
        foreach (var voice in _tts.Voices)
            cmbVoice.Items.Add(voice.DisplayName + " (" + voice.Language + ")");

        // Başlangıçta sentezleyicinin varsayılan sesi seçilir
        int index = _tts.Voices.ToList().FindIndex(v => v.Id == _tts.Voice.Id);
        cmbVoice.SelectedIndex = index >= 0 ? index : 0;
    }

    private void cmbVoice_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (cmbVoice.SelectedIndex >= 0)
            _tts.Voice = _tts.Voices[cmbVoice.SelectedIndex];
    }

    // Kaydırma çubuğu 5..20 arası; 10'a bölünerek 0.5x..2.0x hız elde edilir.
    private void trackRate_ValueChanged(object? sender, EventArgs e)
    {
        _tts.Rate = trackRate.Value / 10.0;
        UpdateRateLabel();
    }

    private void UpdateRateLabel()
    {
        lblRateValue.Text = (trackRate.Value / 10.0).ToString("0.0") + "x";
    }

    /// <summary>Seslendirme sürüyorsa duraklatır, duraklatılmışsa devam ettirir.</summary>
    private void btnPause_Click(object? sender, EventArgs e)
    {
        if (_tts.State == SpeechState.Speaking)
            _tts.Pause();
        else if (_tts.State == SpeechState.Paused)
            _tts.Resume();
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
        btnPause.Enabled = _tts.State != SpeechState.Idle;
        btnStop.Enabled = _tts.State != SpeechState.Idle;
        btnPause.Text = _tts.State == SpeechState.Paused ? "Devam Et" : "Duraklat";

        if (_tts.State == SpeechState.Speaking)
            ShowStatus("● SESLENDİRİLİYOR...", Color.ForestGreen);
        else if (_tts.State == SpeechState.Paused)
            ShowStatus("● SESLENDİRME DURAKLATILDI", Color.DarkOrange);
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
