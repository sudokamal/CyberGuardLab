# 🚀 Detailed Installation & Setup Guide

This guide provides step-by-step instructions for deploying and running **CyberGuardLab** in development and production environments.

---

## 📋 System Prerequisites

Ensure you have the following packages installed on your host system:

*   **Runtime Environments:**
    *   [.NET 10.0 SDK](https://dotnet.microsoft.com/download)
    *   [Node.js (v18 or higher)](https://nodejs.org/) & `npm`
*   **Database Management:**
    *   [Docker](https://www.docker.com/) & `docker-compose` OR a native [PostgreSQL](https://www.postgresql.org/) database server.
*   **Security Scanners (Optional but highly recommended):**
    *   `nmap` CLI utility (for real network port discovery and vulnerability scans)
        ```bash
        # Debian/Ubuntu
        sudo apt-get update && sudo apt-get install -y nmap
        ```

---

## 🛠️ Step 1: Database Initialization

We provide a lightweight `docker-compose.yml` to boot a local PostgreSQL instance.

1. Navigate to the root directory of the workspace:
   ```bash
   cd CyberGuardLab
   ```
2. Start the database container:
   ```bash
   docker-compose up -d
   ```
3. Verify the container is running:
   ```bash
   docker ps
   ```

---

## 🖥️ Step 2: Configure & Run the Backend API

The backend is built with ASP.NET Core and Entity Framework Core (Code-First workflow).

1. Navigate to the API application folder:
   ```bash
   cd backend/CyberGuard.API
   ```
2. Restore project packages:
   ```bash
   dotnet restore
   ```
3. Run Entity Framework migrations to generate the database schema:
   ```bash
   dotnet ef database update
   ```
4. Start the application:
   ```bash
   dotnet run
   ```
5. Confirm host connection:
   *   The API service hosts a swagger documentation interface at `http://localhost:5023/swagger/index.html`.
   *   Verify that backend endpoints respond.

---

## 🌐 Step 3: Configure & Run the Frontend Client

The frontend client is built with React, Vite, and Tailwind CSS.

1. Navigate to the frontend workspace folder:
   ```bash
   cd ../../frontend
   ```
2. Install npm packages:
   ```bash
   npm install
   ```
3. Set the development configurations (default backend target points to `http://localhost:5023/api`).
4. Start the local Vite server:
   ```bash
   npm run dev
   ```
5. Access the user interface by visiting `http://localhost:5173` in a modern web browser.

---

## 🔒 Step 4: Initial Admin Setup

1. Click on the **Register** tab at the login page.
2. Create an admin user (e.g. email: `admin@cyberguard.local`, password: `CyberGuardPass123!`).
3. Log in with your new credentials.
4. Navigate to the **Assets** tab to begin registering hosts and launching auditing tasks.
