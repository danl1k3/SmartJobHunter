using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.IO;
using SmartJobHunter.Models;

namespace SmartJobHunter.DataAccess
{
    public class SqliteHelper
    {
        private readonly string _dbPath;
        private readonly string _connectionString;

        public SqliteHelper()
        {
            _dbPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "smartjob.db");
            _connectionString = $"Data Source={_dbPath};Version=3;";
            InitializeDatabase();
        }

        private void InitializeDatabase()
        {
            if (!File.Exists(_dbPath))
            {
                SQLiteConnection.CreateFile(_dbPath);
            }

            using (var connection = new SQLiteConnection(_connectionString))
            {
                connection.Open();

                string createProfileTable = @"CREATE TABLE IF NOT EXISTS UserProfile (
                                                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                                                FullName TEXT,
                                                Email TEXT,
                                                Phone TEXT,
                                                GitHubUrl TEXT,
                                                LinkedInUrl TEXT
                                            )";
                using (var cmd = new SQLiteCommand(createProfileTable, connection)) cmd.ExecuteNonQuery();

                string createSkillsTable = @"CREATE TABLE IF NOT EXISTS Skills (
                                                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                                                Name TEXT,
                                                Level TEXT,
                                                Weight INTEGER
                                            )";
                using (var cmd = new SQLiteCommand(createSkillsTable, connection)) cmd.ExecuteNonQuery();

                string createLogTable = @"CREATE TABLE IF NOT EXISTS ApplicationLog (
                                            Id INTEGER PRIMARY KEY AUTOINCREMENT,
                                            JobTitle TEXT,
                                            Company TEXT,
                                            MatchScore INTEGER,
                                            ApplicationDate DATETIME,
                                            FolderPath TEXT
                                        )";
                using (var cmd = new SQLiteCommand(createLogTable, connection)) cmd.ExecuteNonQuery();
            }
        }

        public UserProfile GetUserProfile()
        {
            var profile = new UserProfile();
            using (var connection = new SQLiteConnection(_connectionString))
            {
                connection.Open();
                string query = "SELECT * FROM UserProfile LIMIT 1";
                using (var command = new SQLiteCommand(query, connection))
                using (var reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        profile.FullName = reader["FullName"].ToString();
                        profile.Email = reader["Email"].ToString();
                        profile.Phone = reader["Phone"].ToString();
                        profile.GitHubUrl = reader["GitHubUrl"].ToString();
                        profile.LinkedInUrl = reader["LinkedInUrl"].ToString();
                    }
                }
            }
            return profile;
        }

        public void SaveUserProfile(UserProfile profile)
        {
            using (var connection = new SQLiteConnection(_connectionString))
            {
                connection.Open();
                string checkQuery = "SELECT COUNT(*) FROM UserProfile";
                long count;
                using (var checkCmd = new SQLiteCommand(checkQuery, connection))
                {
                    count = (long)checkCmd.ExecuteScalar();
                }

                string query = count == 0
                    ? "INSERT INTO UserProfile (FullName, Email, Phone, GitHubUrl, LinkedInUrl) VALUES (@FullName, @Email, @Phone, @GitHubUrl, @LinkedInUrl)"
                    : "UPDATE UserProfile SET FullName = @FullName, Email = @Email, Phone = @Phone, GitHubUrl = @GitHubUrl, LinkedInUrl = @LinkedInUrl";

                using (var command = new SQLiteCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@FullName", profile.FullName);
                    command.Parameters.AddWithValue("@Email", profile.Email);
                    command.Parameters.AddWithValue("@Phone", profile.Phone);
                    command.Parameters.AddWithValue("@GitHubUrl", profile.GitHubUrl);
                    command.Parameters.AddWithValue("@LinkedInUrl", profile.LinkedInUrl);
                    command.ExecuteNonQuery();
                }
            }
        }

        public List<Skill> GetMySkills()
        {
            var skills = new List<Skill>();
            using (var connection = new SQLiteConnection(_connectionString))
            {
                connection.Open();
                string query = "SELECT * FROM Skills";
                using (var command = new SQLiteCommand(query, connection))
                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        skills.Add(new Skill
                        {
                            Id = Convert.ToInt32(reader["Id"]),
                            Name = reader["Name"].ToString(),
                            Level = reader["Level"].ToString(),
                            Weight = Convert.ToInt32(reader["Weight"])
                        });
                    }
                }
            }
            return skills;
        }

        public void AddSkill(Skill skill)
        {
            using (var connection = new SQLiteConnection(_connectionString))
            {
                connection.Open();
                string query = "INSERT INTO Skills (Name, Level, Weight) VALUES (@Name, @Level, @Weight)";
                using (var command = new SQLiteCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Name", skill.Name);
                    command.Parameters.AddWithValue("@Level", skill.Level);
                    command.Parameters.AddWithValue("@Weight", skill.Weight);
                    command.ExecuteNonQuery();
                }
            }
        }

        // НОВИЙ МЕТОД: Видалення навички
        public void DeleteSkill(string skillName)
        {
            using (var connection = new SQLiteConnection(_connectionString))
            {
                connection.Open();
                string query = "DELETE FROM Skills WHERE Name = @Name";
                using (var command = new SQLiteCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Name", skillName);
                    command.ExecuteNonQuery();
                }
            }
        }

        public void AddApplicationRecord(ApplicationRecord record)
        {
            using (var connection = new SQLiteConnection(_connectionString))
            {
                connection.Open();
                string query = "INSERT INTO ApplicationLog (JobTitle, Company, MatchScore, ApplicationDate, FolderPath) VALUES (@JobTitle, @Company, @MatchScore, @ApplicationDate, @FolderPath)";
                using (var command = new SQLiteCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@JobTitle", record.JobTitle);
                    command.Parameters.AddWithValue("@Company", record.Company);
                    command.Parameters.AddWithValue("@MatchScore", record.MatchScore);
                    command.Parameters.AddWithValue("@ApplicationDate", record.ApplicationDate);
                    command.Parameters.AddWithValue("@FolderPath", record.FolderPath);
                    command.ExecuteNonQuery();
                }
            }
        }

        public List<ApplicationRecord> GetApplicationLogs()
        {
            var logs = new List<ApplicationRecord>();
            using (var connection = new SQLiteConnection(_connectionString))
            {
                connection.Open();
                string query = "SELECT * FROM ApplicationLog ORDER BY ApplicationDate DESC";
                using (var command = new SQLiteCommand(query, connection))
                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        logs.Add(new ApplicationRecord
                        {
                            Id = Convert.ToInt32(reader["Id"]),
                            JobTitle = reader["JobTitle"].ToString(),
                            Company = reader["Company"].ToString(),
                            MatchScore = Convert.ToInt32(reader["MatchScore"]),
                            ApplicationDate = Convert.ToDateTime(reader["ApplicationDate"]),
                            FolderPath = reader["FolderPath"].ToString()
                        });
                    }
                }
            }
            return logs;
        }

        // НОВИЙ МЕТОД: Видалення запису з журналу
        public void DeleteApplicationRecord(int id)
        {
            using (var connection = new SQLiteConnection(_connectionString))
            {
                connection.Open();
                string query = "DELETE FROM ApplicationLog WHERE Id = @Id";
                using (var command = new SQLiteCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Id", id);
                    command.ExecuteNonQuery();
                }
            }
        }
    }
}