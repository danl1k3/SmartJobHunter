using System;
using System.IO;

namespace SmartJobHunter.Interop
{
    /// <summary>
    /// Клас для керування робочим простором ОС: створення папок та їх відкриття (Етап 5.3).
    /// </summary>
    public class WorkspaceManager
    {
        private readonly string _baseDirectory;

        public WorkspaceManager()
        {
            // Створення базової папки в "Документах" користувача
            string myDocuments = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
            _baseDirectory = Path.Combine(myDocuments, "Пошук_Роботи");

            if (!Directory.Exists(_baseDirectory))
            {
                Directory.CreateDirectory(_baseDirectory);
            }
        }

        /// <summary>
        /// Створює ієрархію папок для конкретної компанії та повертає шлях.
        /// </summary>
        public string CreateFolderForCompany(string companyName)
        {
            string safeCompanyName = MakeValidFileName(companyName);
            string targetFolder = Path.Combine(_baseDirectory, safeCompanyName);

            if (!Directory.Exists(targetFolder))
            {
                Directory.CreateDirectory(targetFolder);
            }

            return targetFolder;
        }

        /// <summary>
        /// Відкриває вказану папку у Провіднику Windows (Explorer).
        /// Використовує COM-об'єкт Shell.Application згідно з вимогами.
        /// </summary>
        public void OpenFolderInExplorer(string folderPath)
        {
            if (Directory.Exists(folderPath))
            {
                // Використання Shell32 COM
                Type shellAppType = Type.GetTypeFromProgID("Shell.Application");
                dynamic shell = Activator.CreateInstance(shellAppType);
                shell.Open(folderPath);
            }
        }

        private string MakeValidFileName(string name)
        {
            if (string.IsNullOrWhiteSpace(name)) return "Невідома_Компанія";

            string invalidChars = new string(Path.GetInvalidFileNameChars()) + new string(Path.GetInvalidPathChars());
            foreach (char c in invalidChars)
            {
                name = name.Replace(c.ToString(), "_");
            }
            return name;
        }
    }
}