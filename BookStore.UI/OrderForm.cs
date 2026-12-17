using BookStore.Core.Entities;
using BookStore.Core.Logic;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.TextBox;

namespace BookStore.UI
{
    public partial class OrderForm : Form
    {
        private readonly Cart Cart;
        private readonly FileCardStore CardStore;
        private readonly FileCouponStore CouponStore;

        private readonly DiscountBuilder DiscountBuilder;
        private readonly DiscountFabric DiscountFabric;
        private readonly FileLoadCatalog Catalog;

        private Delivery? delivery;
        private SalesCard? currentSalesCard;
        public Order? CreatedOrder { get; private set; }
        public string CustomerEmail => txtEmail.Text.Trim();

        private readonly FileOrderRepository OrderRepository;
        private decimal totalSpent;

        public OrderForm(
            Cart cart,
            FileCardStore cardStore,
            FileCouponStore couponStore,
            FileLoadCatalog catalog,
            User? currentUser)
        {
            InitializeComponent();

            Cart = cart;
            CardStore = cardStore;
            CouponStore = couponStore;
            Catalog = catalog;

            DiscountBuilder = new();
            DiscountFabric = new(DiscountBuilder, couponStore);
            OrderRepository = new FileOrderRepository(
                Path.Combine(
                AppContext.BaseDirectory,
                "Files",
                "orders.txt"));

            rbPickup.Checked = true;
            btnConfirm.Enabled = false;

            rbPickup.CheckedChanged += Delivery_CheckedChanged;
            rbPost.CheckedChanged += Delivery_CheckedChanged;
            rbCourier.CheckedChanged += Delivery_CheckedChanged;

            mtbPhone.TextChanged += DeliveryFields_TextChanged;
            txtEmail.TextChanged += DeliveryFields_TextChanged;
            txtAddress.TextChanged += DeliveryFields_TextChanged;
            txtPostIndex.TextChanged += DeliveryFields_TextChanged;

            cbFindCard.CheckedChanged += cbFindCard_CheckedChanged;

            btnApplyCoupon.Click += btnApplyCoupon_Click;

            btnClearDiscounts.Click += btnClearDiscounts_Click;

            btnConfirm.Click += btnConfirm_Click;
            btnCancel.Click += btnCancel_Click;

            if (currentUser != null)
            {
                mtbPhone.Text = currentUser.Phone[4..];
                cbFindCard.Checked = true;

                totalSpent = OrderRepository.GetTotalSpentByPhone(currentUser.Phone);
                DiscountBuilder.SetCumulativeDiscount(totalSpent);
            }

            UpdateDelivery();
        }

        private void Delivery_CheckedChanged(object? sender, EventArgs e)
        {
            UpdateDelivery();
        }
        private void DeliveryFields_TextChanged(object? sender, EventArgs e)
        {
            UpdateDelivery();
        }
        private void UpdateDelivery()
        {
            txtAddress.Enabled = !rbPickup.Checked;
            txtPostIndex.Visible = rbPost.Checked;

            if (rbPickup.Checked)
            {
                delivery = new PickupDelivery(
                    0m,
                    txtAddress.Text,
                    mtbPhone.Text,
                    txtEmail.Text);
            }
            else if (rbPost.Checked)
            {
                int booksCount = Cart.Items.Sum(item => item.Quantity);

                delivery = new PostDelivery(
                    5m,
                    2m,
                    txtAddress.Text,
                    txtPostIndex.Text,
                    mtbPhone.Text,
                    txtEmail.Text,
                    booksCount);
            }
            else if (rbCourier.Checked)
            {
                delivery = new CourierDelivery(
                    10m,
                    txtAddress.Text,
                    mtbPhone.Text,
                    txtEmail.Text);
            }

            UpdateDeliveryErrors();
            UpdateSalesCard();
        }

