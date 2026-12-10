using BookStore.Core.Entities;
using BookStore.Core.Logic;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace BookStore.UI
{
    public partial class OrderForm : Form
    {
        private readonly Cart Cart;
        private readonly FileCardStore CardStore;
        private readonly FileCouponStore CouponStore;

        private readonly DiscountBuilder DiscountBuilder;
        private readonly DiscountFabric DiscountFabric;


        private Delivery? delivery;
        public OrderForm(
            Cart cart,
            FileCardStore cardStore,
            FileCouponStore couponStore)
        {
            InitializeComponent();

            Cart = cart;
            CardStore = cardStore;
            CouponStore = couponStore;

            DiscountBuilder = new();
            DiscountFabric = new(DiscountBuilder, couponStore);

            rbPickup.Checked = true;
            btnConfirm.Enabled = false;
        }
    }
}
