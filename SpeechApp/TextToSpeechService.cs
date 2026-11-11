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

    /// <summary>Seslendirme başladığında, bittiğinde veya durdurulduğunda tetiklenir.</summary>
    public event Action? StateChanged;

    public TextToSpeechService()
    {
        _uiContext = SynchronizationContext.Current;
        _player.MediaEnded += (s, e) => RunOnUi(() => SetState(SpeechState.Idle));
    }

    /// <summary>Metni sese çevirip çalmaya başlar. Önceki seslendirme varsa durdurulur.</summary>
    public async Task SpeakAsync(string text)
    {
        Stop();

        // Metin önce bellekte bir ses akışına (stream) çevrilir, sonra MediaPlayer ile çalınır.
        SpeechSynthesisStream stream = await _synthesizer.SynthesizeTextToStreamAsync(text);
        _player.Source = MediaSource.CreateFromStream(stream, stream.ContentType);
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
