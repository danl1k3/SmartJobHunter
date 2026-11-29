using System;

namespace SmartJobHunter.Models
{
    /// <summary>
    /// Модель, яка описує навичку користувача.
    /// Зберігається в таблиці Skills (Етап 2.1).
    /// </summary>
    public class Skill
    {
        public int Id { get; set; }
        public string Name { get; set; }

        // Рівень навички (Junior, Middle, Senior) або її "вага"
        public string Level { get; set; }

        // Вага для алгоритму (наприклад 1 - 10)
        public int Weight { get; set; }
    }
}