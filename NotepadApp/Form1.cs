namespace NotepadApp
{
    public partial class Form1 : Form
    {
        private readonly NoteRepository repository = new NoteRepository(NoteRepository.GetDefaultFilePath());
        private readonly NoteExporter exporter = new NoteExporter();
        private NoteBook notebook = new NoteBook(new List<Note>());

        private Note? selectedNote;     // düzenlenen not (null = yeni, henüz kaydedilmemiş not)
        private bool isDirty;           // kaydedilmemiş değişiklik var mı?
        private bool isLoading;         // kod alanları doldururken olayları yok saymak için

        // Menü
        private readonly MenuStrip menu = new MenuStrip();

        // Sol taraf: arama ve not listesi
        private readonly TextBox txtSearch = new TextBox();
        private readonly ListBox lstNotes = new ListBox();
        private readonly Label lblCount = new Label();

        // Sağ taraf: düzenleme alanı
        private readonly TextBox txtTitle = new TextBox();
        private readonly RichTextBox txtContent = new RichTextBox();
        private readonly Label lblDates = new Label();
        private readonly Button btnNew = new Button();
        private readonly Button btnSave = new Button();
        private readonly Button btnDelete = new Button();
        private readonly Button btnExport = new Button();

        // Alt durum çubuğu
        private readonly StatusStrip statusStrip = new StatusStrip();
        private readonly ToolStripStatusLabel lblStatus = new ToolStripStatusLabel();

        public Form1()
        {
            InitializeComponent();
            BuildUi();
            LoadNotes();

            FormClosing += Form1_FormClosing;
            ShowNote(null);
            RefreshList(null);
        }

        // ================= Arayüzün oluşturulması =================

        private void BuildUi()
        {
            Text = "Not Defteri - YMH219";
            ClientSize = new Size(960, 600);
            MinimumSize = new Size(800, 480);
            StartPosition = FormStartPosition.CenterScreen;
            Font = new Font("Segoe UI", 10);

            BuildMenu();

            SplitContainer split = new SplitContainer();
            split.Dock = DockStyle.Fill;
            split.Panel1MinSize = 200;
            split.Panel1.Padding = new Padding(8);
            split.Panel2.Padding = new Padding(8);
            BuildListPanel(split.Panel1);
            BuildEditorPanel(split.Panel2);

            statusStrip.ShowItemToolTips = true;   // durum yazısının üzerine gelince tam dosya yolu görünsün
            lblStatus.ToolTipText = repository.FilePath;
            statusStrip.Items.Add(lblStatus);

            Controls.Add(split);
            Controls.Add(statusStrip);
            Controls.Add(menu);
            MainMenuStrip = menu;
            split.BringToFront();   // Fill olan kontrol en son yerleşsin

            Load += (s, e) => split.SplitterDistance = 280;   // sol listenin genişliği
        }

        private void BuildMenu()
        {
            ToolStripMenuItem fileMenu = new ToolStripMenuItem("Dosya");
            fileMenu.DropDownItems.Add(CreateMenuItem("Yeni Not", Keys.Control | Keys.N, BtnNew_Click));
            fileMenu.DropDownItems.Add(CreateMenuItem("Kaydet", Keys.Control | Keys.S, BtnSave_Click));
            fileMenu.DropDownItems.Add(new ToolStripSeparator());
            fileMenu.DropDownItems.Add(CreateMenuItem("Dışa Aktar (.txt)...", Keys.Control | Keys.E, BtnExport_Click));
            fileMenu.DropDownItems.Add(new ToolStripSeparator());
            fileMenu.DropDownItems.Add(CreateMenuItem("Çıkış", Keys.None, (s, e) => Close()));

            ToolStripMenuItem editMenu = new ToolStripMenuItem("Düzen");
            editMenu.DropDownItems.Add(CreateMenuItem("Notu Sil", Keys.None, BtnDelete_Click));

            menu.Items.Add(fileMenu);
            menu.Items.Add(editMenu);
        }

        private static ToolStripMenuItem CreateMenuItem(string text, Keys shortcut, EventHandler onClick)
        {
            ToolStripMenuItem item = new ToolStripMenuItem(text, null, onClick);
            if (shortcut != Keys.None)
                item.ShortcutKeys = shortcut;
            return item;
        }

        private void BuildListPanel(Control panel)
        {
            txtSearch.Dock = DockStyle.Top;
            txtSearch.PlaceholderText = "🔍 Başlık veya içerikte ara...";
            txtSearch.TextChanged += (s, e) => RefreshList(selectedNote);

            lstNotes.Dock = DockStyle.Fill;
            lstNotes.IntegralHeight = false;
            lstNotes.SelectedIndexChanged += LstNotes_SelectedIndexChanged;

            lblCount.Dock = DockStyle.Bottom;
            lblCount.AutoSize = true;
            lblCount.ForeColor = Color.DimGray;
            lblCount.Padding = new Padding(0, 4, 0, 0);

            panel.Controls.Add(lstNotes);
            panel.Controls.Add(txtSearch);
            panel.Controls.Add(lblCount);
            lstNotes.BringToFront();
        }

        private void BuildEditorPanel(Control panel)
        {
            Label lblTitleCaption = new Label { Text = "Başlık:", Dock = DockStyle.Top, AutoSize = true };
            Label lblContentCaption = new Label { Text = "İçerik:", Dock = DockStyle.Top, AutoSize = true, Padding = new Padding(0, 8, 0, 0) };

            txtTitle.Dock = DockStyle.Top;
            txtTitle.MaxLength = 100;
            txtTitle.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            txtTitle.TextChanged += Editor_TextChanged;

            txtContent.Dock = DockStyle.Fill;
            txtContent.AcceptsTab = true;
            txtContent.TextChanged += Editor_TextChanged;

            lblDates.Dock = DockStyle.Bottom;
            lblDates.AutoSize = true;
            lblDates.ForeColor = Color.DimGray;
            lblDates.Padding = new Padding(0, 6, 0, 0);

            FlowLayoutPanel buttons = new FlowLayoutPanel { Dock = DockStyle.Bottom, AutoSize = true, WrapContents = false, Padding = new Padding(0, 6, 0, 0) };
            SetupButton(btnNew, "➕ Yeni Not", BtnNew_Click);
            SetupButton(btnSave, "💾 Kaydet", BtnSave_Click);
            SetupButton(btnDelete, "🗑 Sil", BtnDelete_Click);
            SetupButton(btnExport, "📄 Dışa Aktar (.txt)", BtnExport_Click);
            buttons.Controls.AddRange(new Control[] { btnNew, btnSave, btnDelete, btnExport });

            // Dock sırası: Fill önce eklenir; üsttekiler aşağıdan yukarıya, alttakiler yukarıdan aşağıya
            panel.Controls.Add(txtContent);
            panel.Controls.Add(lblContentCaption);
            panel.Controls.Add(txtTitle);
            panel.Controls.Add(lblTitleCaption);
            panel.Controls.Add(lblDates);
            panel.Controls.Add(buttons);
        }

        private static void SetupButton(Button button, string text, EventHandler onClick)
        {
            button.Text = text;
            button.AutoSize = true;
            button.MinimumSize = new Size(100, 36);
            button.Click += onClick;
        }

        // ================= Yükleme ve kaydetme =================

        // Program açılınca notları JSON dosyasından otomatik yükler
        private void LoadNotes()
        {
            List<Note> loaded;

            try
            {
                loaded = repository.Load();
            }
            catch (InvalidDataException ex)
            {
                // Dosya bozuk: yedekle ve boş not defteriyle başla
                string backup = repository.BackupCorruptFile();
                MessageBox.Show(
                    ex.Message + "\n\nBozuk dosya şu adla yedeklendi:\n" + backup +
                    "\n\nUygulama boş bir not defteriyle başlatılıyor.",
                    "Not dosyası bozuk", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                loaded = new List<Note>();
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
            {
                MessageBox.Show("Not dosyası okunamadı:\n" + ex.Message,
                    "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                loaded = new List<Note>();
            }

            notebook = new NoteBook(loaded);
            lblStatus.Text = $"{loaded.Count} not yüklendi (notes.json)";
        }

        // Tüm notları diske yazar (her işlemden sonra otomatik çağrılır)
        private bool SaveToDisk()
        {
            try
            {
                repository.Save(notebook.Notes);
                lblStatus.Text = $"Tüm notlar kaydedildi ({DateTime.Now:HH:mm:ss})";
                return true;
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
            {
                MessageBox.Show("Notlar dosyaya kaydedilemedi:\n" + ex.Message,
                    "Kaydetme hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        // ================= Liste ve düzenleyici =================

        // Listeyi arama metnine göre yeniden doldurur
        private void RefreshList(Note? noteToSelect)
        {
            isLoading = true;

            lstNotes.BeginUpdate();
            lstNotes.Items.Clear();
            foreach (Note note in notebook.Search(txtSearch.Text))
                lstNotes.Items.Add(note);
            lstNotes.EndUpdate();

            if (noteToSelect != null && lstNotes.Items.Contains(noteToSelect))
                lstNotes.SelectedItem = noteToSelect;

            isLoading = false;

            lblCount.Text = txtSearch.Text.Length > 0
                ? $"{lstNotes.Items.Count} sonuç  (toplam {notebook.Notes.Count} not)"
                : $"Toplam {notebook.Notes.Count} not";
        }

        // Seçilen notu düzenleme alanına getirir (null = boş yeni not)
        private void ShowNote(Note? note)
        {
            isLoading = true;
            selectedNote = note;
            txtTitle.Text = note?.Title ?? "";
            txtContent.Text = note?.Content ?? "";
            isLoading = false;

            isDirty = false;
            UpdateUi();
        }

        private void SelectInList(Note? note)
        {
            isLoading = true;
            if (note != null && lstNotes.Items.Contains(note))
                lstNotes.SelectedItem = note;
            else
                lstNotes.ClearSelected();
            isLoading = false;
        }

        private void UpdateUi()
        {
            btnSave.Enabled = isDirty;
            btnDelete.Enabled = selectedNote != null;
            btnExport.Enabled = selectedNote != null;

            lblDates.Text = selectedNote == null
                ? "Yeni not (henüz kaydedilmedi)"
                : $"Oluşturulma: {selectedNote.CreatedAt:dd.MM.yyyy HH:mm}     Son düzenleme: {selectedNote.ModifiedAt:dd.MM.yyyy HH:mm}";

            Text = "Not Defteri - YMH219" + (isDirty ? "  *" : "");   // * = kaydedilmemiş değişiklik
        }

        // Kutulardaki metin, notun kayıtlı halinden farklı mı?
        private bool HasUnsavedChanges()
        {
            string savedTitle = selectedNote?.Title ?? "";
            string savedContent = selectedNote?.Content ?? "";

            return txtTitle.Text != savedTitle || txtContent.Text != savedContent;
        }

        private void Editor_TextChanged(object? sender, EventArgs e)
        {
            if (isLoading)
                return;

            isDirty = HasUnsavedChanges();
            UpdateUi();
        }

        // Kaydedilmemiş değişiklik varsa kullanıcıya sorar. Devam edilebilirse true döner.
        private bool ConfirmSaveIfDirty()
        {
            if (!isDirty)
                return true;

            DialogResult answer = MessageBox.Show(
                "Kaydedilmemiş değişiklikler var. Kaydedilsin mi?", "Not Defteri",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            return answer == DialogResult.No || SaveCurrent();
        }

        // Düzenleme alanındaki notu kaydeder (yeni ise ekler, varsa günceller)
        private bool SaveCurrent()
        {
            try
            {
                if (selectedNote == null)
                    selectedNote = notebook.Add(txtTitle.Text, txtContent.Text);
                else
                    notebook.Update(selectedNote, txtTitle.Text, txtContent.Text);
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTitle.Focus();
                return false;
            }

            isDirty = false;
            SaveToDisk();
            RefreshList(selectedNote);
            UpdateUi();
            return true;
        }

        // ================= Olaylar =================

        private void LstNotes_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (isLoading || lstNotes.SelectedItem is not Note clicked || clicked == selectedNote)
                return;

            if (!ConfirmSaveIfDirty())
            {
                SelectInList(selectedNote);   // kaydedilemediyse eski seçime geri dön
                return;
            }

            ShowNote(clicked);
            SelectInList(clicked);
        }

        private void BtnNew_Click(object? sender, EventArgs e)
        {
            if (!ConfirmSaveIfDirty())
                return;

            ShowNote(null);
            SelectInList(null);
            txtTitle.Focus();
        }

        private void BtnSave_Click(object? sender, EventArgs e)
        {
            if (isDirty)
                SaveCurrent();
        }

        private void BtnDelete_Click(object? sender, EventArgs e)
        {
            if (selectedNote == null)
                return;

            DialogResult answer = MessageBox.Show(
                $"\"{selectedNote}\" notu silinsin mi?\nBu işlem geri alınamaz.", "Notu Sil",
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (answer != DialogResult.Yes)
                return;

            notebook.Remove(selectedNote);
            SaveToDisk();
            ShowNote(null);
            RefreshList(null);
        }

        private void BtnExport_Click(object? sender, EventArgs e)
        {
            // Değişiklik varsa önce kaydet ki dışa aktarılan hali güncel olsun
            if (isDirty && !SaveCurrent())
                return;

            if (selectedNote == null)
            {
                MessageBox.Show("Dışa aktarmak için önce bir not seçin.", "Uyarı",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using SaveFileDialog dialog = new SaveFileDialog();
            dialog.Title = "Notu Dışa Aktar";
            dialog.Filter = "Metin dosyası (*.txt)|*.txt";
            dialog.FileName = NoteExporter.SuggestFileName(selectedNote);

            if (dialog.ShowDialog(this) != DialogResult.OK)
                return;

            try
            {
                exporter.ExportToText(selectedNote, dialog.FileName);
                MessageBox.Show("Not dışa aktarıldı:\n" + dialog.FileName, "Dışa Aktarıldı",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
            {
                MessageBox.Show("Dosya yazılamadı:\n" + ex.Message, "Hata",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Form1_FormClosing(object? sender, FormClosingEventArgs e)
        {
            if (!isDirty)
                return;

            DialogResult answer = MessageBox.Show(
                "Kaydedilmemiş değişiklikler var. Çıkmadan önce kaydedilsin mi?", "Not Defteri",
                MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);

            if (answer == DialogResult.Cancel || (answer == DialogResult.Yes && !SaveCurrent()))
                e.Cancel = true;   // kapanmayı iptal et
        }
    }
}