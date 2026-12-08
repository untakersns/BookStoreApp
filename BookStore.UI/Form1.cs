using BookStore.Core.Entities;
using BookStore.Core.Logic;

namespace BookStore.UI
{
    public partial class Form1 : Form
    {
        public List<Book> books = [];
        public Form1()
        {
            InitializeComponent();

            dgvBooks.AutoGenerateColumns = false;

            Load += Form1_Load;

            dgvBooks.SelectionChanged += dgvBooks_SelectionChanged;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            string filePath = Path.Combine(AppContext.BaseDirectory, "Files", "books.txt");

            FileLoadCatalog loader = new(filePath);

            books = loader.LoadAll();
            dgvBooks.DataSource = books;
        }

        private void dgvBooks_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvBooks.CurrentRow?.DataBoundItem is not Book selectedBook)
                return;

            labelName.Text = selectedBook.Name;
            labelAuthor.Text = selectedBook.Author;
            labelGenre.Text = selectedBook.Genre;
            labelPrice.Text = selectedBook.Price.ToString();
            labelRemaining.Text = selectedBook.Remaining.ToString();
            textBoxAnnotation.Text = selectedBook.Annotation;
            LoadBookCover(selectedBook);
        }

        private void LoadBookCover(Book selectedBook)
        {
            string coverPath = Path.Combine(
                AppContext.BaseDirectory,
                "Files",
                "Covers",
                selectedBook.CoverFileName
            );

            if (!File.Exists(coverPath))
            {
                coverPath = Path.Combine(
                    AppContext.BaseDirectory,
                    "Files",
                    "Covers",
                    "no_cover.jpg"
                );
            }

            pictureBoxCover.Image?.Dispose();
            pictureBoxCover.Image = null;

            if (File.Exists(coverPath))
            {
                using Image sourceImage = Image.FromFile(coverPath);
                pictureBoxCover.Image = new Bitmap(sourceImage);
            }
        }
    }
}
