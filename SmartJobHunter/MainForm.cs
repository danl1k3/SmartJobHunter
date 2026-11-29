using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using SmartJobHunter.DataAccess;
using SmartJobHunter.Models;
using SmartJobHunter.Services;
using SmartJobHunter.Interop;

namespace SmartJobHunter
{
    public partial class MainForm : Form
    {
        private readonly SqliteHelper _sqliteHelper;
        private readonly LiteDbHelper _liteDbHelper;
        private readonly JobApiService _apiService;
        private readonly WorkspaceManager _workspaceManager;
        private readonly WordGenerator _wordGenerator;
        private readonly ExcelLogger _excelLogger;

        private List<JobOffer> _currentJobs = new List<JobOffer>();

        public MainForm()
        {
            InitializeComponent();

            _sqliteHelper = new SqliteHelper();
            _liteDbHelper = new LiteDbHelper();
            _apiService = new JobApiService();
            _workspaceManager = new WorkspaceManager();
            _wordGenerator = new WordGenerator();
            _excelLogger = new ExcelLogger();

            InitializeCustomLogic();
        }

        private void InitializeCustomLogic()
        {
            dgvJobs.AutoGenerateColumns = false;
            if (dgvJobs.Columns.Count == 0)
            {
                dgvJobs.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Назва вакансії", DataPropertyName = "Title", AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill });
                dgvJobs.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Компанія", DataPropertyName = "Company", Width = 150 });
                dgvJobs.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Локація", DataPropertyName = "Location", Width = 100 });
                dgvJobs.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Score (%)", DataPropertyName = "Score", Width = 80 });
            }

            this.Load += MainForm_Load;
            dgvJobs.CellFormatting += DgvJobs_CellFormatting;
            dgvJobs.SelectionChanged += DgvJobs_SelectionChanged;
            tabControlMain.SelectedIndexChanged += TabControlMain_SelectedIndexChanged;
        }

        private async void MainForm_Load(object sender, EventArgs e)
        {
            LoadUserProfile();
            LoadSkills();

            await SyncWithBrainAsync();
        }

        private async Task SyncWithBrainAsync()
        {
            var skills = _sqliteHelper.GetMySkills();
            if (skills != null && skills.Any())
            {
                try
                {
                    await _apiService.SyncProfileAsync(skills);
                }
                catch (Exception ex)
                {
                    statusLblApi.Text = "API: Помилка синхронізації";
                    System.Diagnostics.Debug.WriteLine($"Startup Sync Error: {ex.Message}");
                }
            }
        }

        private void LoadUserProfile()
        {
            var profile = _sqliteHelper.GetUserProfile();
            txtFullName.Text = profile.FullName;
            txtEmail.Text = profile.Email;
            txtPhone.Text = profile.Phone;
            txtGitHub.Text = profile.GitHubUrl;
            txtLinkedIn.Text = profile.LinkedInUrl;
        }

        private void LoadSkills()
        {
            var skills = _sqliteHelper.GetMySkills();
            dgvSkills.DataSource = skills;
        }

        private async void btnSearch_Click(object sender, EventArgs e)
        {
            try
            {
                btnSearch.Enabled = false;
                progressBar.Style = ProgressBarStyle.Marquee;
                statusLblApi.Text = "Бекенд: Пошук та аналіз нейромережею...";

                string keyword = txtKeywords.Text;
                string location = txtLocation.Text;

                _currentJobs = await _apiService.FetchJobsAsync(keyword, location);

                _liteDbHelper.SaveJobsToCache(_currentJobs);

                dgvJobs.DataSource = null;
                dgvJobs.DataSource = _currentJobs;

                statusLblApi.Text = $"Бекенд: Знайдено {_currentJobs.Count} результатів";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Помилка пошуку: {ex.Message}", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                statusLblApi.Text = "Бекенд: Помилка";
            }
            finally
            {
                btnSearch.Enabled = true;
                progressBar.Style = ProgressBarStyle.Blocks;
            }
        }

