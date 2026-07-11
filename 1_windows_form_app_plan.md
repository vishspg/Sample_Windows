# Windows Forms Application Plan

## Overview
A simple Windows Forms (.NET) desktop application that captures a user's **First Name** and **Last Name** via two text boxes.

## Goals
- Provide a single form with labeled input fields for First Name and Last Name.
- Keep the UI clean, minimal, and easy to use.
- Establish a foundation that can be extended later (validation, saving data, etc.).

## Technology Stack
- **Language:** C#
- **Framework:** .NET (Windows Forms / WinForms)
- **IDE/Tooling:** Visual Studio or `dotnet` CLI
- **Target OS:** Windows

## Project Structure
```
Sample_Windows/
├── SampleWinFormsApp.sln
└── SampleWinFormsApp/
    ├── SampleWinFormsApp.csproj
    ├── Program.cs          # Application entry point
    ├── MainForm.cs         # Form logic
    └── MainForm.Designer.cs# Form layout (controls)
```

## UI Design
| Control        | Type      | Purpose                          |
|----------------|-----------|----------------------------------|
| `lblFirstName` | Label     | Caption "First Name"             |
| `txtFirstName` | TextBox   | Input for the first name         |
| `lblLastName`  | Label     | Caption "Last Name"              |
| `txtLastName`  | TextBox   | Input for the last name          |
| `btnSubmit`    | Button    | (Optional) Confirm / display input |

### Layout
- Vertical arrangement: First Name row on top, Last Name row below.
- Labels left-aligned, text boxes to their right.
- Optional Submit button at the bottom.

## Implementation Steps
1. **Create the project** – scaffold a new WinForms project (`dotnet new winforms` or via Visual Studio).
2. **Design the form** – add two labels and two text boxes in `MainForm.Designer.cs`.
3. **Name the controls** – set meaningful names (`txtFirstName`, `txtLastName`).
4. **(Optional) Add a Submit button** – wire a click handler to read and display the entered values (e.g., via `MessageBox`).
5. **Build & run** – verify the form displays and inputs work.

## Optional Enhancements (Future)
- Input validation (non-empty, character limits).
- Display a greeting combining first and last name.
- Persist entered data to a file or database.
- Clear/reset button.

## Acceptance Criteria
- Application launches and shows a single window.
- Two clearly labeled text boxes: **First Name** and **Last Name**.
- User can type into both fields.
- Application closes cleanly.
