using Windows.Media.Core;
using Windows.Media.Playback;
using Windows.Media.SpeechSynthesis;

namespace SpeechApp;

/// <summary>
/// Metni sese çevirir ve çalar (Text-to-Speech).
/// Windows'un yerleşik konuşma sentezleyicisini (Windows.Media.SpeechSynthesis) kullanır;
/// Türkçe "Microsoft Tolga" sesi Windows ile birlikte gelir.
/// Form bilmez; durum değişince StateChanged olayıyla haber verir.
/// </summary>
public class TextToSpeechService : IDisposable
{
    private readonly SpeechSynthesizer _synthesizer = new SpeechSynthesizer();
    private readonly MediaPlayer _player = new MediaPlayer();

    // MediaPlayer olaylarını arka plandaki bir iş parçacığından gönderir.
    // Formdaki kontrollere dokunabilmek için olayı arayüz iş parçacığına geri yollarız.
    private readonly SynchronizationContext? _uiContext;

    public SpeechState State { get; private set; } = SpeechState.Idle;

    /// <summary>Bilgisayarda kurulu konuşma sesleri.</summary>
    public IReadOnlyList<VoiceInformation> Voices => SpeechSynthesizer.AllVoices;

    /// <summary>Seçili ses (ör. Microsoft Tolga - Türkçe).</summary>
    public VoiceInformation Voice
    {
        get => _synthesizer.Voice;
        set => _synthesizer.Voice = value;
    }

    /// <summary>Konuşma hızı: 1.0 normal, 0.5 yarı hız, 2.0 iki kat. Bir sonraki seslendirmede geçerli olur.</summary>
    public double Rate
    {
        get => _synthesizer.Options.SpeakingRate;
        set => _synthesizer.Options.SpeakingRate = value;
    }

    /// <summary>Seslendirme başladığında, bittiğinde veya durdurulduğunda tetiklenir.</summary>
    public event Action? StateChanged;

    /// <summary>Çalma sırasında bir hata olursa tetiklenir.</summary>
    public event Action<string>? ErrorOccurred;

    public TextToSpeechService()
    {
        _uiContext = SynchronizationContext.Current;
        _player.MediaEnded += (s, e) => RunOnUi(() => SetState(SpeechState.Idle));

        // Ses çalınamazsa (ör. hoparlör/ses kartı yok) durum boşa döner ve hata bildirilir.
        _player.MediaFailed += (s, e) => RunOnUi(() =>
        {
            SetState(SpeechState.Idle);
            ErrorOccurred?.Invoke("Ses çalınamadı: " + e.ErrorMessage);
        });
    }

    /// <summary>
    /// Metni sese çevirip çalmaya başlar. Önceki seslendirme varsa durdurulur.
    /// Ses yoksa veya servis çalışmıyorsa SpeechServiceException fırlatır.
    /// </summary>
    public async Task SpeakAsync(string text)
    {
        Stop();

        if (Voices.Count == 0)
            throw new SpeechServiceException("Bilgisayarda kurulu bir seslendirme sesi bulunamadı.\n" +
                                             "Ayarlar > Saat ve dil > Konuşma bölümünden ses ekleyebilirsiniz.");

        try
        {
            // Metin önce bellekte bir ses akışına (stream) çevrilir, sonra MediaPlayer ile çalınır.
            SpeechSynthesisStream stream = await _synthesizer.SynthesizeTextToStreamAsync(text);
            _player.Source = MediaSource.CreateFromStream(stream, stream.ContentType);
            _player.Play();
        }
        catch (Exception ex)
        {
            throw new SpeechServiceException("Seslendirme servisine erişilemedi: " + ex.Message, ex);
        }

        SetState(SpeechState.Speaking);
    }

    public void Pause()
    {
        if (State != SpeechState.Speaking)
            return;

        _player.Pause();
        SetState(SpeechState.Paused);
    }

    /// <summary>Duraklatılan seslendirmeye kaldığı yerden devam eder.</summary>
    public void Resume()
    {
        if (State != SpeechState.Paused)
            return;

        _player.Play();
        SetState(SpeechState.Speaking);
    }

    public void Stop()
    {
        _player.Pause();
        _player.Source = null;   // çalınan sesi bırak; tekrar Play denirse baştan başlamaz
        SetState(SpeechState.Idle);
    }

    private void SetState(SpeechState state)
    {
        if (State == state)
            return;

        State = state;
        StateChanged?.Invoke();
    }

    private void RunOnUi(Action action)
    {
        if (_uiContext != null)
            _uiContext.Post(_ => action(), null);
        else
            action();
    }

    public void Dispose()
    {
        _player.Dispose();
        _synthesizer.Dispose();
    }
}
