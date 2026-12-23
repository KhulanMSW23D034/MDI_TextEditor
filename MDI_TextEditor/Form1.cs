namespace MDI_TextEditor
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

            // Window цэс
            windowToolStripMenuItem.DropDownItems.Add("Cascade", null, (s, e) => LayoutMdi(MdiLayout.Cascade));
            windowToolStripMenuItem.DropDownItems.Add("Tile Horizontal", null, (s, e) => LayoutMdi(MdiLayout.TileHorizontal));
            windowToolStripMenuItem.DropDownItems.Add("Tile Vertical", null, (s, e) => LayoutMdi(MdiLayout.TileVertical));
            windowToolStripMenuItem.DropDownItems.Add("Arrange Icons", null, (s, e) => LayoutMdi(MdiLayout.ArrangeIcons));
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
            dialog.Filter = "Text files|*.txt";
            if (dialog.ShowDialog() != DialogResult.OK) return;

            RichTextBox box = CreateChild(Path.GetFileName(dialog.FileName));
            box.Text = File.ReadAllText(dialog.FileName);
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

        private void Zoom(float step)
        {
            RichTextBox box = ActiveBox();
            if (box != null) box.ZoomFactor = Math.Clamp(box.ZoomFactor + step, 0.5f, 5f);
        }
    }
}