using BookStore.Core.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace BookStore.Core.Logic
{
    public class FileWishListRepository(string filePath)
    {
        private string FilePath { get; set; } = filePath;

        public WishList LoadForUser(string phone, List<Book> catalog)
        {
            WishList wishList = new();

            if (!File.Exists(FilePath) || string.IsNullOrWhiteSpace(phone))
                return wishList;

            var lines = File.ReadAllLines(FilePath)
                .Where(line => !string.IsNullOrWhiteSpace(line));

            foreach (var line in lines)
            {
                string[] fields = line.Split(';');

                if (fields.Length < 2 ||
                    !string.Equals(
                        fields[0].Trim(),
                        phone,
                        StringComparison.Ordinal))
                    continue;

                if (int.TryParse(fields[1].Trim(), out int bookId))
                {
                    Book? book = catalog.FirstOrDefault(
                        book => book.Id == bookId);

                    if (book != null)
                        wishList.AddBook(book);
                }
            }

            return wishList;
        }

        public void SaveForUser(string phone, WishList wishList)
        {
            if (string.IsNullOrWhiteSpace(phone))
                return;

            List<string> lines = [];

            if (File.Exists(FilePath))
            {
                lines = File.ReadAllLines(FilePath)
                    .Where(line =>
                    {
                        string[] fields = line.Split(';');

                        return fields.Length == 0 ||
                            !string.Equals(
                                fields[0].Trim(),
                                phone,
                                StringComparison.Ordinal);
                    })
                    .ToList();
            }

            foreach (Book book in wishList.Books)
            {
                lines.Add($"{phone};{book.Id}");
            }

            string tempPath = FilePath + ".tmp";

            File.WriteAllLines(tempPath, lines);
            File.Move(tempPath, FilePath, overwrite: true);
        }
    }
}
