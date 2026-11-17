using System.Text;

namespace SpeechApp;

/// <summary>
/// Tanınan metni ve zaman damgalı sonuç listesini .txt dosyasına yazar.
/// Dosya hatalarını yakalamaz; çağıran form yakalayıp kullanıcıya gösterir.
/// </summary>
public static class ResultFileWriter
{
    public static void Save(string path, string text, IEnumerable<RecognitionResult> results)
    {
        using var writer = new StreamWriter(path, false, Encoding.UTF8);

        writer.WriteLine("Konuşmadan yazıya çevrilen metin");
        writer.WriteLine("Kaydedilme zamanı: " + DateTime.Now.ToString("dd.MM.yyyy HH:mm:ss"));
        writer.WriteLine(new string('-', 40));
        writer.WriteLine(text);
        writer.WriteLine();
        writer.WriteLine("Zaman damgalı sonuçlar:");

        foreach (RecognitionResult result in results)
            writer.WriteLine(result);
    }
}
