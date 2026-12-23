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

            // File цэс: Open, Save, Exit
            var fileMenu = (ToolStripMenuItem)newToolStripMenuItem.OwnerItem;
            fileMenu.DropDownItems.Insert(1, new ToolStripMenuItem("Open", null, (s, e) => OpenFile()));
            fileMenu.DropDownItems.Insert(2, new ToolStripMenuItem("Save", null, (s, e) => SaveFile()));
            exitToolStripMenuItem.Click += (s, e) => Close();
        }

        private void newToolStripMenuItem_Click(object sender, EventArgs e)
        {
            CreateChild("Баримт " + (MdiChildren.Length + 1));
        }

        // Шинэ хүү цонх үүсгээд бичих талбарыг нь буцаана
        private RichTextBox CreateChild(string title)
        {
            Form child = new Form();
            child.Text = title;
            child.MdiParent = this;

            RichTextBox box = new RichTextBox();
            box.Dock = DockStyle.Fill;
            child.Controls.Add(box);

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
            if (ActiveMdiChild == null) return;
            RichTextBox box = (RichTextBox)ActiveMdiChild.Controls[0];

            SaveFileDialog dialog = new SaveFileDialog();
            dialog.Filter = "Text files|*.txt";
            if (dialog.ShowDialog() != DialogResult.OK) return;

            File.WriteAllText(dialog.FileName, box.Text);
            ActiveMdiChild.Text = Path.GetFileName(dialog.FileName);
        }
    }
}