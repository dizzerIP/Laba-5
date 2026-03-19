using System;
using System.Collections.Generic;
using System.Text;

namespace Laba_5
{
    public abstract class FileSystemItem
    {
        public string Name { get; set; }

        public FileSystemItem(string name)
        {
            Name = name;
        }

        public abstract long GetSize();


        public virtual void Add(FileSystemItem item)
        {
            throw new NotSupportedException("Операция не поддерживается для данного элемента");
        }

        public virtual void Remove(FileSystemItem item)
        {
            throw new NotSupportedException("Операция не поддерживается для данного элемента");
        }

        public virtual FileSystemItem GetChild(int index)
        {
            throw new NotSupportedException("Операция не поддерживается для данного элемента");
        }
    }
}
