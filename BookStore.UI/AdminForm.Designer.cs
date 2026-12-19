namespace BookStore.UI
{
    partial class AdminForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend1 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series1 = new System.Windows.Forms.DataVisualization.Charting.Series();
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea2 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend2 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series2 = new System.Windows.Forms.DataVisualization.Charting.Series();
            tabControlAdmin = new TabControl();
            tabPageManagement = new TabPage();
            groupBoxBackup = new GroupBox();
            btnRestoreBackup = new Button();
            btnCreateBackup = new Button();
            gbCoupons = new GroupBox();
            btnGenerateCouponCode = new Button();
            btnAddCoupon = new Button();
            nudCouponValue = new NumericUpDown();
            label8 = new Label();
            cbCouponType = new ComboBox();
            txtCouponName = new TextBox();
            label9 = new Label();
            label7 = new Label();
            gbBookStock = new GroupBox();
            cbStockBook = new ComboBox();
            nudBookStock = new NumericUpDown();
            lblBookStock = new Label();
            btnUpdateStock = new Button();
            gbAddBook = new GroupBox();
            nudBookInitialStock = new NumericUpDown();
            nudBookPrice = new NumericUpDown();
            txtBookAuthor = new TextBox();
            txtBookAnnotation = new TextBox();
            txtBookGenre = new TextBox();
            txtBookName = new TextBox();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            label6 = new Label();
            label5 = new Label();
            label1 = new Label();
            btnChooseCover = new Button();
            pictureBoxBookCover = new PictureBox();
            btnAddBook = new Button();
            tabPageAnalytics = new TabPage();
            btnExportReport = new Button();
            dtpEndDate = new DateTimePicker();
            dtpStartDate = new DateTimePicker();
            chartTopBooks = new System.Windows.Forms.DataVisualization.Charting.Chart();
            chartGenreSales = new System.Windows.Forms.DataVisualization.Charting.Chart();
            btnRefreshAnalytics = new Button();
            groupBox1 = new GroupBox();
            groupBox6 = new GroupBox();
            lblLeastPopularBook = new Label();
            groupBox5 = new GroupBox();
            lblMostPopularBook = new Label();
            groupBox4 = new GroupBox();
            lblTotalOrders = new Label();
            groupBox3 = new GroupBox();
            lblTotalRevenue = new Label();
            groupBox2 = new GroupBox();
            lblMaxOrderAmount = new Label();
            tabControlAdmin.SuspendLayout();
            tabPageManagement.SuspendLayout();
            groupBoxBackup.SuspendLayout();
            gbCoupons.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudCouponValue).BeginInit();
            gbBookStock.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudBookStock).BeginInit();
            gbAddBook.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudBookInitialStock).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudBookPrice).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBoxBookCover).BeginInit();
            tabPageAnalytics.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)chartTopBooks).BeginInit();
            ((System.ComponentModel.ISupportInitialize)chartGenreSales).BeginInit();
            groupBox1.SuspendLayout();
            groupBox6.SuspendLayout();
            groupBox5.SuspendLayout();
            groupBox4.SuspendLayout();
            groupBox3.SuspendLayout();
            groupBox2.SuspendLayout();
            SuspendLayout();
            // 
            // tabControlAdmin
            // 
            tabControlAdmin.Controls.Add(tabPageManagement);
            tabControlAdmin.Controls.Add(tabPageAnalytics);
            tabControlAdmin.Dock = DockStyle.Fill;
            tabControlAdmin.Location = new Point(0, 0);
            tabControlAdmin.Name = "tabControlAdmin";
            tabControlAdmin.SelectedIndex = 0;
            tabControlAdmin.Size = new Size(976, 601);
            tabControlAdmin.TabIndex = 0;
            // 
            // tabPageManagement
            // 
            tabPageManagement.Controls.Add(groupBoxBackup);
            tabPageManagement.Controls.Add(gbCoupons);
            tabPageManagement.Controls.Add(gbBookStock);
            tabPageManagement.Controls.Add(gbAddBook);
            tabPageManagement.Location = new Point(4, 28);
            tabPageManagement.Name = "tabPageManagement";
            tabPageManagement.Padding = new Padding(3);
            tabPageManagement.Size = new Size(968, 569);
            tabPageManagement.TabIndex = 0;
            tabPageManagement.Text = "Управление каталогом и купонами";
            tabPageManagement.UseVisualStyleBackColor = true;
            // 
            // groupBoxBackup
            // 
            groupBoxBackup.Controls.Add(btnRestoreBackup);
            groupBoxBackup.Controls.Add(btnCreateBackup);
            groupBoxBackup.Location = new Point(666, 354);
            groupBoxBackup.Name = "groupBoxBackup";
            groupBoxBackup.Size = new Size(302, 215);
            groupBoxBackup.TabIndex = 9;
            groupBoxBackup.TabStop = false;
            groupBoxBackup.Text = "Резервное копирование";
            // 
            // btnRestoreBackup
            // 
            btnRestoreBackup.Location = new Point(36, 107);
            btnRestoreBackup.Name = "btnRestoreBackup";
            btnRestoreBackup.Size = new Size(236, 45);
            btnRestoreBackup.TabIndex = 0;
            btnRestoreBackup.Text = "Восстановить из копии";
            btnRestoreBackup.UseVisualStyleBackColor = true;
            btnRestoreBackup.Click += btnRestoreBackup_Click;
            // 
            // btnCreateBackup
            // 
            btnCreateBackup.Location = new Point(36, 45);
            btnCreateBackup.Name = "btnCreateBackup";
            btnCreateBackup.Size = new Size(236, 43);
            btnCreateBackup.TabIndex = 0;
            btnCreateBackup.Text = "Создать резервную копию(ZIP)";
            btnCreateBackup.UseVisualStyleBackColor = true;
            btnCreateBackup.Click += btnCreateBackup_Click;
            // 
            // gbCoupons
            // 
            gbCoupons.Controls.Add(btnGenerateCouponCode);
            gbCoupons.Controls.Add(btnAddCoupon);
            gbCoupons.Controls.Add(nudCouponValue);
            gbCoupons.Controls.Add(label8);
            gbCoupons.Controls.Add(cbCouponType);
            gbCoupons.Controls.Add(txtCouponName);
            gbCoupons.Controls.Add(label9);
            gbCoupons.Controls.Add(label7);
            gbCoupons.Location = new Point(260, 354);
            gbCoupons.Name = "gbCoupons";
            gbCoupons.Size = new Size(400, 215);
            gbCoupons.TabIndex = 8;
            gbCoupons.TabStop = false;
            gbCoupons.Text = "Создание купонов";
            // 
            // btnGenerateCouponCode
            // 
            btnGenerateCouponCode.Location = new Point(216, 47);
            btnGenerateCouponCode.Name = "btnGenerateCouponCode";
            btnGenerateCouponCode.Size = new Size(164, 26);
            btnGenerateCouponCode.TabIndex = 6;
            btnGenerateCouponCode.Text = "Сгенерировать код";
            btnGenerateCouponCode.UseVisualStyleBackColor = true;
            btnGenerateCouponCode.Click += btnGenerateCouponCode_Click;
            // 
            // btnAddCoupon
            // 
            btnAddCoupon.Location = new Point(95, 149);
            btnAddCoupon.Name = "btnAddCoupon";
            btnAddCoupon.Size = new Size(223, 45);
            btnAddCoupon.TabIndex = 5;
            btnAddCoupon.Text = "Добавить купон";
            btnAddCoupon.UseVisualStyleBackColor = true;
            btnAddCoupon.Click += btnAddCoupon_Click;
            // 
            // nudCouponValue
            // 
            nudCouponValue.DecimalPlaces = 2;
            nudCouponValue.Location = new Point(216, 108);
            nudCouponValue.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
            nudCouponValue.Minimum = new decimal(new int[] { 1, 0, 0, 131072 });
            nudCouponValue.Name = "nudCouponValue";
            nudCouponValue.Size = new Size(164, 26);
            nudCouponValue.TabIndex = 4;
            nudCouponValue.Value = new decimal(new int[] { 1, 0, 0, 131072 });
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(15, 85);
            label8.Name = "label8";
            label8.Size = new Size(88, 20);
            label8.TabIndex = 3;
            label8.Text = "Тип купона";
            // 
            // cbCouponType
            // 
            cbCouponType.DropDownStyle = ComboBoxStyle.DropDownList;
            cbCouponType.FormattingEnabled = true;
            cbCouponType.Location = new Point(15, 107);
            cbCouponType.Name = "cbCouponType";
            cbCouponType.Size = new Size(176, 27);
            cbCouponType.TabIndex = 2;
            cbCouponType.SelectedIndexChanged += cbCouponType_SelectedIndexChanged;
            // 
            // txtCouponName
            // 
            txtCouponName.Location = new Point(15, 47);
            txtCouponName.Name = "txtCouponName";
            txtCouponName.PlaceholderText = "Введите код купона";
            txtCouponName.Size = new Size(176, 26);
            txtCouponName.TabIndex = 1;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(216, 85);
            label9.Name = "label9";
            label9.Size = new Size(111, 20);
            label9.TabIndex = 0;
            label9.Text = "Размер скидки";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(15, 24);
            label7.Name = "label7";
            label7.Size = new Size(35, 20);
            label7.TabIndex = 0;
            label7.Text = "Код";
            // 
            // gbBookStock
            // 
            gbBookStock.Controls.Add(cbStockBook);
            gbBookStock.Controls.Add(nudBookStock);
            gbBookStock.Controls.Add(lblBookStock);
            gbBookStock.Controls.Add(btnUpdateStock);
            gbBookStock.Dock = DockStyle.Left;
            gbBookStock.Location = new Point(3, 354);
            gbBookStock.Name = "gbBookStock";
            gbBookStock.Size = new Size(251, 212);
            gbBookStock.TabIndex = 7;
            gbBookStock.TabStop = false;
            gbBookStock.Text = "Пополнение остатков";
            // 
            // cbStockBook
            // 
            cbStockBook.FormattingEnabled = true;
            cbStockBook.Location = new Point(20, 42);
            cbStockBook.Name = "cbStockBook";
            cbStockBook.Size = new Size(205, 27);
            cbStockBook.TabIndex = 8;
            // 
            // nudBookStock
            // 
            nudBookStock.Location = new Point(20, 108);
            nudBookStock.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
            nudBookStock.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudBookStock.Name = "nudBookStock";
            nudBookStock.Size = new Size(205, 26);
            nudBookStock.TabIndex = 3;
            nudBookStock.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // lblBookStock
            // 
            lblBookStock.AutoSize = true;
            lblBookStock.Location = new Point(20, 85);
            lblBookStock.Name = "lblBookStock";
            lblBookStock.Size = new Size(93, 20);
            lblBookStock.TabIndex = 1;
            lblBookStock.Text = "Количество:";
            // 
            // btnUpdateStock
            // 
            btnUpdateStock.Location = new Point(20, 149);
            btnUpdateStock.Name = "btnUpdateStock";
            btnUpdateStock.Size = new Size(205, 45);
            btnUpdateStock.TabIndex = 4;
            btnUpdateStock.Text = "Пополнить остаток";
            btnUpdateStock.UseVisualStyleBackColor = true;
            btnUpdateStock.Click += btnUpdateStock_Click;
            // 
            // gbAddBook
            // 
            gbAddBook.Controls.Add(nudBookInitialStock);
            gbAddBook.Controls.Add(nudBookPrice);
            gbAddBook.Controls.Add(txtBookAuthor);
            gbAddBook.Controls.Add(txtBookAnnotation);
            gbAddBook.Controls.Add(txtBookGenre);
            gbAddBook.Controls.Add(txtBookName);
            gbAddBook.Controls.Add(label4);
            gbAddBook.Controls.Add(label3);
            gbAddBook.Controls.Add(label2);
            gbAddBook.Controls.Add(label6);
            gbAddBook.Controls.Add(label5);
            gbAddBook.Controls.Add(label1);
            gbAddBook.Controls.Add(btnChooseCover);
            gbAddBook.Controls.Add(pictureBoxBookCover);
            gbAddBook.Controls.Add(btnAddBook);
            gbAddBook.Dock = DockStyle.Top;
            gbAddBook.Location = new Point(3, 3);
            gbAddBook.Name = "gbAddBook";
            gbAddBook.Size = new Size(962, 351);
            gbAddBook.TabIndex = 6;
            gbAddBook.TabStop = false;
            gbAddBook.Text = "Добавление книги";
            // 
            // nudBookInitialStock
            // 
            nudBookInitialStock.Location = new Point(241, 254);
            nudBookInitialStock.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
            nudBookInitialStock.Name = "nudBookInitialStock";
            nudBookInitialStock.Size = new Size(223, 26);
            nudBookInitialStock.TabIndex = 10;
            // 
            // nudBookPrice
            // 
            nudBookPrice.Location = new Point(241, 186);
            nudBookPrice.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
            nudBookPrice.Minimum = new decimal(new int[] { 1, 0, 0, 131072 });
            nudBookPrice.Name = "nudBookPrice";
            nudBookPrice.Size = new Size(223, 26);
            nudBookPrice.TabIndex = 10;
            nudBookPrice.Value = new decimal(new int[] { 1, 0, 0, 131072 });
            // 
            // txtBookAuthor
            // 
            txtBookAuthor.Location = new Point(241, 109);
            txtBookAuthor.Name = "txtBookAuthor";
            txtBookAuthor.PlaceholderText = "Введите автора";
            txtBookAuthor.Size = new Size(223, 26);
            txtBookAuthor.TabIndex = 9;
            // 
            // txtBookAnnotation
            // 
            txtBookAnnotation.Location = new Point(517, 109);
            txtBookAnnotation.Multiline = true;
            txtBookAnnotation.Name = "txtBookAnnotation";
            txtBookAnnotation.PlaceholderText = "Введите аннотацию";
            txtBookAnnotation.Size = new Size(223, 171);
            txtBookAnnotation.TabIndex = 9;
            // 
            // txtBookGenre
            // 
            txtBookGenre.Location = new Point(517, 48);
            txtBookGenre.Name = "txtBookGenre";
            txtBookGenre.PlaceholderText = "Введите жанр";
            txtBookGenre.Size = new Size(223, 26);
            txtBookGenre.TabIndex = 9;
            // 
            // txtBookName
            // 
            txtBookName.Location = new Point(241, 48);
            txtBookName.Name = "txtBookName";
            txtBookName.PlaceholderText = "Введите название";
            txtBookName.Size = new Size(223, 26);
            txtBookName.TabIndex = 9;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(241, 231);
            label4.Name = "label4";
            label4.Size = new Size(161, 20);
            label4.TabIndex = 8;
            label4.Text = "Количество на складе";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(241, 163);
            label3.Name = "label3";
            label3.Size = new Size(45, 20);
            label3.TabIndex = 8;
            label3.Text = "Цена";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(241, 86);
            label2.Name = "label2";
            label2.Size = new Size(51, 20);
            label2.TabIndex = 8;
            label2.Text = "Автор";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(517, 86);
            label6.Name = "label6";
            label6.Size = new Size(86, 20);
            label6.TabIndex = 8;
            label6.Text = "Аннотация";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(517, 25);
            label5.Name = "label5";
            label5.Size = new Size(48, 20);
            label5.TabIndex = 8;
            label5.Text = "Жанр";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(241, 25);
            label1.Name = "label1";
            label1.Size = new Size(77, 20);
            label1.TabIndex = 8;
            label1.Text = "Название";
            // 
            // btnChooseCover
            // 
            btnChooseCover.Location = new Point(6, 295);
            btnChooseCover.Name = "btnChooseCover";
            btnChooseCover.Size = new Size(219, 37);
            btnChooseCover.TabIndex = 7;
            btnChooseCover.Text = "Выбрать обложку";
            btnChooseCover.UseVisualStyleBackColor = true;
            btnChooseCover.Click += btnChooseCover_Click;
            // 
            // pictureBoxBookCover
            // 
            pictureBoxBookCover.Location = new Point(6, 25);
            pictureBoxBookCover.Name = "pictureBoxBookCover";
            pictureBoxBookCover.Size = new Size(219, 264);
            pictureBoxBookCover.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBoxBookCover.TabIndex = 6;
            pictureBoxBookCover.TabStop = false;
            // 
            // btnAddBook
            // 
            btnAddBook.Location = new Point(517, 295);
            btnAddBook.Name = "btnAddBook";
            btnAddBook.Size = new Size(223, 46);
            btnAddBook.TabIndex = 5;
            btnAddBook.Text = "Добавить книгу";
            btnAddBook.UseVisualStyleBackColor = true;
            btnAddBook.Click += btnAddBook_Click;
            // 
            // tabPageAnalytics
            // 
            tabPageAnalytics.Controls.Add(btnExportReport);
            tabPageAnalytics.Controls.Add(dtpEndDate);
            tabPageAnalytics.Controls.Add(dtpStartDate);
            tabPageAnalytics.Controls.Add(chartTopBooks);
            tabPageAnalytics.Controls.Add(chartGenreSales);
            tabPageAnalytics.Controls.Add(btnRefreshAnalytics);
            tabPageAnalytics.Controls.Add(groupBox1);
            tabPageAnalytics.Location = new Point(4, 28);
            tabPageAnalytics.Name = "tabPageAnalytics";
            tabPageAnalytics.Padding = new Padding(3);
            tabPageAnalytics.Size = new Size(968, 569);
            tabPageAnalytics.TabIndex = 2;
            tabPageAnalytics.Text = "Аналитика";
            tabPageAnalytics.UseVisualStyleBackColor = true;
            // 
            // btnExportReport
            // 
            btnExportReport.Location = new Point(773, 146);
            btnExportReport.Name = "btnExportReport";
            btnExportReport.Size = new Size(187, 28);
            btnExportReport.TabIndex = 5;
            btnExportReport.Text = "Экспорт отчета в CSV";
            btnExportReport.UseVisualStyleBackColor = true;
            btnExportReport.Click += btnExportReport_Click;
            // 
            // dtpEndDate
            // 
            dtpEndDate.Location = new Point(522, 148);
            dtpEndDate.Name = "dtpEndDate";
            dtpEndDate.Size = new Size(240, 26);
            dtpEndDate.TabIndex = 4;
            // 
            // dtpStartDate
            // 
            dtpStartDate.Location = new Point(270, 148);
            dtpStartDate.Name = "dtpStartDate";
            dtpStartDate.Size = new Size(240, 26);
            dtpStartDate.TabIndex = 3;
            // 
            // chartTopBooks
            // 
            chartArea1.Name = "ChartArea1";
            chartTopBooks.ChartAreas.Add(chartArea1);
            legend1.Name = "Legend1";
            chartTopBooks.Legends.Add(legend1);
            chartTopBooks.Location = new Point(481, 183);
            chartTopBooks.Name = "chartTopBooks";
            series1.ChartArea = "ChartArea1";
            series1.Legend = "Legend1";
            series1.Name = "Series1";
            chartTopBooks.Series.Add(series1);
            chartTopBooks.Size = new Size(484, 359);
            chartTopBooks.TabIndex = 2;
            chartTopBooks.Text = "chart1";
            // 
            // chartGenreSales
            // 
            chartArea2.Name = "ChartArea1";
            chartGenreSales.ChartAreas.Add(chartArea2);
            legend2.Name = "Legend1";
            chartGenreSales.Legends.Add(legend2);
            chartGenreSales.Location = new Point(3, 183);
            chartGenreSales.Name = "chartGenreSales";
            series2.ChartArea = "ChartArea1";
            series2.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Pie;
            series2.Legend = "Legend1";
            series2.Name = "Series1";
            chartGenreSales.Series.Add(series2);
            chartGenreSales.Size = new Size(472, 359);
            chartGenreSales.TabIndex = 2;
            chartGenreSales.Text = "chart1";
            // 
            // btnRefreshAnalytics
            // 
            btnRefreshAnalytics.Location = new Point(3, 149);
            btnRefreshAnalytics.Name = "btnRefreshAnalytics";
            btnRefreshAnalytics.Size = new Size(165, 28);
            btnRefreshAnalytics.TabIndex = 1;
            btnRefreshAnalytics.Text = "Обновить статистику";
            btnRefreshAnalytics.UseVisualStyleBackColor = true;
            btnRefreshAnalytics.Click += btnRefreshAnalytics_Click;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(groupBox6);
            groupBox1.Controls.Add(groupBox5);
            groupBox1.Controls.Add(groupBox4);
            groupBox1.Controls.Add(groupBox3);
            groupBox1.Controls.Add(groupBox2);
            groupBox1.Dock = DockStyle.Top;
            groupBox1.Location = new Point(3, 3);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(962, 140);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "KPI-показатели";
            // 
            // groupBox6
            // 
            groupBox6.Controls.Add(lblLeastPopularBook);
            groupBox6.Location = new Point(723, 25);
            groupBox6.Name = "groupBox6";
            groupBox6.Size = new Size(236, 87);
            groupBox6.TabIndex = 0;
            groupBox6.TabStop = false;
            groupBox6.Text = "Наименее популярная книга";
            // 
            // lblLeastPopularBook
            // 
            lblLeastPopularBook.AutoSize = true;
            lblLeastPopularBook.Font = new Font("Segoe UI", 9F);
            lblLeastPopularBook.Location = new Point(19, 36);
            lblLeastPopularBook.Name = "lblLeastPopularBook";
            lblLeastPopularBook.Size = new Size(58, 20);
            lblLeastPopularBook.TabIndex = 0;
            lblLeastPopularBook.Text = "label10";
            lblLeastPopularBook.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // groupBox5
            // 
            groupBox5.Controls.Add(lblMostPopularBook);
            groupBox5.Location = new Point(478, 25);
            groupBox5.Name = "groupBox5";
            groupBox5.Size = new Size(239, 87);
            groupBox5.TabIndex = 0;
            groupBox5.TabStop = false;
            groupBox5.Text = "Лидер продаж";
            // 
            // lblMostPopularBook
            // 
            lblMostPopularBook.AutoSize = true;
            lblMostPopularBook.Font = new Font("Segoe UI", 9F);
            lblMostPopularBook.Location = new Point(23, 36);
            lblMostPopularBook.Name = "lblMostPopularBook";
            lblMostPopularBook.Size = new Size(58, 20);
            lblMostPopularBook.TabIndex = 0;
            lblMostPopularBook.Text = "label10";
            lblMostPopularBook.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // groupBox4
            // 
            groupBox4.Controls.Add(lblTotalOrders);
            groupBox4.Location = new Point(332, 25);
            groupBox4.Name = "groupBox4";
            groupBox4.Size = new Size(140, 87);
            groupBox4.TabIndex = 0;
            groupBox4.TabStop = false;
            groupBox4.Text = "Число заказов";
            // 
            // lblTotalOrders
            // 
            lblTotalOrders.AutoSize = true;
            lblTotalOrders.Font = new Font("Segoe UI", 9F);
            lblTotalOrders.Location = new Point(51, 36);
            lblTotalOrders.Name = "lblTotalOrders";
            lblTotalOrders.Size = new Size(17, 20);
            lblTotalOrders.TabIndex = 0;
            lblTotalOrders.Text = "0";
            lblTotalOrders.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(lblTotalRevenue);
            groupBox3.Location = new Point(162, 25);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(164, 87);
            groupBox3.TabIndex = 0;
            groupBox3.TabStop = false;
            groupBox3.Text = "Общая выручка";
            // 
            // lblTotalRevenue
            // 
            lblTotalRevenue.AutoSize = true;
            lblTotalRevenue.Font = new Font("Segoe UI", 9F);
            lblTotalRevenue.Location = new Point(29, 36);
            lblTotalRevenue.Name = "lblTotalRevenue";
            lblTotalRevenue.Size = new Size(17, 20);
            lblTotalRevenue.TabIndex = 0;
            lblTotalRevenue.Text = "0";
            lblTotalRevenue.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(lblMaxOrderAmount);
            groupBox2.Location = new Point(6, 25);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(150, 87);
            groupBox2.TabIndex = 0;
            groupBox2.TabStop = false;
            groupBox2.Text = "Макс. чек";
            // 
            // lblMaxOrderAmount
            // 
            lblMaxOrderAmount.AutoSize = true;
            lblMaxOrderAmount.Font = new Font("Segoe UI", 9F);
            lblMaxOrderAmount.Location = new Point(15, 36);
            lblMaxOrderAmount.Name = "lblMaxOrderAmount";
            lblMaxOrderAmount.Size = new Size(17, 20);
            lblMaxOrderAmount.TabIndex = 0;
            lblMaxOrderAmount.Text = "0";
            lblMaxOrderAmount.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // AdminForm
            // 
            AutoScaleDimensions = new SizeF(8F, 19F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(976, 601);
            Controls.Add(tabControlAdmin);
            Name = "AdminForm";
            Text = "AdminForm";
            Load += AdminForm_Load;
            tabControlAdmin.ResumeLayout(false);
            tabPageManagement.ResumeLayout(false);
            groupBoxBackup.ResumeLayout(false);
            gbCoupons.ResumeLayout(false);
            gbCoupons.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudCouponValue).EndInit();
            gbBookStock.ResumeLayout(false);
            gbBookStock.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudBookStock).EndInit();
            gbAddBook.ResumeLayout(false);
            gbAddBook.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudBookInitialStock).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudBookPrice).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBoxBookCover).EndInit();
            tabPageAnalytics.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)chartTopBooks).EndInit();
            ((System.ComponentModel.ISupportInitialize)chartGenreSales).EndInit();
            groupBox1.ResumeLayout(false);
            groupBox6.ResumeLayout(false);
            groupBox6.PerformLayout();
            groupBox5.ResumeLayout(false);
            groupBox5.PerformLayout();
            groupBox4.ResumeLayout(false);
            groupBox4.PerformLayout();
            groupBox3.ResumeLayout(false);
            groupBox3.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private TabControl tabControlAdmin;
        private TabPage tabPageManagement;
        private TabPage tabPageAnalytics;
        private Label lblBookStock;
        private NumericUpDown nudBookStock;
        private Button btnUpdateStock;
        private Button btnAddBook;
        private GroupBox gbAddBook;
        private GroupBox gbBookStock;
        private ComboBox cbStockBook;
        private PictureBox pictureBoxBookCover;
        private Button btnChooseCover;
        private Label label1;
        private TextBox txtBookName;
        private Label label2;
        private TextBox txtBookAuthor;
        private Label label3;
        private NumericUpDown nudBookInitialStock;
        private NumericUpDown nudBookPrice;
        private TextBox txtBookAnnotation;
        private TextBox txtBookGenre;
        private Label label4;
        private Label label6;
        private Label label5;
        private GroupBox gbCoupons;
        private Label label7;
        private TextBox txtCouponName;
        private ComboBox cbCouponType;
        private Label label8;
        private NumericUpDown nudCouponValue;
        private Label label9;
        private Button btnAddCoupon;
        private Button btnGenerateCouponCode;
        private GroupBox groupBox1;
        private GroupBox groupBox2;
        private Label lblMaxOrderAmount;
        private GroupBox groupBox3;
        private Label lblTotalRevenue;
        private GroupBox groupBox4;
        private Label lblTotalOrders;
        private GroupBox groupBox6;
        private Label lblLeastPopularBook;
        private GroupBox groupBox5;
        private Label lblMostPopularBook;
        private Button btnRefreshAnalytics;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartTopBooks;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartGenreSales;
        private DateTimePicker dtpStartDate;
        private DateTimePicker dtpEndDate;
        private Button btnExportReport;
        private GroupBox groupBoxBackup;
        private Button btnRestoreBackup;
        private Button btnCreateBackup;
    }
}