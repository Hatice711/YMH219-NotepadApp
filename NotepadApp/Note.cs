namespace NotepadApp
{
    // Tek bir notu temsil eden sınıf (föydeki "Not" sınıfı)
    public class Note
    {
        // JSON'dan geri yüklenebilmeleri için özelliklerin "set" kısmı public
        public Guid Id { get; set; } = Guid.NewGuid();   // her nota benzersiz kimlik
        public string Title { get; set; } = "";
        public string Content { get; set; } = "";
        public DateTime CreatedAt { get; set; } = DateTime.Now;    // oluşturma tarihi
        public DateTime ModifiedAt { get; set; } = DateTime.Now;   // son düzenleme tarihi

        // ListBox notu listelerken bu metni gösterir
        public override string ToString()
        {
            return string.IsNullOrWhiteSpace(Title) ? "(Başlıksız not)" : Title;
        }
    }
}