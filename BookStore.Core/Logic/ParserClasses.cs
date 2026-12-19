using BookStore.Core.Entities;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;

namespace BookStore.Core.Logic
{
    public class FileLoadCatalog(string filePath)
    {
        private string FilePath { get; set; } = filePath;

        public List<Book> LoadAll()
        {
            List<Book> books = [];
            //чтение файла и запись в список книг

            if (!File.Exists(FilePath))
            {
                return books;
            }

            var lines = File.ReadAllLines(FilePath)
                .Where(line => !string.IsNullOrWhiteSpace(line));


            foreach (var line in lines)
            {
                string[] fields = line.Split(';', 8);

                if (fields.Length < 8) continue;

                if (int.TryParse(fields[0].Trim(), out int id) &&
                    fields[1].Trim() != "" &&
                    fields[2].Trim() != "" &&
                    decimal.TryParse(fields[3], out decimal cost) &&
                    fields[4].Trim() != "" &&
                    int.TryParse(fields[5], out int remaining) &&
                    fields[6].Trim() != "" &&
                    fields[7].Trim() != "")
                {
                    books.Add(new Book(
                        id,
                        fields[1].Trim(),
                        fields[2].Trim(),
                        cost,
                        fields[4],
                        remaining,
                        fields[6],
                        fields[7]
                        ));
                }
                else continue;
            }

            return books;
        }

        public void SaveBooks(IEnumerable<Book> books)
        {
            using StreamWriter writer = new(FilePath, false);

            foreach (Book book in books)
            {
                writer.WriteLine(string.Join(";",
                    book.Id,
                    book.Name,
                    book.Author,
                    book.Price,
                    book.Genre,
                    book.Remaining,
                    book.CoverFileName,
                    book.Annotation));
            }
        }

        
        public void AddBook(Book book)
        {
            List<Book> books = LoadAll();

            if (books.Any(b => b.Id == book.Id))
                return;

            books.Add(book);

            SaveBooks(books);
        }
        
    }

    public class FileCardStore(string filePath)
    {
        private string FilePath { get; set; } = filePath;
        public List<SalesCard> salesCards { get; set; } = [];


        public void FillCards()
        {
            salesCards.Clear();

            var lines = File.ReadAllLines(FilePath)
                .Where(line => !string.IsNullOrWhiteSpace(line));

            foreach (var line in lines)
            {
                string[] fields = line.Split(';');

                if (fields.Length < 2) continue;

                if ((Regex.IsMatch(fields[0].Trim(), @"^\+375\(0[\d]{2}\)[\d]{3}-[\d]{2}-[\d]{2}$") ||
                    Regex.IsMatch(fields[0].Trim(), @"^8-\([\d]{3}\)-[\d]{3}-[\d]{2}-[\d]{2}$")) &&
                    int.TryParse(fields[1].Trim(), out int amountPercent))
                {
                    salesCards.Add(new SalesCard
                        (
                            fields[0].Trim(),
                            amountPercent
                        ));
                }
                else continue;
            }
        }


        public SalesCard? FindCard(string phoneNumber)
        {
            return salesCards.FirstOrDefault(card =>
                string.Equals(
                    card.Number,
                    phoneNumber,
                    StringComparison.OrdinalIgnoreCase));
        }

    }

    public class FileCouponStore(string filePath)
    {
        private string FilePath { get; set; } = filePath;
        public List<AmountCoupon> amountCoupons { get; set; } = [];
        public List<PercentCoupon> percentCoupons { get; set; } = [];

        public void FillCoupons()
        {
            amountCoupons.Clear();
            percentCoupons.Clear();

            var lines = File.ReadAllLines(FilePath)
                .Where(line => !string.IsNullOrWhiteSpace(line));

            foreach (var line in lines)
            {
                string[] fields = line.Split(';');

                if (fields.Length < 2) continue;

                if (fields[1].Trim().Contains('%'))
                {
                    percentCoupons.Add(new PercentCoupon(
                        fields[0].Trim(),
                        int.Parse(fields[1].Trim().Replace("%", ""))
                        ));
                }
                else if (int.TryParse(fields[1].Trim(), out int amount))
                {
                    amountCoupons.Add(new AmountCoupon(
                        fields[0].Trim(),
                        amount
                        ));
                }
                else continue;
            }
        }

        
        public void AddCoupon(Coupon coupon)
        {
            if (string.IsNullOrWhiteSpace(coupon.Name))
                return;

            if (FindCoupon(coupon.Name) != null)
                return;

            string value = coupon switch
            {
                PercentCoupon percentCoupon =>
                    $"{percentCoupon.DiscountPercent}%",

                AmountCoupon amountCoupon =>
                    amountCoupon.DiscountAmount.ToString(),

                _ => throw new ArgumentException("Неизвестный тип купона.")
            };

            string? directory = Path.GetDirectoryName(FilePath);

            if (!string.IsNullOrEmpty(directory))
                Directory.CreateDirectory(directory);

            File.AppendAllText(
                FilePath,
                $"{coupon.Name};{value}{Environment.NewLine}");

            if (coupon is PercentCoupon percent)
                percentCoupons.Add(percent);
            else if (coupon is AmountCoupon amount)
                amountCoupons.Add(amount);
        }
        
        
        public Coupon? FindCoupon(string name)
        {
            Coupon? percentCoupon = percentCoupons.FirstOrDefault(coupon =>
                string.Equals(
                    coupon.Name,
                    name,
                    StringComparison.OrdinalIgnoreCase));

            if (percentCoupon != null)
                return percentCoupon;

            return amountCoupons.FirstOrDefault(coupon =>
                string.Equals(
                    coupon.Name,
                    name,
                    StringComparison.OrdinalIgnoreCase));
        }

        public int RemoveCoupon(List<string> names)
        {
            HashSet<string> namesToRemove = new(
                names.Where(name => !string.IsNullOrWhiteSpace(name)),
                StringComparer.OrdinalIgnoreCase
                );

            if(namesToRemove.Count == 0)
            {
                return 0;
            }

            if (!File.Exists(FilePath))
            {
                return 0;
            }

            string[] lines = File.ReadAllLines(FilePath);

            //Оставляет все строки кроме использованных купонов
            string[] remainingLines = lines
                .Where(line =>
                {
                    int separatorIndex = line.IndexOf(';');

                    string couponName = (
                        separatorIndex >= 0 ? line[..separatorIndex] : line
                    ).Trim();

                    return !namesToRemove.Contains(couponName);
                }).ToArray();

            int removedCount = lines.Length - remainingLines.Length;

            if (removedCount == 0) return 0;

            //создание временного файла
            string tempPath = FilePath + ".tmp";

            try
            {
                File.WriteAllLines(tempPath, remainingLines);

                File.Move(tempPath, FilePath, overwrite: true);
            }
            catch
            {
                if (File.Exists(tempPath))
                {
                    File.Delete(tempPath);
                }
                return 0;
            }

            amountCoupons.RemoveAll(c => namesToRemove.Contains(c.Name));
            percentCoupons.RemoveAll(c => namesToRemove.Contains(c.Name));

            return removedCount;
        }
    }
}