<div align="center">

# 🚀 SmartJobHunter

### Find better opportunities with skill-aware job matching

<p>
  <img src="https://img.shields.io/badge/C%23-.NET%20Framework%204.7.2-512BD4?logo=.net&logoColor=white" alt="C# and .NET Framework 4.7.2">
  <img src="https://img.shields.io/badge/Python-3.11-3776AB?logo=python&logoColor=white" alt="Python 3.11">
  <img src="https://img.shields.io/badge/FastAPI-0.110-009688?logo=fastapi&logoColor=white" alt="FastAPI">
  <img src="https://img.shields.io/badge/Windows%20Forms-Desktop-0078D6?logo=windows&logoColor=white" alt="Windows Forms">
  <img src="https://img.shields.io/badge/ChromaDB-Vector%20Store-FF6F00" alt="ChromaDB">
  <img src="https://img.shields.io/badge/Playwright-Browser%20Automation-2EAD33?logo=playwright&logoColor=white" alt="Playwright">
  <img src="https://img.shields.io/badge/Docker-Ready-2496ED?logo=docker&logoColor=white" alt="Docker">
</p>

<p>
  A Windows desktop application with a Python-powered matching service that searches job listings,<br>
  compares them with a weighted skills profile, and helps prepare application documents.
</p>

<img width="1213" height="836" alt="image" src="https://github.com/user-attachments/assets/518562e9-fbb0-4508-8eb8-da4953240ad5" />


</div>

## Table of contents

