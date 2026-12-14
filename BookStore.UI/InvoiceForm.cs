using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace BookStore.UI
{
    public partial class InvoiceForm : Form
    {
        public bool ClearCart { get; private set; }

        public InvoiceForm(string invoiceText)
        {
            InitializeComponent();
        
            rtbInvoice.Text = invoiceText;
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
    }
}