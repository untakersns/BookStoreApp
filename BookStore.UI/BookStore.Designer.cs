namespace BookStore.UI
{
    partial class BookStore
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(BookStore));
            panelCatalog = new Panel();
            dgvBooks = new DataGridView();
            colId = new DataGridViewTextBoxColumn();
            colName = new DataGridViewTextBoxColumn();
            colAuthor = new DataGridViewTextBoxColumn();
            colGenre = new DataGridViewTextBoxColumn();
            colPrice = new DataGridViewTextBoxColumn();
            colRemaining = new DataGridViewTextBoxColumn();
            flowLayoutPanelBooks = new FlowLayoutPanel();
            panelSearch = new Panel();
            rbCardView = new RadioButton();
            rbTableView = new RadioButton();
            btnResetFilters = new Button();
            cmbGenre = new ComboBox();
            txtSearch = new TextBox();
            tabControlMain = new TabControl();
            tabPageCatalog = new TabPage();
            panelDetails = new Panel();
            groupBoxBook = new GroupBox();
            btnAddToWishList = new Button();
            btnAddToCart = new Button();
            numericQuantity = new NumericUpDown();
            textBoxAnnotation = new TextBox();
            labelRemaining = new Label();
            labelPrice = new Label();
            labelGenre = new Label();
            labelAuthor = new Label();
            labelName = new Label();
            label5 = new Label();
            label7 = new Label();
            label4 = new Label();
            label3 = new Label();
            label6 = new Label();
            label2 = new Label();
            label1 = new Label();
            pictureBoxCover = new PictureBox();
            tabPageCart = new TabPage();
            btnCreateOrder = new Button();
            btnRemoveOne = new Button();
            labelCartTotal = new Label();
            btnCleanCart = new Button();
            btnRemoveFromCart = new Button();
            dgvCart = new DataGridView();
            colCartID = new DataGridViewTextBoxColumn();
            colCartTitle = new DataGridViewTextBoxColumn();
            colCartPrice = new DataGridViewTextBoxColumn();
            colCartQuantity = new DataGridViewTextBoxColumn();
            colCartTotal = new DataGridViewTextBoxColumn();
            tabWishList = new TabPage();
            btnMoveToCart = new Button();
            btnRemoveFromWishList = new Button();
            dgvWishList = new DataGridView();
            colWishName = new DataGridViewTextBoxColumn();
            colWishAuthor = new DataGridViewTextBoxColumn();
            colWishPrice = new DataGridViewTextBoxColumn();
            colWishRemaining = new DataGridViewTextBoxColumn();
            tabPageOrderHistory = new TabPage();
            btnReturnOrder = new Button();
            btnOpenInvoice = new Button();
            btnResetOrderDate = new Button();
            btnFilterOrderDate = new Button();
            dtpOrderDate = new DateTimePicker();
            panelLoyalty = new Panel();
            progressBarLoyalty = new ProgressBar();
            lblNextLevel = new Label();
            lblTotalSpent = new Label();
            lblLoyaltyStatus = new Label();
            dgvOrderHistory = new DataGridView();
            colOrderId = new DataGridViewTextBoxColumn();
            colOrderDate = new DataGridViewTextBoxColumn();
            colOrderItems = new DataGridViewTextBoxColumn();
            colOrderAmount = new DataGridViewTextBoxColumn();
            menuStripMain = new MenuStrip();
            menuUser = new ToolStripMenuItem();
            menuLogin = new ToolStripMenuItem();
            menuLogout = new ToolStripMenuItem();
            menuAdminPanel = new ToolStripMenuItem();
            notifyIconWishList = new NotifyIcon(components);
            panelCatalog.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvBooks).BeginInit();
            panelSearch.SuspendLayout();
            tabControlMain.SuspendLayout();
            tabPageCatalog.SuspendLayout();
            panelDetails.SuspendLayout();
            groupBoxBook.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numericQuantity).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBoxCover).BeginInit();
            tabPageCart.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvCart).BeginInit();
            tabWishList.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvWishList).BeginInit();
            tabPageOrderHistory.SuspendLayout();
            panelLoyalty.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvOrderHistory).BeginInit();
            menuStripMain.SuspendLayout();
            SuspendLayout();
            // 
            // panelCatalog
            // 
            panelCatalog.Controls.Add(dgvBooks);
            panelCatalog.Location = new Point(3, 70);
            panelCatalog.Name = "panelCatalog";
            panelCatalog.Padding = new Padding(10);
            panelCatalog.Size = new Size(650, 600);
            panelCatalog.TabIndex = 0;
            // 
            // dgvBooks
            // 
            dgvBooks.AllowUserToAddRows = false;
            dgvBooks.AllowUserToDeleteRows = false;
            dgvBooks.AllowUserToResizeColumns = false;
            dgvBooks.AllowUserToResizeRows = false;
            dgvBooks.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvBooks.BackgroundColor = Color.White;
            dgvBooks.BorderStyle = BorderStyle.Fixed3D;
            dgvBooks.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvBooks.Columns.AddRange(new DataGridViewColumn[] { colId, colName, colAuthor, colGenre, colPrice, colRemaining });
            dgvBooks.Location = new Point(10, 0);
            dgvBooks.MultiSelect = false;
            dgvBooks.Name = "dgvBooks";
            dgvBooks.ReadOnly = true;
            dgvBooks.RowHeadersVisible = false;
            dgvBooks.RowHeadersWidth = 49;
            dgvBooks.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvBooks.Size = new Size(630, 695);
            dgvBooks.TabIndex = 0;
            dgvBooks.ColumnHeaderMouseClick += dgvBooks_ColumnHeaderMouseClick;
            dgvBooks.SelectionChanged += dgvBooks_SelectionChanged;
            // 
            // colId
            // 
            colId.DataPropertyName = "Id";
            colId.FillWeight = 53.9682655F;
            colId.HeaderText = "ID";
            colId.MinimumWidth = 6;
            colId.Name = "colId";
            colId.ReadOnly = true;
            // 
            // colName
            // 
            colName.DataPropertyName = "Name";
            colName.FillWeight = 134.050674F;
            colName.HeaderText = "Название";
            colName.MinimumWidth = 6;
            colName.Name = "colName";
            colName.ReadOnly = true;
            // 
            // colAuthor
            // 
            colAuthor.DataPropertyName = "Author";
            colAuthor.FillWeight = 114.59417F;
            colAuthor.HeaderText = "Автор";
            colAuthor.MinimumWidth = 6;
            colAuthor.Name = "colAuthor";
            colAuthor.ReadOnly = true;
            // 
            // colGenre
            // 
            colGenre.DataPropertyName = "Genre";
            colGenre.FillWeight = 103.90551F;
            colGenre.HeaderText = "Жанр";
            colGenre.MinimumWidth = 6;
            colGenre.Name = "colGenre";
            colGenre.ReadOnly = true;
            // 
            // colPrice
            // 
            colPrice.DataPropertyName = "Price";
            colPrice.FillWeight = 117.677124F;
            colPrice.HeaderText = "Цена";
            colPrice.MinimumWidth = 6;
            colPrice.Name = "colPrice";
            colPrice.ReadOnly = true;
            // 
            // colRemaining
            // 
            colRemaining.DataPropertyName = "Remaining";
            colRemaining.FillWeight = 75.80442F;
            colRemaining.HeaderText = "Остаток";
            colRemaining.MinimumWidth = 6;
            colRemaining.Name = "colRemaining";
            colRemaining.ReadOnly = true;
            // 
            // flowLayoutPanelBooks
            // 
            flowLayoutPanelBooks.AutoScroll = true;
            flowLayoutPanelBooks.Location = new Point(0, 70);
            flowLayoutPanelBooks.Name = "flowLayoutPanelBooks";
            flowLayoutPanelBooks.Size = new Size(1171, 603);
            flowLayoutPanelBooks.TabIndex = 2;
            // 
            // panelSearch
            // 
            panelSearch.Controls.Add(rbCardView);
            panelSearch.Controls.Add(rbTableView);
            panelSearch.Controls.Add(btnResetFilters);
            panelSearch.Controls.Add(cmbGenre);
            panelSearch.Controls.Add(txtSearch);
            panelSearch.Dock = DockStyle.Top;
            panelSearch.Location = new Point(3, 3);
            panelSearch.Name = "panelSearch";
            panelSearch.Padding = new Padding(5);
            panelSearch.Size = new Size(1168, 50);
            panelSearch.TabIndex = 1;
            // 
            // rbCardView
            // 
            rbCardView.AutoSize = true;
            rbCardView.Font = new Font("Segoe UI", 9F);
            rbCardView.Location = new Point(1064, 12);
            rbCardView.Name = "rbCardView";
            rbCardView.Size = new Size(86, 24);
            rbCardView.TabIndex = 3;
            rbCardView.TabStop = true;
            rbCardView.Text = "Витрина";
            rbCardView.UseVisualStyleBackColor = true;
            rbCardView.CheckedChanged += rbCardView_CheckedChanged;
            // 
            // rbTableView
            // 
            rbTableView.AutoSize = true;
            rbTableView.Font = new Font("Segoe UI", 9F);
            rbTableView.Location = new Point(902, 12);
            rbTableView.Name = "rbTableView";
            rbTableView.Size = new Size(86, 24);
            rbTableView.TabIndex = 3;
            rbTableView.TabStop = true;
            rbTableView.Text = "Таблица";
            rbTableView.UseVisualStyleBackColor = true;
            rbTableView.CheckedChanged += rbTableView_CheckedChanged;
            // 
            // btnResetFilters
            // 
            btnResetFilters.Location = new Point(550, 10);
            btnResetFilters.Name = "btnResetFilters";
            btnResetFilters.Size = new Size(100, 28);
            btnResetFilters.TabIndex = 2;
            btnResetFilters.Text = "Сбросить";
            btnResetFilters.UseVisualStyleBackColor = true;
            btnResetFilters.Click += btnResetFilters_Click;
            // 
            // cmbGenre
            // 
            cmbGenre.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbGenre.FormattingEnabled = true;
            cmbGenre.Location = new Point(366, 10);
            cmbGenre.Name = "cmbGenre";
            cmbGenre.Size = new Size(174, 27);
            cmbGenre.TabIndex = 1;
            cmbGenre.SelectedIndexChanged += cmbGenre_SelectedIndexChanged;
            // 
            // txtSearch
            // 
            txtSearch.Location = new Point(3, 10);
            txtSearch.Name = "txtSearch";
            txtSearch.PlaceholderText = "Введите название или автор...";
            txtSearch.Size = new Size(357, 26);
            txtSearch.TabIndex = 0;
            txtSearch.TextChanged += txtSearch_TextChanged;
            // 
            // tabControlMain
            // 
            tabControlMain.Controls.Add(tabPageCatalog);
            tabControlMain.Controls.Add(tabPageCart);
            tabControlMain.Controls.Add(tabWishList);
            tabControlMain.Controls.Add(tabPageOrderHistory);
            tabControlMain.Location = new Point(0, 31);
            tabControlMain.Name = "tabControlMain";
            tabControlMain.SelectedIndex = 0;
            tabControlMain.Size = new Size(1182, 705);
            tabControlMain.TabIndex = 0;
            tabControlMain.DrawItem += tabControlMain_DrawItem;
            // 
            // tabPageCatalog
            // 
            tabPageCatalog.Controls.Add(flowLayoutPanelBooks);
            tabPageCatalog.Controls.Add(panelDetails);
            tabPageCatalog.Controls.Add(panelSearch);
            tabPageCatalog.Controls.Add(panelCatalog);
            tabPageCatalog.Location = new Point(4, 28);
            tabPageCatalog.Name = "tabPageCatalog";
            tabPageCatalog.Padding = new Padding(3);
            tabPageCatalog.Size = new Size(1174, 673);
            tabPageCatalog.TabIndex = 0;
            tabPageCatalog.Text = "Каталог";
            tabPageCatalog.UseVisualStyleBackColor = true;
            // 
            // panelDetails
            // 
            panelDetails.Controls.Add(groupBoxBook);
            panelDetails.Location = new Point(653, 70);
            panelDetails.Name = "panelDetails";
            panelDetails.Padding = new Padding(15);
            panelDetails.Size = new Size(518, 600);
            panelDetails.TabIndex = 1;
            // 
            // groupBoxBook
            // 
            groupBoxBook.Controls.Add(btnAddToWishList);
            groupBoxBook.Controls.Add(btnAddToCart);
            groupBoxBook.Controls.Add(numericQuantity);
            groupBoxBook.Controls.Add(textBoxAnnotation);
            groupBoxBook.Controls.Add(labelRemaining);
            groupBoxBook.Controls.Add(labelPrice);
            groupBoxBook.Controls.Add(labelGenre);
            groupBoxBook.Controls.Add(labelAuthor);
            groupBoxBook.Controls.Add(labelName);
            groupBoxBook.Controls.Add(label5);
            groupBoxBook.Controls.Add(label7);
            groupBoxBook.Controls.Add(label4);
            groupBoxBook.Controls.Add(label3);
            groupBoxBook.Controls.Add(label6);
            groupBoxBook.Controls.Add(label2);
            groupBoxBook.Controls.Add(label1);
            groupBoxBook.Controls.Add(pictureBoxCover);
            groupBoxBook.Location = new Point(15, 10);
            groupBoxBook.Name = "groupBoxBook";
            groupBoxBook.Size = new Size(488, 642);
            groupBoxBook.TabIndex = 0;
            groupBoxBook.TabStop = false;
            groupBoxBook.Text = "Информация о книге";
            // 
            // btnAddToWishList
            // 
            btnAddToWishList.Location = new Point(13, 301);
            btnAddToWishList.Name = "btnAddToWishList";
            btnAddToWishList.Size = new Size(208, 26);
            btnAddToWishList.TabIndex = 8;
            btnAddToWishList.Text = "В избранное";
            btnAddToWishList.UseVisualStyleBackColor = true;
            btnAddToWishList.Click += btnAddToWishList_Click;
            // 
            // btnAddToCart
            // 
            btnAddToCart.Location = new Point(13, 328);
            btnAddToCart.Name = "btnAddToCart";
            btnAddToCart.Size = new Size(208, 26);
            btnAddToCart.TabIndex = 8;
            btnAddToCart.Text = "Добавить в корзину";
            btnAddToCart.UseVisualStyleBackColor = true;
            btnAddToCart.Click += btnAddToCart_Click;
            // 
            // numericQuantity
            // 
            numericQuantity.Location = new Point(241, 328);
            numericQuantity.Maximum = new decimal(new int[] { 1, 0, 0, 0 });
            numericQuantity.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numericQuantity.Name = "numericQuantity";
            numericQuantity.Size = new Size(144, 26);
            numericQuantity.TabIndex = 7;
            numericQuantity.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // textBoxAnnotation
            // 
            textBoxAnnotation.Location = new Point(3, 399);
            textBoxAnnotation.Multiline = true;
            textBoxAnnotation.Name = "textBoxAnnotation";
            textBoxAnnotation.ReadOnly = true;
            textBoxAnnotation.ScrollBars = ScrollBars.Vertical;
            textBoxAnnotation.Size = new Size(482, 243);
            textBoxAnnotation.TabIndex = 6;
            // 
            // labelRemaining
            // 
            labelRemaining.Location = new Point(241, 276);
            labelRemaining.Name = "labelRemaining";
            labelRemaining.Size = new Size(255, 20);
            labelRemaining.TabIndex = 5;
            labelRemaining.Text = "labelRemaining";
            // 
            // labelPrice
            // 
            labelPrice.Location = new Point(241, 221);
            labelPrice.Name = "labelPrice";
            labelPrice.Size = new Size(255, 20);
            labelPrice.TabIndex = 5;
            labelPrice.Text = "labelPrice";
            // 
            // labelGenre
            // 
            labelGenre.Location = new Point(241, 168);
            labelGenre.Name = "labelGenre";
            labelGenre.Size = new Size(255, 20);
            labelGenre.TabIndex = 5;
            labelGenre.Text = "labelGenre";
            // 
            // labelAuthor
            // 
            labelAuthor.Location = new Point(241, 110);
            labelAuthor.Name = "labelAuthor";
            labelAuthor.Size = new Size(255, 20);
            labelAuthor.TabIndex = 5;
            labelAuthor.Text = "labelAuthor";
            // 
            // labelName
            // 
            labelName.Location = new Point(241, 52);
            labelName.Name = "labelName";
            labelName.Size = new Size(255, 24);
            labelName.TabIndex = 5;
            labelName.Text = "labelName";
            // 
            // label5
            // 
            label5.Location = new Point(0, 371);
            label5.Name = "label5";
            label5.Size = new Size(103, 22);
            label5.TabIndex = 4;
            label5.Text = "Аннотация:";
            // 
            // label7
            // 
            label7.Location = new Point(241, 301);
            label7.Name = "label7";
            label7.Size = new Size(104, 24);
            label7.TabIndex = 4;
            label7.Text = "Количество:";
            // 
            // label4
            // 
            label4.Location = new Point(241, 252);
            label4.Name = "label4";
            label4.Size = new Size(82, 24);
            label4.TabIndex = 4;
            label4.Text = "Остаток:";
            // 
            // label3
            // 
            label3.Location = new Point(241, 197);
            label3.Name = "label3";
            label3.Size = new Size(60, 24);
            label3.TabIndex = 3;
            label3.Text = "Цена:";
            // 
            // label6
            // 
            label6.Location = new Point(241, 144);
            label6.Name = "label6";
            label6.Size = new Size(60, 24);
            label6.TabIndex = 2;
            label6.Text = "Жанр:";
            // 
            // label2
            // 
            label2.Location = new Point(241, 86);
            label2.Name = "label2";
            label2.Size = new Size(60, 24);
            label2.TabIndex = 2;
            label2.Text = "Автор:";
            // 
            // label1
            // 
            label1.Location = new Point(241, 28);
            label1.Name = "label1";
            label1.Size = new Size(130, 24);
            label1.TabIndex = 1;
            label1.Text = "Название книги:";
            // 
            // pictureBoxCover
            // 
            pictureBoxCover.BorderStyle = BorderStyle.FixedSingle;
            pictureBoxCover.Location = new Point(13, 28);
            pictureBoxCover.Name = "pictureBoxCover";
            pictureBoxCover.Size = new Size(208, 266);
            pictureBoxCover.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBoxCover.TabIndex = 0;
            pictureBoxCover.TabStop = false;
            // 
            // tabPageCart
            // 
            tabPageCart.Controls.Add(btnCreateOrder);
            tabPageCart.Controls.Add(btnRemoveOne);
            tabPageCart.Controls.Add(labelCartTotal);
            tabPageCart.Controls.Add(btnCleanCart);
            tabPageCart.Controls.Add(btnRemoveFromCart);
            tabPageCart.Controls.Add(dgvCart);
            tabPageCart.Location = new Point(4, 28);
            tabPageCart.Name = "tabPageCart";
            tabPageCart.Padding = new Padding(3);
            tabPageCart.Size = new Size(1174, 673);
            tabPageCart.TabIndex = 1;
            tabPageCart.Text = "Корзина";
            tabPageCart.UseVisualStyleBackColor = true;
            // 
            // btnCreateOrder
            // 
            btnCreateOrder.Location = new Point(441, 553);
            btnCreateOrder.Name = "btnCreateOrder";
            btnCreateOrder.Size = new Size(235, 52);
            btnCreateOrder.TabIndex = 4;
            btnCreateOrder.Text = "Создать заказ";
            btnCreateOrder.UseVisualStyleBackColor = true;
            btnCreateOrder.Click += btnCreateOrder_Click;
            // 
            // btnRemoveOne
            // 
            btnRemoveOne.Location = new Point(19, 491);
            btnRemoveOne.Name = "btnRemoveOne";
            btnRemoveOne.Size = new Size(235, 48);
            btnRemoveOne.TabIndex = 3;
            btnRemoveOne.Text = "Удалить один элемент";
            btnRemoveOne.UseVisualStyleBackColor = true;
            btnRemoveOne.Click += btnRemoveOne_Click;
            // 
            // labelCartTotal
            // 
            labelCartTotal.Font = new Font("Segoe UI", 12F);
            labelCartTotal.Location = new Point(865, 431);
            labelCartTotal.Name = "labelCartTotal";
            labelCartTotal.Size = new Size(301, 38);
            labelCartTotal.TabIndex = 2;
            labelCartTotal.Text = "Итого: 0.00 руб.";
            // 
            // btnCleanCart
            // 
            btnCleanCart.Location = new Point(441, 421);
            btnCleanCart.Name = "btnCleanCart";
            btnCleanCart.Size = new Size(235, 48);
            btnCleanCart.TabIndex = 1;
            btnCleanCart.Text = "Очистить корзину";
            btnCleanCart.UseVisualStyleBackColor = true;
            btnCleanCart.Click += btnCleanCart_Click;
            // 
            // btnRemoveFromCart
            // 
            btnRemoveFromCart.Location = new Point(19, 421);
            btnRemoveFromCart.Name = "btnRemoveFromCart";
            btnRemoveFromCart.Size = new Size(235, 48);
            btnRemoveFromCart.TabIndex = 1;
            btnRemoveFromCart.Text = "Удалить выбранную книгу";
            btnRemoveFromCart.UseVisualStyleBackColor = true;
            btnRemoveFromCart.Click += btnRemoveFromCart_Click;
            // 
            // dgvCart
            // 
            dgvCart.AllowUserToAddRows = false;
            dgvCart.AllowUserToDeleteRows = false;
            dgvCart.AllowUserToResizeColumns = false;
            dgvCart.AllowUserToResizeRows = false;
            dgvCart.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvCart.BackgroundColor = Color.White;
            dgvCart.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvCart.Columns.AddRange(new DataGridViewColumn[] { colCartID, colCartTitle, colCartPrice, colCartQuantity, colCartTotal });
            dgvCart.Dock = DockStyle.Top;
            dgvCart.Location = new Point(3, 3);
            dgvCart.MultiSelect = false;
            dgvCart.Name = "dgvCart";
            dgvCart.ReadOnly = true;
            dgvCart.RowHeadersVisible = false;
            dgvCart.RowHeadersWidth = 49;
            dgvCart.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvCart.Size = new Size(1168, 400);
            dgvCart.TabIndex = 0;
            dgvCart.ColumnHeaderMouseClick += dgvCart_ColumnHeaderMouseClick;
            dgvCart.SelectionChanged += dgvCart_SelectionChanged;
            // 
            // colCartID
            // 
            colCartID.DataPropertyName = "BookId";
            colCartID.HeaderText = "ID";
            colCartID.MinimumWidth = 6;
            colCartID.Name = "colCartID";
            colCartID.ReadOnly = true;
            // 
            // colCartTitle
            // 
            colCartTitle.DataPropertyName = "Title";
            colCartTitle.HeaderText = "Название";
            colCartTitle.MinimumWidth = 6;
            colCartTitle.Name = "colCartTitle";
            colCartTitle.ReadOnly = true;
            // 
            // colCartPrice
            // 
            colCartPrice.DataPropertyName = "Price";
            colCartPrice.HeaderText = "Цена";
            colCartPrice.MinimumWidth = 6;
            colCartPrice.Name = "colCartPrice";
            colCartPrice.ReadOnly = true;
            // 
            // colCartQuantity
            // 
            colCartQuantity.DataPropertyName = "Quantity";
            colCartQuantity.HeaderText = "Количество";
            colCartQuantity.MinimumWidth = 6;
            colCartQuantity.Name = "colCartQuantity";
            colCartQuantity.ReadOnly = true;
            // 
            // colCartTotal
            // 
            colCartTotal.DataPropertyName = "TotalPrice";
            colCartTotal.HeaderText = "Стоимость";
            colCartTotal.MinimumWidth = 6;
            colCartTotal.Name = "colCartTotal";
            colCartTotal.ReadOnly = true;
            // 
            // tabWishList
            // 
            tabWishList.Controls.Add(btnMoveToCart);
            tabWishList.Controls.Add(btnRemoveFromWishList);
            tabWishList.Controls.Add(dgvWishList);
            tabWishList.Location = new Point(4, 28);
            tabWishList.Name = "tabWishList";
            tabWishList.Padding = new Padding(3);
            tabWishList.Size = new Size(1174, 673);
            tabWishList.TabIndex = 2;
            tabWishList.Text = "Избранное";
            tabWishList.UseVisualStyleBackColor = true;
            // 
            // btnMoveToCart
            // 
            btnMoveToCart.Location = new Point(722, 529);
            btnMoveToCart.Name = "btnMoveToCart";
            btnMoveToCart.Size = new Size(259, 66);
            btnMoveToCart.TabIndex = 1;
            btnMoveToCart.Text = "Добавить в корзину";
            btnMoveToCart.UseVisualStyleBackColor = true;
            btnMoveToCart.Click += btnMoveToCart_Click;
            // 
            // btnRemoveFromWishList
            // 
            btnRemoveFromWishList.Location = new Point(170, 529);
            btnRemoveFromWishList.Name = "btnRemoveFromWishList";
            btnRemoveFromWishList.Size = new Size(259, 66);
            btnRemoveFromWishList.TabIndex = 1;
            btnRemoveFromWishList.Text = "Удалить из избранного";
            btnRemoveFromWishList.UseVisualStyleBackColor = true;
            btnRemoveFromWishList.Click += btnRemoveFromWishList_Click;
            // 
            // dgvWishList
            // 
            dgvWishList.AllowUserToAddRows = false;
            dgvWishList.AllowUserToResizeColumns = false;
            dgvWishList.AllowUserToResizeRows = false;
            dgvWishList.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvWishList.BackgroundColor = Color.White;
            dgvWishList.ColumnHeadersHeight = 28;
            dgvWishList.Columns.AddRange(new DataGridViewColumn[] { colWishName, colWishAuthor, colWishPrice, colWishRemaining });
            dgvWishList.Location = new Point(8, 6);
            dgvWishList.MultiSelect = false;
            dgvWishList.Name = "dgvWishList";
            dgvWishList.ReadOnly = true;
            dgvWishList.RowHeadersVisible = false;
            dgvWishList.RowHeadersWidth = 49;
            dgvWishList.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvWishList.Size = new Size(1163, 460);
            dgvWishList.TabIndex = 0;
            // 
            // colWishName
            // 
            colWishName.DataPropertyName = "Name";
            colWishName.HeaderText = "Название";
            colWishName.MinimumWidth = 6;
            colWishName.Name = "colWishName";
            colWishName.ReadOnly = true;
            // 
            // colWishAuthor
            // 
            colWishAuthor.DataPropertyName = "Author";
            colWishAuthor.HeaderText = "Автор";
            colWishAuthor.MinimumWidth = 6;
            colWishAuthor.Name = "colWishAuthor";
            colWishAuthor.ReadOnly = true;
            // 
            // colWishPrice
            // 
            colWishPrice.DataPropertyName = "Price";
            colWishPrice.HeaderText = "Цена";
            colWishPrice.MinimumWidth = 6;
            colWishPrice.Name = "colWishPrice";
            colWishPrice.ReadOnly = true;
            // 
            // colWishRemaining
            // 
            colWishRemaining.DataPropertyName = "Remaining";
            colWishRemaining.HeaderText = "Наличие";
            colWishRemaining.MinimumWidth = 6;
            colWishRemaining.Name = "colWishRemaining";
            colWishRemaining.ReadOnly = true;
            // 
            // tabPageOrderHistory
            // 
            tabPageOrderHistory.Controls.Add(btnReturnOrder);
            tabPageOrderHistory.Controls.Add(btnOpenInvoice);
            tabPageOrderHistory.Controls.Add(btnResetOrderDate);
            tabPageOrderHistory.Controls.Add(btnFilterOrderDate);
            tabPageOrderHistory.Controls.Add(dtpOrderDate);
            tabPageOrderHistory.Controls.Add(panelLoyalty);
            tabPageOrderHistory.Controls.Add(dgvOrderHistory);
            tabPageOrderHistory.Location = new Point(4, 28);
            tabPageOrderHistory.Name = "tabPageOrderHistory";
            tabPageOrderHistory.Padding = new Padding(3);
            tabPageOrderHistory.Size = new Size(1174, 673);
            tabPageOrderHistory.TabIndex = 3;
            tabPageOrderHistory.Text = "История заказов";
            tabPageOrderHistory.UseVisualStyleBackColor = true;
            // 
            // btnReturnOrder
            // 
            btnReturnOrder.Location = new Point(655, 150);
            btnReturnOrder.Name = "btnReturnOrder";
            btnReturnOrder.Size = new Size(189, 28);
            btnReturnOrder.TabIndex = 5;
            btnReturnOrder.Text = "Оформить возврат";
            btnReturnOrder.UseVisualStyleBackColor = true;
            btnReturnOrder.Click += btnReturnOrder_Click;
            // 
            // btnOpenInvoice
            // 
            btnOpenInvoice.Location = new Point(1013, 150);
            btnOpenInvoice.Name = "btnOpenInvoice";
            btnOpenInvoice.Size = new Size(153, 28);
            btnOpenInvoice.TabIndex = 4;
            btnOpenInvoice.Text = "Открыть чек";
            btnOpenInvoice.UseVisualStyleBackColor = true;
            btnOpenInvoice.Click += btnOpenInvoice_Click;
            // 
            // btnResetOrderDate
            // 
            btnResetOrderDate.Location = new Point(363, 150);
            btnResetOrderDate.Name = "btnResetOrderDate";
            btnResetOrderDate.Size = new Size(90, 28);
            btnResetOrderDate.TabIndex = 3;
            btnResetOrderDate.Text = "Сбросить";
            btnResetOrderDate.UseVisualStyleBackColor = true;
            btnResetOrderDate.Click += btnResetOrderDate_Click;
            // 
            // btnFilterOrderDate
            // 
            btnFilterOrderDate.Location = new Point(254, 150);
            btnFilterOrderDate.Name = "btnFilterOrderDate";
            btnFilterOrderDate.Size = new Size(103, 28);
            btnFilterOrderDate.TabIndex = 3;
            btnFilterOrderDate.Text = "Применить";
            btnFilterOrderDate.UseVisualStyleBackColor = true;
            btnFilterOrderDate.Click += btnFilterOrderDate_Click;
            // 
            // dtpOrderDate
            // 
            dtpOrderDate.Location = new Point(8, 152);
            dtpOrderDate.Name = "dtpOrderDate";
            dtpOrderDate.Size = new Size(240, 26);
            dtpOrderDate.TabIndex = 2;
            // 
            // panelLoyalty
            // 
            panelLoyalty.Controls.Add(progressBarLoyalty);
            panelLoyalty.Controls.Add(lblNextLevel);
            panelLoyalty.Controls.Add(lblTotalSpent);
            panelLoyalty.Controls.Add(lblLoyaltyStatus);
            panelLoyalty.Dock = DockStyle.Top;
            panelLoyalty.Location = new Point(3, 3);
            panelLoyalty.Name = "panelLoyalty";
            panelLoyalty.Size = new Size(1168, 141);
            panelLoyalty.TabIndex = 1;
            // 
            // progressBarLoyalty
            // 
            progressBarLoyalty.Location = new Point(5, 77);
            progressBarLoyalty.Name = "progressBarLoyalty";
            progressBarLoyalty.Size = new Size(1160, 28);
            progressBarLoyalty.TabIndex = 1;
            // 
            // lblNextLevel
            // 
            lblNextLevel.AutoSize = true;
            lblNextLevel.Location = new Point(5, 108);
            lblNextLevel.Name = "lblNextLevel";
            lblNextLevel.Size = new Size(202, 20);
            lblNextLevel.TabIndex = 0;
            lblNextLevel.Text = "До следующего уровня: 200";
            // 
            // lblTotalSpent
            // 
            lblTotalSpent.AutoSize = true;
            lblTotalSpent.Location = new Point(5, 39);
            lblTotalSpent.Name = "lblTotalSpent";
            lblTotalSpent.Size = new Size(143, 20);
            lblTotalSpent.TabIndex = 0;
            lblTotalSpent.Text = "Всего покупок: 0,00";
            // 
            // lblLoyaltyStatus
            // 
            lblLoyaltyStatus.AutoSize = true;
            lblLoyaltyStatus.Location = new Point(5, 3);
            lblLoyaltyStatus.Name = "lblLoyaltyStatus";
            lblLoyaltyStatus.Size = new Size(137, 20);
            lblLoyaltyStatus.TabIndex = 0;
            lblLoyaltyStatus.Text = "Уровень: Базовый";
            // 
            // dgvOrderHistory
            // 
            dgvOrderHistory.AllowUserToAddRows = false;
            dgvOrderHistory.AllowUserToDeleteRows = false;
            dgvOrderHistory.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvOrderHistory.BackgroundColor = Color.White;
            dgvOrderHistory.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvOrderHistory.Columns.AddRange(new DataGridViewColumn[] { colOrderId, colOrderDate, colOrderItems, colOrderAmount });
            dgvOrderHistory.Dock = DockStyle.Bottom;
            dgvOrderHistory.Location = new Point(3, 184);
            dgvOrderHistory.MultiSelect = false;
            dgvOrderHistory.Name = "dgvOrderHistory";
            dgvOrderHistory.ReadOnly = true;
            dgvOrderHistory.RowHeadersVisible = false;
            dgvOrderHistory.RowHeadersWidth = 49;
            dgvOrderHistory.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvOrderHistory.Size = new Size(1168, 486);
            dgvOrderHistory.TabIndex = 0;
            dgvOrderHistory.CellDoubleClick += dgvOrderHistory_CellDoubleClick;
            dgvOrderHistory.CellFormatting += dgvOrderHistory_CellFormatting;
            // 
            // colOrderId
            // 
            colOrderId.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            colOrderId.DataPropertyName = "OrderId";
            colOrderId.HeaderText = "Номер заказа";
            colOrderId.MinimumWidth = 6;
            colOrderId.Name = "colOrderId";
            colOrderId.ReadOnly = true;
            // 
            // colOrderDate
            // 
            colOrderDate.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            colOrderDate.DataPropertyName = "OrderDate";
            colOrderDate.HeaderText = "Дата";
            colOrderDate.MinimumWidth = 6;
            colOrderDate.Name = "colOrderDate";
            colOrderDate.ReadOnly = true;
            // 
            // colOrderItems
            // 
            colOrderItems.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            colOrderItems.DataPropertyName = "ItemsSummary";
            colOrderItems.HeaderText = "Состав заказа";
            colOrderItems.MinimumWidth = 6;
            colOrderItems.Name = "colOrderItems";
            colOrderItems.ReadOnly = true;
            // 
            // colOrderAmount
            // 
            colOrderAmount.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            colOrderAmount.DataPropertyName = "FinalAmount";
            colOrderAmount.HeaderText = "Сумма";
            colOrderAmount.MinimumWidth = 6;
            colOrderAmount.Name = "colOrderAmount";
            colOrderAmount.ReadOnly = true;
            // 
            // menuStripMain
            // 
            menuStripMain.ImageScalingSize = new Size(19, 19);
            menuStripMain.Items.AddRange(new ToolStripItem[] { menuUser, menuAdminPanel });
            menuStripMain.Location = new Point(0, 0);
            menuStripMain.Name = "menuStripMain";
            menuStripMain.Size = new Size(1182, 28);
            menuStripMain.TabIndex = 2;
            menuStripMain.Text = "menuStrip1";
            // 
            // menuUser
            // 
            menuUser.DropDownItems.AddRange(new ToolStripItem[] { menuLogin, menuLogout });
            menuUser.Name = "menuUser";
            menuUser.Size = new Size(60, 24);
            menuUser.Text = "Гость";
            // 
            // menuLogin
            // 
            menuLogin.Name = "menuLogin";
            menuLogin.Size = new Size(135, 26);
            menuLogin.Text = "Войти";
            menuLogin.Click += menuLogin_Click;
            // 
            // menuLogout
            // 
            menuLogout.Name = "menuLogout";
            menuLogout.Size = new Size(135, 26);
            menuLogout.Text = "Выйти";
            menuLogout.Visible = false;
            menuLogout.Click += menuLogout_Click;
            // 
            // menuAdminPanel
            // 
            menuAdminPanel.Name = "menuAdminPanel";
            menuAdminPanel.Size = new Size(195, 24);
            menuAdminPanel.Text = "Панель администратора";
            menuAdminPanel.Visible = false;
            menuAdminPanel.Click += menuAdminPanel_Click;
            // 
            // notifyIconWishList
            // 
            notifyIconWishList.BalloonTipTitle = "Книги из избранного доступны";
            notifyIconWishList.Icon = (Icon)resources.GetObject("notifyIconWishList.Icon");
            notifyIconWishList.Text = "notifyIcon1";
            // 
            // BookStore
            // 
            AutoScaleDimensions = new SizeF(8F, 19F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1182, 739);
            Controls.Add(menuStripMain);
            Controls.Add(tabControlMain);
            MainMenuStrip = menuStripMain;
            MaximumSize = new Size(1200, 784);
            MinimumSize = new Size(1000, 650);
            Name = "BookStore";
            Text = "BookStore";
            FormClosing += BookStore_FormClosing;
            Load += Form1_Load;
            panelCatalog.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvBooks).EndInit();
            panelSearch.ResumeLayout(false);
            panelSearch.PerformLayout();
            tabControlMain.ResumeLayout(false);
            tabPageCatalog.ResumeLayout(false);
            panelDetails.ResumeLayout(false);
            groupBoxBook.ResumeLayout(false);
            groupBoxBook.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numericQuantity).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBoxCover).EndInit();
            tabPageCart.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvCart).EndInit();
            tabWishList.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvWishList).EndInit();
            tabPageOrderHistory.ResumeLayout(false);
            panelLoyalty.ResumeLayout(false);
            panelLoyalty.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvOrderHistory).EndInit();
            menuStripMain.ResumeLayout(false);
            menuStripMain.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel panelCatalog;
        private DataGridView dgvBooks;
        private DataGridViewTextBoxColumn colId;
        private DataGridViewTextBoxColumn colName;
        private DataGridViewTextBoxColumn colAuthor;
        private DataGridViewTextBoxColumn colGenre;
        private DataGridViewTextBoxColumn colPrice;
        private DataGridViewTextBoxColumn colRemaining;
        private Panel panelSearch;
        private TextBox txtSearch;
        private ComboBox cmbGenre;
        private Button btnResetFilters;
        private TabControl tabControlMain;
        private TabPage tabPageCatalog;
        private TabPage tabPageCart;
        private Panel panelDetails;
        private GroupBox groupBoxBook;
        private TextBox textBoxAnnotation;
        private Label labelRemaining;
        private Label labelPrice;
        private Label labelGenre;
        private Label labelAuthor;
        private Label labelName;
        private Label label5;
        private Label label4;
        private Label label3;
        private Label label6;
        private Label label2;
        private Label label1;
        private PictureBox pictureBoxCover;
        private Label label7;
        private NumericUpDown numericQuantity;
        private Button btnAddToCart;
        private DataGridView dgvCart;
        private Button btnRemoveFromCart;
        private Button btnCleanCart;
        private Label labelCartTotal;
        private Button btnRemoveOne;
        private DataGridViewTextBoxColumn colCartID;
        private DataGridViewTextBoxColumn colCartTitle;
        private DataGridViewTextBoxColumn colCartPrice;
        private DataGridViewTextBoxColumn colCartQuantity;
        private DataGridViewTextBoxColumn colCartTotal;
        private Button btnCreateOrder;
        private MenuStrip menuStripMain;
        private ToolStripMenuItem menuUser;
        private ToolStripMenuItem menuAdminPanel;
        private ToolStripMenuItem menuLogin;
        private ToolStripMenuItem menuLogout;
        private Button btnAddToWishList;
        private TabPage tabWishList;
        private DataGridView dgvWishList;
        private DataGridViewTextBoxColumn colWishName;
        private DataGridViewTextBoxColumn colWishAuthor;
        private DataGridViewTextBoxColumn colWishPrice;
        private DataGridViewTextBoxColumn colWishRemaining;
        private Button btnMoveToCart;
        private Button btnRemoveFromWishList;
        private TabPage tabPageOrderHistory;
        private DataGridView dgvOrderHistory;
        private DataGridViewTextBoxColumn colOrderId;
        private DataGridViewTextBoxColumn colOrderDate;
        private DataGridViewTextBoxColumn colOrderItems;
        private DataGridViewTextBoxColumn colOrderAmount;
        private Panel panelLoyalty;
        private Label lblLoyaltyStatus;
        private Label lblTotalSpent;
        private ProgressBar progressBarLoyalty;
        private Label lblNextLevel;
        private DateTimePicker dtpOrderDate;
        private Button btnFilterOrderDate;
        private Button btnResetOrderDate;
        private Button btnOpenInvoice;
        private RadioButton rbTableView;
        private RadioButton rbCardView;
        private FlowLayoutPanel flowLayoutPanelBooks;
        private Button btnReturnOrder;
        private NotifyIcon notifyIconWishList;
    }
}
