using System;

namespace Laba_5
{
    class Program
    {
        static void Main(string[] args)
        {

            var documents = new Folder("Documents");

            var resume = new File("resume.pdf", 512 * 1024);
            var coverLetter = new File("cover_letter.docx", 128 * 1024);

            documents.Add(resume);
            documents.Add(coverLetter);

            var projects = new Folder("Projects");
            var project1 = new File("project1.cs", 256 * 1024);
            var project2 = new File("project2.cs", 384 * 1024);

            projects.Add(project1);
            projects.Add(project2);

            var bin = new Folder("Bin");
            var output = new File("output.exe", 2 * 1024 * 1024);
            var config = new File("config.ini", 4 * 1024);

            bin.Add(output);
            bin.Add(config);

            projects.Add(bin);
            documents.Add(projects);

            Console.WriteLine("Создаём иерархию файлов и папок:\n");
            documents.Display();
            Console.WriteLine($"\nРазмер папки Documents: {documents.GetSize() / 1024} КБ\n");

            Console.WriteLine("Работа с локальной файловой системой через адаптер");
            IFileSystem localFS = new FileSystemAdapter(documents);

            var items = localFS.ListItems("/");
            Console.WriteLine("Содержимое папки /Documents:");
            foreach (var item in items)
            {
                Console.WriteLine($"  {item}");
            }

            Console.WriteLine("\nЧтение файла /Documents/resume.pdf:");
            localFS.ReadFile("/Documents/resume.pdf");

            Console.WriteLine("\nЗапись файла /Documents/notes.txt:");
            localFS.WriteFile("/Documents/notes.txt", new byte[1024]);

            Console.WriteLine("\nУдаление файла /Documents/notes.txt:");
            localFS.DeleteItem("/Documents/notes.txt");

            Console.WriteLine("\nРабота с облачным хранилищем через адаптер");
            var cloudStorage = new CloudStorage();
            IFileSystem cloudFS = new CloudStorageAdapter(cloudStorage);

            var cloudItems = cloudFS.ListItems("/");
            Console.WriteLine("Содержимое папки /CloudRoot:");
            foreach (var item in cloudItems)
            {
                Console.WriteLine($"  {item}");
            }

            Console.WriteLine("\nЧтение файла /CloudRoot/readme.txt:");
            cloudFS.ReadFile("/readme.txt");

            var facade = new FileManagerFacade(localFS, cloudFS);

            Console.WriteLine("Синхронизация папок через фасад");
            facade.SyncFolder("/", "/CloudRoot");

            Console.WriteLine("\nРезервное копирование через фасад");
            facade.Backup("/CloudRoot", "/Backup");
        }
    }
}