- [Overview](#overview)
- [Features](#features)
- [How it works](#how-it-works)
- [Technology stack](#technology-stack)
- [Project structure](#project-structure)
- [Screenshots](#screenshots)
- [Requirements](#requirements)
- [Getting started](#getting-started)
  - [Start the Python service locally](#start-the-python-service-locally)
  - [Start the Python service with Docker](#start-the-python-service-with-docker)
  - [Build and run the desktop application](#build-and-run-the-desktop-application)
- [Using the application](#using-the-application)
- [API reference](#api-reference)
- [Data and generated files](#data-and-generated-files)
- [Troubleshooting](#troubleshooting)
- [Roadmap](#roadmap)
- [Contributing](#contributing)
- [License](#license)

## Overview

SmartJobHunter is a two-part job-search assistant:

1. A C# Windows Forms client stores the candidate profile locally, provides the user interface, caches results, generates a tailored resume, and records applications.
2. A Python FastAPI service searches DOU.ua vacancies with Playwright, extracts vacancy content, checks it against the candidate's weighted skills, and returns ranked matches.

The matching score is based on weighted skills found in the vacancy text. Senior-level skills receive more weight than Middle- and Junior-level skills, so the result is easy to understand and adjust.

> Note: The current implementation is focused on DOU.ua and local Windows workflows. Respect the website's terms, robots policy, and applicable laws when using automated browsing.

## Features

- 🔎 Search vacancies by keyword and location.
- 🧠 Match vacancies against a personal skill profile.
- ⚖️ Assign Junior, Middle, or Senior weights to skills.
- 📊 Display and color-code match scores.
- 💾 Store the profile in SQLite and cache job results in LiteDB.
- 📄 Generate a resume from `resume_template.docx` using Microsoft Word bookmarks.
- 📈 Log applications to an Excel workbook with company, vacancy, score, date, and URL.
- 🗂️ Create a separate workspace folder for each company.
- 🐳 Run the matching service locally or in Docker.

## How it works

```text
Candidate profile
        │
        ▼
Windows Forms client ── POST /profile/update ──► FastAPI + ChromaDB
        │                                             │
        │ search keyword/location                      │ Playwright + DOU.ua
        └──────────── POST /search ◄──────────────────┘
                         │
                         ▼
                 Ranked vacancy results
                         │
                         ▼
          Resume generation + Excel application log
```

## Technology stack

| Area | Technologies |
| --- | --- |
| Desktop client | C#, Windows Forms, .NET Framework 4.7.2 |
| HTTP/serialization | `HttpClient`, Newtonsoft.Json |
| Local persistence | SQLite, LiteDB |
| Matching API | Python, FastAPI, Uvicorn, Pydantic |
| Vacancy collection | Playwright + Chromium, Trafilatura |
| Matching storage | ChromaDB with `all-MiniLM-L6-v2` embeddings |
| Documents and reporting | Microsoft Word Interop, Microsoft Excel Interop |
| Packaging | Docker |

## Project structure

```text
.
├── SmartJobHunter/                 # C# Windows Forms client
│   ├── DataAccess/                 # SQLite and LiteDB helpers
│   ├── Interop/                    # Word, Excel, and workspace integration
│   ├── Models/                     # Profile, skill, job, and application models
│   ├── Services/                   # HTTP client for the Python service
│   ├── MainForm.cs                 # Main user interface and workflows
│   ├── SmartJobHunter.csproj       # .NET Framework project
│   └── resume_template.docx        # Word template copied to the build output
├── SmartJobHunter.Brain/            # Python matching service
│   ├── main.py                     # FastAPI app and vacancy analysis
│   ├── requirements.txt            # Pinned Python dependencies
│   ├── Dockerfile                  # Container image definition
│   └── data/                       # ChromaDB and model cache (generated)
├── SmartJobHunter.slnx             # Solution entry point
└── README.md
```

## Screenshots

Add screenshots to `docs/screenshots/` and replace the placeholders below. Suggested screenshots are the search screen, profile/skills screen, generated workspace, and application history.

| Screenshot | Interface |
| --- | --- |
| Search results | <img width="1043" height="723" alt="image" src="https://github.com/user-attachments/assets/0e1f64af-e6e4-4ba9-93db-7c0a9c10f2da" />|
| Profile and skills |<img width="1051" height="655" alt="image" src="https://github.com/user-attachments/assets/db4bc9be-137e-42ea-bd41-f4f7e7d5033d" />|
| Application history | <img width="1211" height="775" alt="image" src="https://github.com/user-attachments/assets/b139f8ad-4fe2-4edf-944f-359e65341439" />|
| EXCEL Table | <img width="1185" height="319" alt="image" src="https://github.com/user-attachments/assets/02899fcf-c34c-4df0-9498-5c1e7da4245c" />|
| Changed CV | <img width="1107" height="707" alt="image" src="https://github.com/user-attachments/assets/2e443323-5850-45cd-9125-dc1e1eb6afe8" />|


## Requirements

### Desktop client

- Windows 10 or newer.
- Visual Studio 2022 with the .NET desktop development workload.
- .NET Framework 4.7.2 Developer Pack.
- Microsoft Word and Excel desktop applications for resume generation and application logging.
- NuGet package restore enabled.

### Python service

- Python 3.11 for local execution, or Docker Desktop.
- Internet access for DOU.ua vacancy pages and the first model download.
- Chromium, installed through Playwright when running outside Docker.

## Getting started

### Start the Python service locally

From the repository root:

```powershell
cd SmartJobHunter.Brain
python -m venv .venv
.\.venv\Scripts\Activate.ps1
python -m pip install --upgrade pip
pip install -r requirements.txt
playwright install chromium
python main.py
```

The service listens on `http://127.0.0.1:8000`. Interactive API documentation is available at `http://127.0.0.1:8000/docs`.

### Start the Python service with Docker

```powershell
cd SmartJobHunter.Brain
docker build -t smartjobhunter-brain .
docker run --rm -p 8000:8000 -v "${PWD}\data:/app/data" smartjobhunter-brain
```

The volume keeps the ChromaDB collection and downloaded model data between container runs.

### Build and run the desktop application

1. Start the Python service using one of the methods above.
2. Open `SmartJobHunter.slnx` in Visual Studio.
3. Restore NuGet packages if Visual Studio does not do so automatically.
4. Select `Debug` and `Any CPU` (or `x64`) as the build configuration.
5. Build and run the `SmartJobHunter` project.
6. Confirm that `resume_template.docx` is present beside the generated executable.

The desktop client currently uses the fixed API address `http://127.0.0.1:8000`, configured in `SmartJobHunter/Services/JobApiService.cs`.

## Using the application

1. Fill in the profile fields and save the profile.
2. Add skills and choose a level for each skill. The level controls its matching weight.
3. Enter a vacancy keyword and optional location, then select **Search**.
4. Select a result to inspect its description and match score.
5. Use the generation action for a selected vacancy to create a company workspace, generate a resume from the Word template, and append the application to the Excel log.
6. Review application statistics and open a company workspace from the application history view.

## API reference

### `POST /profile/update`

Synchronizes the candidate's weighted skills with ChromaDB.

```json
{
  "user_id": "default_user",
  "skills": [
    { "name": "C#", "weight": 3 },
    { "name": "SQL", "weight": 2 }
  ]
}
```

### `POST /search?user_id=default_user`

Searches DOU.ua and returns ranked vacancies.

```json
{
  "keyword": ".NET developer",
  "location": "Kyiv",
  "limit": 5
}
```

Each result contains the job title, company, URL, description excerpt, match score, and detected concepts.

## Data and generated files

The application creates local data that should not be committed:

- `SmartJobHunter/data/` — SQLite/LiteDB files and local application data.
- `SmartJobHunter.Brain/data/` — ChromaDB files, downloaded model files, and caches.
- `bin/`, `obj/`, `.vs/` — Visual Studio build and user files.
- Generated company workspaces, resumes, and Excel logs — user-specific output.

The included `resume_template.docx` is a required project asset. Edit its bookmarks if you want to customize generated resumes.

## Troubleshooting

| Symptom | Fix |
| --- | --- |
| `API: Помилка синхронізації` or search fails | Start the Python service and verify `http://127.0.0.1:8000/docs` opens. |
| Playwright cannot launch Chromium | Run `playwright install chromium`, or use the provided Dockerfile. |
| First request is slow | The embedding model may be downloading or initializing for the first time. |
| Resume generation fails | Install Microsoft Word, keep `resume_template.docx` beside the executable, and verify the template bookmarks. |
| Excel logging fails | Install Microsoft Excel and close any locked output workbook before retrying. |
| NuGet references are missing | Restore packages in Visual Studio or run NuGet restore for the solution. |

## Roadmap

- [ ] Move the brain URL to configuration instead of a hard-coded constant.
- [ ] Add automated tests for scoring, API contracts, and local persistence.
- [ ] Support additional job boards through pluggable collectors.
- [ ] Improve semantic matching beyond exact skill-name occurrences.
- [ ] Add a CI build and lint/test pipeline.
- [ ] Add a configurable export directory and template selection.

## Contributing

1. Create a feature branch.
2. Keep generated data, credentials, build output, and local IDE files out of commits.
3. Make focused changes and document user-facing behavior.
4. Test both the API and desktop client when changing their integration.
5. Open a pull request with a clear summary and screenshots for UI changes.

## License

No license file is currently included. Add a `LICENSE` file before distributing the project publicly.

