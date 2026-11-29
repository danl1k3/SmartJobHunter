using System;
using System.Collections.Generic;
using LiteDB;
using SmartJobHunter.Models;

namespace SmartJobHunter.DataAccess
{
    /// <summary>
    /// Клас для роботи з NoSQL базою даних LiteDB (Етап 2).
    /// Використовується для кешування "сирих" вакансій, отриманих через API.
    /// </summary>
    public class LiteDbHelper
    {
        private const string DbPath = "cache.db";
        private const string CollectionName = "Jobs_Cache";

        public void SaveJobsToCache(IEnumerable<JobOffer> jobs)
        {
            using (var db = new LiteDatabase(DbPath))
            {
                var collection = db.GetCollection<JobOffer>(CollectionName);

                // Очищаємо старий кеш 
                collection.DeleteAll();

                // Вставляємо нові вакансії
                collection.InsertBulk(jobs);

                // Створюємо індекс за компанією
                collection.EnsureIndex(x => x.Company);
            }
        }

        public List<JobOffer> GetCachedJobs()
        {
            using (var db = new LiteDatabase(DbPath))
            {
                var collection = db.GetCollection<JobOffer>(CollectionName);
                return new List<JobOffer>(collection.FindAll());
            }
        }
    }
}