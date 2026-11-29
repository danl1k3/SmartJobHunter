namespace SmartJobHunter
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.tabControlMain = new System.Windows.Forms.TabControl();
            this.tabPageSearch = new System.Windows.Forms.TabPage();
            this.dgvJobs = new System.Windows.Forms.DataGridView();
            this.pnlSearchAction = new System.Windows.Forms.Panel();
            this.btnGenerate = new System.Windows.Forms.Button();
            this.lblMatchDetails = new System.Windows.Forms.Label();
            this.rtbJobDescription = new System.Windows.Forms.RichTextBox();
            this.pnlSearchTop = new System.Windows.Forms.Panel();
            this.progressBar = new System.Windows.Forms.ProgressBar();
            this.btnSearch = new System.Windows.Forms.Button();
            this.txtLocation = new System.Windows.Forms.TextBox();
            this.lblLocation = new System.Windows.Forms.Label();
            this.txtKeywords = new System.Windows.Forms.TextBox();
            this.lblKeywords = new System.Windows.Forms.Label();
            this.tabPageProfile = new System.Windows.Forms.TabPage();
            this.gbSkills = new System.Windows.Forms.GroupBox();
            this.btnDeleteSkill = new System.Windows.Forms.Button();
            this.btnAddSkill = new System.Windows.Forms.Button();
            this.cmbSkillLevel = new System.Windows.Forms.ComboBox();
            this.txtNewSkill = new System.Windows.Forms.TextBox();
            this.dgvSkills = new System.Windows.Forms.DataGridView();
            this.gbPersonalInfo = new System.Windows.Forms.GroupBox();
            this.btnSaveProfile = new System.Windows.Forms.Button();
            this.txtLinkedIn = new System.Windows.Forms.TextBox();
            this.lblLinkedIn = new System.Windows.Forms.Label();
            this.txtGitHub = new System.Windows.Forms.TextBox();
            this.lblGitHub = new System.Windows.Forms.Label();
            this.txtPhone = new System.Windows.Forms.TextBox();
            this.lblPhone = new System.Windows.Forms.Label();
            this.txtEmail = new System.Windows.Forms.TextBox();
            this.lblEmail = new System.Windows.Forms.Label();
            this.txtFullName = new System.Windows.Forms.TextBox();
            this.lblFullName = new System.Windows.Forms.Label();
            this.tabPageStats = new System.Windows.Forms.TabPage();
            this.btnDeleteLog = new System.Windows.Forms.Button();
            this.btnOpenFolder = new System.Windows.Forms.Button();
            this.dgvLog = new System.Windows.Forms.DataGridView();
            this.gbStats = new System.Windows.Forms.GroupBox();
            this.lblTopTech = new System.Windows.Forms.Label();
            this.lblAvgScore = new System.Windows.Forms.Label();
            this.lblTotalApps = new System.Windows.Forms.Label();
            this.statusStrip = new System.Windows.Forms.StatusStrip();
            this.statusLblDb = new System.Windows.Forms.ToolStripStatusLabel();
            this.statusLblApi = new System.Windows.Forms.ToolStripStatusLabel();
            this.statusLblAction = new System.Windows.Forms.ToolStripStatusLabel();

            this.tabControlMain.SuspendLayout();
            this.tabPageSearch.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvJobs)).BeginInit();
            this.pnlSearchAction.SuspendLayout();
            this.pnlSearchTop.SuspendLayout();
            this.tabPageProfile.SuspendLayout();
            this.gbSkills.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSkills)).BeginInit();
            this.gbPersonalInfo.SuspendLayout();
            this.tabPageStats.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLog)).BeginInit();
            this.gbStats.SuspendLayout();
            this.statusStrip.SuspendLayout();
            this.SuspendLayout();

            // tabControlMain
            this.tabControlMain.Controls.Add(this.tabPageSearch);
            this.tabControlMain.Controls.Add(this.tabPageProfile);
            this.tabControlMain.Controls.Add(this.tabPageStats);
            this.tabControlMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControlMain.Location = new System.Drawing.Point(0, 0);
            this.tabControlMain.Name = "tabControlMain";
            this.tabControlMain.SelectedIndex = 0;
            this.tabControlMain.Size = new System.Drawing.Size(884, 539);
            this.tabControlMain.TabIndex = 0;

            // tabPageSearch
            this.tabPageSearch.Controls.Add(this.dgvJobs);
            this.tabPageSearch.Controls.Add(this.pnlSearchAction);
            this.tabPageSearch.Controls.Add(this.pnlSearchTop);
            this.tabPageSearch.Location = new System.Drawing.Point(4, 24);
            this.tabPageSearch.Name = "tabPageSearch";
            this.tabPageSearch.Padding = new System.Windows.Forms.Padding(3);
            this.tabPageSearch.Size = new System.Drawing.Size(876, 511);
            this.tabPageSearch.TabIndex = 0;
            this.tabPageSearch.Text = "Пошук та аналіз";
            this.tabPageSearch.UseVisualStyleBackColor = true;

            // dgvJobs
            this.dgvJobs.AllowUserToAddRows = false;
            this.dgvJobs.AllowUserToDeleteRows = false;
            this.dgvJobs.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvJobs.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvJobs.Location = new System.Drawing.Point(3, 63);
            this.dgvJobs.Name = "dgvJobs";
            this.dgvJobs.ReadOnly = true;
            this.dgvJobs.RowTemplate.Height = 25;
            this.dgvJobs.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvJobs.Size = new System.Drawing.Size(870, 315);
            this.dgvJobs.TabIndex = 2;

            // pnlSearchAction
            this.pnlSearchAction.Controls.Add(this.btnGenerate);
            this.pnlSearchAction.Controls.Add(this.lblMatchDetails);
            this.pnlSearchAction.Controls.Add(this.rtbJobDescription);
            this.pnlSearchAction.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlSearchAction.Location = new System.Drawing.Point(3, 378);
            this.pnlSearchAction.Name = "pnlSearchAction";
            this.pnlSearchAction.Size = new System.Drawing.Size(870, 130);
            this.pnlSearchAction.TabIndex = 1;

            // btnGenerate
            this.btnGenerate.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnGenerate.Location = new System.Drawing.Point(673, 85);
            this.btnGenerate.Name = "btnGenerate";
            this.btnGenerate.Size = new System.Drawing.Size(180, 35);
            this.btnGenerate.TabIndex = 2;
            this.btnGenerate.Text = "Згенерувати відгук";
            this.btnGenerate.UseVisualStyleBackColor = true;
            this.btnGenerate.Click += new System.EventHandler(this.btnGenerate_Click);

            // lblMatchDetails
            this.lblMatchDetails.AutoSize = true;
            this.lblMatchDetails.Location = new System.Drawing.Point(544, 15);
            this.lblMatchDetails.Name = "lblMatchDetails";
            this.lblMatchDetails.Size = new System.Drawing.Size(211, 15);
            this.lblMatchDetails.TabIndex = 1;
            this.lblMatchDetails.Text = "Збіг: 0%. Оберіть вакансію для деталей.";

            // rtbJobDescription
            this.rtbJobDescription.Dock = System.Windows.Forms.DockStyle.Left;
            this.rtbJobDescription.Location = new System.Drawing.Point(0, 0);
            this.rtbJobDescription.Name = "rtbJobDescription";
            this.rtbJobDescription.ReadOnly = true;
            this.rtbJobDescription.Size = new System.Drawing.Size(527, 130);
            this.rtbJobDescription.TabIndex = 0;
            this.rtbJobDescription.Text = "Короткий опис вибраної вакансії з\'явиться тут...";

            // pnlSearchTop
            this.pnlSearchTop.Controls.Add(this.progressBar);
            this.pnlSearchTop.Controls.Add(this.btnSearch);
            this.pnlSearchTop.Controls.Add(this.txtLocation);
            this.pnlSearchTop.Controls.Add(this.lblLocation);
            this.pnlSearchTop.Controls.Add(this.txtKeywords);
            this.pnlSearchTop.Controls.Add(this.lblKeywords);
            this.pnlSearchTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlSearchTop.Location = new System.Drawing.Point(3, 3);
            this.pnlSearchTop.Name = "pnlSearchTop";
            this.pnlSearchTop.Size = new System.Drawing.Size(870, 60);
            this.pnlSearchTop.TabIndex = 0;

            // progressBar
            this.progressBar.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.progressBar.Location = new System.Drawing.Point(15, 41);
            this.progressBar.Name = "progressBar";
            this.progressBar.Size = new System.Drawing.Size(838, 10);
            this.progressBar.TabIndex = 5;

            // btnSearch
            this.btnSearch.Location = new System.Drawing.Point(636, 11);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(120, 25);
            this.btnSearch.TabIndex = 4;
            this.btnSearch.Text = "Знайти вакансії";
            this.btnSearch.UseVisualStyleBackColor = true;
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);

            // txtLocation
            this.txtLocation.Location = new System.Drawing.Point(408, 12);
            this.txtLocation.Name = "txtLocation";
            this.txtLocation.Size = new System.Drawing.Size(200, 23);
            this.txtLocation.TabIndex = 3;

            // lblLocation
            this.lblLocation.AutoSize = true;
            this.lblLocation.Location = new System.Drawing.Point(346, 15);
            this.lblLocation.Name = "lblLocation";
            this.lblLocation.Size = new System.Drawing.Size(56, 15);
            this.lblLocation.TabIndex = 2;
            this.lblLocation.Text = "Локація:";

            // txtKeywords
            this.txtKeywords.Location = new System.Drawing.Point(111, 12);
            this.txtKeywords.Name = "txtKeywords";
            this.txtKeywords.Size = new System.Drawing.Size(200, 23);
            this.txtKeywords.TabIndex = 1;

            // lblKeywords
            this.lblKeywords.AutoSize = true;
            this.lblKeywords.Location = new System.Drawing.Point(15, 15);
            this.lblKeywords.Name = "lblKeywords";
            this.lblKeywords.Size = new System.Drawing.Size(90, 15);
            this.lblKeywords.TabIndex = 0;
            this.lblKeywords.Text = "Ключові слова:";

            // tabPageProfile
            this.tabPageProfile.Controls.Add(this.gbSkills);
            this.tabPageProfile.Controls.Add(this.gbPersonalInfo);
            this.tabPageProfile.Location = new System.Drawing.Point(4, 24);
            this.tabPageProfile.Name = "tabPageProfile";
            this.tabPageProfile.Padding = new System.Windows.Forms.Padding(3);
            this.tabPageProfile.Size = new System.Drawing.Size(876, 511);
            this.tabPageProfile.TabIndex = 1;
            this.tabPageProfile.Text = "Мій профіль";
            this.tabPageProfile.UseVisualStyleBackColor = true;

            // gbSkills
            this.gbSkills.Controls.Add(this.btnDeleteSkill);
            this.gbSkills.Controls.Add(this.btnAddSkill);
            this.gbSkills.Controls.Add(this.cmbSkillLevel);
            this.gbSkills.Controls.Add(this.txtNewSkill);
            this.gbSkills.Controls.Add(this.dgvSkills);
            this.gbSkills.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gbSkills.Location = new System.Drawing.Point(383, 3);
            this.gbSkills.Name = "gbSkills";
            this.gbSkills.Size = new System.Drawing.Size(490, 505);
            this.gbSkills.TabIndex = 1;
            this.gbSkills.TabStop = false;
            this.gbSkills.Text = "Матриця навичок";

            // btnDeleteSkill
            this.btnDeleteSkill.Location = new System.Drawing.Point(344, 56);
            this.btnDeleteSkill.Name = "btnDeleteSkill";
            this.btnDeleteSkill.Size = new System.Drawing.Size(120, 25);
            this.btnDeleteSkill.TabIndex = 4;
            this.btnDeleteSkill.Text = "Видалити навичку";
            this.btnDeleteSkill.UseVisualStyleBackColor = true;
            this.btnDeleteSkill.Click += new System.EventHandler(this.btnDeleteSkill_Click);

            // btnAddSkill
            this.btnAddSkill.Location = new System.Drawing.Point(344, 25);
            this.btnAddSkill.Name = "btnAddSkill";
            this.btnAddSkill.Size = new System.Drawing.Size(120, 25);
            this.btnAddSkill.TabIndex = 3;
            this.btnAddSkill.Text = "Додати навичку";
            this.btnAddSkill.UseVisualStyleBackColor = true;
            this.btnAddSkill.Click += new System.EventHandler(this.btnAddSkill_Click);

            // cmbSkillLevel
            this.cmbSkillLevel.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbSkillLevel.FormattingEnabled = true;
            this.cmbSkillLevel.Items.AddRange(new object[] { "Junior", "Middle", "Senior" });
            this.cmbSkillLevel.Location = new System.Drawing.Point(198, 26);
            this.cmbSkillLevel.Name = "cmbSkillLevel";
            this.cmbSkillLevel.Size = new System.Drawing.Size(130, 23);
            this.cmbSkillLevel.TabIndex = 2;

            // txtNewSkill
            this.txtNewSkill.Location = new System.Drawing.Point(21, 26);
            this.txtNewSkill.Name = "txtNewSkill";
            this.txtNewSkill.Size = new System.Drawing.Size(160, 23);
            this.txtNewSkill.TabIndex = 1;

            // dgvSkills
            this.dgvSkills.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvSkills.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvSkills.Location = new System.Drawing.Point(21, 90);
            this.dgvSkills.Name = "dgvSkills";
            this.dgvSkills.Size = new System.Drawing.Size(443, 394);
            this.dgvSkills.TabIndex = 0;

            // gbPersonalInfo
            this.gbPersonalInfo.Controls.Add(this.btnSaveProfile);
            this.gbPersonalInfo.Controls.Add(this.txtLinkedIn);
            this.gbPersonalInfo.Controls.Add(this.lblLinkedIn);
            this.gbPersonalInfo.Controls.Add(this.txtGitHub);
            this.gbPersonalInfo.Controls.Add(this.lblGitHub);
            this.gbPersonalInfo.Controls.Add(this.txtPhone);
            this.gbPersonalInfo.Controls.Add(this.lblPhone);
            this.gbPersonalInfo.Controls.Add(this.txtEmail);
            this.gbPersonalInfo.Controls.Add(this.lblEmail);
            this.gbPersonalInfo.Controls.Add(this.txtFullName);
            this.gbPersonalInfo.Controls.Add(this.lblFullName);
            this.gbPersonalInfo.Dock = System.Windows.Forms.DockStyle.Left;
            this.gbPersonalInfo.Location = new System.Drawing.Point(3, 3);
            this.gbPersonalInfo.Name = "gbPersonalInfo";
            this.gbPersonalInfo.Size = new System.Drawing.Size(380, 505);
            this.gbPersonalInfo.TabIndex = 0;
            this.gbPersonalInfo.TabStop = false;
            this.gbPersonalInfo.Text = "Персональні дані";

            // btnSaveProfile
            this.btnSaveProfile.Location = new System.Drawing.Point(20, 226);
            this.btnSaveProfile.Name = "btnSaveProfile";
            this.btnSaveProfile.Size = new System.Drawing.Size(330, 35);
            this.btnSaveProfile.TabIndex = 10;
            this.btnSaveProfile.Text = "Зберегти профіль";
            this.btnSaveProfile.UseVisualStyleBackColor = true;
            this.btnSaveProfile.Click += new System.EventHandler(this.btnSaveProfile_Click);

            // txtLinkedIn
            this.txtLinkedIn.Location = new System.Drawing.Point(100, 178);
            this.txtLinkedIn.Name = "txtLinkedIn";
            this.txtLinkedIn.Size = new System.Drawing.Size(250, 23);
            this.txtLinkedIn.TabIndex = 9;

            // lblLinkedIn
            this.lblLinkedIn.AutoSize = true;
            this.lblLinkedIn.Location = new System.Drawing.Point(20, 181);
            this.lblLinkedIn.Name = "lblLinkedIn";
            this.lblLinkedIn.Size = new System.Drawing.Size(55, 15);
            this.lblLinkedIn.TabIndex = 8;
            this.lblLinkedIn.Text = "LinkedIn:";

            // txtGitHub
            this.txtGitHub.Location = new System.Drawing.Point(100, 142);
            this.txtGitHub.Name = "txtGitHub";
            this.txtGitHub.Size = new System.Drawing.Size(250, 23);
            this.txtGitHub.TabIndex = 7;

            // lblGitHub
            this.lblGitHub.AutoSize = true;
            this.lblGitHub.Location = new System.Drawing.Point(20, 145);
            this.lblGitHub.Name = "lblGitHub";
            this.lblGitHub.Size = new System.Drawing.Size(48, 15);
            this.lblGitHub.TabIndex = 6;
            this.lblGitHub.Text = "GitHub:";

            // txtPhone
            this.txtPhone.Location = new System.Drawing.Point(100, 105);
            this.txtPhone.Name = "txtPhone";
            this.txtPhone.Size = new System.Drawing.Size(250, 23);
            this.txtPhone.TabIndex = 5;

            // lblPhone
            this.lblPhone.AutoSize = true;
            this.lblPhone.Location = new System.Drawing.Point(20, 108);
            this.lblPhone.Name = "lblPhone";
            this.lblPhone.Size = new System.Drawing.Size(59, 15);
            this.lblPhone.TabIndex = 4;
            this.lblPhone.Text = "Телефон:";

            // txtEmail
            this.txtEmail.Location = new System.Drawing.Point(100, 68);
            this.txtEmail.Name = "txtEmail";
            this.txtEmail.Size = new System.Drawing.Size(250, 23);
            this.txtEmail.TabIndex = 3;

            // lblEmail
            this.lblEmail.AutoSize = true;
            this.lblEmail.Location = new System.Drawing.Point(20, 71);
            this.lblEmail.Name = "lblEmail";
            this.lblEmail.Size = new System.Drawing.Size(39, 15);
            this.lblEmail.TabIndex = 2;
            this.lblEmail.Text = "Email:";

            // txtFullName
            this.txtFullName.Location = new System.Drawing.Point(100, 32);
            this.txtFullName.Name = "txtFullName";
            this.txtFullName.Size = new System.Drawing.Size(250, 23);
            this.txtFullName.TabIndex = 1;

            // lblFullName
            this.lblFullName.AutoSize = true;
            this.lblFullName.Location = new System.Drawing.Point(20, 35);
            this.lblFullName.Name = "lblFullName";
            this.lblFullName.Size = new System.Drawing.Size(31, 15);
            this.lblFullName.TabIndex = 0;
            this.lblFullName.Text = "ПІБ:";

            // tabPageStats
            this.tabPageStats.Controls.Add(this.btnDeleteLog);
            this.tabPageStats.Controls.Add(this.btnOpenFolder);
            this.tabPageStats.Controls.Add(this.dgvLog);
            this.tabPageStats.Controls.Add(this.gbStats);
            this.tabPageStats.Location = new System.Drawing.Point(4, 24);
            this.tabPageStats.Name = "tabPageStats";
            this.tabPageStats.Padding = new System.Windows.Forms.Padding(3);
            this.tabPageStats.Size = new System.Drawing.Size(876, 511);
            this.tabPageStats.TabIndex = 2;
            this.tabPageStats.Text = "Журнал активності";
            this.tabPageStats.UseVisualStyleBackColor = true;

            // btnDeleteLog
            this.btnDeleteLog.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnDeleteLog.Location = new System.Drawing.Point(480, 461);
            this.btnDeleteLog.Name = "btnDeleteLog";
            this.btnDeleteLog.Size = new System.Drawing.Size(180, 35);
            this.btnDeleteLog.TabIndex = 3;
            this.btnDeleteLog.Text = "Видалити запис";
            this.btnDeleteLog.UseVisualStyleBackColor = true;
            this.btnDeleteLog.Click += new System.EventHandler(this.btnDeleteLog_Click);

            // btnOpenFolder
            this.btnOpenFolder.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnOpenFolder.Location = new System.Drawing.Point(673, 461);
            this.btnOpenFolder.Name = "btnOpenFolder";
            this.btnOpenFolder.Size = new System.Drawing.Size(180, 35);
            this.btnOpenFolder.TabIndex = 2;
            this.btnOpenFolder.Text = "Відкрити папку відгуку";
            this.btnOpenFolder.UseVisualStyleBackColor = true;
            this.btnOpenFolder.Click += new System.EventHandler(this.btnOpenFolder_Click);

            // dgvLog
            this.dgvLog.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvLog.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvLog.Location = new System.Drawing.Point(20, 115);
            this.dgvLog.Name = "dgvLog";
            this.dgvLog.Size = new System.Drawing.Size(833, 330);
            this.dgvLog.TabIndex = 1;

            // gbStats
            this.gbStats.Controls.Add(this.lblTopTech);
            this.gbStats.Controls.Add(this.lblAvgScore);
            this.gbStats.Controls.Add(this.lblTotalApps);
            this.gbStats.Dock = System.Windows.Forms.DockStyle.Top;
            this.gbStats.Location = new System.Drawing.Point(3, 3);
            this.gbStats.Name = "gbStats";
            this.gbStats.Size = new System.Drawing.Size(870, 90);
            this.gbStats.TabIndex = 0;
            this.gbStats.TabStop = false;
            this.gbStats.Text = "Загальна статистика";

            // lblTopTech
            this.lblTopTech.AutoSize = true;
            this.lblTopTech.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lblTopTech.Location = new System.Drawing.Point(540, 40);
            this.lblTopTech.Name = "lblTopTech";
            this.lblTopTech.Size = new System.Drawing.Size(217, 19);
            this.lblTopTech.TabIndex = 2;
            this.lblTopTech.Text = "Найпопулярніша технологія: C#";

            // lblAvgScore
            this.lblAvgScore.AutoSize = true;
            this.lblAvgScore.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lblAvgScore.Location = new System.Drawing.Point(270, 40);
            this.lblAvgScore.Name = "lblAvgScore";
            this.lblAvgScore.Size = new System.Drawing.Size(130, 19);
            this.lblAvgScore.TabIndex = 1;
            this.lblAvgScore.Text = "Середній Score: 0%";

            // lblTotalApps
            this.lblTotalApps.AutoSize = true;
            this.lblTotalApps.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lblTotalApps.Location = new System.Drawing.Point(30, 40);
            this.lblTotalApps.Name = "lblTotalApps";
            this.lblTotalApps.Size = new System.Drawing.Size(122, 19);
            this.lblTotalApps.TabIndex = 0;
            this.lblTotalApps.Text = "Всього відгуків: 0";

            // statusStrip
            this.statusStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.statusLblDb,
            this.statusLblApi,
            this.statusLblAction});
            this.statusStrip.Location = new System.Drawing.Point(0, 539);
            this.statusStrip.Name = "statusStrip";
            this.statusStrip.Size = new System.Drawing.Size(884, 22);
            this.statusStrip.TabIndex = 1;
            this.statusStrip.Text = "statusStrip";

            // statusLblDb
            this.statusLblDb.Name = "statusLblDb";
            this.statusLblDb.Size = new System.Drawing.Size(148, 17);
            this.statusLblDb.Text = "База даних: Підключено | ";

            // statusLblApi
            this.statusLblApi.Name = "statusLblApi";
            this.statusLblApi.Size = new System.Drawing.Size(81, 17);
            this.statusLblApi.Text = "API: Готово | ";

            // statusLblAction
            this.statusLblAction.Name = "statusLblAction";
            this.statusLblAction.Size = new System.Drawing.Size(95, 17);
            this.statusLblAction.Text = "Дія: Очікування";

            // MainForm
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(884, 561);
            this.Controls.Add(this.tabControlMain);
            this.Controls.Add(this.statusStrip);
            this.MinimumSize = new System.Drawing.Size(800, 600);
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "SmartJob Hunter & Resume Tailor";

            this.tabControlMain.ResumeLayout(false);
            this.tabPageSearch.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvJobs)).EndInit();
            this.pnlSearchAction.ResumeLayout(false);
            this.pnlSearchAction.PerformLayout();
            this.pnlSearchTop.ResumeLayout(false);
            this.pnlSearchTop.PerformLayout();
            this.tabPageProfile.ResumeLayout(false);
            this.gbSkills.ResumeLayout(false);
            this.gbSkills.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSkills)).EndInit();
            this.gbPersonalInfo.ResumeLayout(false);
            this.gbPersonalInfo.PerformLayout();
            this.tabPageStats.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvLog)).EndInit();
            this.gbStats.ResumeLayout(false);
            this.gbStats.PerformLayout();
            this.statusStrip.ResumeLayout(false);
            this.statusStrip.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TabControl tabControlMain;
        private System.Windows.Forms.TabPage tabPageSearch;
        private System.Windows.Forms.TabPage tabPageProfile;
        private System.Windows.Forms.TabPage tabPageStats;
        private System.Windows.Forms.Button btnDeleteSkill;
        private System.Windows.Forms.Button btnDeleteLog;

        // Tab 1: Search
        private System.Windows.Forms.Panel pnlSearchTop;
        private System.Windows.Forms.Panel pnlSearchAction;
        private System.Windows.Forms.DataGridView dgvJobs;
        private System.Windows.Forms.Label lblKeywords;
        private System.Windows.Forms.TextBox txtKeywords;
        private System.Windows.Forms.Label lblLocation;
        private System.Windows.Forms.TextBox txtLocation;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.ProgressBar progressBar;
        private System.Windows.Forms.RichTextBox rtbJobDescription;
        private System.Windows.Forms.Label lblMatchDetails;
        private System.Windows.Forms.Button btnGenerate;

        // Tab 2: Profile
        private System.Windows.Forms.GroupBox gbPersonalInfo;
        private System.Windows.Forms.GroupBox gbSkills;
        private System.Windows.Forms.Label lblFullName;
        private System.Windows.Forms.TextBox txtFullName;
        private System.Windows.Forms.Label lblEmail;
        private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.Label lblPhone;
        private System.Windows.Forms.TextBox txtPhone;
        private System.Windows.Forms.Label lblGitHub;
        private System.Windows.Forms.TextBox txtGitHub;
        private System.Windows.Forms.Label lblLinkedIn;
        private System.Windows.Forms.TextBox txtLinkedIn;
        private System.Windows.Forms.Button btnSaveProfile;
        private System.Windows.Forms.DataGridView dgvSkills;
        private System.Windows.Forms.TextBox txtNewSkill;
        private System.Windows.Forms.ComboBox cmbSkillLevel;
        private System.Windows.Forms.Button btnAddSkill;

        // Tab 3: Stats
        private System.Windows.Forms.GroupBox gbStats;
        private System.Windows.Forms.Label lblTotalApps;
        private System.Windows.Forms.Label lblAvgScore;
        private System.Windows.Forms.Label lblTopTech;
        private System.Windows.Forms.DataGridView dgvLog;
        private System.Windows.Forms.Button btnOpenFolder;

        // StatusStrip
        private System.Windows.Forms.StatusStrip statusStrip;
        private System.Windows.Forms.ToolStripStatusLabel statusLblDb;
        private System.Windows.Forms.ToolStripStatusLabel statusLblApi;
        private System.Windows.Forms.ToolStripStatusLabel statusLblAction;
    }
}