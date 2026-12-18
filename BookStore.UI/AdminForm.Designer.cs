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
            tabControlAdmin = new TabControl();
            tabPageManagement = new TabPage();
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
            tabControlAdmin.SuspendLayout();
            tabPageManagement.SuspendLayout();
            gbBookStock.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudBookStock).BeginInit();
            gbAddBook.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudBookInitialStock).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudBookPrice).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBoxBookCover).BeginInit();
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
            tabControlAdmin.Size = new Size(765, 601);
            tabControlAdmin.TabIndex = 0;
            // 
            // tabPageManagement
            // 
            tabPageManagement.Controls.Add(gbBookStock);
            tabPageManagement.Controls.Add(gbAddBook);
            tabPageManagement.Location = new Point(4, 28);
            tabPageManagement.Name = "tabPageManagement";
            tabPageManagement.Padding = new Padding(3);
            tabPageManagement.Size = new Size(757, 569);
            tabPageManagement.TabIndex = 0;
            tabPageManagement.Text = "Управление каталогом и купонами";
            tabPageManagement.UseVisualStyleBackColor = true;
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
            gbAddBook.Size = new Size(751, 351);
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
            tabPageAnalytics.Location = new Point(4, 28);
            tabPageAnalytics.Name = "tabPageAnalytics";
            tabPageAnalytics.Padding = new Padding(3);
            tabPageAnalytics.Size = new Size(757, 569);
            tabPageAnalytics.TabIndex = 2;
            tabPageAnalytics.Text = "Аналитика";
            tabPageAnalytics.UseVisualStyleBackColor = true;
            // 
            // AdminForm
            // 
            AutoScaleDimensions = new SizeF(8F, 19F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(765, 601);
            Controls.Add(tabControlAdmin);
            Name = "AdminForm";
            Text = "AdminForm";
            Load += AdminForm_Load;
            tabControlAdmin.ResumeLayout(false);
            tabPageManagement.ResumeLayout(false);
            gbBookStock.ResumeLayout(false);
            gbBookStock.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudBookStock).EndInit();
            gbAddBook.ResumeLayout(false);
            gbAddBook.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudBookInitialStock).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudBookPrice).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBoxBookCover).EndInit();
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
    }
}