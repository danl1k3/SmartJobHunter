using System;

namespace SmartJobHunter.Models
{
    /// <summary>
    /// Модель для зберігання персональних даних користувача.
    /// Відповідає таблиці User_Profile в SQLite.
    /// </summary>
    public class UserProfile
    {
        public int Id { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public string GitHubUrl { get; set; }
        public string LinkedInUrl { get; set; }
    }
}