# Responsi Junior Project – Developer Team Performance Tracker

**Full guide (practice exam).** C# Windows Forms + PostgreSQL + OOP (encapsulation & inheritance).
Repo name: `532760-RafiBusthami-ResponsiJuniorProject`

---

## 0. What you need

| Thing | Notes |
|---|---|
| **Windows** | WinForms only runs on Windows. On a Mac use the lab PC, a Windows VM (Parallels / UTM, Windows 11 ARM works fine) or remote desktop. |
| **Visual Studio 2022** | When installing, tick the workload **".NET desktop development"**. |
| **PostgreSQL + pgAdmin 4** | Remember the password you set for user `postgres`. |
| **Git + GitHub account** | For the final push. |

---

## 1. Understand the case in 30 seconds

- There are 2 tables: **project** and **developer**.
- Look at the ERD: the line has a "crow's foot" on the developer side. That means **1 project → many developers**. So `developer` holds the foreign key `id_project`.
- Projects are **fixed** (5 rows from Figure 2). You only do **CRUD on developers**.
- The table in the app shows: developer name, contract status, project name, features done, bug count.
- The project name lives in another table, so you need a **JOIN**.
- Contract status is **Fulltime** or **Freelance**. That's your **inheritance**: one parent `Developer` class, two child classes.

---

## 2. Database (≈10 minutes)

1. Open **pgAdmin** → right-click *Databases* → *Create → Database* → name: `responsi_junpro` → Save.
2. Right-click `responsi_junpro` → **Query Tool**.
3. Open `Database/responsi_junpro.sql`, paste everything **after** the comment block, and press **F5 (Execute)**.
4. The last `SELECT` should show 6 developers. Done ✅

What the script does, simply:

- `SERIAL PRIMARY KEY` → ID numbers are created automatically (1, 2, 3, …).
- `FOREIGN KEY (id_project) REFERENCES project` → a developer must point to a real project.
- `CHECK (contract_status IN ('Fulltime','Freelance'))` → the database itself refuses other values.
- `CHECK (bug_count >= 0)` → no negative numbers.
- `ON DELETE RESTRICT` → you can't delete a project that still has developers. That's safe, and projects are fixed anyway.

---

## 3. Create the C# project (≈5 minutes)

**Option A – use the finished project:** unzip, then double-click `ResponsiJunpro.csproj`. Visual Studio opens it and downloads Npgsql automatically.

