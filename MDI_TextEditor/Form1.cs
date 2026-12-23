namespace MDI_TextEditor
{
    public partial class Form1 : Form
    {
        private string searchText = "";

        public Form1()
        {
            InitializeComponent();

            // Window цэс
            windowToolStripMenuItem.DropDownItems.Add("Cascade", null, (s, e) => LayoutMdi(MdiLayout.Cascade));
            windowToolStripMenuItem.DropDownItems.Add("Tile Horizontal", null, (s, e) => LayoutMdi(MdiLayout.TileHorizontal));
            windowToolStripMenuItem.DropDownItems.Add("Tile Vertical", null, (s, e) => LayoutMdi(MdiLayout.TileVertical));
            windowToolStripMenuItem.DropDownItems.Add("Arrange Icons", null, (s, e) => LayoutMdi(MdiLayout.ArrangeIcons));
            windowToolStripMenuItem.DropDownItems.Add("Close All", null, (s, e) =>
            {
                foreach (Form f in MdiChildren) f.Close();
            });
            menuStrip1.MdiWindowListItem = windowToolStripMenuItem;

            // File цэс
            var fileMenu = (ToolStripMenuItem)newToolStripMenuItem.OwnerItem;
            fileMenu.DropDownItems.Insert(1, new ToolStripMenuItem("Open", null, (s, e) => OpenFile()));
            fileMenu.DropDownItems.Insert(2, new ToolStripMenuItem("Save", null, (s, e) => SaveFile()));
            exitToolStripMenuItem.Click += (s, e) => Close();

            // Edit цэс
            var edit = new ToolStripMenuItem("Edit");
            edit.DropDownItems.Add("Copy", null, (s, e) => ActiveBox()?.Copy());
            var paste = new ToolStripMenuItem("Paste", null, (s, e) => ActiveBox()?.Paste());
            edit.DropDownItems.Add(paste);
            edit.DropDownOpening += (s, e) => paste.Enabled = Clipboard.ContainsText();
            edit.DropDownItems.Add(new ToolStripMenuItem("Find", null, (s, e) => Find(), Keys.Control | Keys.F));
            edit.DropDownItems.Add(new ToolStripMenuItem("Find Next", null, (s, e) => FindNext(), Keys.F3));
            menuStrip1.Items.Insert(1, edit);

            // Format цэс
            var format = new ToolStripMenuItem("Format");
            format.DropDownItems.Add("Color", null, (s, e) => ChangeColor());
            format.DropDownItems.Add("Font", null, (s, e) => ChangeFont());
            format.DropDownItems.Add("Left", null, (s, e) => Align(HorizontalAlignment.Left));
            format.DropDownItems.Add("Center", null, (s, e) => Align(HorizontalAlignment.Center));
            format.DropDownItems.Add("Right", null, (s, e) => Align(HorizontalAlignment.Right));
            format.DropDownItems.Add("Zoom In", null, (s, e) => Zoom(0.5f));
            format.DropDownItems.Add("Zoom Out", null, (s, e) => Zoom(-0.5f));
            menuStrip1.Items.Insert(2, format);
        }

        private void newToolStripMenuItem_Click(object sender, EventArgs e)
        {
            CreateChild("Баримт " + (MdiChildren.Length + 1));
        }

        private RichTextBox ActiveBox()
        {
            return ActiveMdiChild?.Controls[0] as RichTextBox;
        }

        private RichTextBox CreateChild(string title)
        {
            Form child = new Form();
            child.Text = title;
            child.MdiParent = this;

            RichTextBox box = new RichTextBox();
            box.Dock = DockStyle.Fill;

            // Доод талын мэдээллийн мөр
            StatusStrip bar = new StatusStrip();
            ToolStripStatusLabel info = new ToolStripStatusLabel("Мөр: 1  Багана: 1  Тэмдэгт: 0");
            bar.Items.Add(info);

            void UpdateInfo()
            {
                int line = box.GetLineFromCharIndex(box.SelectionStart);
                int column = box.SelectionStart - box.GetFirstCharIndexFromLine(line);
                info.Text = $"Мөр: {line + 1}  Багана: {column + 1}  Тэмдэгт: {box.TextLength}";
            }
            box.SelectionChanged += (s, e) => UpdateInfo();
            box.TextChanged += (s, e) => UpdateInfo();

            child.Controls.Add(box);
            child.Controls.Add(bar);

            child.Show();
            return box;
        }

        private void OpenFile()
        {
            OpenFileDialog dialog = new OpenFileDialog();
            dialog.Filter = "Text files|*.txt|Images|*.jpg;*.bmp;*.gif;*.png";
            if (dialog.ShowDialog() != DialogResult.OK) return;

            string name = Path.GetFileName(dialog.FileName);
            string ext = Path.GetExtension(dialog.FileName).ToLower();

            if (ext == ".txt")
            {
                CreateChild(name).Text = File.ReadAllText(dialog.FileName);
                return;
            }

            Form child = new Form { Text = name, MdiParent = this };
            PictureBox picture = new PictureBox
            {
                Dock = DockStyle.Fill,
                SizeMode = PictureBoxSizeMode.Zoom,
                Image = new Bitmap(dialog.FileName)
            };
            child.Controls.Add(picture);
            child.Show();
        }

        private void SaveFile()
        {
            RichTextBox box = ActiveBox();
            if (box == null) return;

            SaveFileDialog dialog = new SaveFileDialog();
            dialog.Filter = "Text files|*.txt";
            if (dialog.ShowDialog() != DialogResult.OK) return;

            File.WriteAllText(dialog.FileName, box.Text);
            ActiveMdiChild.Text = Path.GetFileName(dialog.FileName);
        }

        private void ChangeColor()
        {
            RichTextBox box = ActiveBox();
            ColorDialog dialog = new ColorDialog();
            if (box != null && dialog.ShowDialog() == DialogResult.OK)
                box.SelectionColor = dialog.Color;
        }

        private void ChangeFont()
        {
            RichTextBox box = ActiveBox();
            FontDialog dialog = new FontDialog();
            if (box != null && dialog.ShowDialog() == DialogResult.OK)
                box.SelectionFont = dialog.Font;
        }

        private void Align(HorizontalAlignment side)
        {
            RichTextBox box = ActiveBox();
            if (box != null) box.SelectionAlignment = side;
        }

        private void Find()
        {
            if (ActiveBox() == null) return;

            // Хайх үг асуух жижиг цонх
            Form dialog = new Form { Text = "Хайх", ClientSize = new Size(300, 80), StartPosition = FormStartPosition.CenterParent };
            TextBox input = new TextBox { Left = 10, Top = 10, Width = 280, Text = searchText };
            Button ok = new Button { Text = "OK", Left = 215, Top = 45, DialogResult = DialogResult.OK };
            dialog.Controls.Add(input);
            dialog.Controls.Add(ok);
            dialog.AcceptButton = ok;

            if (dialog.ShowDialog(this) != DialogResult.OK) return;
            searchText = input.Text;
            ActiveBox().Select(0, 0);
            FindNext();
        }

        private void FindNext()
        {
            RichTextBox box = ActiveBox();
            if (box == null || searchText == "") return;

            int start = box.SelectionStart + box.SelectionLength;
            int index = box.Text.IndexOf(searchText, start, StringComparison.CurrentCultureIgnoreCase);

            if (index < 0)
            {
                MessageBox.Show("Олдсонгүй");
                return;
            }
            box.Focus();
            box.Select(index, searchText.Length);
        }

        private void Zoom(float step)
        {
            RichTextBox box = ActiveBox();
            if (box != null) box.ZoomFactor = Math.Clamp(box.ZoomFactor + step, 0.5f, 5f);
        }
    }
}