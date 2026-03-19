using System;
using System.Collections.Generic;
using System.Text;

namespace Laba_5
{
    public class FileManagerFacade
    {
        private IFileSystem _source;
        private IFileSystem _target;

        public FileManagerFacade(IFileSystem source, IFileSystem target)
        {
            _source = source;
            _target = target;
        }

        public void SyncFolder(string sourcePath, string targetPath)
        {
            Console.WriteLine($"\nЗапуск синхронизации из {sourcePath} в {targetPath}:");

            try
            {
                var items = _source.ListItems(sourcePath);
                foreach (var item in items)
                {
                    string itemName = item.Split(' ')[0];
                    string sourceItemPath = sourcePath + "/" + itemName;
                    string targetItemPath = targetPath + "/" + itemName;

                    if (item.Contains("папка"))
                    {
                        Console.WriteLine($"  Обработка папки: {sourceItemPath}");
                        SyncFolder(sourceItemPath, targetItemPath);
                    }
                    else
                    {
                        Console.WriteLine($"  Копирование файла: {sourceItemPath}");
                        byte[] data = _source.ReadFile(sourceItemPath);
                        _target.WriteFile(targetItemPath, data);
                    }
                }
                Console.WriteLine($"Синхронизация завершена!");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка при синхронизации: {ex.Message}");
            }
        }

        public void Backup(string sourcePath, string backupPath)
        {
            Console.WriteLine($"\nЗапуск резервного копирования из {sourcePath} в {backupPath}:");

            int fileCount = 0;
            try
            {
                var items = _source.ListItems(sourcePath);
                foreach (var item in items)
                {
                    string itemName = item.Split(' ')[0];
                    string sourceItemPath = sourcePath + "/" + itemName;
                    string backupItemPath = backupPath + "/" + itemName;

                    if (item.Contains("папка"))
                    {
                        Backup(sourceItemPath, backupItemPath);
                    }
                    else
                    {
                        try
                        {
                            Console.WriteLine($"  Копирование: {sourceItemPath}");
                            byte[] data = _source.ReadFile(sourceItemPath);
                            _target.WriteFile(backupItemPath, data);
                            fileCount++;
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine($"  Ошибка копирования {sourceItemPath}: {ex.Message}");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка при резервном копировании: {ex.Message}");
            }
        }
    }
}
