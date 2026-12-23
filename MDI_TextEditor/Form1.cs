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

            // Exit
            exitToolStripMenuItem.Click += (s, e) => Close();
        }

        private void newToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // Шинэ хүү цонх үүсгэх
            Form child = new Form();
            child.Text = "Баримт " + (MdiChildren.Length + 1);
            child.MdiParent = this;

            // Бичих талбар нэмэх
            RichTextBox box = new RichTextBox();
            box.Dock = DockStyle.Fill;
            child.Controls.Add(box);

            child.Show();
        }
    }
}