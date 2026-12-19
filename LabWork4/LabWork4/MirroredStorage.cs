using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;

namespace LabWork4
{
    public class MirroredStorage
    {
        // Путь к основной каталог хранилище
        public string PrimaryDir { get; }
        // Путь к зеркальный каталог хранилище
        public string MirrorDir { get; }

        public MirroredStorage(string primaryDir, string mirrorDir)
        {
            // Получение путь к основной каталог хранилище
            PrimaryDir = Path.GetFullPath(primaryDir);
            // Получение путь зеркальный каталог хранилище
            MirrorDir = Path.GetFullPath(mirrorDir);
        }

        // Добавления файла
        public bool AddFile(string sourceFile)
        {
            if (!File.Exists(sourceFile)) // Проверка на существования файла
                throw new FileNotFoundException("Исходный файл не найден.", sourceFile);

            string fileName = Path.GetFileName(sourceFile); // Получения имени файла

            string primaryCopy = Path.Combine(PrimaryDir, fileName); // Объединение пути и имени файла к основной каталог хранилище
            string mirrorCopy = Path.Combine(MirrorDir, fileName); // // Объединение пути и имени файла к зеркальный каталог хранилище

            File.Copy(sourceFile, primaryCopy, true); // Копирование файла
            File.Copy(sourceFile, mirrorCopy, true); // Копирование файла

            WriteChecksum(primaryCopy); // Вставка хеша
            WriteChecksum(mirrorCopy); // Вставка хеша

            bool primaryOk = VerifyCopy(primaryCopy); // Проверка в правильности копии
            bool mirrorOk = VerifyCopy(mirrorCopy); // Проверка в правильности копии

            return primaryOk && mirrorOk;
        }

        // Проверка файла
        public bool TryGetFile(string fileName, string destinationPath)
        {
            string primaryCopy = Path.Combine(PrimaryDir, fileName); // Объединение пути и имени файла
            string mirrorCopy = Path.Combine(MirrorDir, fileName); // Объединение пути и имени файла

            string? validCopy = null;

            if (VerifyCopy(primaryCopy)) // Проверка в правильности копии
                validCopy = primaryCopy;
            if (VerifyCopy(mirrorCopy)) // Проверка в правильности копии
                validCopy = mirrorCopy;

            if (validCopy is null)
                return false;

            string? destinationDir = Path.GetDirectoryName(destinationPath); // Получение пути без файла
            if (!string.IsNullOrEmpty(destinationDir))
                Directory.CreateDirectory(destinationDir); // Созд

            File.Copy(validCopy, destinationPath, true); // Копирования файла
            return true;
        }

        // Проверка в правильности копии
        private static bool VerifyCopy(string filePath)
        {
            string checksumPath = ChecksumPathFor(filePath); // Получения пути файла

            if (!File.Exists(filePath) || !File.Exists(checksumPath)) // Проверка на существования файла
                return false;

            string expected = File.ReadAllText(checksumPath).Trim(); // Получить весь текст файла без двойных пробелов

            if (string.IsNullOrWhiteSpace(expected))
                return false;

            try
            {
                string actual = ComputeSha256(filePath); // Получения хеша файла
                return string.Equals(expected, actual, StringComparison.OrdinalIgnoreCase); // Про
            }
            catch
            {
                return false;
            }
        }

        // Получения пути файла с именем и разрешением checksum
        private static string ChecksumPathFor(string filePath)
        {
            string? dir = Path.GetDirectoryName(filePath); // Получение пути без файла
            string nameWithoutExt = Path.GetFileNameWithoutExtension(filePath); // Получения имя файла без пути и расширения
            string checksumName = nameWithoutExt + ".checksum";

            return string.IsNullOrEmpty(dir) ? checksumName : Path.Combine(dir, checksumName); // Возвращает путь файла с именем и разрешением checksum
        }

        // Вставка хеша
        private static void WriteChecksum(string filePath)
        {
            string hash = ComputeSha256(filePath);
            File.WriteAllText(ChecksumPathFor(filePath), hash);
        }

        // Получение хеша из бинарного в строкового значения
        private static string ComputeSha256(string filePath)
        {
            using var sha = SHA256.Create();
            using var stream = File.OpenRead(filePath);

            byte[] hash = sha.ComputeHash(stream);
            return Convert.ToHexString(hash);
        }
    }
}
