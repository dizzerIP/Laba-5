using System;
using System.Collections.Generic;
using System.Text;

namespace Laba_5
{
    public class CloudStorage
    {
        private Dictionary<string, List<string>> _contents = new Dictionary<string, List<string>>();
        private Dictionary<string, byte[]> _files = new Dictionary<string, byte[]>();

        public CloudStorage()
        {
            _contents["/"] = new List<string> { "Photos", "Documents", "readme.txt" };
            _contents["/Photos"] = new List<string> { "vacation.jpg", "family.png" };
            _contents["/Documents"] = new List<string> { "work.doc" };

            _files["/readme.txt"] = new byte[1024];
            _files["/Photos/vacation.jpg"] = new byte[5120];
            _files["/Photos/family.png"] = new byte[3072];
            _files["/Documents/work.doc"] = new byte[2048];
        }

        public string[] CloudListItems(string path)
        {
            Console.WriteLine($"  [CloudStorage] Запрос содержимого {path}");
            if (_contents.ContainsKey(path))
                return _contents[path].ToArray();
            return new string[0];
        }

        public byte[] CloudDownloadFile(string path)
        {
            Console.WriteLine($"  [CloudStorage] Скачивание файла {path}");
            if (_files.ContainsKey(path))
                return _files[path];
            return new byte[0];
        }

        public void CloudUploadFile(string path, byte[] data)
        {
            Console.WriteLine($"  [CloudStorage] Загрузка файла {path} (размер: {data.Length} байт)");
            _files[path] = data;

            string folder = path.Substring(0, path.LastIndexOf('/'));
            if (!_contents.ContainsKey(folder))
                _contents[folder] = new List<string>();

            string fileName = path.Substring(path.LastIndexOf('/') + 1);
            if (!_contents[folder].Contains(fileName))
                _contents[folder].Add(fileName);
        }

        public void CloudDeleteItem(string path)
        {
            Console.WriteLine($"  [CloudStorage] Удаление {path}");
            if (_files.ContainsKey(path))
                _files.Remove(path);

            string folder = path.Substring(0, path.LastIndexOf('/'));
            string fileName = path.Substring(path.LastIndexOf('/') + 1);
            if (_contents.ContainsKey(folder))
                _contents[folder].Remove(fileName);
        }
    }
}
