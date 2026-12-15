using BookStore.Core.Logic;
using System;
using System.Collections.Generic;
using System.Text;

namespace BookStore.Core.Entities
{
    public class User
    {
        private readonly string _passwordHash;
        private readonly string _passwordSalt;

        public string Login { get; private set; }
        public string Phone { get; private set; }
        public string FullName { get; private set; }
        public UserRole Role { get; private set; }

        // Свойства для получения хеша и соли при сохранении в файл
        public string PasswordHash => _passwordHash;
        public string PasswordSalt => _passwordSalt;

        // Конструктор для создания нового пользователя
        public User(
            string phone,
            string plainPassword,
            string fullName,
            UserRole role = UserRole.Customer)
        {
            Phone = phone;
            Login = phone;
            FullName = fullName;
            Role = role;

            _passwordSalt = PasswordHasher.GenerateSalt();
            _passwordHash = PasswordHasher.HashPassword(
                plainPassword, _passwordSalt);
        }

        // Конструктор для загрузки пользователя из файла
        public User(
            string phone,
            string passwordHash,
            string passwordSalt,
            string fullName,
            UserRole role)
        {
            Phone = phone;
            Login = phone;
            FullName = fullName;
            Role = role;

            _passwordHash = passwordHash;
            _passwordSalt = passwordSalt;
        }

        public bool CheckPassword(string enteredPassword)
        {
            return PasswordHasher.VerifyPassword(
                enteredPassword,
                _passwordHash,
                _passwordSalt);
        }
    }
}
