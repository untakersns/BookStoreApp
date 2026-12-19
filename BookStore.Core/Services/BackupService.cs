using System;
using System.Collections.Generic;
using System.IO.Compression;
using System.Text;

namespace BookStore.Core.Services
{
    public class BackupService
    {
        private readonly string _dataDirectory;

        public BackupService(string dataDirectory)
        {
            _dataDirectory = dataDirectory;
        }

        public void CreateBackup(string destinationZipPath)
        {
            if (!Directory.Exists(_dataDirectory))
                throw new DirectoryNotFoundException(
                    "Папка с данными не найдена.");

            string dataPath = Path.GetFullPath(_dataDirectory);
            string backupPath = Path.GetFullPath(destinationZipPath);

            if (backupPath.StartsWith(
                dataPath + Path.DirectorySeparatorChar,
                StringComparison.OrdinalIgnoreCase))
            {
                throw new InvalidOperationException(
                    "Архив должен находиться за пределами папки Files.");
            }

            ZipFile.CreateFromDirectory(
                _dataDirectory,
                destinationZipPath,
                CompressionLevel.Optimal,
                false);
        }

        public bool RestoreBackup(string sourceZipPath)
        {
            if (!File.Exists(sourceZipPath))
                return false;

            try
            {
                using (ZipArchive archive =
                    ZipFile.OpenRead(sourceZipPath))
                {
                    bool hasBooks = archive.Entries.Any(
                        entry => entry.FullName == "books.txt");

                    bool hasUsers = archive.Entries.Any(
                        entry => entry.FullName == "users.txt");

                    if (!hasBooks || !hasUsers)
                        return false;
                }

                Directory.CreateDirectory(_dataDirectory);

                foreach (string file in Directory.GetFiles(_dataDirectory))
                    File.Delete(file);

                foreach (string directory in
                    Directory.GetDirectories(_dataDirectory))
                {
                    Directory.Delete(directory, true);
                }

                ZipFile.ExtractToDirectory(
                    sourceZipPath,
                    _dataDirectory);

                return true;
            }
            catch
            {
                return false;
            }
        }
    }
}
