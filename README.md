# 🛡️ CyberGuardLab

[![.NET 10 Build](https://img.shields.io/badge/.NET-10.0-blueviolet?style=for-the-badge&logo=dotnet)](https://dotnet.microsoft.com/)
[![React + Vite](https://img.shields.io/badge/React-18-61DAFB?style=for-the-badge&logo=react)](https://react.dev/)
[![Tailwind CSS v4](https://img.shields.io/badge/Tailwind_CSS-v4.0-38B2AC?style=for-the-badge&logo=tailwindcss)](https://tailwindcss.com/)
[![PostgreSQL](https://img.shields.io/badge/PostgreSQL-15-336791?style=for-the-badge&logo=postgresql)](https://www.postgresql.org/)
[![License: MIT](https://img.shields.io/badge/License-MIT-yellow.svg?style=for-the-badge)](LICENSE)

CyberGuardLab is a premium, enterprise-grade cybersecurity orchestrator and automated host vulnerability auditing portal. Designed for security operations centers (SOC) and sysadmins, it provides a centralized dashboard to track assets, trigger modular security scans, manage vulnerabilities, and export detailed executive reports.

---

## 🏛️ System Architecture

The application is built using **Clean Architecture** principles. The backend API delegates scanning work to background pipelines asynchronously, returning state changes to the UI client.

```mermaid
graph TD
    Client[React + Vite Frontend Client] <-->|JSON over HTTP / JWT Auth| API[ASP.NET Core Web API]
    API <-->|EF Core UnitOfWork| DB[(PostgreSQL Database)]
    API <-->|Asynchronous Task| Scanners[Scanner Engines]
```

### Flow of Execution (Example: Vulnerability Audit)
1. **Trigger**: Operator triggers a scan or schedules a scan from the **Assets** view.
2. **Accept**: The API creates a `ScanJob` with state `Running` and immediately returns `202 Accepted` to the client.
3. **Background Execution**: A scope-safe background thread initializes the specific scanner engine (e.g. `VulnerabilityScanner`) to execute the audit.
4. **Completion**: Findings are written to `ScanResults` in PostgreSQL, updating the job status to `Completed`.

---

## ✨ Features List

*   **Executive Dashboard**: Real-time aggregation of inventory statistics and active threat distribution charts, including a radial SVG security score gauge.
*   **Asset Management**: Node addition, label editing, and decommissioning dashboard.
*   **Multi-Module Scanning**: Trigger specialized scans including:
    *   *Port Scanner*: Discovers open service ports and versions.
    *   *Network Scanner*: Discovers active hosts in local subnets.
    *   *Vulnerability Scanner*: Audits targets against CVE templates.
    *   *Malware File Scanner*: Validates file signature hashes.
    *   *Packet Capture Analyzer*: Processes and charts PCAP protocols.
*   **Background Scan Scheduling**: Configure Daily, Weekly, or custom interval background sweeps.
*   **Password Strength Analyzer**: Interactive audit tool offering real-time entropy calculation, dynamic complexity metrics, and suggestions.
*   **Executive PDF Exporter**: Renders structured assessment summaries as downloadable PDF reports.
*   **Security & Auth**: BCrypt password hashing and stateless JWT-based route authorization.
*   **Modern Styling**: Premium Tailwind CSS dark-mode theme, glassmorphic card designs, and CSS scrollbars.

---

## 📂 Project Directory Structure

```text
CyberGuardLab/
├── docker-compose.yml          # Container configuration for PostgreSQL
├── backend/
│   └── CyberGuard.API/         # ASP.NET Core API Application Root
│       ├── Controllers/        # API Controllers (Auth, Asset, ScanJobs, Schedules, etc.)
│       ├── Data/               # EF DbContext and Migrations
│       ├── DTOs/               # Input data transfer validation models
│       ├── Interfaces/         # Interface declarations (Repositories, Unit of Work, Scanners)
│       ├── Models/             # Domain DB Entities (User, Asset, ScanJob, ScanResult, ScanSchedule)
│       └── Repositories/       # Data Access Layer implementations (Generic Repository, Unit of Work)
└── frontend/
    ├── src/
    │   ├── components/         # UI layouts (Sidebar Navigation, Drag-and-Drop Uploader)
    │   ├── pages/              # Full page views (Dashboard, Assets, PasswordAnalyzer)
    │   ├── services/           # Axios API client services and interceptors
    │   └── App.tsx             # Route guards and application router
```

---

## 🔑 Environment Settings & Configuration

### Backend (`appsettings.json`)
Configure your keys and connection details:
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Port=5433;Database=cyberguard_db;Username=postgres;Password=Cyber@123"
  },
  "Jwt": {
    "Key": "CyberGuardSuperSecretKey123456789_ThisIsAVerySecureKeyForProductionUseOnly!",
    "Issuer": "CyberGuardAPI",
    "Audience": "CyberGuardClient",
    "ExpireMinutes": 60
  },
  "Cors": {
    "AllowedOrigins": [ "http://localhost:5173" ]
  }
}
```

### Frontend Configuration
The frontend connects by default to: `http://localhost:5023/api`. Configure this URL in `src/services/api.ts`.

---

## 📖 API Documentation Reference

All endpoints except authentication routes require the header `Authorization: Bearer <token>`.

### Authentication
*   `POST /api/auth/register` - Registers a new user.
*   `POST /api/auth/login` - Returns authentication JWT.

### Asset Inventory
*   `GET /api/asset` - List all inventory assets.
*   `POST /api/asset` - Registers a new node (Target Host & Label).
*   `PUT /api/asset/{id}` - Updates a node's details.
*   `DELETE /api/asset/{id}` - Decommissions a node.

### Scan Job Orchestrator
*   `POST /api/scanjobs/trigger` - Schedules an asynchronous audit task.
*   `GET /api/scanjobs` - Lists all scan jobs.
*   `GET /api/scanjobs/{id}` - Retrieves details for a job.
*   `POST /api/scanjobs/upload-pcap` - Uploads a PCAP packet capture file for analysis.
*   `POST /api/scanjobs/upload-malware` - Uploads a malware binary check sample.

### Scan Schedules
*   `GET /api/schedules` - List all schedules.
*   `POST /api/schedules` - Creates a recurring job schedule.
*   `PUT /api/schedules/{id}/toggle` - Toggles schedule active state.
*   `DELETE /api/schedules/{id}` - Deletes a schedule.

### Reporting & Metrics
*   `GET /api/dashboard/summary` - Aggregates severity statistics.
*   `GET /api/report/pdf/{scanJobId}` - Downloads executive report PDF file.

---

## 🚀 Installation & Quickstart

For a detailed walkthrough, refer to the [Installation Guide](docs/INSTALL.md).

### Step 1: Start PostgreSQL Container
```bash
docker-compose up -d
```

### Step 2: Set up Database & API Backend
```bash
cd backend/CyberGuard.API
dotnet ef database update
dotnet run
```
*API Swagger interface will be hosted on `http://localhost:5023/swagger`.*

### Step 3: Launch React Client
```bash
cd frontend
npm install
npm run dev
```
*Open `http://localhost:5173/` in your browser.*

---

## 🤝 Contributing

Contributions are welcome! Please check our [Contributing Guide](docs/CONTRIBUTING.md) and review the [Changelog](docs/CHANGELOG.md).

---

## 📄 License

Distributed under the **MIT License**. See `LICENSE` for more information.