**Option B – build it yourself (what you'll do in the real exam):**

1. Visual Studio → *Create a new project* → **Windows Forms App** (C#, the one *without* "(.NET Framework)") → .NET 8.
2. Install the PostgreSQL driver: *Tools → NuGet Package Manager → Manage NuGet Packages for Solution → Browse* → search **Npgsql** → Install.
3. Make these folders (right-click project → *Add → New Folder*): `Database`, `Models`, `Repositories`, `Forms`.

> If the lab uses **.NET Framework 4.x** instead, everything still works. Install an Npgsql version that supports it (NuGet shows this), and replace the short `using var x = ...;` lines with the classic `using (var x = ...) { ... }` blocks.

---

## 4. Project structure – what each file does

```
ResponsiJunpro/
├── Program.cs                      ← starts the app, opens MainForm
├── Database/
│   ├── responsi_junpro.sql         ← creates tables + sample data
│   └── DatabaseHelper.cs           ← connection string (the ONLY place with DB settings)
├── Models/                         ← the OOP part
│   ├── Project.cs                  ← project data (encapsulated)
│   ├── Developer.cs                ← PARENT class (abstract)
│   ├── FulltimeDeveloper.cs        ← CHILD class
│   ├── FreelanceDeveloper.cs       ← CHILD class
│   └── DeveloperFactory.cs         ← "Fulltime"/"Freelance" text → correct child object
├── Repositories/                   ← all SQL lives here
│   ├── ProjectRepository.cs        ← read projects (for the dropdown)
│   └── DeveloperRepository.cs      ← Insert / Read / Update / Delete developers
└── Forms/
    ├── MainForm.cs                 ← button logic
    └── MainForm.Designer.cs        ← layout (made by the designer)
```

Why split it like this? The **form** only talks to the **repository**, and the **repository** is the only place that talks to the **database**. If the asisten asks, "where is your SQL?", the answer is one place. It's also easier to fix things under time pressure.

---

## 5. The OOP part (this is what gets graded – learn to explain it)

### Encapsulation = "hide the data, control the door"

In `Developer.cs`, every field is `private` (`_devName`, `_bugCount`, …). Outside code can only use the **properties**, and the setters check values first:

```csharp
public int BugCount
{
    get => _bugCount;
    set
    {
        if (value < 0)
            throw new ArgumentException("Bug count cannot be negative.");
        _bugCount = value;
    }
}
```

Also, `IdDev` is **read-only** (`public int IdDev => _idDev;`), because only the database should decide the ID.

**How to explain it:** *"The fields are private, so nobody can put wrong data in directly. They must go through the property, and the property validates it."*

### Inheritance = "parent shares, children differ"

```
            Developer  (abstract parent)
           /                          \
FulltimeDeveloper              FreelanceDeveloper
```

- The **parent** has everything both types share: name, project, features, bugs, validation, and `CalculatePerformanceScore()`.
- It's `abstract`, so you can't create a plain "Developer". Every developer must be one of the two types.
- Each **child** uses `: base(...)` to reuse the parent constructor, then `override`s what's different:

| | Fulltime | Freelance |
|---|---|---|
| `ContractStatus` | "Fulltime" | "Freelance" |
| `CalculateSalary()` | 5,000,000 base + 200k/feature − 50k/bug (never below base) | 500k/feature − 100k/bug (never below 0) |

This matches the case study ("payroll differs between permanent employees and freelancers"). The salary formula is **my assumption**, since the exam doesn't give one. You can change the numbers.

**Bonus point – polymorphism:** in the form, `d.CalculateSalary()` is called on a `Developer` variable, but C# automatically runs the **child's** version. That's why the Salary column shows different results for the same features/bugs.

### Why `DeveloperFactory`?

The database stores the status as text. The factory turns that text into the right object:

```csharp
if (status == "Freelance") return new FreelanceDeveloper(...);
if (status == "Fulltime")  return new FulltimeDeveloper(...);
```

It's used in 2 places: when reading from the DB, and when reading the form.

---

## 6. Build the form (match the wireframe)

Drag these from the **Toolbox**. Set **(Name)** in the Properties window **exactly** like this, or the code won't find them:

| Wireframe part | Control | (Name) | Important properties |
|---|---|---|---|
| LOGO | Label (or PictureBox) | `lblLogo` | BorderStyle = FixedSingle |
| App Title | Label | `lblTitle` | big bold font |
| subtitle | Label | `lblSubtitle` | "Developer Team Performance Tracker" |
| DEVELOPER DATA box | GroupBox | `grpDeveloper` | |
| Developer Name | TextBox | `txtName` | |
| Select Project | ComboBox | `cbProject` | **DropDownStyle = DropDownList** |
| Contract Status | ComboBox | `cbStatus` | **DropDownStyle = DropDownList** |
| PERFORMANCE DATA box | GroupBox | `grpPerformance` | |
| Features Done | NumericUpDown | `nudFeatures` | Maximum = 10000 |
| Bug Count | NumericUpDown | `nudBugs` | Maximum = 10000 |
| INSERT / UPDATE / DELETE | Button ×3 | `btnInsert`, `btnUpdate`, `btnDelete` | |
| (extra) CLEAR | Button | `btnClear` | |
| TEAM PERFORMANCE LIST | Label | `lblList` | |
| table | DataGridView | `dgvDevelopers` | ReadOnly = True, SelectionMode = FullRowSelect, AllowUserToAddRows = False, AutoSizeColumnsMode = Fill |

**Tips:**
- I used **NumericUpDown** instead of TextBox for the numbers, so the user can't type letters or negatives. The exam allows different designs as long as it works.
- **DropDownList** stops the user from typing a random project name.
- To create event handlers: **double-click** each button. For the table, select it → ⚡ (Events) → double-click **CellClick**. For the form, double-click the empty form → **Load**.

---

## 7. How the app works (flow)

### When the form opens – `MainForm_Load`
1. Fill `cbStatus` with "Fulltime" and "Freelance".
2. `LoadProjects()` → fill `cbProject` from the DB.
   - `DisplayMember = "ProjectName"` → what the user **sees**.
   - `ValueMember = "IdProject"` → what we **save**.
3. `LoadDevelopers()` → run the JOIN query, show results in the DataGridView.

### Read – `LoadDevelopers()`
```sql
SELECT d.id_dev, d.dev_name, d.contract_status, d.id_project,
       p.project_name, d.features_completed, d.bug_count
FROM developer d
JOIN project p ON d.id_project = p.id_project
```
The results become `Developer` objects (through the factory). We keep the list in `_developers`, and the grid shows only the columns we want.

### Click a row – `dgvDevelopers_CellClick`
Gets `_developers[e.RowIndex]`, saves its ID in `_selectedDevId`, and copies the values into the inputs. This is how Update and Delete know **which** developer you mean.

### Insert
`ReadForm(0)` → validation runs inside the model → `_developerRepo.Insert(dev)` → reload table → clear inputs.

### Update
Checks that a row was clicked (`_selectedDevId != 0`) → `ReadForm(_selectedDevId)` → `Update` → reload.

### Delete
Checks a row was clicked → asks "Delete X?" (Yes/No) → `Delete(id)` → reload.

### Errors
Everything is in `try/catch`:
- `ArgumentException` = your own validation message (yellow warning).
- `NpgsqlException` = a database problem (red error).
- The app never crashes; it just shows a message box.

### SQL safety
All queries use `@parameters` (`cmd.Parameters.AddWithValue("@dev_name", ...)`) and never `"... '" + txtName.Text + "'"`. That protects against SQL injection. Good to mention if asked.

---

## 8. Connection string

Open `Database/DatabaseHelper.cs` and change the password:

```csharp
"Host=localhost;Port=5432;Username=postgres;Password=YOUR_PASSWORD;Database=responsi_junpro"
```

Using Neon instead? Copy the host, user and password from the Neon dashboard and add `;SSL Mode=Require` at the end.

---

## 9. Common errors and quick fixes

| Error | Meaning | Fix |
|---|---|---|
| `28P01: password authentication failed` | Wrong password | Fix it in `DatabaseHelper.cs` |
| `3D000: database "responsi_junpro" does not exist` | DB not created / typo | Create it in pgAdmin |
| `42P01: relation "developer" does not exist` | Script ran in the wrong DB | Open the Query Tool **on responsi_junpro** and run again |
| `The type or namespace 'Npgsql' could not be found` | Package missing | Install Npgsql from NuGet |
| `23514: violates check constraint` | Status not Fulltime/Freelance, or a negative number | Use the dropdown |
| `23503: violates foreign key` | `id_project` doesn't exist | Projects must be inserted first |
| Nothing happens on button click | Event not connected | Double-click the button in the designer again |
| `InvalidCastException` on `(int)cbProject.SelectedValue` | `ValueMember` set after `DataSource`, or wrong name | Check spelling: `"IdProject"` |
| Can't connect from VM to PostgreSQL on Mac | Different machines | Install PostgreSQL **inside** the VM, or use Neon |

---

## 10. Push to GitHub (requirement 8)

1. On GitHub: **New repository** → name `532760-RafiBusthami-ResponsiJuniorProject` (check the exact NIU/name format with the asisten) → Public → **don't** add a README (you already have one).
2. In the project folder (Git Bash or terminal):

```bash
git init
git add .
git commit -m "Responsi Junior Project: developer performance tracker"
git branch -M main
git remote add origin https://github.com/<your-username>/532760-RafiBusthami-ResponsiJuniorProject.git
git push -u origin main
```

`.gitignore` already skips `bin/`, `obj/`, `.vs/` so you only push source code.

> Visual Studio shortcut: *Git → Create Git Repository → Push to GitHub*, and choose the repo name there.

---

## 11. Exam-day plan (practice with a timer)

| Time | Do |
|---|---|
| 0–10 min | pgAdmin: create DB + tables + data (keep the SQL script in your head or notes) |
| 10–15 min | New WinForms project, install Npgsql, make folders |
| 15–30 min | Models: `Developer` → 2 children → factory |
| 30–45 min | `DatabaseHelper` + repositories |
| 45–65 min | Form layout + names |
| 65–85 min | Load / CellClick / Insert / Update / Delete |
| 85–95 min | Test everything (add, edit, delete, empty name, no project) |
| last 5 min | **Push to GitHub** (push early once, then push again at the end – don't lose everything at the last minute) |

---

## 12. Final checklist vs the exam

- [x] **1.** View, add, edit, delete developers; projects fixed
- [x] **2.** Connects to PostgreSQL (Npgsql)
- [x] **3.** Follows the ERD (project 1 → N developer, FK `id_project`)
- [x] **4.** Table shows name, contract status, project name, features, bugs (+ score & salary as extras)
- [x] **5.** At least 5 developers in the DB (6 included)
- [x] **6.** OOP: encapsulation (private fields + validated properties) and inheritance (abstract `Developer` → `FulltimeDeveloper` / `FreelanceDeveloper`), plus polymorphism
- [x] **7.** Layout follows the wireframe
- [x] **8.** Pushed to GitHub with the correct repo name
