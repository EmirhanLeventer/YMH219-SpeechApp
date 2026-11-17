namespace SpeechApp;

/// <summary>
/// Ana pencere: solda metni seslendirme (TTS), sağda konuşmayı yazıya çevirme (STT).
/// Üstteki durum etiketi o an hangi işlemin yapıldığını gösterir.
/// Asıl işler TextToSpeechService sınıfındadır; form yalnızca arayüzü yönetir.
/// </summary>
public partial class MainForm : Form
{
    private readonly TextToSpeechService _tts;
    private readonly SpeechToTextService _stt;

    public MainForm()
    {
        InitializeComponent();

        // Servis burada (InitializeComponent'ten sonra) oluşturulur: o anda pencerenin
        // SynchronizationContext'i hazırdır ve servis olayları arayüz iş parçacığına gönderebilir.
        // Alan tanımında "= new ..." yazılsaydı form daha oluşmadan çalışır ve bağlam null olurdu.
        _tts = new TextToSpeechService();
        _tts.StateChanged += UpdateStatus;
        _tts.ErrorOccurred += ShowError;

        // Türkçe model programın yanındaki "model" klasöründe aranır.
        _stt = new SpeechToTextService(Path.Combine(AppContext.BaseDirectory, "model"));
        _stt.PartialTextChanged += Stt_PartialTextChanged;
        _stt.TextRecognized += Stt_TextRecognized;
        _stt.ListeningChanged += UpdateStatus;
        _stt.ErrorOccurred += ShowError;

        FormClosed += (s, e) =>
        {
            _tts.Dispose();
            _stt.Dispose();
        };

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

        if (cmbVoice.Items.Count == 0)
        {
            cmbVoice.Items.Add("(kurulu ses bulunamadı)");
            cmbVoice.SelectedIndex = 0;
            cmbVoice.Enabled = false;
            return;
        }

        // Başlangıçta sentezleyicinin varsayılan sesi seçilir
        int index = _tts.Voices.ToList().FindIndex(v => v.Id == _tts.Voice.Id);
        cmbVoice.SelectedIndex = index >= 0 ? index : 0;
    }

    private void cmbVoice_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (cmbVoice.Enabled && cmbVoice.SelectedIndex >= 0)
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

        try
        {
            await _tts.SpeakAsync(text);
        }
        catch (SpeechServiceException ex)
        {
            ShowError(ex.Message);
        }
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

    private void btnListen_Click(object? sender, EventArgs e)
    {
        Cursor = Cursors.WaitCursor;   // model ilk seferde birkaç saniyede yüklenir
        try
        {
            _stt.Start();
        }
        catch (SpeechServiceException ex)
        {
            ShowError(ex.Message);
        }
        finally
        {
            Cursor = Cursors.Default;
        }
    }

    private void btnStopListen_Click(object? sender, EventArgs e)
    {
        _stt.Stop();
    }

    private void btnClearStt_Click(object? sender, EventArgs e)
    {
        txtRecognized.Clear();
        lstResults.Items.Clear();
    }

    /// <summary>Tanınan metni ve sonuç listesini kullanıcının seçtiği .txt dosyasına kaydeder.</summary>
    private void btnSaveStt_Click(object? sender, EventArgs e)
    {
        if (txtRecognized.Text.Trim() == "" && lstResults.Items.Count == 0)
        {
            MessageBox.Show("Kaydedilecek metin yok.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        using var dialog = new SaveFileDialog();
        dialog.Filter = "Metin dosyası (*.txt)|*.txt";
        dialog.FileName = $"konusma_{DateTime.Now:yyyyMMdd_HHmm}.txt";

        if (dialog.ShowDialog() != DialogResult.OK)
            return;

        try
        {
            ResultFileWriter.Save(dialog.FileName, txtRecognized.Text, lstResults.Items.Cast<RecognitionResult>());
            MessageBox.Show("Kaydedildi:\n" + dialog.FileName, "Kaydedildi",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
        {
            ShowError("Dosya kaydedilemedi: " + ex.Message);
        }
    }

    /// <summary>Konuşma sürerken anlaşılan kısım gri yazıyla gösterilir.</summary>
    private void Stt_PartialTextChanged(string text)
    {
        lblPartial.Text = "Anlık: " + (text == "" ? "-" : text);
    }

    /// <summary>Kesinleşen cümle metin alanının sonuna ve zaman damgasıyla sonuç listesine eklenir.</summary>
    private void Stt_TextRecognized(string text)
    {
        if (txtRecognized.TextLength > 0)
            txtRecognized.AppendText(Environment.NewLine);
        txtRecognized.AppendText(text);

        lstResults.Items.Add(new RecognitionResult(text));
        lstResults.TopIndex = lstResults.Items.Count - 1;   // en alta kaydır
    }

    /// <summary>Durum etiketini ve butonları o anki işleme göre ayarlar.</summary>
    private void UpdateStatus()
    {
        btnSpeak.Enabled = _tts.State == SpeechState.Idle;
        btnPause.Enabled = _tts.State != SpeechState.Idle;
        btnStop.Enabled = _tts.State != SpeechState.Idle;
        btnPause.Text = _tts.State == SpeechState.Paused ? "Devam Et" : "Duraklat";

        btnListen.Enabled = !_stt.IsListening;
        btnStopListen.Enabled = _stt.IsListening;

        // Dinleme ve seslendirme aynı anda olabilir; ikisi de etikette görünür.
        if (_stt.IsListening && _tts.State == SpeechState.Speaking)
            ShowStatus("● DİNLENİYOR (mikrofon açık) + SESLENDİRİLİYOR", Color.Firebrick);
        else if (_stt.IsListening)
            ShowStatus("● DİNLENİYOR (mikrofon açık)", Color.Firebrick);
        else if (_tts.State == SpeechState.Speaking)
            ShowStatus("● SESLENDİRİLİYOR...", Color.ForestGreen);
        else if (_tts.State == SpeechState.Paused)
            ShowStatus("● SESLENDİRME DURAKLATILDI", Color.DarkOrange);
        else
            ShowStatus("● HAZIR", Color.DimGray);
    }

    private void ShowError(string text)
    {
        MessageBox.Show(text, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
    }

    /// <summary>Üstteki durum etiketini değiştirir.</summary>
    private void ShowStatus(string text, Color color)
    {
        lblStatus.Text = text;
        lblStatus.ForeColor = color;
    }
}
