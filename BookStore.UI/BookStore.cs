using BookStore.Core.Entities;
using BookStore.Core.Logic;
using BookStore.Core.Services;
using System.Collections;
using System.Security.Cryptography;

namespace BookStore.UI
{
    public partial class BookStore : Form
    {
        private List<Book> books = [];
        private readonly Cart cart = new();
        private readonly BindingSource cartBindingSource = [];
        private readonly BindingSource booksBindingSource = [];
        private readonly BindingSource wishListBindingSource = [];
        private readonly BindingSource orderHistoryBindingSource = [];
        private bool booksAscending = true;
        private bool cartAscending = true;
        private FileCardStore cardStore;
        private FileCouponStore couponStore;

        private readonly FileLoadCatalog loader = new("Files/books.txt");
        private User? _currentUser;
        private WishList wishList = new();

        private readonly FileWishListRepository wishListRepository =
            new(Path.Combine(
                AppContext.BaseDirectory,
                "Files",
                "wishlist.txt"));

        private readonly FileOrderRepository orderRepository =
            new(Path.Combine(
                AppContext.BaseDirectory,
                "Files",
                "orders.txt"));

        private readonly FileUserRepository userRepository = new("Files/users.txt");
        private readonly OrderReturnService returnService;

        private bool hasAvailableWishListBooks;
        private readonly HashSet<int> newlyAvailableBookIds = [];

        public BookStore()
        {
            InitializeComponent();

            returnService = new OrderReturnService(
                loader,
                orderRepository);

            tabControlMain.TabPages.Remove(tabPageOrderHistory);

            rbTableView.Checked = true;
            flowLayoutPanelBooks.Visible = false;

            dgvBooks.AutoGenerateColumns = false;
            dgvCart.AutoGenerateColumns = false;
            dgvWishList.AutoGenerateColumns = false;
            dgvOrderHistory.AutoGenerateColumns = false;

            dgvCart.DataSource = cartBindingSource;
            dgvWishList.DataSource = wishListBindingSource;
            dgvOrderHistory.DataSource = orderHistoryBindingSource;

            dgvBooks.SelectionChanged += dgvBooks_SelectionChanged!;

            txtSearch.TextChanged += txtSearch_TextChanged!;

            cmbGenre.SelectedIndexChanged += cmbGenre_SelectedIndexChanged!;

            btnResetFilters.Click += btnResetFilters_Click!;

            dgvCart.SelectionChanged += dgvCart_SelectionChanged!;

            foreach (DataGridViewColumn column in dgvBooks.Columns)
            {
                column.SortMode = DataGridViewColumnSortMode.Programmatic;
            }

            foreach (DataGridViewColumn column in dgvCart.Columns)
            {
                column.SortMode = DataGridViewColumnSortMode.Programmatic;
            }

            tabControlMain.DrawMode = TabDrawMode.OwnerDrawFixed;
        }
        private void Form1_Load(object sender, EventArgs e)
        {
            dgvBooks.CellFormatting += dgvBooks_CellFormatting;

            UpdateUserMenu();

            books = loader.LoadAll()
                .OrderBy(b => b.Remaining == 0)
                .ToList();
            booksBindingSource.DataSource = books;
            dgvBooks.DataSource = booksBindingSource;

            string cardsPath = Path.Combine(
                AppContext.BaseDirectory, "Files", "salesCards.txt");

            if (!File.Exists(cardsPath))
                File.Create(Path.Combine(
                AppContext.BaseDirectory, "Files", "salesCards.txt"));

            string couponsPath = Path.Combine(
                AppContext.BaseDirectory, "Files", "coupons.txt");

            if (!File.Exists(cardsPath))
                File.Create(Path.Combine(
                AppContext.BaseDirectory, "Files", "coupons.txt"));

            cardStore = new FileCardStore(cardsPath);
            cardStore.FillCards();

            couponStore = new FileCouponStore(couponsPath);
            couponStore.FillCoupons();

            cmbGenre.Items.Clear();
            cmbGenre.Items.Add("Все жанры");

            var genres = books
                .Select(book => book.Genre)
                .Distinct()
                .OrderBy(genre => genre);

            foreach (string genre in genres)
            {
                cmbGenre.Items.Add(genre);
            }

            cmbGenre.SelectedIndex = 0;

            RefreshCart();
        }

