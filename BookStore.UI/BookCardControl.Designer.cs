namespace BookStore.UI
{
    partial class BookCardControl
    {
        /// <summary> 
        /// Обязательная переменная конструктора.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Освободить все используемые ресурсы.
        /// </summary>
        /// <param name="disposing">истинно, если управляемый ресурс должен быть удален; иначе ложно.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Код, автоматически созданный конструктором компонентов

        /// <summary> 
        /// Требуемый метод для поддержки конструктора — не изменяйте 
        /// содержимое этого метода с помощью редактора кода.
        /// </summary>
        private void InitializeComponent()
        {
            pictureBoxCover = new PictureBox();
            lblName = new Label();
            lblAuthor = new Label();
            lblPrice = new Label();
            lblRemaining = new Label();
            btnAddToCart = new Button();
            btnAddToWishList = new Button();
            ((System.ComponentModel.ISupportInitialize)pictureBoxCover).BeginInit();
            SuspendLayout();
            // 
            // pictureBoxCover
            // 
            pictureBoxCover.Dock = DockStyle.Top;
            pictureBoxCover.Location = new Point(0, 0);
            pictureBoxCover.Name = "pictureBoxCover";
            pictureBoxCover.Size = new Size(248, 135);
            pictureBoxCover.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBoxCover.TabIndex = 0;
            pictureBoxCover.TabStop = false;
            // 
            // lblName
            // 
            lblName.AutoSize = true;
            lblName.Font = new Font("Segoe UI", 8.765218F, FontStyle.Bold);
            lblName.Location = new Point(12, 138);
            lblName.Name = "lblName";
            lblName.Size = new Size(78, 20);
            lblName.TabIndex = 1;
            lblName.Text = "Название";
            // 
            // lblAuthor
            // 
            lblAuthor.AutoSize = true;
            lblAuthor.Location = new Point(12, 168);
            lblAuthor.Name = "lblAuthor";
            lblAuthor.Size = new Size(51, 20);
            lblAuthor.TabIndex = 2;
            lblAuthor.Text = "Автор";
            // 
            // lblPrice
            // 
            lblPrice.AutoSize = true;
            lblPrice.Location = new Point(13, 200);
            lblPrice.Name = "lblPrice";
            lblPrice.Size = new Size(45, 20);
            lblPrice.TabIndex = 3;
            lblPrice.Text = "Цена";
            // 
            // lblRemaining
            // 
            lblRemaining.AutoSize = true;
            lblRemaining.Location = new Point(13, 229);
            lblRemaining.Name = "lblRemaining";
            lblRemaining.Size = new Size(89, 20);
            lblRemaining.TabIndex = 4;
            lblRemaining.Text = "В наличии: ";
            // 
            // btnAddToCart
            // 
            btnAddToCart.Location = new Point(0, 252);
            btnAddToCart.Name = "btnAddToCart";
            btnAddToCart.Size = new Size(248, 28);
            btnAddToCart.TabIndex = 5;
            btnAddToCart.Text = "В корзину";
            btnAddToCart.UseVisualStyleBackColor = true;
            // 
            // btnAddToWishList
            // 
            btnAddToWishList.Location = new Point(0, 282);
            btnAddToWishList.Name = "btnAddToWishList";
            btnAddToWishList.Size = new Size(248, 28);
            btnAddToWishList.TabIndex = 5;
            btnAddToWishList.Text = "В избранное";
            btnAddToWishList.UseVisualStyleBackColor = true;
            // 
            // BookCardControl
            // 
            AutoScaleDimensions = new SizeF(8F, 19F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(btnAddToWishList);
            Controls.Add(btnAddToCart);
            Controls.Add(lblRemaining);
            Controls.Add(lblPrice);
            Controls.Add(lblAuthor);
            Controls.Add(lblName);
            Controls.Add(pictureBoxCover);
            Name = "BookCardControl";
            Size = new Size(248, 310);
            ((System.ComponentModel.ISupportInitialize)pictureBoxCover).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox pictureBoxCover;
        private Label lblName;
        private Label lblAuthor;
        private Label lblPrice;
        private Label lblRemaining;
        private Button btnAddToCart;
        private Button btnAddToWishList;
    }
}
