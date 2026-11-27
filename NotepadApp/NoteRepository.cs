using System.Text;
using System.Text.Json;

namespace NotepadApp
{
    // Notları JSON dosyasına kaydeden ve dosyadan yükleyen sınıf
    public class NoteRepository
    {
        // WriteIndented: JSON dosyası okunaklı (girintili) yazılsın
        private static readonly JsonSerializerOptions jsonOptions = new JsonSerializerOptions { WriteIndented = true };

        public string FilePath { get; }

        public NoteRepository(string filePath)
        {
            FilePath = filePath;
        }

        // Varsayılan konum: C:\Users\<kullanıcı>\AppData\Roaming\YMH219-NotepadApp\notes.json
        public static string GetDefaultFilePath()
        {
            string appData = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
            return Path.Combine(appData, "YMH219-NotepadApp", "notes.json");
        }

        // Notları dosyadan yükler (ters serileştirme)
        public List<Note> Load()
        {
            // İlk çalıştırmada dosya henüz yoktur: boş listeyle başla
            if (!File.Exists(FilePath))
                return new List<Note>();

            string json;
            using (StreamReader reader = new StreamReader(FilePath, Encoding.UTF8))
            {
                json = reader.ReadToEnd();
            }

            if (string.IsNullOrWhiteSpace(json))
                return new List<Note>();

            try
            {
                return JsonSerializer.Deserialize<List<Note>>(json, jsonOptions) ?? new List<Note>();
            }
            catch (JsonException ex)
            {
                throw new InvalidDataException("Not dosyası bozuk ya da geçersiz bir biçimde.", ex);
            }
        }

        // Notları dosyaya kaydeder (serileştirme)
        public void Save(IEnumerable<Note> notes)
        {
            string? folder = Path.GetDirectoryName(FilePath);
            if (folder != null)
                Directory.CreateDirectory(folder);   // klasör yoksa oluştur

            string json = JsonSerializer.Serialize(notes, jsonOptions);

            // Önce geçici dosyaya yaz, sonra asıl dosyanın yerine koy.
            // Böylece yazma yarıda kesilirse eski notlar bozulmaz.
            string tempPath = FilePath + ".tmp";
            using (StreamWriter writer = new StreamWriter(tempPath, false, Encoding.UTF8))
            {
                writer.Write(json);
            }

            File.Move(tempPath, FilePath, overwrite: true);
        }

        // Bozuk dosyayı yedek adıyla kenara alır; yedeğin yolunu döndürür
        public string BackupCorruptFile()
        {
            string backupPath = FilePath + $".bozuk_{DateTime.Now:yyyyMMdd_HHmmss}";
            File.Move(FilePath, backupPath);
            return backupPath;
        }
    }
}