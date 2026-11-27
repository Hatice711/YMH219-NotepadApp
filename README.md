# YMH219 - Not Defteri Uygulaması

Nesne Tabanlı Programlama (YMH 219) dersi kapsamında C# ve Windows Forms ile geliştirilmiş bir not defteri uygulamasıdır. Kullanıcı başlık ve içerikten oluşan notlar ekleyebilir, düzenleyebilir, silebilir ve arayabilir. Notlar **JSON** biçiminde bir dosyaya serileştirilerek kalıcı olarak saklanır; uygulama kapatılıp açıldığında otomatik olarak geri yüklenir.

## Geliştirici
- **Ad Soyad:** Hatice Kırmızıgül
- **Öğrenci No:** 250541102

## Kullanılan Teknolojiler
- C#
- .NET 10 (Windows Forms)
- `System.Text.Json` ile serileştirme (JSON)
- `System.IO`: `File`, `StreamReader`, `StreamWriter`
- Visual Studio
- Harici NuGet paketi kullanılmamıştır.

## Kurulum ve Çalıştırma
1. Depoyu klonlayın:
   `git clone https://github.com/Hatice711/YMH219-NotepadApp.git`
2. `NotepadApp.slnx` dosyasını Visual Studio ile açın.
3. **F5** tuşuna basarak projeyi çalıştırın.

Notlar şu dosyada saklanır:
`C:\Users\<kullanıcı>\AppData\Roaming\YMH219-NotepadApp\notes.json`
(Durum çubuğundaki yazının üzerine gelindiğinde tam yol görünür.)

> Gereksinim: Windows işletim sistemi ve .NET 10 SDK.

## Özellikler
- **Not ekleme, listeleme, düzenleme ve silme** (başlık + içerik)
- Her not için **oluşturma** ve **son düzenleme** tarihi
- Notların **JSON dosyasına kaydedilmesi** ve uygulama açılışında **otomatik yüklenmesi**
- **Her işlemden sonra otomatik kaydetme** (ekleme, güncelleme, silme)
- Seçili notu **düz metin (.txt) olarak dışa aktarma**
- Başlıkta veya içerikte **arama / filtreleme**; notlar son düzenlenene göre sıralanır
- Menü ve klavye kısayolları: **Ctrl+N** (yeni not), **Ctrl+S** (kaydet), **Ctrl+E** (dışa aktar)
- Kaydedilmemiş değişiklik göstergesi (pencere başlığında `*`), başka nota geçerken ve çıkarken kaydetme sorusu

**Hata Yönetimi**
- Not dosyası henüz yoksa (ilk çalıştırma) boş not defteriyle başlama
- Not dosyası **bozuksa** dosyanın `notes.json.bozuk_<tarih>` adıyla yedeklenmesi ve kullanıcıya bilgi verilmesi
- Dosya okunamadığında / yazılamadığında uygulamanın kapanmadan hata mesajı göstermesi
- Kaydetmenin önce geçici dosyaya yapılması (yazma yarıda kesilirse eski notlar bozulmaz)
- Başlığı boş not kaydedilmeye çalışıldığında uyarı
- Silme işleminden önce onay

## Sınıf Yapısı
| Sınıf | Görevi |
|---|---|
| `Note` | Tek bir not: kimlik (`Guid`), başlık, içerik, oluşturma ve düzenleme tarihleri |
| `NoteBook` | Notların koleksiyonu (`List<Note>`): ekleme, güncelleme, silme, arama |
| `NoteRepository` | Notları `StreamWriter` + `JsonSerializer` ile kaydetme, `StreamReader` ile yükleme; bozuk dosya yedekleme |
| `NoteExporter` | Bir notu `StreamWriter` ile `.txt` dosyasına dışa aktarma |
| `Form1` | Arayüz, menü, olaylar ve kullanıcı geri bildirimi |

## JSON Dosya Örneği
```json
[
  {
    "Id": "3f2a5c1e-8b4d-4e2a-9c7f-1a2b3c4d5e6f",
    "Title": "VTYS Konuları",
    "Content": "1.normalizasyon\n2.JOIN türleri\n3.indeksler",
    "CreatedAt": "2026-11-27T13:43:10",
    "ModifiedAt": "2026-11-27T13:43:56"
  }
]
```

## Ekran Görüntüleri
### Not Listesi ve Düzenleme
![Not listesi ekranı](NotepadApp/screenshots/not_listesi.png)

### Arama / Filtreleme
![Arama ekranı](NotepadApp/screenshots/arama.png)

## Bilinen Sınırlamalar / Geliştirme Notları
- Notlar düz metin olarak saklanır; zengin metin biçimlendirmesi (kalın, renk vb.) desteklenmez.
- Kategori / etiket desteği yoktur.
- Tüm notlar tek bir JSON dosyasında tutulur; çok sayıda not için veritabanı daha uygun olabilir.
- Aynı anda tek bir not düzenlenebilir.
