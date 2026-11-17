using System.Text.Json;
using NAudio.Wave;
using Vosk;

namespace SpeechApp;

/// <summary>
/// Mikrofondan gelen konuşmayı yazıya çevirir (Speech-to-Text).
/// Ses NAudio ile mikrofondan alınır, Vosk kütüphanesi ve Türkçe modeli ile yazıya çevrilir.
/// İnternet gerektirmez. Form bilmez; sonuçları olaylarla bildirir.
/// </summary>
public class SpeechToTextService : IDisposable
{
    /// <summary>Vosk modelinin beklediği ses biçimi: saniyede 16000 örnek, 16 bit, tek kanal.</summary>
    private const int SampleRate = 16000;

    private readonly string _modelPath;
    private Model? _model;
    private VoskRecognizer? _recognizer;
    private WaveInEvent? _waveIn;

    // Mikrofon verisi arka plan iş parçacığında işlenirken tanıyıcı (recognizer) başka yerden
    // kapatılmasın diye: tanıyıcıyı kullanan her yer bu kilidi alır (aynı anda tek kişi).
    private readonly object _recognizerLock = new object();

    // Mikrofon verisi arka plandaki bir iş parçacığında gelir; sonuçları arayüz iş parçacığına yollarız.
    private readonly SynchronizationContext? _uiContext;

    public bool IsListening { get; private set; }

    /// <summary>Konuşma sürerken o ana kadar anlaşılan (henüz kesinleşmemiş) metin.</summary>
    public event Action<string>? PartialTextChanged;

    /// <summary>Bir cümle bitince (kısa bir sessizlikten sonra) kesinleşen metin.</summary>
    public event Action<string>? TextRecognized;

    /// <summary>Dinleme başladığında veya durduğunda tetiklenir.</summary>
    public event Action? ListeningChanged;

    /// <summary>Dinleme sırasında bir hata olursa (ör. mikrofon çıkarıldı) tetiklenir.</summary>
    public event Action<string>? ErrorOccurred;

    public SpeechToTextService(string modelPath)
    {
        _modelPath = modelPath;
        _uiContext = SynchronizationContext.Current;
        Vosk.Vosk.SetLogLevel(-1);   // Vosk'un konsola yazdığı teknik mesajları kapat
    }

    /// <summary>
    /// Dinlemeyi başlatır. Model veya mikrofon yoksa ya da açılamazsa
    /// SpeechServiceException fırlatır (form yakalayıp kullanıcıya gösterir).
    /// </summary>
    public void Start()
    {
        if (IsListening)
            return;

        LoadModel();

        if (WaveInEvent.DeviceCount == 0)
            throw new SpeechServiceException("Bilgisayarda bağlı bir mikrofon bulunamadı.");

        _recognizer = new VoskRecognizer(_model, SampleRate);

        _waveIn = new WaveInEvent();
        _waveIn.WaveFormat = new WaveFormat(SampleRate, 16, 1);
        _waveIn.BufferMilliseconds = 100;   // her 100 ms'de bir ses parçası gelir
        _waveIn.DataAvailable += WaveIn_DataAvailable;
        _waveIn.RecordingStopped += WaveIn_RecordingStopped;

        try
        {
            _waveIn.StartRecording();
        }
        catch (Exception ex)
        {
            // Mikrofon başka bir program tarafından kullanılıyor veya erişim engellenmiş olabilir.
            _waveIn.Dispose();
            _waveIn = null;
            _recognizer.Dispose();
            _recognizer = null;
            throw new SpeechServiceException("Mikrofon açılamadı. Başka bir program kullanıyor olabilir " +
                                             "veya Windows mikrofon izni kapalı olabilir.\n\n" + ex.Message, ex);
        }

        IsListening = true;
        ListeningChanged?.Invoke();
    }

