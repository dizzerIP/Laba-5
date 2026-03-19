using System;
using System.Collections.Generic;
using System.Text;

namespace Laba_5
{
    public class File : FileSystemItem
    {
        private long _size;

        public File(string name, long size) : base(name)
        {
            _size = size;
        }

        public override long GetSize()
        {
            return _size;
        }

        public override string ToString()
        {
            return $"Файл: {Name} (размер: {_size} байт)";
        }
    }
}
