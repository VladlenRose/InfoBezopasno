using System;
using System.IO;

public class Program
{
    public static void Main(string[] args)
    {
        // Запрашиваем путь к каталогу от пользователя
        Console.WriteLine("Please enter the path to the directory:");
        string directoryPath = Console.ReadLine();

        // Проверяем, был ли введен путь
        if (string.IsNullOrWhiteSpace(directoryPath))
        {
            Console.WriteLine("No directory selected.");
            return;
        }

        // Проверяем, существует ли указанный каталог
        if (Directory.Exists(directoryPath))
        {
            string hashFilePath = Path.Combine(directoryPath, DiskRevizorMethods.hashFileName); // Получаем путь к файлу с хэшами

            if (File.Exists(hashFilePath))
            {
                // Если файл с хэш-суммами уже существует, проверяем целостность
                Console.WriteLine("Checking integrity...");
                bool changesFound = DiskRevizorMethods.CheckIntegrity(directoryPath, hashFilePath);

                if (changesFound)
                {
                    // Автоматически обновляем хэш-файл при обнаружении изменений
                    Console.WriteLine("Updating hash file...");
                    DiskRevizorMethods.GenerateHashes(directoryPath, hashFilePath);
                    Console.WriteLine("Hash file updated successfully.");
                }
                else
                {
                    Console.WriteLine("No changes detected. Hash file is up to date.");
                }
            }
            else
            {
                // Если файла с хэш-суммами нет, создаем новый
                Console.WriteLine("Creating hash file...");
                DiskRevizorMethods.GenerateHashes(directoryPath, hashFilePath);
                Console.WriteLine("Hash file created successfully.");
            }
        }
        else
        {
            Console.WriteLine("The directory specified could not be found.");
        }

        // Ожидаем нажатие клавиши, чтобы консоль не закрывалась сразу
        Console.WriteLine("Press any key to exit...");
        Console.ReadLine();
    }
}