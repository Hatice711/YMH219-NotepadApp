namespace NotepadApp
{
    // Not koleksiyonunu (List<Note>) yöneten sınıf: ekleme, güncelleme, silme, arama
    public class NoteBook
    {
        private readonly List<Note> notes;

        // Dışarıdan sadece okunabilir; değişiklikler bu sınıfın metotlarıyla yapılır
        public IReadOnlyList<Note> Notes => notes;

        public NoteBook(List<Note> initialNotes)
        {
            notes = initialNotes;
        }

        public Note Add(string title, string content)
        {
            ValidateTitle(title);

            Note note = new Note
            {
                Title = title.Trim(),
                Content = content,
                CreatedAt = DateTime.Now,
                ModifiedAt = DateTime.Now
            };

            notes.Add(note);
            return note;
        }

        public void Update(Note note, string title, string content)
        {
            ValidateTitle(title);

            note.Title = title.Trim();
            note.Content = content;
            note.ModifiedAt = DateTime.Now;   // düzenleme tarihini güncelle
        }

        public void Remove(Note note)
        {
            notes.Remove(note);
        }

        // Başlıkta veya içerikte geçen metne göre arar, en son düzenlenen en üstte olacak şekilde sıralar
        public List<Note> Search(string text)
        {
            IEnumerable<Note> result = notes;

            if (!string.IsNullOrWhiteSpace(text))
            {
                result = notes.Where(n =>
                    n.Title.Contains(text, StringComparison.CurrentCultureIgnoreCase) ||
                    n.Content.Contains(text, StringComparison.CurrentCultureIgnoreCase));
            }

            return result.OrderByDescending(n => n.ModifiedAt).ToList();
        }

        private static void ValidateTitle(string title)
        {
            if (string.IsNullOrWhiteSpace(title))
                throw new ArgumentException("Not başlığı boş olamaz.");
        }
    }
}