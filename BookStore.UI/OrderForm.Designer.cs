namespace BookStore.UI
{
    partial class OrderForm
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
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(OrderForm));
            groupBoxDelivery = new GroupBox();
            rbPickup = new RadioButton();
            rbPost = new RadioButton();
            rbCourier = new RadioButton();
            mtbPhone = new MaskedTextBox();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            txtEmail = new TextBox();
            txtAddress = new TextBox();
            label4 = new Label();
            txtPostIndex = new TextBox();
            cbFindCard = new CheckBox();
            label5 = new Label();
            panel1 = new Panel();
            txtCoupon = new TextBox();
            btnApplyCoupon = new Button();
            btnClearDiscounts = new Button();
            label6 = new Label();
            lbDiscounts = new ListBox();
            panel2 = new Panel();
            label7 = new Label();
            label8 = new Label();
            label9 = new Label();
            label10 = new Label();
            lblBooksCost = new Label();
            lblDeliveryCost = new Label();
            lblDiscount = new Label();
            lblTotal = new Label();
            btnConfirm = new Button();
            btnCancel = new Button();
            errorProvider = new ErrorProvider(components);
            groupBoxDelivery.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)errorProvider).BeginInit();
            SuspendLayout();
            // 
            // groupBoxDelivery
            // 
            groupBoxDelivery.Controls.Add(rbCourier);
            groupBoxDelivery.Controls.Add(rbPost);
            groupBoxDelivery.Controls.Add(rbPickup);
            groupBoxDelivery.Location = new Point(12, 12);
            groupBoxDelivery.Name = "groupBoxDelivery";
            groupBoxDelivery.Size = new Size(240, 155);
            groupBoxDelivery.TabIndex = 0;
            groupBoxDelivery.TabStop = false;
            groupBoxDelivery.Text = "Способ доставки";
            // 
            // rbPickup
            // 
            rbPickup.AutoSize = true;
            rbPickup.Location = new Point(6, 32);
            rbPickup.Name = "rbPickup";
            rbPickup.Size = new Size(107, 24);
            rbPickup.TabIndex = 0;
            rbPickup.TabStop = true;
            rbPickup.Text = "Самовывоз";
            rbPickup.UseVisualStyleBackColor = true;
            // 
            // rbPost
            // 
            rbPost.AutoSize = true;
            rbPost.Location = new Point(6, 71);
            rbPost.Name = "rbPost";
            rbPost.Size = new Size(69, 24);
            rbPost.TabIndex = 0;
            rbPost.TabStop = true;
            rbPost.Text = "Почта";
            rbPost.UseVisualStyleBackColor = true;
            // 
            // rbCourier
            // 
            rbCourier.AutoSize = true;
            rbCourier.Location = new Point(6, 110);
            rbCourier.Name = "rbCourier";
            rbCourier.Size = new Size(155, 24);
            rbCourier.TabIndex = 0;
            rbCourier.TabStop = true;
            rbCourier.Text = "Курьер по Минску";
            rbCourier.UseVisualStyleBackColor = true;
            // 
            // mtbPhone
            // 
            mtbPhone.Location = new Point(378, 15);
            mtbPhone.Mask = "+375(000)000-00-00";
            mtbPhone.Name = "mtbPhone";
            mtbPhone.Size = new Size(305, 26);
            mtbPhone.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(271, 18);
            label1.Name = "label1";
            label1.Size = new Size(72, 20);
            label1.TabIndex = 2;
            label1.Text = "Телефон:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(271, 58);
            label2.Name = "label2";
            label2.Size = new Size(55, 20);
            label2.TabIndex = 2;
            label2.Text = "E-mail:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(271, 101);
            label3.Name = "label3";
            label3.Size = new Size(54, 20);
            label3.TabIndex = 2;
            label3.Text = "Адрес:";
            // 
            // txtEmail
            // 
            txtEmail.Location = new Point(378, 55);
            txtEmail.Name = "txtEmail";
            txtEmail.PlaceholderText = "example@gmail.com";
            txtEmail.Size = new Size(305, 26);
            txtEmail.TabIndex = 3;
            // 
            // txtAddress
            // 
            txtAddress.Location = new Point(378, 97);
            txtAddress.Name = "txtAddress";
            txtAddress.PlaceholderText = "ул. Пушкина...";
            txtAddress.Size = new Size(305, 26);
            txtAddress.TabIndex = 3;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(271, 144);
            label4.Name = "label4";
            label4.Size = new Size(135, 20);
            label4.TabIndex = 2;
            label4.Text = "Почтовый индекс:";
            // 
            // txtPostIndex
            // 
            txtPostIndex.Location = new Point(426, 141);
            txtPostIndex.Name = "txtPostIndex";
            txtPostIndex.PlaceholderText = "000000";
            txtPostIndex.Size = new Size(151, 26);
            txtPostIndex.TabIndex = 4;
            // 
            // cbFindCard
            // 
            cbFindCard.AutoSize = true;
            cbFindCard.Location = new Point(12, 173);
            cbFindCard.Name = "cbFindCard";
            cbFindCard.Size = new Size(283, 24);
            cbFindCard.TabIndex = 5;
            cbFindCard.Text = "Найти скидочную карту по телефону";
            cbFindCard.UseVisualStyleBackColor = true;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(13, 216);
            label5.Name = "label5";
            label5.Size = new Size(55, 20);
            label5.TabIndex = 6;
            label5.Text = "Купон:";
            // 
            // panel1
            // 
            panel1.BackColor = Color.Black;
            panel1.Location = new Point(12, 203);
            panel1.Name = "panel1";
            panel1.Size = new Size(671, 1);
            panel1.TabIndex = 7;
            // 
            // txtCoupon
            // 
            txtCoupon.Location = new Point(74, 213);
            txtCoupon.Name = "txtCoupon";
            txtCoupon.Size = new Size(178, 26);
            txtCoupon.TabIndex = 8;
            // 
            // btnApplyCoupon
            // 
            btnApplyCoupon.Location = new Point(269, 212);
            btnApplyCoupon.Name = "btnApplyCoupon";
            btnApplyCoupon.Size = new Size(148, 28);
            btnApplyCoupon.TabIndex = 9;
            btnApplyCoupon.Text = "Применить купон";
            btnApplyCoupon.UseVisualStyleBackColor = true;
            // 
            // btnClearDiscounts
            // 
            btnClearDiscounts.Location = new Point(513, 213);
            btnClearDiscounts.Name = "btnClearDiscounts";
            btnClearDiscounts.Size = new Size(170, 28);
            btnClearDiscounts.TabIndex = 10;
            btnClearDiscounts.Text = "Сбросить скидки";
            btnClearDiscounts.UseVisualStyleBackColor = true;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(12, 253);
            label6.Name = "label6";
            label6.Size = new Size(165, 20);
            label6.TabIndex = 11;
            label6.Text = "Примененные скидки:";
            // 
            // lbDiscounts
            // 
            lbDiscounts.FormattingEnabled = true;
            lbDiscounts.Location = new Point(13, 276);
            lbDiscounts.Name = "lbDiscounts";
            lbDiscounts.Size = new Size(312, 80);
            lbDiscounts.TabIndex = 12;
            // 
            // panel2
            // 
            panel2.BackColor = Color.Black;
            panel2.Location = new Point(13, 372);
            panel2.Name = "panel2";
            panel2.Size = new Size(671, 1);
            panel2.TabIndex = 7;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(18, 392);
            label7.Name = "label7";
            label7.Size = new Size(121, 20);
            label7.TabIndex = 13;
            label7.Text = "Стоимость книг:";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(18, 428);
            label8.Name = "label8";
            label8.Size = new Size(152, 20);
            label8.TabIndex = 13;
            label8.Text = "Стоимость доставки:";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(18, 462);
            label9.Name = "label9";
            label9.Size = new Size(60, 20);
            label9.TabIndex = 13;
            label9.Text = "Скидка:";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label10.Location = new Point(18, 493);
            label10.Name = "label10";
            label10.Size = new Size(164, 28);
            label10.TabIndex = 13;
            label10.Text = "Итого к оплате:";
            // 
            // lblBooksCost
            // 
            lblBooksCost.Location = new Point(191, 392);
            lblBooksCost.Name = "lblBooksCost";
            lblBooksCost.RightToLeft = RightToLeft.Yes;
            lblBooksCost.Size = new Size(121, 20);
            lblBooksCost.TabIndex = 13;
            lblBooksCost.Text = "-";
            // 
            // lblDeliveryCost
            // 
            lblDeliveryCost.Location = new Point(191, 428);
            lblDeliveryCost.Name = "lblDeliveryCost";
            lblDeliveryCost.RightToLeft = RightToLeft.Yes;
            lblDeliveryCost.Size = new Size(121, 20);
            lblDeliveryCost.TabIndex = 13;
            lblDeliveryCost.Text = "-";
            // 
            // lblDiscount
            // 
            lblDiscount.Location = new Point(191, 462);
            lblDiscount.Name = "lblDiscount";
            lblDiscount.RightToLeft = RightToLeft.Yes;
            lblDiscount.Size = new Size(121, 20);
            lblDiscount.TabIndex = 13;
            lblDiscount.Text = "-";
            // 
            // lblTotal
            // 
            lblTotal.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblTotal.Location = new Point(191, 493);
            lblTotal.Name = "lblTotal";
            lblTotal.RightToLeft = RightToLeft.Yes;
            lblTotal.Size = new Size(121, 32);
            lblTotal.TabIndex = 13;
            lblTotal.Text = "-";
            // 
            // btnConfirm
            // 
            btnConfirm.BackColor = Color.DodgerBlue;
            btnConfirm.ForeColor = Color.White;
            btnConfirm.Location = new Point(426, 437);
            btnConfirm.Name = "btnConfirm";
            btnConfirm.Size = new Size(257, 41);
            btnConfirm.TabIndex = 14;
            btnConfirm.Text = "Подтвердить заказ";
            btnConfirm.UseVisualStyleBackColor = false;
            // 
            // btnCancel
            // 
            btnCancel.Location = new Point(426, 484);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(257, 41);
            btnCancel.TabIndex = 14;
            btnCancel.Text = "Отмена";
            btnCancel.UseVisualStyleBackColor = true;
            // 
            // errorProvider
            // 
            errorProvider.ContainerControl = this;
            errorProvider.Icon = (Icon)resources.GetObject("errorProvider.Icon");
            // 
            // OrderForm
            // 
            AutoScaleDimensions = new SizeF(8F, 19F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(695, 539);
            Controls.Add(btnCancel);
            Controls.Add(btnConfirm);
            Controls.Add(label10);
            Controls.Add(label9);
            Controls.Add(label8);
            Controls.Add(lblTotal);
            Controls.Add(lblDiscount);
            Controls.Add(lblDeliveryCost);
            Controls.Add(lblBooksCost);
            Controls.Add(label7);
            Controls.Add(lbDiscounts);
            Controls.Add(label6);
            Controls.Add(btnClearDiscounts);
            Controls.Add(btnApplyCoupon);
            Controls.Add(txtCoupon);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Controls.Add(label5);
            Controls.Add(cbFindCard);
            Controls.Add(txtPostIndex);
            Controls.Add(txtAddress);
            Controls.Add(txtEmail);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(mtbPhone);
            Controls.Add(groupBoxDelivery);
            Name = "OrderForm";
            Text = "OrderForm";
            groupBoxDelivery.ResumeLayout(false);
            groupBoxDelivery.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)errorProvider).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private GroupBox groupBoxDelivery;
        private RadioButton rbCourier;
        private RadioButton rbPost;
        private RadioButton rbPickup;
        private MaskedTextBox mtbPhone;
        private Label label1;
        private Label label2;
        private Label label3;
        private TextBox txtEmail;
        private TextBox txtAddress;
        private Label label4;
        private TextBox txtPostIndex;
        private CheckBox cbFindCard;
        private Label label5;
        private Panel panel1;
        private TextBox txtCoupon;
        private Button btnApplyCoupon;
        private Button btnClearDiscounts;
        private Label label6;
        private ListBox lbDiscounts;
        private Panel panel2;
        private Label label7;
        private Label label8;
        private Label label9;
        private Label label10;
        private Label lblBooksCost;
        private Label lblDeliveryCost;
        private Label lblDiscount;
        private Label lblTotal;
        private Button btnConfirm;
        private Button btnCancel;
        private ErrorProvider errorProvider;
    }
}