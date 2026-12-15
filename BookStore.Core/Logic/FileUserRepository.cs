using BookStore.Core.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace BookStore.Core.Logic
{
    public class FileUserRepository
    {
        private readonly string FilePath;

        private const string AdminPhone = "+3750290000000";
        private const string AdminPassword = "Admin123";

        public FileUserRepository(string filePath)
        {
            FilePath = filePath;

            string? directory = Path.GetDirectoryName(FilePath);

            if (!string.IsNullOrEmpty(directory))
                Directory.CreateDirectory(directory);

            if (!File.Exists(FilePath) ||
                new FileInfo(FilePath).Length == 0)
            {
                CreateDefaultAdmin();
            }
        }

        private void CreateDefaultAdmin()
        {
            User admin = new User(
                AdminPhone,
                AdminPassword,
                "Администратор",
                UserRole.Admin);

            string userData = string.Join(";",
                admin.Phone,
                admin.PasswordHash,
                admin.PasswordSalt,
                admin.FullName,
                admin.Role);

            File.WriteAllText(FilePath, userData + Environment.NewLine);
        }

        public User? Authenticate(string phone, string enteredPassword)
        {
            if (!File.Exists(FilePath))
                return null;

            string[] lines = File.ReadAllLines(FilePath);

            foreach (string line in lines)
            {
                string[] fields = line.Split(';');

                if (fields.Length != 5)
                    continue;

                string storedPhone = fields[0].Trim();
                string storedHash = fields[1].Trim();
                string storedSalt = fields[2].Trim();
                string fullName = fields[3].Trim();

                if (!Enum.TryParse(fields[4].Trim(), true, out UserRole role) ||
                    !Enum.IsDefined(role) ||
                    storedPhone != phone ||
                    !PasswordHasher.VerifyPassword(enteredPassword, storedHash, storedSalt)
                    )
                    continue;

                return new User(
                    storedPhone,
                    storedHash,
                    storedSalt,
                    fullName,
                    role);
            }

            return null;
        }

        public bool Register(string phone, string plainPassword, string fullName)
        {
            if (Exists(phone))
                return false;

            User user = new User(phone, plainPassword, fullName);

            string userData = string.Join(";",
                user.Phone,
                user.PasswordHash,
                user.PasswordSalt,
                user.FullName,
                user.Role);

            File.AppendAllText(
                FilePath,
                userData + Environment.NewLine);

            return true;
        }

        public bool Exists(string phone)
        {
            if (!File.Exists(FilePath))
                return false;

            string[] lines = File.ReadAllLines(FilePath);

            foreach (string line in lines)
            {
                string[] fields = line.Split(';');

                if (fields.Length == 5 &&
                    fields[0].Trim() == phone)
                {
                    return true;
                }
            }

            return false;
        }
    }
}
