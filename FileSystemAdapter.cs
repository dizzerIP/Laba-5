using System;
using System.Collections.Generic;
using System.Text;

namespace Laba_5
{
    public class FileSystemAdapter : IFileSystem
    {
        private FileSystemItem _root;

        public FileSystemAdapter(FileSystemItem root)
        {
            _root = root;
        }
        private FileSystemItem FindItem(string path)
        {
            if (path == "/" || path == "\\")
                return _root;

            string[] parts = path.TrimStart('/').Split('/');
            FileSystemItem current = _root;

            for (int i = 0; i < parts.Length; i++)
            {
                if (string.IsNullOrEmpty(parts[i]))
                    continue;

                if (current is Folder folder)
                {
                    bool found = false;
                    for (int j = 0; j < 100; j++)
                    {
                        var child = folder.GetChild(j);
                        if (child == null) break;
                        if (child.Name == parts[i])
                        {
                            current = child;
                            found = true;
                            break;
                        }
                    }
                    if (!found)
                        throw new Exception($"Элемент '{parts[i]}' не найден");
                }
                else
                {
                    throw new Exception($"'{current.Name}' не является папкой");
                }
            }
            return current;
        }

        public List<string> ListItems(string path)
        {
            var item = FindItem(path);
            if (item is Folder folder)
            {
                var result = new List<string>();
                for (int i = 0; i < 100; i++)
                {
                    var child = folder.GetChild(i);
                    if (child == null) break;
                    result.Add($"{child.Name} ({(child is Folder ? "папка" : "файл")})");
                }
                return result;
            }
            else
            {
                return new List<string> { item.Name };
            }
        }

        public byte[] ReadFile(string path)
        {
            var item = FindItem(path);
            if (item is File file)
            {
                Console.WriteLine($"  Чтение файла {path} (размер: {file.GetSize()} байт)");
                return new byte[file.GetSize()];
            }
            throw new Exception($"'{path}' не является файлом");
        }

        public void WriteFile(string path, byte[] data)
        {
            Console.WriteLine($"  Запись файла {path} (размер: {data.Length} байт)");
        }

        public void DeleteItem(string path)
        {
            Console.WriteLine($"  Удаление элемента {path}");
        }
    }
}
