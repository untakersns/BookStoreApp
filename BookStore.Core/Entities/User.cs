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

        public User(
            string login,
            string phone,
            string fullName,
            UserRole role,
            string passwordHash,
            string passwordSalt)
        {
            Login = login;
            Phone = phone;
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
