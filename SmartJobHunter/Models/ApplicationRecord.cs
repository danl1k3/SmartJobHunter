using System;

namespace SmartJobHunter.Models
{
    /// <summary>
    /// Модель для логування історії відгуків.
    /// Відповідає таблиці Applications_Log в SQLite.
    /// </summary>
    public class ApplicationRecord
    {
        public int Id { get; set; }
        public string JobTitle { get; set; }
        public string Company { get; set; }
        public int MatchScore { get; set; }
        public DateTime ApplicationDate { get; set; }
        public string FolderPath { get; set; }
    }
}