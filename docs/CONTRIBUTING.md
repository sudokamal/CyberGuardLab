# 🤝 Contributing to CyberGuardLab

We welcome contributions from the community! By participating in this project, you agree to abide by our code of conduct.

---

## 🛠️ How to Contribute

### 1. Report Bugs & Request Features
*   Open an issue on GitHub describing the bug or feature request.
*   Provide a clear description of the steps to reproduce the issue, along with any relevant log files or screenshots.

### 2. Code Contributions
1. **Fork the Repository:** Create a personal copy of the repository on GitHub.
2. **Clone your Fork:**
   ```bash
   git clone https://github.com/your-username/CyberGuardLab.git
   ```
3. **Create a Feature Branch:**
   ```bash
   git checkout -b feature/your-feature-name
   ```
4. **Follow Code Quality Guidelines:**
   *   Write clean, self-documenting code.
   *   Maintain clean separation of concerns matching the **Clean Architecture** specifications.
   *   Verify that your modifications compile locally with no errors or warnings before committing.
5. **Commit & Push Changes:**
   ```bash
   git commit -m "feat: implement port scan threshold controls"
   git push origin feature/your-feature-name
   ```
6. **Submit a Pull Request:** Open a PR targeting the main repository branch. Detail what your changes solve.

---

## 🏗️ Development Code Style Guidelines

*   **Backend (.NET C#):**
    *   Follow Standard C# conventions (PascalCase naming for methods and properties, camelCase for local variables).
    *   Ensure database queries in repositories run asynchronously (`async` / `await` context).
*   **Frontend (TypeScript/React):**
    *   Follow JSX/TSX layout conventions.
    *   Separate logic services from view components.