        private void dgvBooks_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvBooks.CurrentRow?.DataBoundItem is not Book selectedBook)
            {
                btnAddToCart.Enabled = false;
                numericQuantity.Enabled = false;
                return;
            }

            labelName.Text = selectedBook.Name;
            labelAuthor.Text = selectedBook.Author;
            labelGenre.Text = selectedBook.Genre;
            labelPrice.Text = selectedBook.Price.ToString();
            labelRemaining.Text = selectedBook.Remaining.ToString();
            textBoxAnnotation.Text = selectedBook.Annotation;
            LoadBookCover(selectedBook);

            UpdateQuantity(selectedBook);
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

        private void btnResetFilters_Click(object sender, EventArgs e)
        {
            txtSearch.Clear();
            cmbGenre.SelectedIndex = 0;

            FilterBooks();
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            FilterBooks();
        }

        private void cmbGenre_SelectedIndexChanged(object sender, EventArgs e)
        {
            FilterBooks();
        }

        private void FilterBooks()
        {
            string serachText = txtSearch.Text.Trim();

            string selectedGenre = cmbGenre.SelectedItem?.ToString() ?? "Все жанры";

            var filteredBooks = books.Where(book =>
                (string.IsNullOrWhiteSpace(serachText) ||
                book.Name.Contains(serachText, StringComparison.OrdinalIgnoreCase) ||
                book.Author.Contains(serachText, StringComparison.OrdinalIgnoreCase)) &&
                (selectedGenre == "Все жанры" ||
                book.Genre == selectedGenre)
            )
            .ToList();

            booksBindingSource.DataSource = filteredBooks;
            RefreshBookCards(filteredBooks);
        }

        private void RefreshCart()
        {
            cartBindingSource.DataSource = cart.Items.ToList();

            cartBindingSource.ResetBindings(false);

            labelCartTotal.Text = $"Итого: {cart.GetTotalCost():F2} руб.";

            btnRemoveFromCart.Enabled = dgvCart.CurrentRow != null;
        }

        private void UpdateQuantity(Book selectedBook)
        {
            int cartQuantity = cart.GetBookQuantity(selectedBook.Id);

            int availableQuantity = selectedBook.Remaining - cartQuantity;

            numericQuantity.Minimum = 1;
            numericQuantity.Maximum = Math.Max(1, availableQuantity);

            if (numericQuantity.Value > numericQuantity.Maximum)
                numericQuantity.Value = numericQuantity.Maximum;

            btnAddToCart.Enabled = availableQuantity > 0;
            numericQuantity.Enabled = availableQuantity > 0;
        }