        private void UpdateDeliveryErrors()
        {
            if (delivery == null)
                return;

            errorProvider.SetError(
                mtbPhone,
                delivery.IsPhoneValid ? "" : "Некорректный номер телефона");

            errorProvider.SetError(
                txtEmail,
                delivery.IsEmailValid ? "" : "Некорректный Email");

            if (rbCourier.Checked)
            {
                errorProvider.SetError(
                    txtAddress,
                    delivery.IsAddressValid ? "" : "Доставка доступна только по Минску");

                errorProvider.SetError(txtPostIndex, "");
            }
            else if (rbPost.Checked)
            {
                errorProvider.SetError(txtPostIndex,
                    delivery.IsAddressValid ? "" : "Индекс должен содержать 6 цифр");

                errorProvider.SetError(txtAddress, "");
            }
            else
            {
                errorProvider.SetError(txtAddress, "");
                errorProvider.SetError(txtPostIndex, "");
            }

            btnConfirm.Enabled = delivery.IsValid;
        }
        private void cbFindCard_CheckedChanged(object? sender, EventArgs e)
        {
            UpdateSalesCard();
        }
        private void UpdateSalesCard()
        {
            if (!cbFindCard.Checked ||
                delivery == null ||
                !delivery.IsPhoneValid)
            {
                DiscountBuilder.ClearSalesCard();
                currentSalesCard = null;

                UpdateDiscountList();
                return;
            }

            SalesCard? foundCard = CardStore.FindCard(delivery.PhoneNumber);

            if (foundCard == null)
            {
                DiscountBuilder.ClearSalesCard();
                currentSalesCard = null;
            }
            else
            {
                DiscountBuilder.SetSalesCard(foundCard);
                currentSalesCard = foundCard;
            }

            UpdateDiscountList();
        }
        private void UpdateDiscountList()
        {
            lbDiscounts.Items.Clear();

            if (currentSalesCard != null)
            {
                lbDiscounts.Items.Add(
                    $"Скидочная карта #{currentSalesCard.Number} " +
                    $"(-{currentSalesCard.SalesAmount}%)");
            }

            foreach (string couponName in DiscountBuilder.GetUsedCouponNames())
            {
                Coupon? coupon = CouponStore.FindCoupon(couponName);

                if (coupon is PercentCoupon percent)
                {
                    lbDiscounts.Items.Add(
                        $"Купон #{percent.Name} (-{percent.DiscountPercent}%)");
                }
                else if (coupon is AmountCoupon amount)
                {
                    lbDiscounts.Items.Add(
                        $"Купон #{amount.Name} (-{amount.DiscountAmount} руб.)");
                }
            }

            decimal loyaltyDiscount = totalSpent switch
            {
                >= 1000m => 5m,
                >= 500m => 3m,
                >= 200m => 2m,
                _ => 0m
            };

            if (loyaltyDiscount > 0)
            {
                lbDiscounts.Items.Add(
                    $"Скидка за лояльность (-{loyaltyDiscount}%)");
            }

            UpdateOrderCost();
        }
        private void btnApplyCoupon_Click(object? sender, EventArgs e)
        {
            bool success = DiscountFabric.TryAddCoupon(
                                txtCoupon.Text.Trim(),
                                out Coupon? replacedCoupon,
                                out string message);

            if (!success)
            {
                MessageBox.Show(
                    message,
                    "Не удалось применить купон",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            txtCoupon.Clear();

            UpdateDiscountList();

            MessageBox.Show(
                message,
                "Купон применён",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        private void UpdateOrderCost()
        {
            if (delivery == null)
                return;

            decimal booksCost = Cart.GetTotalCost();
            decimal deliveryCost = delivery.CalculateDeliveryCost();

            var discountValues = DiscountBuilder.GetDiscountValues();

            IDiscount discount = DiscountBuilder.Build();

            decimal discountedPrice = discount.ApplyDiscount(
                booksCost,
                discountValues.SalesCardPercent,
                discountValues.CouponPercent,
                discountValues.AmountDiscounts);

            decimal discountAmount = booksCost - discountedPrice;
            decimal total = discountedPrice + deliveryCost;

            lblBooksCost.Text = $"{booksCost:F2} руб.";
            lblDeliveryCost.Text = $"{deliveryCost:F2} руб.";
            lblDiscount.Text = $"-{discountAmount:F2} руб.";
            lblTotal.Text = $"{total:F2} руб.";
        }

        private void btnClearDiscounts_Click(object? sender, EventArgs e)
        {
            DiscountBuilder.Clear();
            currentSalesCard = null;

            UpdateSalesCard();
        }

        private void btnConfirm_Click(object? sender, EventArgs e)
        {
            if (delivery == null || !delivery.IsValid)
                return;

            List<Book> books = Catalog.LoadAll();

            foreach (CartItem item in Cart.Items)
            {
                Book? book = books.FirstOrDefault(b => b.Id == item.BookId);

                if (book == null || book.Remaining < item.Quantity)
                {
                    MessageBox.Show(
                        $"Недостаточно книг на складе: {item.Title}",
                        "Ошибка оформления",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    return;
                }
            }

            foreach (CartItem item in Cart.Items)
            {
                Book book = books.First(b => b.Id == item.BookId);
                book.DecreaseStock(item.Quantity);
            }

            var discountValues = DiscountBuilder.GetDiscountValues();
            List<string> usedCoupons =
                DiscountBuilder.GetUsedCouponNames().ToList();

            Order order = new(
                Cart,
                delivery,
                DiscountBuilder.Build(),
                discountValues.SalesCardPercent,
                discountValues.CouponPercent,
                discountValues.AmountDiscounts,
                DiscountBuilder.GetDiscountDescription());

            try
            {
                Catalog.SaveBooks(books);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Не удалось сохранить каталог:\n{ex.Message}",
                    "Ошибка сохранения",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                return;
            }

            if (usedCoupons.Count > 0)
            {
                int removedCount = CouponStore.RemoveCoupon(usedCoupons);

                if (removedCount != usedCoupons.Count)
                {
                    MessageBox.Show(
                        "Заказ оформлен, но не все использованные купоны удалось удалить.",
                        "Предупреждение",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                }
            }

            CreatedOrder = order;
            DialogResult = DialogResult.OK;
            Close();
        }

        private void btnCancel_Click(object? sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }

        private void lbDiscounts_DoubleClick(object sender, EventArgs e)
        {
            if (lbDiscounts.SelectedItem == null)
                return;

            string selectedItem = lbDiscounts.SelectedItem.ToString()!;

            if (currentSalesCard != null &&
                selectedItem.StartsWith("Скидочная карта #"))
            {
                DiscountBuilder.ClearSalesCard();
                currentSalesCard = null;
                cbFindCard.Checked = false;
            }
            else
            {
                foreach (string couponName in DiscountBuilder.GetUsedCouponNames())
                {
                    Coupon? coupon = CouponStore.FindCoupon(couponName);

                    string itemText = coupon switch
                    {
                        PercentCoupon percent =>
                            $"Купон #{percent.Name} (-{percent.DiscountPercent}%)",

                        AmountCoupon amount =>
                            $"Купон #{amount.Name} (-{amount.DiscountAmount} руб.)",

                        _ => string.Empty
                    };

                    if (itemText == selectedItem)
                    {
                        DiscountBuilder.RemoveCoupon(couponName);
                        break;
                    }
                }
            }

            UpdateDiscountList();
        }
    }
}
