namespace BookStore.UI
{
    partial class InvoiceForm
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
            rtbInvoice = new RichTextBox();
            btnSave = new Button();
            btnClose = new Button();
            saveFileDialog = new SaveFileDialog();
            SuspendLayout();
            // 
            // rtbInvoice
            // 
            rtbInvoice.Font = new Font("Consolas", 10.0173912F, FontStyle.Regular, GraphicsUnit.Point, 204);
            rtbInvoice.Location = new Point(12, 12);
            rtbInvoice.Name = "rtbInvoice";
            rtbInvoice.ReadOnly = true;
            rtbInvoice.Size = new Size(904, 255);
            rtbInvoice.TabIndex = 0;
            rtbInvoice.Text = "";
            // 
            // btnSave
            // 
            btnSave.Location = new Point(114, 334);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(201, 49);
            btnSave.TabIndex = 1;
            btnSave.Text = "Сохранить";
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += btnSave_Click;
            // 
            // btnClose
            // 
            btnClose.Location = new Point(572, 334);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(201, 49);
            btnClose.TabIndex = 1;
            btnClose.Text = "Закрыть";
            btnClose.UseVisualStyleBackColor = true;
            btnClose.Click += btnClose_Click;
            // 
            // InvoiceForm
            // 
            AutoScaleDimensions = new SizeF(8F, 19F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(928, 450);
            Controls.Add(btnClose);
            Controls.Add(btnSave);
            Controls.Add(rtbInvoice);
            Name = "InvoiceForm";
            Text = "Счет-фактура";
            ResumeLayout(false);
        }

        #endregion

        private RichTextBox rtbInvoice;
        private Button btnSave;
        private Button btnClose;
        private SaveFileDialog saveFileDialog;
    }
}