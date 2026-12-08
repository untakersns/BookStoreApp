namespace BookStore.UI
{
    partial class Form1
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
            panelCatalog = new Panel();
            dgvBooks = new DataGridView();
            colId = new DataGridViewTextBoxColumn();
            colName = new DataGridViewTextBoxColumn();
            colAuthor = new DataGridViewTextBoxColumn();
            colGenre = new DataGridViewTextBoxColumn();
            colPrice = new DataGridViewTextBoxColumn();
            colRemaining = new DataGridViewTextBoxColumn();
            panelDetails = new Panel();
            groupBoxBook = new GroupBox();
            textBoxAnnotation = new TextBox();
            labelRemaining = new Label();
            labelPrice = new Label();
            labelGenre = new Label();
            labelAuthor = new Label();
            labelName = new Label();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            label6 = new Label();
            label2 = new Label();
            label1 = new Label();
            pictureBoxCover = new PictureBox();
            panelCatalog.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvBooks).BeginInit();
            panelDetails.SuspendLayout();
            groupBoxBook.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBoxCover).BeginInit();
            SuspendLayout();
            // 
            // panelCatalog
            // 
            panelCatalog.Controls.Add(dgvBooks);
            panelCatalog.Dock = DockStyle.Left;
            panelCatalog.Location = new Point(0, 0);
            panelCatalog.Name = "panelCatalog";
            panelCatalog.Padding = new Padding(10);
            panelCatalog.Size = new Size(650, 705);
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
            dgvBooks.Dock = DockStyle.Fill;
            dgvBooks.Location = new Point(10, 10);
            dgvBooks.MultiSelect = false;
            dgvBooks.Name = "dgvBooks";
            dgvBooks.ReadOnly = true;
            dgvBooks.RowHeadersVisible = false;
            dgvBooks.RowHeadersWidth = 49;
            dgvBooks.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvBooks.Size = new Size(630, 685);
            dgvBooks.TabIndex = 0;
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
            // panelDetails
            // 
            panelDetails.Controls.Add(groupBoxBook);
            panelDetails.Dock = DockStyle.Fill;
            panelDetails.Location = new Point(650, 0);
            panelDetails.Name = "panelDetails";
            panelDetails.Padding = new Padding(15);
            panelDetails.Size = new Size(532, 705);
            panelDetails.TabIndex = 1;
            // 
            // groupBoxBook
            // 
            groupBoxBook.Controls.Add(textBoxAnnotation);
            groupBoxBook.Controls.Add(labelRemaining);
            groupBoxBook.Controls.Add(labelPrice);
            groupBoxBook.Controls.Add(labelGenre);
            groupBoxBook.Controls.Add(labelAuthor);
            groupBoxBook.Controls.Add(labelName);
            groupBoxBook.Controls.Add(label5);
            groupBoxBook.Controls.Add(label4);
            groupBoxBook.Controls.Add(label3);
            groupBoxBook.Controls.Add(label6);
            groupBoxBook.Controls.Add(label2);
            groupBoxBook.Controls.Add(label1);
            groupBoxBook.Controls.Add(pictureBoxCover);
            groupBoxBook.Dock = DockStyle.Fill;
            groupBoxBook.Location = new Point(15, 15);
            groupBoxBook.Name = "groupBoxBook";
            groupBoxBook.Size = new Size(502, 675);
            groupBoxBook.TabIndex = 0;
            groupBoxBook.TabStop = false;
            groupBoxBook.Text = "Информация о книге";
            // 
            // textBoxAnnotation
            // 
            textBoxAnnotation.Location = new Point(13, 344);
            textBoxAnnotation.Multiline = true;
            textBoxAnnotation.Name = "textBoxAnnotation";
            textBoxAnnotation.ReadOnly = true;
            textBoxAnnotation.ScrollBars = ScrollBars.Vertical;
            textBoxAnnotation.Size = new Size(483, 325);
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
            label5.Location = new Point(13, 310);
            label5.Name = "label5";
            label5.Size = new Size(103, 24);
            label5.TabIndex = 4;
            label5.Text = "Аннотация:";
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
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 19F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1182, 705);
            Controls.Add(panelDetails);
            Controls.Add(panelCatalog);
            MaximumSize = new Size(1200, 750);
            MinimumSize = new Size(1000, 650);
            Name = "Form1";
            Text = "BookStore";
            Load += Form1_Load;
            panelCatalog.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvBooks).EndInit();
            panelDetails.ResumeLayout(false);
            groupBoxBook.ResumeLayout(false);
            groupBoxBook.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBoxCover).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panelCatalog;
        private Panel panelDetails;
        private DataGridView dgvBooks;
        private GroupBox groupBoxBook;
        private PictureBox pictureBoxCover;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label labelName;
        private Label labelAuthor;
        private Label labelRemaining;
        private Label labelPrice;
        private Label label5;
        private TextBox textBoxAnnotation;
        private Label label6;
        private Label labelGenre;
        private DataGridViewTextBoxColumn colId;
        private DataGridViewTextBoxColumn colName;
        private DataGridViewTextBoxColumn colAuthor;
        private DataGridViewTextBoxColumn colGenre;
        private DataGridViewTextBoxColumn colPrice;
        private DataGridViewTextBoxColumn colRemaining;
    }
}
