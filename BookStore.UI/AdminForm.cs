using BookStore.Core.Entities;
using BookStore.Core.Logic;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace BookStore.UI
{
    public partial class AdminForm : Form
    {
        private readonly FileLoadCatalog _loader;
        private readonly FileCouponStore _couponStore;
        private readonly FileOrderRepository _orderRepository;
        private readonly List<Book> _books;

        private string coverFileName = "";

        public AdminForm(
            FileLoadCatalog loader,
            FileCouponStore couponStore,
            FileOrderRepository orderRepository,
            List<Book> books)
        {
            InitializeComponent();

            _loader = loader;
            _couponStore = couponStore;
            _orderRepository = orderRepository;
            _books = books;
        }

        private void AdminForm_Load(object sender, EventArgs e)
        {
            cbStockBook.DisplayMember = nameof(Book.Name);
            cbStockBook.ValueMember = nameof(Book.Id);
            cbStockBook.DataSource = _books;
        }

        private void btnUpdateStock_Click(object sender, EventArgs e)
        {
            if (cbStockBook.SelectedItem is not Book selectedBook)
            {
                MessageBox.Show("Выберите книгу.");
                return;
            }

            int quantity = (int)nudBookStock.Value;

            selectedBook.Remaining += quantity;

            _loader.SaveBooks(_books);

            MessageBox.Show(
                $"Остаток книги «{selectedBook.Name}» пополнен на {quantity} шт.");
        }

        private void btnAddBook_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtBookName.Text) ||
                string.IsNullOrWhiteSpace(txtBookAuthor.Text) ||
                string.IsNullOrWhiteSpace(txtBookGenre.Text))
            {
                MessageBox.Show("Заполните название, автора и жанр книги.");
                return;
            }

            if (string.IsNullOrEmpty(coverFileName))
            {
                MessageBox.Show("Выберите обложку книги.");
                return;
            }

            int newId = _books.Count == 0
                ? 1
                : _books.Max(book => book.Id) + 1;

            Book newBook = new(
                newId,
                txtBookName.Text.Trim(),
                txtBookAuthor.Text.Trim(),
                nudBookPrice.Value,
                txtBookGenre.Text.Trim(),
                (int)nudBookInitialStock.Value,
                coverFileName,
                txtBookAnnotation.Text.Trim());

            _loader.AddBook(newBook);
            _books.Add(newBook);

            MessageBox.Show("Книга успешно добавлена!");

            txtBookName.Clear();
            txtBookAuthor.Clear();
            txtBookGenre.Clear();
            txtBookAnnotation.Clear();

            nudBookPrice.Value = nudBookPrice.Minimum;
            nudBookInitialStock.Value = nudBookInitialStock.Minimum;

            pictureBoxBookCover.Image?.Dispose();
            pictureBoxBookCover.Image = null;
            coverFileName = "";
        }

        private void btnChooseCover_Click(object sender, EventArgs e)
        {
            using OpenFileDialog openFileDialog = new()
            {
                Filter = "Изображения|*.jpg;*.jpeg;*.png;*.bmp",
                Title = "Выберите обложку книги"
            };

            if (openFileDialog.ShowDialog() != DialogResult.OK)
                return;

            string coversDirectory = Path.Combine(
                AppContext.BaseDirectory,
                "Files",
                "Covers");

            Directory.CreateDirectory(coversDirectory);

            coverFileName = Guid.NewGuid().ToString()
                + Path.GetExtension(openFileDialog.FileName);

            string destinationPath = Path.Combine(
                coversDirectory,
                coverFileName);

            File.Copy(openFileDialog.FileName, destinationPath);

            using Image image = Image.FromFile(destinationPath);

            pictureBoxBookCover.Image?.Dispose();
            pictureBoxBookCover.Image = new Bitmap(image);
        }
    }
}
