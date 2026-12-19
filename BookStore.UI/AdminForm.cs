using BookStore.Core.Entities;
using BookStore.Core.Logic;
using BookStore.Core.Services;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace BookStore.UI
{
    public partial class AdminForm : Form
    {
        private readonly FileLoadCatalog _loader;
        private readonly FileCouponStore _couponStore;
        private readonly FileOrderRepository _orderRepository;
        private readonly List<Book> _books;

        private string coverFileName = "";

        private readonly ReportExportService reportExportService;
        private readonly FileOrderRepository orderRepository = new("Files/orders.txt");
        private readonly BackupService _backupService;

        public event Action? BackupRestored;
        public event Action<Book>? BookStockUpdated;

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
            reportExportService = new(_orderRepository);
            _backupService = new BackupService(
                Path.Combine(
                    AppContext.BaseDirectory,
                    "Files"));
        }

        private void AdminForm_Load(object sender, EventArgs e)
        {
            cbStockBook.DisplayMember = nameof(Book.Name);
            cbStockBook.ValueMember = nameof(Book.Id);
            cbStockBook.DataSource = _books;

            cbCouponType.Items.Add("Процентная скидка");
            cbCouponType.Items.Add("Фиксированная сумма");
            cbCouponType.SelectedIndex = 0;

            UpdateAnalytics();
        }

        private void btnUpdateStock_Click(object sender, EventArgs e)
        {
            if (cbStockBook.SelectedItem is not Book selectedBook)
            {
                MessageBox.Show("Выберите книгу.");
                return;
            }

            int quantity = (int)nudBookStock.Value;

            int previousRemaining = selectedBook.Remaining;

            selectedBook.Remaining += quantity;

            _loader.SaveBooks(_books);

            // Проверяем, стала ли книга доступна после пополнения
            if (previousRemaining == 0 && selectedBook.Remaining > 0)
            {
                BookStockUpdated?.Invoke(selectedBook);
            }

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

        private void btnGenerateCouponCode_Click(object sender, EventArgs e)
        {
            const string chars = "ABCDEFGHJKLMNPQRSTUVWXYZ23456789";

            Random random = new();

            string code;

            do
            {
                string part1 = new(Enumerable.Range(0, 4)
                    .Select(_ => chars[random.Next(chars.Length)]).ToArray());

                string part2 = new(Enumerable.Range(0, 4)
                    .Select(_ => chars[random.Next(chars.Length)]).ToArray());

                code = $"{part1}-{part2}";

            } while (_couponStore.FindCoupon(code) != null);

            txtCouponName.Text = code;
        }

        private void cbCouponType_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbCouponType.SelectedIndex == 0)
            {
                nudCouponValue.Maximum = 100;

                if (nudCouponValue.Value > 100)
                    nudCouponValue.Value = 100;
            }
            else
            {
                nudCouponValue.Maximum = 100000;
            }
        }

        private void btnAddCoupon_Click(object sender, EventArgs e)
        {
            string couponName = txtCouponName.Text.Trim();

            if (string.IsNullOrWhiteSpace(couponName))
            {
                MessageBox.Show("Введите или сгенерируйте код купона.");
                return;
            }

            if (_couponStore.FindCoupon(couponName) != null)
            {
                MessageBox.Show("Купон с таким кодом уже существует.");
                return;
            }

            Coupon coupon;

            if (cbCouponType.SelectedIndex == 0)
            {
                coupon = new PercentCoupon(
                    couponName,
                    (int)nudCouponValue.Value);
            }
            else
            {
                coupon = new AmountCoupon(
                    couponName,
                    nudCouponValue.Value);
            }

            _couponStore.AddCoupon(coupon);

            MessageBox.Show("Купон успешно выпущен!");

            txtCouponName.Clear();
            nudCouponValue.Value = nudCouponValue.Minimum;
        }

        private void UpdateAnalytics()
        {
            SalesAnalyticsService analytics = new(
                _books,
                _orderRepository.GetAllOrders());

            UpdateGenreChart(analytics);
            UpdateTopBooksChart(analytics);

            lblMaxOrderAmount.Text =
                $"{analytics.GetMaxOrderAmount():N2} BYN";

            lblTotalRevenue.Text =
                $"{analytics.GetTotalRevenue():N2} BYN";

            lblTotalOrders.Text =
                $"{analytics.GetTotalOrdersCount()}";

            Book? mostPopular = analytics.GetMostPopularBook();
            Book? leastPopular = analytics.GetLeastPopularBook();

            lblMostPopularBook.Text =
                $"{mostPopular?.Name ?? "Нет данных"}";

            lblLeastPopularBook.Text =
                $"{leastPopular?.Name ?? "Нет данных"}";
        }

        private void btnRefreshAnalytics_Click(object sender, EventArgs e)
        {
            UpdateAnalytics();
        }

        private void UpdateGenreChart(SalesAnalyticsService analytics)
        {
            Dictionary<string, int> salesByGenre = analytics.GetSalesByGenre();

            chartGenreSales.Series.Clear();
            chartGenreSales.Legends.Clear();

            chartGenreSales.Legends.Add(new Legend("GenreLegend"));

            Series series = new Series("Продажи по жанрам")
            {
                ChartType = SeriesChartType.Pie,
                IsValueShownAsLabel = true,
                Legend = "GenreLegend",
                Label = "#VALX: #VAL (#PERCENT)"
            };

            foreach (var item in salesByGenre)
            {
                series.Points.AddXY(item.Key, item.Value);
            }

            chartGenreSales.Series.Add(series);
        }

        private void UpdateTopBooksChart(SalesAnalyticsService analytics)
        {
            Dictionary<Book, int> topBooks =
                analytics.GetTopSellingBooksWithCount();

            chartTopBooks.Series.Clear();

            Series series = new Series("Продажи книг")
            {
                ChartType = SeriesChartType.Column,
                IsValueShownAsLabel = true,
                IsXValueIndexed = true
            };

            series["DrawSideBySide"] = "True";

            foreach (var item in topBooks)
            {
                series.Points.AddXY(item.Key.Name, item.Value);
            }

            chartTopBooks.Series.Add(series);

            chartTopBooks.ChartAreas[0].AxisX.Interval = 1;
            chartTopBooks.ChartAreas[0].AxisX.LabelStyle.Angle = -45;
            chartTopBooks.ChartAreas[0].AxisX.Title = "Книги";
            chartTopBooks.ChartAreas[0].AxisY.Title = "Количество продаж";
        }

        private void btnExportReport_Click(object sender, EventArgs e)
        {
            DateTime startDate = dtpStartDate.Value.Date;
            DateTime endDate = dtpEndDate.Value.Date;

            if (startDate > endDate)
            {
                MessageBox.Show(
                    "Дата начала периода не может быть позже даты окончания.",
                    "Ошибка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            SaveFileDialog saveFileDialog = new()
            {
                Filter = "CSV-файл (*.csv)|*.csv",
                Title = "Экспорт отчёта",
                FileName = $"SalesReport_{DateTime.Now:yyyyMMdd_HHmmss}.csv"
            };

            if (saveFileDialog.ShowDialog() != DialogResult.OK)
                return;

            List<OrderRecord> report = reportExportService.GenerateReport(
                dtpStartDate.Value.Date,
                dtpEndDate.Value.Date);

            reportExportService.ExportToCsv(
                saveFileDialog.FileName,
                report);

            MessageBox.Show(
                "Отчёт успешно экспортирован!",
                "Экспорт завершён",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        private void btnCreateBackup_Click(object sender, EventArgs e)
        {
            using SaveFileDialog saveFileDialog = new()
            {
                Filter = "ZIP-архив (*.zip)|*.zip",
                Title = "Создание резервной копии",
                FileName = $"BookStore_Backup_{DateTime.Now:yyyy-MM-dd}.zip",
                DefaultExt = "zip",
                AddExtension = true
            };

            if (saveFileDialog.ShowDialog() != DialogResult.OK)
                return;

            try
            {
                _backupService.CreateBackup(saveFileDialog.FileName);

                MessageBox.Show(
                    "Резервная копия успешно создана!",
                    "Резервное копирование",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Не удалось создать резервную копию:\n{ex.Message}",
                    "Ошибка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void btnRestoreBackup_Click(object sender, EventArgs e)
        {
            DialogResult confirmation = MessageBox.Show(
                "Восстановление резервной копии полностью заменит текущие данные магазина.\n\n" +
                "Вы действительно хотите продолжить?",
                "Подтверждение восстановления",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (confirmation != DialogResult.Yes)
                return;

            using OpenFileDialog openFileDialog = new()
            {
                Filter = "ZIP-архив (*.zip)|*.zip",
                Title = "Выберите резервную копию"
            };

            if (openFileDialog.ShowDialog() != DialogResult.OK)
                return;

            bool success = _backupService.RestoreBackup(
                openFileDialog.FileName);


            if (!success)
            {
                MessageBox.Show(
                    "Не удалось восстановить резервную копию. " +
                    "Возможно, архив повреждён или не содержит необходимых файлов.",
                    "Ошибка восстановления",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                return;
            }

            _books.Clear();
            _books.AddRange(_loader.LoadAll());

            cbStockBook.DataSource = null;
            cbStockBook.DataSource = _books;
            cbStockBook.DisplayMember = nameof(Book.Name);
            cbStockBook.ValueMember = nameof(Book.Id);

            UpdateAnalytics();

            BackupRestored?.Invoke();

            MessageBox.Show(
                "Резервная копия успешно восстановлена!",
                "Восстановление завершено",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }
    }
}
