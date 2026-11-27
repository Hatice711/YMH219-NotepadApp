using System.Text;

namespace NotepadApp
{
    // Bir notu düz metin (.txt) dosyası olarak dışa aktaran sınıf
    public class NoteExporter
    {
        public void ExportToText(Note note, string filePath)
        {
            using StreamWriter writer = new StreamWriter(filePath, false, Encoding.UTF8);

            writer.WriteLine(note.Title);
            writer.WriteLine(new string('=', Math.Max(10, note.Title.Length)));
            writer.WriteLine($"Oluşturulma  : {note.CreatedAt:dd.MM.yyyy HH:mm}");
            writer.WriteLine($"Son düzenleme: {note.ModifiedAt:dd.MM.yyyy HH:mm}");
            writer.WriteLine();
            writer.WriteLine(note.Content);
        }

        // Not başlığından geçerli bir dosya adı önerir (ör. "Alışveriş listesi.txt")
        public static string SuggestFileName(Note note)
        {
            string name = note.Title;
            foreach (char c in Path.GetInvalidFileNameChars())
                name = name.Replace(c, '_');

            return name.Trim() + ".txt";
        }
    }
}