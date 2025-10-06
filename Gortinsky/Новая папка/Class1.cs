using System;
using System.Collections.Generic;
using System.IO;
using System.Security.Cryptography;
using Newtonsoft.Json;

public static class DiskRevizorMethods
{
    public static string hashFileName = "hashes.json";  // Имя файла, в котором хранятся хэш-суммы

    // Метод для подсчета хэш-суммы файла
    public static int ComputeFileHash(string filePath)
    {
        int hash = 0;
        byte[] buffer = new byte[2]; // Чтение 16-битных блоков
        using (FileStream fs = new FileStream(filePath, FileMode.Open, FileAccess.Read))
        {
            int bytesRead;
            while ((bytesRead = fs.Read(buffer, 0, buffer.Length)) > 0)
            {
                if (bytesRead < 2) // Дополняем недостающие биты нулями
                    buffer[bytesRead] = 0;
                hash ^= BitConverter.ToUInt16(buffer, 0); // Применяем XOR
            }
        }
        return hash;
    }

    // Метод для создания файла с хэш-суммами
    public static void GenerateHashes(string directoryPath, string hashFilePath)
    {
        var fileHashes = new Dictionary<string, int>();

        foreach (var file in Directory.GetFiles(directoryPath, "*", SearchOption.AllDirectories))
        {
            int hash = ComputeFileHash(file);
            fileHashes[file] = hash;
        }

        // Сохраняем хэши в файл JSON
        File.WriteAllText(hashFilePath, JsonConvert.SerializeObject(fileHashes, Formatting.Indented));
        Console.WriteLine("Hash file created.");
    }

    // Метод для проверки целостности файлов
    public static bool CheckIntegrity(string directoryPath, string hashFilePath)
    {
        var savedHashes = JsonConvert.DeserializeObject<Dictionary<string, int>>(File.ReadAllText(hashFilePath));
        var currentHashes = new Dictionary<string, int>();

        bool changesDetected = false;

        // Получаем текущие хэш-суммы файлов (ИСКЛЮЧАЯ хэш-файл)
        foreach (var file in Directory.GetFiles(directoryPath, "*", SearchOption.AllDirectories))
        {
            if (file == hashFilePath)
                continue;

            int hash = ComputeFileHash(file);
            currentHashes[file] = hash;
        }

        // Проверяем целостность
        foreach (var file in savedHashes)
        {
            if (!currentHashes.ContainsKey(file.Key))
            {
                Console.WriteLine($"File deleted: {file.Key}");
                changesDetected = true;
            }
            else if (file.Value != currentHashes[file.Key])
            {
                Console.WriteLine($"File modified: {file.Key}");
                changesDetected = true;
            }
            currentHashes.Remove(file.Key);
        }

        // Проверяем новые файлы
        foreach (var newFile in currentHashes)
        {
            Console.WriteLine($"New file added: {newFile.Key}");
            changesDetected = true;
        }

        if (!changesDetected)
        {
            Console.WriteLine("No changes detected. All files are intact.");
        }

        return changesDetected;
    }

}