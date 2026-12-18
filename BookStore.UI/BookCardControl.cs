using BookStore.Core.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace BookStore.UI
{
    public partial class BookCardControl : UserControl
    {
        private Book? _currentBook;

        public event EventHandler<Book>? AddToCartClicked;
        public event EventHandler<Book>? AddToWishListClicked;
        public event EventHandler<Book>? CardClicked;

        public BookCardControl()
        {
            InitializeComponent();

            btnAddToCart.Click += (sender, e) =>
            {
                if (_currentBook != null)
                    AddToCartClicked?.Invoke(this, _currentBook);
            };

            btnAddToWishList.Click += (sender, e) =>
            {
                if (_currentBook != null)
                    AddToWishListClicked?.Invoke(this, _currentBook);
            };

            Click += (sender, e) =>
            {
                if (_currentBook != null)
                    CardClicked?.Invoke(this, _currentBook);
            };

            pictureBoxCover.Click += (sender, e) =>
            {
                if (_currentBook != null)
                    CardClicked?.Invoke(this, _currentBook);
            };

            lblName.Click += (sender, e) =>
            {
                if (_currentBook != null)
                    CardClicked?.Invoke(this, _currentBook);
            };
        }

        public void BindBook(Book book, bool isCustomerAuthorized)
        {
            _currentBook = book;

            lblName.Text = book.Name;
            lblAuthor.Text = $"Автор: {book.Author}";
            lblPrice.Text = $"Цена: {book.Price:N2} BYN";
            lblRemaining.Text = $"В наличии: {book.Remaining}";

            btnAddToCart.Enabled = book.Remaining > 0;
            btnAddToWishList.Enabled = isCustomerAuthorized;

            string coverPath = Path.Combine(
                AppContext.BaseDirectory,
                "Files",
                "Covers",
                book.CoverFileName);

            pictureBoxCover.Image?.Dispose();
            pictureBoxCover.Image = null;

            if (File.Exists(coverPath))
            {
                using Image image = Image.FromFile(coverPath);
                pictureBoxCover.Image = new Bitmap(image);
            }
        }
    }
}
