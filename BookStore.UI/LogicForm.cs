using BookStore.Core.Entities;
using BookStore.Core.Logic;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace BookStore.UI
{
    public partial class LogicForm : Form
    {
        private readonly FileUserRepository UserRepository;
        public User? CurrentUser { get; private set; }
        public LogicForm(FileUserRepository userRepository)
        {
            InitializeComponent();

            UserRepository = userRepository;
        }

        private void linkLabelToLogin_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            panelRegister.Visible = false;
            panelLogin.Visible = true;
        }

        private void linkLabelToRegister_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            panelLogin.Visible = false;
            panelRegister.Visible = true;
        }

        private void buttonLogin_Click(object sender, EventArgs e)
        {
            string phone = textBoxLoginPhone.Text.Trim();
            string password = textBoxLoginPassword.Text;

            if (string.IsNullOrWhiteSpace(phone) ||
                string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("Заполните все поля.");
                return;
            }

            User? user = UserRepository.Authenticate(phone, password);

            if (user == null)
            {
                MessageBox.Show("Неверный номер телефона или пароль.");
                return;
            }

            CurrentUser = user;
            DialogResult = DialogResult.OK;
            Close();
        }

        private void buttonRegister_Click(object sender, EventArgs e)
        {
            string name = textBoxRegisterName.Text.Trim();
            string phone = textBoxRegisterPhone.Text.Trim();
            string password = textBoxRegisterPassword.Text;
            string confirmPassword = textBoxConfirmPassword.Text;

            if (string.IsNullOrWhiteSpace(name) ||
                string.IsNullOrWhiteSpace(phone) ||
                string.IsNullOrWhiteSpace(password) ||
                string.IsNullOrWhiteSpace(confirmPassword))
            {
                MessageBox.Show("Заполните все поля.");
                return;
            }

            if (!Regex.IsMatch(phone, @"^\+3750(25|29|33|44)\d{7}$"))
            {
                MessageBox.Show("Некорректный формат номера телефона.");
                return;
            }

            if (password != confirmPassword)
            {
                MessageBox.Show("Пароли не совпадают.");
                return;
            }

            if (UserRepository.Exists(phone))
            {
                MessageBox.Show("Пользователь с таким номером уже зарегистрирован.");
                return;
            }

            if (UserRepository.Register(phone, password, name))
            {
                MessageBox.Show("Регистрация прошла успешно!");

                textBoxLoginPhone.Text = phone;
                textBoxLoginPassword.Clear();

                panelRegister.Visible = false;
                panelLogin.Visible = true;
            }
            else
            {
                MessageBox.Show("Не удалось зарегистрировать пользователя.");
            }
        }

        private void buttonGuest_Click(object sender, EventArgs e)
        {
            CurrentUser = null;
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}