        private void btnAddToCart_Click(object sender, EventArgs e)
        {
            if (dgvBooks.CurrentRow?.DataBoundItem is not Book selectedBook)
                return;

            int quantity = (int)numericQuantity.Value;

            bool result = cart.AddBook(selectedBook, quantity);

            if (!result)
            {
                MessageBox.Show(
                    $"Не удалось добавить книгу {selectedBook.Name} в корзину. Проверьте количество доступных книг.",
                    "Ошибка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                UpdateQuantity(selectedBook);
                return;
            }

            RefreshCart();

            UpdateQuantity(selectedBook);

            MessageBox.Show(
                $"Книга {selectedBook.Name} успешно добавлена в корзину.",
                "Успех",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        private void btnRemoveFromCart_Click(object sender, EventArgs e)
        {
            if (dgvCart.CurrentRow?.DataBoundItem is not CartItem selectedItem)
                return;

            cart.RemoveBook(selectedItem.BookId);

            RefreshCart();

            if (dgvBooks.CurrentRow?.DataBoundItem is Book selectedBook)
            {
                UpdateQuantity(selectedBook);
            }
        }

        private void btnCleanCart_Click(object sender, EventArgs e)
        {
            if (cart.Items.Count == 0)
                return;

            DialogResult result = MessageBox.Show(
                "Вы действительно хотите очистить корзину?",
                "Очистка корзины",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result != DialogResult.Yes)
                return;

            cart.Clear();

            RefreshCart();

            if (dgvBooks.CurrentRow?.DataBoundItem is Book selectedBook)
                UpdateQuantity(selectedBook);
        }

        private void dgvCart_SelectionChanged(object sender, EventArgs e)
        {
            btnRemoveFromCart.Enabled = dgvCart.CurrentRow != null;
            btnRemoveOne.Enabled = dgvCart.CurrentRow != null;
        }

        private void dgvBooks_ColumnHeaderMouseClick(object? sender, DataGridViewCellMouseEventArgs e)
        {
            string property = dgvBooks.Columns[e.ColumnIndex].DataPropertyName;

            if (booksAscending)
            {
                books = books.OrderBy(b => b.Remaining == 0)
                    .ThenBy(b =>
                property switch
                {
                    "Id" => (object)b.Id,
                    "Name" => b.Name,
                    "Author" => b.Author,
                    "Genre" => b.Genre,
                    "Price" => b.Price,
                    "Remaining" => b.Remaining,
                    _ => null
                }).ToList();
            }
            else
            {
                books = books.OrderBy(b => b.Remaining == 0)
                    .ThenByDescending(b =>
                property switch
                {
                    "Id" => (object)b.Id,
                    "Name" => b.Name,
                    "Author" => b.Author,
                    "Genre" => b.Genre,
                    "Price" => b.Price,
                    "Remaining" => b.Remaining,
                    _ => null
                }).ToList();
            }

            booksAscending = !booksAscending;

            booksBindingSource.DataSource = books;
        }
        private void dgvCart_ColumnHeaderMouseClick(object? sender, DataGridViewCellMouseEventArgs e)
        {
            string property = dgvCart.Columns[e.ColumnIndex].DataPropertyName;

            var items = cart.Items.ToList();

            if (cartAscending)
            {
                items = items.OrderBy(item =>
                property switch
                {
                    "BookId" => (object)item.BookId,
                    "Title" => item.Title,
                    "Price" => item.Price,
                    "Quantity" => item.Quantity,
                    "TotalPrice" => item.TotalPrice,
                    _ => null
                }).ToList();
            }
            else
            {
                items = items.OrderByDescending(item =>
                property switch
                {
                    "BookId" => (object)item.BookId,
                    "Title" => item.Title,
                    "Price" => item.Price,
                    "Quantity" => item.Quantity,
                    "TotalPrice" => item.TotalPrice,
                    _ => null
                }).ToList();
            }

            cartAscending = !cartAscending;

            cartBindingSource.DataSource = items;
        }
        private void dgvBooks_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            Book book = (Book)dgvBooks.Rows[e.RowIndex].DataBoundItem!;

            if (book.Remaining == 0)
            {
                e.CellStyle.ForeColor = Color.Gray;
                e.CellStyle.SelectionForeColor = Color.Gray;
            }
        }

        private void btnRemoveOne_Click(object sender, EventArgs e)
        {
            if (dgvCart.CurrentRow == null)
                return;

            int bookId = (int)dgvCart.CurrentRow.Cells["colCartID"].Value;

            cart.RemoveOne(bookId);

            RefreshCart();
        }

        private void btnCreateOrder_Click(object sender, EventArgs e)
        {
            if (cart.Items.Count == 0)
            {
                MessageBox.Show("Корзина пуста");
                return;
            }

            string customerEmail = "";

            using OrderForm orderForm = new(
                cart, cardStore, couponStore, loader, _currentUser);

            if (orderForm.ShowDialog() != DialogResult.OK)
                return;
            customerEmail = orderForm.CustomerEmail;

            Order? order = orderForm.CreatedOrder;

            if (order == null)
                return;

            string invoiceText = Order_Formatting.SchetFaktura(order);

            string customerPhone = _currentUser?.Phone
                    ?? order.Delivery.PhoneNumber;

            string itemsSummary = string.Join(", ",
                    order.Cart.Items.Select(item =>
                        $"{item.Title} (x{item.Quantity})"));

            string itemsData = string.Join(",",
                order.Cart.Items.Select(item =>
                    $"{item.BookId}:{item.Quantity}"));

            OrderRecord record = new(
                Guid.NewGuid().ToString(),
                customerPhone,
                DateTime.Now,
                itemsSummary,
                order.BooksCost - order.DiscountAmount,
                invoiceText,
                itemsData);

            orderRepository.SaveOrder(record);


            using InvoiceForm invoiceForm = new(invoiceText, customerEmail);
            invoiceForm.ShowDialog(this);

            if (invoiceForm.ClearCart)
            {
                cart.Clear();
                RefreshCart();
            }

            books = loader.LoadAll()
                .OrderBy(b => b.Remaining == 0)
                .ToList();

            LoadWishList();
            LoadOrderHistory();

            FilterBooks();

            if (dgvBooks.CurrentRow?.DataBoundItem is Book selectedBook)
                dgvBooks_SelectionChanged(dgvBooks, EventArgs.Empty);
        }

        private void menuLogin_Click(object sender, EventArgs e)
        {
            using LogicForm logicForm = new(userRepository);

            if (logicForm.ShowDialog(this) == DialogResult.OK)
            {
                _currentUser = logicForm.CurrentUser;
                LoadWishList();
                LoadOrderHistory();
                UpdateUserMenu();
                CheckWishListAvailability();
            }
        }

        private void menuLogout_Click(object sender, EventArgs e)
        {
            _currentUser = null;

            notifyIconWishList.Visible = false;

            hasAvailableWishListBooks = false;
            tabControlMain.Invalidate();

            LoadWishList();
            LoadOrderHistory();
            UpdateUserMenu();
        }

        private void menuAdminPanel_Click(object sender, EventArgs e)
        {
            if (_currentUser == null || _currentUser.Role != UserRole.Admin)
                return;

            using AdminForm adminForm = new(
                loader,
                couponStore,
                orderRepository,
                books);

            adminForm.BackupRestored += RefreshDataAfterRestore;
            adminForm.BookStockUpdated += OnBookStockUpdated;

            adminForm.ShowDialog(this);

            books = loader.LoadAll()
                .OrderBy(b => b.Remaining == 0)
                .ToList();

            booksBindingSource.DataSource = books;
            booksBindingSource.ResetBindings(false);
        }

        private void UpdateUserMenu()
        {
            if (_currentUser == null)
            {
                menuUser.Text = "Гость";
                menuLogin.Visible = true;
                menuLogout.Visible = false;
                menuAdminPanel.Visible = false;
                return;
            }

            menuUser.Text = string.IsNullOrWhiteSpace(_currentUser.FullName)
                ? _currentUser.Phone
                : _currentUser.FullName;

            menuLogin.Visible = false;
            menuLogout.Visible = true;

            menuAdminPanel.Visible =
                _currentUser.Role == UserRole.Admin;

            bool isCustomer = _currentUser?.Role == UserRole.Customer;

            if (isCustomer)
            {
                if (!tabControlMain.TabPages.Contains(tabPageOrderHistory))
                    tabControlMain.TabPages.Add(tabPageOrderHistory);
            }
            else
            {
                tabControlMain.TabPages.Remove(tabPageOrderHistory);
            }
        }

        private void LoadWishList()
        {
            wishList.Clear();

            if (_currentUser != null)
            {
                wishList = wishListRepository.LoadForUser(
                    _currentUser,
                    books);
            }

            RefreshWishList();
            HighlightWishListTab();
        }

        private void HighlightWishListTab()
        {
            bool hasAvailableBooks = wishList.Books
                .Any(book => book.Remaining > 0);



            tabWishList.Text = hasAvailableBooks
                ? "Избранное • Есть в наличии!"
                : "Избранное";
        }

        private void AddToWishList(Book book)
        {
            if (_currentUser == null)
                return;

            if (wishList.AddBook(book))
            {
                wishListRepository.SaveForUser(
                    _currentUser,
                    wishList);

                RefreshWishList();
            }
        }

        private void RemoveFromWishList(int bookId)
        {
            if (_currentUser == null)
                return;

            wishList.RemoveBook(bookId);

            wishListRepository.SaveForUser(
                _currentUser,
                wishList);

            RefreshWishList();
        }

        private void btnAddToWishList_Click(object sender, EventArgs e)
        {
            if (_currentUser == null)
            {
                MessageBox.Show(
                    "Для добавления книг в избранное необходимо войти в аккаунт.",
                    "Требуется авторизация",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                return;
            }

            if (dgvBooks.CurrentRow?.DataBoundItem is not Book selectedBook)
            {
                btnAddToCart.Enabled = false;
                numericQuantity.Enabled = false;
                btnAddToWishList.Enabled = false;
                return;
            }

            btnAddToWishList.Enabled = true;

            if (wishList.Contains(selectedBook.Id))
            {
                MessageBox.Show(
                    "Эта книга уже находится в избранном.",
                    "Избранное",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                return;
            }

            AddToWishList(selectedBook);

            MessageBox.Show(
                $"Книга «{selectedBook.Name}» добавлена в избранное.",
                "Избранное",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        private void RefreshWishList()
        {
            wishListBindingSource.DataSource = wishList.Books.ToList();
            wishListBindingSource.ResetBindings(false);
        }

        private void btnRemoveFromWishList_Click(object sender, EventArgs e)
        {
            if (dgvWishList.CurrentRow?.DataBoundItem is not Book selectedBook)
                return;

            RemoveFromWishList(selectedBook.Id);
        }

        private void btnMoveToCart_Click(object sender, EventArgs e)
        {
            if (dgvWishList.CurrentRow?.DataBoundItem is not Book selectedBook)
                return;

            Book? catalogBook = books.FirstOrDefault(
                book => book.Id == selectedBook.Id);

            if (catalogBook == null || catalogBook.Remaining <= cart.GetBookQuantity(catalogBook.Id))
            {
                MessageBox.Show(
                    "Этой книги сейчас нет в наличии.",
                    "Недостаточно книг",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            bool result = cart.AddBook(catalogBook, 1);

            if (!result)
            {
                MessageBox.Show(
                    "Не удалось добавить книгу в корзину.",
                    "Ошибка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            RemoveFromWishList(catalogBook.Id);

            RefreshCart();

            if (dgvBooks.CurrentRow?.DataBoundItem is Book currentBook)
                UpdateQuantity(currentBook);

            MessageBox.Show(
                $"Книга «{catalogBook.Name}» перенесена в корзину.",
                "Избранное",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        private void LoadOrderHistory()
        {
            orderHistoryBindingSource.DataSource =
                _currentUser == null
                    ? new List<OrderRecord>()
                    : orderRepository.GetOrdersByPhone(_currentUser.Phone);

            orderHistoryBindingSource.ResetBindings(false);
            UpdateLoyaltyInfo();
        }

        private void UpdateLoyaltyInfo()
        {
            if (_currentUser?.Role != UserRole.Customer)
            {
                lblLoyaltyStatus.Text = "Уровень: —";
                lblTotalSpent.Text = "Всего покупок: 0,00 BYN";
                lblNextLevel.Text = "";
                progressBarLoyalty.Value = 0;
                return;
            }

            decimal totalSpent =
                orderRepository.GetTotalSpentByPhone(_currentUser.Phone);

            lblTotalSpent.Text =
                $"Всего покупок: {totalSpent:N2} BYN";

            decimal nextLevel;
            decimal progress;

            if (totalSpent >= 1000m)
            {
                lblLoyaltyStatus.Text = "Уровень: Платиновый (5%)";
                lblNextLevel.Text = "Достигнут максимальный уровень!";
                progress = 100;
            }
            else if (totalSpent >= 500m)
            {
                lblLoyaltyStatus.Text = "Уровень: Золотой (3%)";
                nextLevel = 1000m;
                lblNextLevel.Text =
                    $"До следующего уровня: {nextLevel - totalSpent:N2} BYN";
                progress = (totalSpent - 500m) / 500m * 100m;
            }
            else if (totalSpent >= 200m)
            {
                lblLoyaltyStatus.Text = "Уровень: Серебряный (2%)";
                nextLevel = 500m;
                lblNextLevel.Text =
                    $"До следующего уровня: {nextLevel - totalSpent:N2} BYN";
                progress = (totalSpent - 200m) / 300m * 100m;
            }
            else
            {
                lblLoyaltyStatus.Text = "Уровень: Базовый (0%)";
                nextLevel = 200m;
                lblNextLevel.Text =
                    $"До следующего уровня: {nextLevel - totalSpent:N2} BYN";
                progress = totalSpent / 200m * 100m;
            }

            progressBarLoyalty.Value = Math.Clamp(
                (int)progress, 0, 100);
        }

        private void btnFilterOrderDate_Click(object sender, EventArgs e)
        {
            if (_currentUser == null)
                return;

            List<OrderRecord> orders =
                orderRepository.GetOrdersByPhone(_currentUser.Phone);

            orderHistoryBindingSource.DataSource = orders
                .Where(order => order.OrderDate.Date == dtpOrderDate.Value.Date)
                .ToList();

            orderHistoryBindingSource.ResetBindings(false);
        }

        private void btnResetOrderDate_Click(object sender, EventArgs e)
        {
            LoadOrderHistory();
        }

        private void btnOpenInvoice_Click(object sender, EventArgs e)
        {
            OpenSelectedInvoice();
        }

        private void dgvOrderHistory_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            OpenSelectedInvoice();
        }

        private void OpenSelectedInvoice()
        {
            if (orderHistoryBindingSource.Current is not OrderRecord selectedOrder)
                return;

            using InvoiceForm invoiceForm = new(
                selectedOrder.InvoiceText,
                "");

            invoiceForm.ShowDialog(this);
        }

        private void rbTableView_CheckedChanged(object sender, EventArgs e)
        {
            if (rbTableView.Checked)
            {
                dgvBooks.Visible = true;
                flowLayoutPanelBooks.Visible = false;
            }
        }

        private void rbCardView_CheckedChanged(object sender, EventArgs e)
        {
            if (rbCardView.Checked)
            {
                dgvBooks.Visible = false;
                flowLayoutPanelBooks.Visible = true;
                FilterBooks();
            }
        }

        private void BookCard_AddToCartClicked(object? sender, Book book)
        {
            bool result = cart.AddBook(book, 1);

            if (!result)
            {
                MessageBox.Show("Не удалось добавить книгу в корзину.");
                return;
            }

            RefreshCart();

            if (dgvBooks.CurrentRow?.DataBoundItem is Book selectedBook &&
                selectedBook.Id == book.Id)
            {
                UpdateQuantity(book);
            }
        }

        private void BookCard_AddToWishListClicked(object? sender, Book book)
        {
            if (_currentUser == null)
            {
                MessageBox.Show("Для добавления в избранное необходимо авторизоваться.");
                return;
            }

            if (wishList.Contains(book.Id))
            {
                MessageBox.Show("Эта книга уже находится в избранном.");
                return;
            }

            AddToWishList(book);
        }

        private void BookCard_CardClicked(object? sender, Book book)
        {
            MessageBox.Show(
                book.Annotation,
                book.Name,
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        private void RefreshBookCards(List<Book> displayedBooks)
        {
            flowLayoutPanelBooks.SuspendLayout();

            foreach (Control control in flowLayoutPanelBooks.Controls)
            {
                control.Dispose();
            }

            flowLayoutPanelBooks.Controls.Clear();

            foreach (Book book in displayedBooks)
            {
                BookCardControl card = new();
                card.BindBook(book, _currentUser?.Role == UserRole.Customer);

                card.AddToCartClicked += BookCard_AddToCartClicked;
                card.AddToWishListClicked += BookCard_AddToWishListClicked;
                card.CardClicked += BookCard_CardClicked;

                flowLayoutPanelBooks.Controls.Add(card);
            }

            flowLayoutPanelBooks.ResumeLayout();
        }

        private void btnReturnOrder_Click(object sender, EventArgs e)
        {
            if (orderHistoryBindingSource.Current is not OrderRecord selectedOrder)
                return;

            if (selectedOrder.Status == OrderStatus.Returned)
            {
                MessageBox.Show(
                    "Этот заказ уже возвращён.",
                    "Возврат заказа",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                return;
            }

            DialogResult result = MessageBox.Show(
                $"Вы действительно хотите вернуть заказ?\n\n" +
                $"Номер заказа: {selectedOrder.OrderId}\n" +
                $"Сумма возврата: {selectedOrder.FinalAmount:N2} BYN",
                "Подтверждение возврата",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result != DialogResult.Yes)
                return;

            bool success = returnService.ReturnOrder(
                selectedOrder.OrderId,
                out string message);

            MessageBox.Show(
                message,
                success ? "Возврат выполнен" : "Ошибка возврата",
                MessageBoxButtons.OK,
                success ? MessageBoxIcon.Information : MessageBoxIcon.Warning);

            if (!success)
                return;

            books = loader.LoadAll()
                .OrderBy(book => book.Remaining == 0)
                .ToList();

            booksBindingSource.DataSource = books;
            booksBindingSource.ResetBindings(false);

            LoadOrderHistory();

            FilterBooks();

            if (dgvBooks.CurrentRow?.DataBoundItem is Book selectedBook)
                dgvBooks_SelectionChanged(dgvBooks, EventArgs.Empty);
        }

        private void dgvOrderHistory_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            if (dgvOrderHistory.Rows[e.RowIndex].DataBoundItem
                is not OrderRecord order)
                return;

            if (order.Status == OrderStatus.Returned)
            {
                e.CellStyle.BackColor = Color.Yellow;
                e.CellStyle.Font = new Font(
                    dgvOrderHistory.Font,
                    FontStyle.Strikeout);
            }
        }

        private void CheckWishListAvailability()
        {
            if (_currentUser?.Role != UserRole.Customer)
                return;

            List<Book> availableBooks = wishList.Books
                .Where(book =>
                    book.Remaining > 0 &&
                    newlyAvailableBookIds.Contains(book.Id))
                .ToList();

            if (availableBooks.Count == 0)
                return;

            hasAvailableWishListBooks = true;
            tabControlMain.Invalidate();

            string bookNames = string.Join(
                Environment.NewLine,
                availableBooks.Select(book => $"• {book.Name}"));

            notifyIconWishList.BalloonTipTitle =
                "Книги из избранного снова доступны";

            notifyIconWishList.BalloonTipText =
                bookNames.Length > 250
                    ? bookNames[..250] + "..."
                    : bookNames;

            notifyIconWishList.Visible = true;
            notifyIconWishList.ShowBalloonTip(5000);

            // Убираем обработанные книги
            foreach (Book book in availableBooks)
                newlyAvailableBookIds.Remove(book.Id);
        }

        private void BookStore_FormClosing(object sender, FormClosingEventArgs e)
        {
            notifyIconWishList.Visible = false;
        }

        private void RefreshDataAfterRestore()
        {
            books.Clear();
            books.AddRange(loader.LoadAll()
                .OrderBy(book => book.Remaining == 0));

            booksBindingSource.ResetBindings(false);

            cardStore.FillCards();

            couponStore.FillCoupons();

            cmbGenre.Items.Clear();
            cmbGenre.Items.Add("Все жанры");

            foreach (string genre in books
                .Select(book => book.Genre)
                .Distinct()
                .OrderBy(genre => genre))
            {
                cmbGenre.Items.Add(genre);
            }

            cmbGenre.SelectedIndex = 0;

            LoadWishList();
            LoadOrderHistory();

            FilterBooks();
        }

        private void OnBookStockUpdated(Book book)
        {
            newlyAvailableBookIds.Add(book.Id);

            if (_currentUser?.Role != UserRole.Customer)
                return;

            if (!wishList.Contains(book.Id))
                return;

            hasAvailableWishListBooks = true;
            tabControlMain.Invalidate();

            CheckWishListAvailability();
        }

        private void tabControlMain_DrawItem(object sender, DrawItemEventArgs e)
        {
            TabPage page = tabControlMain.TabPages[e.Index];

            Rectangle bounds = e.Bounds;

            bool highlight =
                page == tabWishList &&
                hasAvailableWishListBooks;

            Color backgroundColor = highlight
                ? Color.Yellow
                : SystemColors.Control;

            using SolidBrush brush = new(backgroundColor);

            e.Graphics.FillRectangle(brush, bounds);

            TextRenderer.DrawText(
                e.Graphics,
                page.Text,
                tabControlMain.Font,
                bounds,
                SystemColors.ControlText,
                TextFormatFlags.HorizontalCenter |
                TextFormatFlags.VerticalCenter);
        }
    }
}