    /// <summary>Türkçe modeli ilk kullanımda bir kez yükler.</summary>
    private void LoadModel()
    {
        if (_model != null)
            return;

        if (!Directory.Exists(_modelPath))
            throw new SpeechServiceException("Türkçe konuşma tanıma modeli bulunamadı:\n" + _modelPath +
                                             "\n\nModeli indirme adımları README dosyasında yazıyor.");

        // Klasör var ama içi boş/eksikse Vosk hata fırlatmaz, geçersiz bir model oluşturur ve
        // sonraki adımda program çöker. Bu yüzden modelin ana dosyası (final.mdl) önceden aranır.
        bool hasModelFile = Directory.EnumerateFiles(_modelPath, "final.mdl", SearchOption.AllDirectories).Any();
        if (!hasModelFile)
            throw new SpeechServiceException("Model klasörü eksik veya bozuk (final.mdl dosyası yok):\n" + _modelPath +
                                             "\n\nModeli README dosyasındaki adımlarla yeniden indirin.");

        try
        {
            _model = new Model(_modelPath);
        }
        catch (Exception ex)
        {
            throw new SpeechServiceException("Konuşma tanıma modeli yüklenemedi. Model klasörü eksik veya bozuk olabilir.", ex);
        }
    }

    /// <summary>Kaydı durdurur. Asıl temizlik RecordingStopped olayında yapılır.</summary>
    public void Stop()
    {
        if (IsListening)
            _waveIn?.StopRecording();
    }

    /// <summary>Mikrofondan her ses parçası geldiğinde çalışır (arka plan iş parçacığı).</summary>
    private void WaveIn_DataAvailable(object? sender, WaveInEventArgs e)
    {
        lock (_recognizerLock)
        {
            if (_recognizer == null)
                return;   // dinleme durdurulmuş veya pencere kapanmış

            // AcceptWaveform true dönerse bir cümle bitmiştir; false ise konuşma devam ediyordur.
            if (_recognizer.AcceptWaveform(e.Buffer, e.BytesRecorded))
            {
                string text = ReadJson(_recognizer.Result(), "text");
                if (text != "")
                    RunOnUi(() => TextRecognized?.Invoke(text));
                RunOnUi(() => PartialTextChanged?.Invoke(""));
            }
            else
            {
                string partial = ReadJson(_recognizer.PartialResult(), "partial");
                RunOnUi(() => PartialTextChanged?.Invoke(partial));
            }
        }
    }

    /// <summary>
    /// Kayıt durduğunda çalışır (NAudio bunu arayüz iş parçacığında çağırır).
    /// Son söylenen ama henüz kesinleşmemiş kısım da burada alınır.
    /// </summary>
    private void WaveIn_RecordingStopped(object? sender, StoppedEventArgs e)
    {
        lock (_recognizerLock)
        {
            if (_recognizer != null)
            {
                string text = ReadJson(_recognizer.FinalResult(), "text");
                if (text != "")
                    TextRecognized?.Invoke(text);

                _recognizer.Dispose();
                _recognizer = null;
            }
        }

        _waveIn?.Dispose();
        _waveIn = null;

        IsListening = false;
        PartialTextChanged?.Invoke("");
        ListeningChanged?.Invoke();

        // Kayıt kullanıcı istemeden durduysa (ör. mikrofon çıkarıldı) Exception dolu gelir.
        if (e.Exception != null)
            ErrorOccurred?.Invoke("Mikrofon kaydı beklenmedik şekilde durdu: " + e.Exception.Message);
    }

    /// <summary>Vosk sonuçları JSON gelir, ör: { "text" : "merhaba dünya" }. İstenen alanı okur.</summary>
    private static string ReadJson(string json, string field)
    {
        using JsonDocument doc = JsonDocument.Parse(json);
        if (doc.RootElement.TryGetProperty(field, out JsonElement value))
            return value.GetString() ?? "";
        return "";
    }

    private void RunOnUi(Action action)
    {
        if (_uiContext != null)
            _uiContext.Post(_ => action(), null);
        else
            action();
    }

    /// <summary>
    /// Pencere kapanırken çağrılır. Dinleme sürüyorsa önce olay bağlantıları kesilir ki
    /// kapandıktan sonra gelen son ses parçası veya "kayıt durdu" olayı silinmiş nesneleri kullanmasın.
    /// </summary>
    public void Dispose()
    {
        if (_waveIn != null)
        {
            _waveIn.DataAvailable -= WaveIn_DataAvailable;
            _waveIn.RecordingStopped -= WaveIn_RecordingStopped;
            _waveIn.StopRecording();
            _waveIn.Dispose();
            _waveIn = null;
        }

        lock (_recognizerLock)
        {
            _recognizer?.Dispose();
            _recognizer = null;
        }

        _model?.Dispose();
        _model = null;
        IsListening = false;
    }
}
