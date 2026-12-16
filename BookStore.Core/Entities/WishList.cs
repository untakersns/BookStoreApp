using System;
using System.Collections.Generic;
using System.Text;

namespace BookStore.Core.Entities
{
    public class WishList
    {
        private readonly List<Book> _books = [];

        public IReadOnlyList<Book> Books => _books.AsReadOnly();

        public bool AddBook(Book book)
        {
            if (book == null || Contains(book.Id))
                return false;

            _books.Add(book);
            return true;
        }

        public void RemoveBook(int bookId)
        {
            _books.RemoveAll(book => book.Id == bookId);
        }

        public bool Contains(int bookId)
        {
            return _books.Any(book => book.Id == bookId);
        }

        public void Clear()
        {
            _books.Clear();
        }
    }
}