        private void DgvJobs_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvJobs.SelectedRows.Count > 0)
            {
                var selectedJob = (JobOffer)dgvJobs.SelectedRows[0].DataBoundItem;
                rtbJobDescription.Text = selectedJob.Description;
                lblMatchDetails.Text = $"Збіг: {selectedJob.Score:F1}%. Компанія: {selectedJob.Company}";
            }
        }

        private void DgvJobs_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (dgvJobs.Columns[e.ColumnIndex].HeaderText == "Score (%)" && e.Value != null)
            {
                if (double.TryParse(e.Value.ToString(), out double score))
                {
                    if (score >= 70) e.CellStyle.BackColor = Color.LightGreen;
                    else if (score >= 30) e.CellStyle.BackColor = Color.LightYellow;
                    else e.CellStyle.BackColor = Color.LightCoral;
                }
            }
        }

        private async void btnSaveProfile_Click(object sender, EventArgs e)
        {
            var profile = new UserProfile
            {
                FullName = txtFullName.Text,
                Email = txtEmail.Text,
                Phone = txtPhone.Text,
                GitHubUrl = txtGitHub.Text,
                LinkedInUrl = txtLinkedIn.Text
            };

            _sqliteHelper.SaveUserProfile(profile);

            try
            {
                var skills = _sqliteHelper.GetMySkills();
                await _apiService.SyncProfileAsync(skills);
                MessageBox.Show("Профіль збережено та синхронізовано з нейромережею.", "Успіх", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Дані збережено локально, але сталася помилка зв'язку з Python: {ex.Message}", "Увага", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private async void btnAddSkill_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNewSkill.Text) || cmbSkillLevel.SelectedIndex == -1)
            {
                MessageBox.Show("Введіть назву навички та рівень.", "Увага", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int weight = cmbSkillLevel.SelectedItem.ToString() == "Senior" ? 3 : (cmbSkillLevel.SelectedItem.ToString() == "Middle" ? 2 : 1);

            var newSkill = new Skill
            {
                Name = txtNewSkill.Text.Trim(),
                Level = cmbSkillLevel.SelectedItem.ToString(),
                Weight = weight
            };

            _sqliteHelper.AddSkill(newSkill);
            LoadSkills();

            txtNewSkill.Clear();
            cmbSkillLevel.SelectedIndex = -1;

            try
            {
                var skills = _sqliteHelper.GetMySkills();
                await _apiService.SyncProfileAsync(skills);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Sync error: {ex.Message}");
            }
        }

        private async void btnDeleteSkill_Click(object sender, EventArgs e)
        {
            if (dgvSkills.SelectedRows.Count > 0)
            {
                var selectedSkill = (Skill)dgvSkills.SelectedRows[0].DataBoundItem;
                _sqliteHelper.DeleteSkill(selectedSkill.Name);
                LoadSkills();

                try
                {
                    var skills = _sqliteHelper.GetMySkills();
                    await _apiService.SyncProfileAsync(skills);
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"Помилка синхронізації після видалення: {ex.Message}");
                }
            }
            else
            {
                MessageBox.Show("Оберіть навичку для видалення.", "Увага", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private async void btnGenerate_Click(object sender, EventArgs e)
        {
            if (dgvJobs.SelectedRows.Count == 0) return;

            var selectedJob = (JobOffer)dgvJobs.SelectedRows[0].DataBoundItem;
            var profile = _sqliteHelper.GetUserProfile();

            try
            {
                btnGenerate.Enabled = false;
                statusLblAction.Text = "Дія: Створення документів...";

                await Task.Run(() =>
                {
                    string targetFolder = _workspaceManager.CreateFolderForCompany(selectedJob.Company);
                    string templatePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "resume_template.docx");
                    string safeName = string.IsNullOrWhiteSpace(profile.FullName) ? "My" : profile.FullName.Replace(" ", "_");
                    string outputDoc = Path.Combine(targetFolder, $"Resume_{safeName}_{selectedJob.Company}.docx");


                    string formattedName = profile.FullName ?? "";
                    string[] nameParts = formattedName.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);

                    if (nameParts.Length > 1)
                    {
                        // \v - це символ "м'якого переносу" у Word (Shift+Enter)
                        formattedName = nameParts[0] + "\v" + string.Join(" ", nameParts.Skip(1));
                    }

                    var tags = new Dictionary<string, string>
                    {
                        { "FullName", formattedName },
                        { "Phone", profile.Phone ?? "" },
                        { "Email", profile.Email ?? "" },
                        { "GitHub", profile.GitHubUrl ?? "" },
                        { "LinkedIn", profile.LinkedInUrl ?? "" },
                        { "JobTitle", selectedJob.Title ?? "" },
                        { "Company", selectedJob.Company ?? "" }
                    };

                    if (File.Exists(templatePath))
                    {
                        _wordGenerator.CreateResume(templatePath, outputDoc, tags);
                    }

                    string myDocs = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
                    string excelLogPath = Path.Combine(myDocs, "Пошук_Роботи", "ApplicationsLog.xlsx");

                    int roundedScore = (int)Math.Round(selectedJob.Score);

                    _excelLogger.LogApplication(excelLogPath, selectedJob.Company, selectedJob.Title, roundedScore, selectedJob.Url);

                    _sqliteHelper.AddApplicationRecord(new ApplicationRecord
                    {
                        JobTitle = selectedJob.Title,
                        Company = selectedJob.Company,
                        MatchScore = roundedScore,
                        ApplicationDate = DateTime.Now,
                        FolderPath = targetFolder
                    });
                });

                statusLblAction.Text = "Дія: Готово";
                MessageBox.Show("Резюме згенеровано, журнал оновлено!", "Успіх", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Помилка: {ex.Message}");
            }
            finally
            {
                btnGenerate.Enabled = true;
            }
        }

        private void TabControlMain_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (tabControlMain.SelectedTab == tabPageStats)
            {
                UpdateStatistics();
            }
        }

        private void UpdateStatistics()
        {
            var logs = _sqliteHelper.GetApplicationLogs();
            dgvLog.DataSource = logs;
            lblTotalApps.Text = $"Всього відгуків: {logs.Count}";

            if (logs.Any())
            {
                double avgScore = logs.Average(l => l.MatchScore);
                lblAvgScore.Text = $"Середній Score: {avgScore:F1}%";
            }
            else
            {
                lblAvgScore.Text = "Середній Score: 0%";
            }
        }

        private void btnOpenFolder_Click(object sender, EventArgs e)
        {
            if (dgvLog.SelectedRows.Count > 0)
            {
                var log = (ApplicationRecord)dgvLog.SelectedRows[0].DataBoundItem;
                if (!string.IsNullOrEmpty(log.FolderPath))
                    _workspaceManager.OpenFolderInExplorer(log.FolderPath);
            }
        }

        private void btnDeleteLog_Click(object sender, EventArgs e)
        {
            if (dgvLog.SelectedRows.Count > 0)
            {
                var selectedLog = (ApplicationRecord)dgvLog.SelectedRows[0].DataBoundItem;

                var confirmResult = MessageBox.Show($"Ви дійсно хочете видалити запис про відгук у компанію {selectedLog.Company}?",
                                             "Підтвердження", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (confirmResult == DialogResult.Yes)
                {
                    _sqliteHelper.DeleteApplicationRecord(selectedLog.Id);
                    UpdateStatistics();
                }
            }
            else
            {
                MessageBox.Show("Оберіть запис із журналу для видалення.", "Увага", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}