using System;
using System.Collections.Generic;
using System.Text;

namespace Laba_5
{
    public class CloudStorageAdapter : IFileSystem
    {
        private CloudStorage _cloudStorage;

        public CloudStorageAdapter(CloudStorage cloudStorage)
        {
            _cloudStorage = cloudStorage;
        }

        public List<string> ListItems(string path)
        {
            var items = _cloudStorage.CloudListItems(path);
            var result = new List<string>();
            foreach (var item in items)
            {
                bool isFile = _cloudStorage.CloudDownloadFile(path + "/" + item).Length > 0;
                result.Add($"{item} ({(isFile ? "файл" : "папка")})");
            }
            return result;
        }

        public byte[] ReadFile(string path)
        {
            return _cloudStorage.CloudDownloadFile(path);
        }

        public void WriteFile(string path, byte[] data)
        {
            _cloudStorage.CloudUploadFile(path, data);
        }

        public void DeleteItem(string path)
        {
            _cloudStorage.CloudDeleteItem(path);
        }
    }
}
