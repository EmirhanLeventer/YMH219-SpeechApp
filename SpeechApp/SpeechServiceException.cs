namespace SpeechApp;

/// <summary>
/// Konuşma servislerinde (mikrofon, model, ses) kullanıcıya gösterilecek anlaşılır bir hata.
/// Form yalnızca bu türü yakalayıp mesajını gösterir.
/// </summary>
public class SpeechServiceException : Exception
{
    public SpeechServiceException(string message) : base(message)
    {
    }

    public SpeechServiceException(string message, Exception inner) : base(message, inner)
    {
    }
}
