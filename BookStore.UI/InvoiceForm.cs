using BookStore.Core.Logic;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Net.Mail;
using System.Text;
using System.Windows.Forms;

namespace BookStore.UI
{
    public partial class InvoiceForm : Form
    {
        public bool ClearCart { get; private set; }

        public InvoiceForm(string invoiceText, string customerEmail)
        {
            InitializeComponent();

            rtbInvoice.Text = invoiceText;
            txtEmail.Text = customerEmail;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            using SaveFileDialog dialog = new();

            dialog.Filter = "Текстовый файл (*.txt)|*.txt";
            dialog.DefaultExt = "txt";
            dialog.FileName = $"Счет-фактура-{DateTime.Now}.txt";

            if (dialog.ShowDialog(this) != DialogResult.OK)
                return;

            try
            {
                File.WriteAllText(dialog.FileName, rtbInvoice.Text);

                MessageBox.Show(
                    "Счёт-фактура успешно сохранён!",
                    "Сохранение",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Ошибка сохранения:\n{ex.Message}",
                    "Ошибка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            ClearCart = true;
            Close();
        }

        private async void btnSendEmail_Click(object sender, EventArgs e)
        {
            string recipientEmail = txtEmail.Text.Trim();

            // Проверяем, что адрес не пустой и имеет корректный формат
            if (string.IsNullOrWhiteSpace(recipientEmail))
            {
                MessageBox.Show(
                    "Введите адрес электронной почты!",
                    "Ошибка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            try
            {
                _ = new MailAddress(recipientEmail);
            }
            catch (FormatException)
            {
                MessageBox.Show(
                    "Введите корректный адрес электронной почты!",
                    "Ошибка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            EmailService emailService = new EmailService(
                EmailSettings.SmtpHost,
                EmailSettings.SmtpPort,
                EmailSettings.SenderEmail,
                EmailSettings.AppPassword);

            btnSendEmail.Enabled = false;
            toolStripStatusLabel.Text = "Отправка сообщения...";

            try
            {
                bool result = await emailService.SendInvoiceAsync(
                    recipientEmail,
                    "Счёт-фактура",
                    rtbInvoice.Text);

                toolStripStatusLabel.Text = result
                    ? "Письмо отправлено"
                    : "Ошибка отправки письма";
            }
            finally
            {
                btnSendEmail.Enabled = true;
            } 
        }
    }
}