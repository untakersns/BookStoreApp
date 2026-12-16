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
            btnSendEmail = new Button();
            statusStrip1 = new StatusStrip();
            toolStripStatusLabel = new ToolStripStatusLabel();
            txtEmail = new TextBox();
            statusStrip1.SuspendLayout();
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
            btnSave.Location = new Point(47, 287);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(201, 49);
            btnSave.TabIndex = 1;
            btnSave.Text = "Сохранить";
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += btnSave_Click;
            // 
            // btnClose
            // 
            btnClose.Location = new Point(47, 372);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(201, 49);
            btnClose.TabIndex = 1;
            btnClose.Text = "Закрыть";
            btnClose.UseVisualStyleBackColor = true;
            btnClose.Click += btnClose_Click;
            // 
            // btnSendEmail
            // 
            btnSendEmail.Location = new Point(631, 372);
            btnSendEmail.Name = "btnSendEmail";
            btnSendEmail.Size = new Size(285, 49);
            btnSendEmail.TabIndex = 2;
            btnSendEmail.Text = "Отправить счёт на email";
            btnSendEmail.UseVisualStyleBackColor = true;
            btnSendEmail.Click += btnSendEmail_Click;
            // 
            // statusStrip1
            // 
            statusStrip1.ImageScalingSize = new Size(19, 19);
            statusStrip1.Items.AddRange(new ToolStripItem[] { toolStripStatusLabel });
            statusStrip1.Location = new Point(0, 437);
            statusStrip1.Name = "statusStrip1";
            statusStrip1.Size = new Size(928, 26);
            statusStrip1.TabIndex = 3;
            statusStrip1.Text = "statusStrip1";
            // 
            // toolStripStatusLabel
            // 
            toolStripStatusLabel.Name = "toolStripStatusLabel";
            toolStripStatusLabel.Size = new Size(57, 20);
            toolStripStatusLabel.Text = "Готово";
            // 
            // txtEmail
            // 
            txtEmail.Location = new Point(631, 338);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(285, 26);
            txtEmail.TabIndex = 4;
            // 
            // InvoiceForm
            // 
            AutoScaleDimensions = new SizeF(8F, 19F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(928, 463);
            Controls.Add(txtEmail);
            Controls.Add(statusStrip1);
            Controls.Add(btnSendEmail);
            Controls.Add(btnClose);
            Controls.Add(btnSave);
            Controls.Add(rtbInvoice);
            Name = "InvoiceForm";
            Text = "Счет-фактура";
            statusStrip1.ResumeLayout(false);
            statusStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private RichTextBox rtbInvoice;
        private Button btnSave;
        private Button btnClose;
        private SaveFileDialog saveFileDialog;
        private Button btnSendEmail;
        private StatusStrip statusStrip1;
        private ToolStripStatusLabel toolStripStatusLabel;
        private TextBox txtEmail;
    }
}