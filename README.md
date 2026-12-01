# SimplusClinic

**A modular clinic management and live appointment monitoring system.**

SimplusClinic is a Windows desktop application built using C#, .NET 10 Windows Forms, Microsoft SQL Server, and ADO.NET. It provides a centralized platform for managing patients, doctors, medical records, appointments, and clinical reports.

The application follows Clean Architecture principles, separating business logic, database operations, and presentation components into independent layers.

## Key Features

- Secure authentication and session management
- Patient and doctor management
- Medical record management with historical retention
- Appointment scheduling and conflict detection
- Live appointment monitoring dashboard
- Automatic overdue appointment notifications
- Appointment outcome confirmation
- Philippine medical specialization autocomplete
- Intelligent spelling correction using Levenshtein distance
- Philippine Standard Geographic Code (PSGC) address integration
- Clinical reports and advanced search filters
- SQL Server-backed data persistence
- Modern dark-themed Windows Forms interface

## Getting Started

### Prerequisites

- Windows operating system
- .NET 10 SDK
- Visual Studio with the .NET desktop development workload
- Microsoft SQL Server, SQL Server Express, or LocalDB
- SQL Server Management Studio (SSMS)
- Git (optional)

### 1. Clone the Repository

```bash
git clone https://github.com/Lamar101214/SimplusClinic.git
cd SimplusClinic
```

### 2. Configure the Database

Open SQL Server Management Studio and enable **Query → SQLCMD Mode**.

For a new installation, execute the following scripts in order:

| Script | Description |
| --- | --- |
| `Database/01_CreateDatabase.sql` | Creates the database, tables, relationships, and indexes. |
| `Database/02_ProceduresAndPermissions.sql` | Creates stored procedures and database permissions. |
| `Database/03_LoginUpgrade.sql` | Configures authentication and account management. |
| `Database/04_Specializations.sql` | Creates and populates the Philippine medical specialization directory. |

The database creation script stops if the database already exists. Do not rerun it against a populated database.

Existing installations should execute only the applicable upgrade scripts. The appointment outcome confirmation procedure and updated appointment status constraint must also be installed if they are not already included in the database scripts.

No automatic database migration runs during application startup.

### 3. Configure the Connection String

Edit:

```text
src/SimplusClinic.WinForms/App.config
```

The supplied configuration uses SQL Server LocalDB and Windows authentication.

Example SQL Server Express connection:

```text
Server=.\SQLEXPRESS;
Database=SimplusClinic;
Integrated Security=True;
TrustServerCertificate=True;
```

`TrustServerCertificate=True` is intended for local development. Production deployments should use a trusted server certificate and disable this setting.

### 4. Build and Run

Open `SimplusClinic.slnx` in Visual Studio and set `SimplusClinic.WinForms` as the startup project.

Alternatively, use PowerShell:

```powershell
.\build.ps1

# Launch the application
dotnet run --project src/SimplusClinic.WinForms

# Publish a Windows x64 deployment
.\build.ps1 -Publish
```

### 5. Initial Account Setup

Refer to [START_HERE_LOGIN.md](START_HERE_LOGIN.md) for authentication setup.

Create the first administrator account before accessing the system.

Add a patient and doctor before creating medical records or appointments. A fresh installation intentionally contains no real or demonstration patient records.

---

## System Modules

### Authentication and Account Management

- Secure account authentication.
- PBKDF2 password hashing.
- Administrator account initialization.
- Session expiration and validation.
- Logout and return-to-login functionality.
- Separation of authentication logic from presentation controls.

### Overview Dashboard

The Overview module provides a centralized view of clinic activity.

- Active patient counts.
- Active doctor counts.
- Today's appointments.
- Medical record counts.
- Appointment status monitoring.
- Pending appointment confirmations.
- Periodic database refresh.
- Automatic appointment status transitions in the interface.
- Color-coded appointment statuses.

Dashboard information is retrieved from SQL Server rather than simulated or hardcoded records.

### Patient Management

- Patient demographic information.
- Contact information.
- Philippine residential address.
- Guardian information.
- Add, edit, view, archive, and restore operations.
- Search and filtering.
- Philippine PSGC cascading address selection.

Patient records are archived rather than permanently deleted to preserve historical relationships.

### Doctor Management

- Doctor demographic and contact information.
- Medical specialization.
- Unique professional license number.
- Add, edit, view, archive, and restore operations.
- Advanced search and filtering.
- SQL-backed specialization selection.
- Intelligent specialization spelling suggestions.

### Medical Record Management

- Linked patient and doctor records.
- Diagnosis.
- Treatment.
- Prescriptions.
- Medical record dates.
- Add, edit, view, archive, and restore operations.
- SQL temporal history for retaining previous record versions.
- Historical relationships with archived patients and doctors.

### Appointment Management

- Patient and doctor selection.
- Appointment start and end date/time.
- Live scheduling conflict detection.
- Debounced availability validation.
- Appointment editing and cancellation.
- Automatic overdue appointment detection.
- Appointment outcome confirmation.
- Appointment rescheduling.
- Reminder postponement.
- Database-enforced scheduling integrity.

### Reports

The reporting module provides:

- Active patient directory.
- Active doctor directory.
- Active patients per doctor.
- Doctors per specialization.
- Searchable and paginated results.

Each directory and report is paginated at 100 rows without imposing an overall result limit.

---

## Software Architecture

SimplusClinic follows Clean Architecture and layered architectural principles.

| Project | Responsibility |
| --- | --- |
| `SimplusClinic.Domain` | Domain entities, search criteria, value models, and scheduling rules. |
| `SimplusClinic.Application` | Repository interfaces, validation, authentication, and business services. |
| `SimplusClinic.Infrastructure` | ADO.NET database access, repositories, SQL queries, and stored procedure execution. |
| `SimplusClinic.WinForms` | Presentation controls, dashboards, module pages, editors, and application composition. |
| `SimplusClinic.Tests` | Rule tests, service tests, and opt-in database integration checks. |

### Dependency Flow

```mermaid
flowchart TD
    UI[SimplusClinic.WinForms]
    APP[SimplusClinic.Application]
    DOM[SimplusClinic.Domain]
    INF[SimplusClinic.Infrastructure]
    DB[(SQL Server)]
    TEST[SimplusClinic.Tests]

    UI --> APP
    UI --> DOM
    UI -->|Composition Root| INF
    APP --> DOM
    INF --> APP
    INF --> DOM
    INF --> DB
    TEST --> APP
    TEST --> DOM
```

The domain layer remains independent of Windows Forms and SQL Server implementations.

The presentation layer never constructs SQL directly. Services validate entities, while repositories execute parameterized queries and stored procedures.

Connections, commands, and readers are disposed after each database operation.

---

## Live Appointment Monitoring

SimplusClinic automatically monitors scheduled appointments and identifies appointments whose scheduled end time has passed.

The monitoring system periodically queries SQL Server for unresolved appointments and prompts authorized application users to confirm their outcomes.

### Appointment Status Lifecycle

| Status | Description |
| --- | --- |
| Scheduled | The appointment has not started. |
| In progress | The current time falls within the appointment interval. |
| Awaiting confirmation | The appointment has ended but its outcome remains unresolved. |
| Completed | Staff confirmed that the appointment was completed. |
| No-show | Staff confirmed that the patient did not attend. |
| Cancelled | The appointment was cancelled. |

`In progress` and `Awaiting confirmation` are dynamically calculated display statuses. They do not require separate persisted database status values.

### Appointment Monitoring Workflow

```mermaid
flowchart TD
    A[Appointment created] --> B[Scheduled]
    B --> C{Start time reached?}
    C -->|No| B
    C -->|Yes| D[In progress]
    D --> E{End time reached?}
    E -->|No| D
    E -->|Yes| F[Awaiting confirmation]
    F --> G[Appointment confirmation dialog]
    G --> H[Completed]
    G --> I[No-show]
    G --> J[Reschedule]
    G --> K[Remind later]
    H --> L[(SQL Server)]
    I --> L
    J --> B
    K --> F
    L --> M[Refresh dashboard]
```

### Major Appointment Components

| Component | Responsibility |
| --- | --- |
| `Appointment.cs` | Appointment entity and calculated status properties. |
| `AppointmentRules.cs` | Scheduling rules, interval validation, and status calculation. |
| `AppointmentService` | Business validation and appointment outcome processing. |
| `AppointmentRepository.cs` | SQL-backed appointment retrieval and persistence. |
| `AppointmentMonitorService.cs` | Periodic overdue appointment detection and reminder management. |
| `AppointmentConfirmationForm.cs` | Appointment outcome confirmation dialog. |
| `MainForm.cs` | Monitoring timer, notification coordination, and page refresh. |
| `DashboardPage.cs` | Appointment overview and status presentation. |
| `EntityEditor.cs` | Appointment editing, validation, and rescheduling. |
| `EntityPage.cs` | Appointment directory and manual confirmation actions. |

### Outcome Confirmation

The confirmation dialog allows clinic staff to:

- Mark an appointment as completed.
- Mark an appointment as a no-show.
- Reschedule the appointment.
- Postpone the reminder.

An appointment is never automatically marked completed solely because its scheduled end time has passed.

Confirmed outcomes are persisted through `dbo.ConfirmAppointmentOutcome`.

Reminder postponement is maintained in application memory during the active session.

---

## Scheduling Policy

Appointment intervals follow the half-open interval convention:

```text
[StartAt, EndAt)
```

An appointment scheduled from 10:00 to 10:30 can be followed immediately by another appointment from 10:30 to 11:00.

An overlapping appointment is detected when:

```sql
existing.StartAt < requested.EndAt
AND existing.EndAt > requested.StartAt
```

Scheduling rules include:

- The same doctor or patient cannot occupy overlapping appointment intervals.
- Updates exclude the appointment's own identifier.
- Cancelled appointments do not reserve their intervals.
- Completed and no-show appointments retain their historical intervals.
- Overnight appointments are supported.
- Appointment duration must be positive and cannot exceed 24 hours.
- Appointment outcomes require explicit staff confirmation.

The editor performs a debounced conflict preview. Saving repeats validation through the application service.

The `SaveAppointment` stored procedure performs final conflict validation inside a transaction holding an exclusive application lock.

The `ConfirmAppointmentOutcome` procedure validates the appointment status, scheduled end time, and row version before saving the confirmed outcome.

This design prioritizes scheduling correctness and data integrity over maximum concurrent write throughput.

---

## Philippine Medical Specialization Integration

SimplusClinic includes a Philippine-focused medical specialization directory based on the supplied `philippine_medicine_specializations.json` dataset.

The dataset contains 89 selectable specialty and subspecialty entries, organized by medical division and associated professional societies.

### Supported Medical Divisions

- Anesthesiology
- Family and Community Medicine
- Internal Medicine
- Obstetrics and Gynecology
- Pathology
- Pediatrics
- Radiology
- Surgery
- Psychiatry
- Physical Medicine and Rehabilitation

The dataset is intended as a clinic reference directory, not an official medical credential verification service.

### Intelligent Specialization Search

The specialization input uses a searchable ComboBox with:

- Exact matching.
- Prefix matching.
- Partial text matching.
- Fuzzy spelling matching.
- Case-insensitive searching.
- Input validation.
- Existing doctor specialization compatibility.

Example suggestions:

| User Input | Suggested Specialization |
| --- | --- |
| `Card` | Cardiology |
| `Cardiolgy` | Cardiology |
| `Dermatolgy` | Dermatology |
| `Neuro` | Neurology or Neurosurgery |
| `Pedia` | Pediatric specializations |
| `ENT` | Otolaryngology - Head and Neck Surgery (ENT) |
| `Nephrolgy` | Nephrology |

Fuzzy matching uses the Levenshtein distance algorithm to calculate spelling differences between the user's input and available specialization names.

Suggestions must be confirmed before saving. The application does not silently replace an entered specialization with an unrelated value.

### Specialization Architecture

```mermaid
flowchart TD
    JSON[Philippine Specialization Dataset]
    SQL[(dbo.Specializations)]
    REPO[OverviewRepository.cs]
    EDITOR[EntityEditor.cs]
    COMBO[SpecializationComboBox.cs]
    SEARCH[SpecializationSearch.cs]
    SERVICE[EntityService]
    DOCTOR[(dbo.Doctors)]

    JSON -->|Initial SQL Import| SQL
    SQL --> REPO
    REPO --> EDITOR
    EDITOR --> COMBO
    COMBO --> SEARCH
    SEARCH -->|Ranked Suggestions| COMBO
    COMBO -->|Validated Selection| EDITOR
    EDITOR --> SERVICE
    SERVICE --> DOCTOR
```

### Specialization Components

| Component | Responsibility |
| --- | --- |
| `04_Specializations.sql` | Creates and populates the specialization directory. |
| `SpecializationSearch.cs` | Intelligent search ranking and spelling similarity calculations. |
| `SpecializationComboBox.cs` | Reusable specialization input and validation control. |
| `OverviewRepository.cs` | Retrieves active SQL specialization records and existing doctor values. |
| `EntityEditor.cs` | Integrates specialization selection into doctor registration and editing. |

### Database Compatibility

The existing `Doctors.Specialization` string column is retained for backward compatibility.

The specialization directory is stored separately in `dbo.Specializations`.

This avoids breaking existing doctor records, stored procedures, search filters, and reports.

The feature works without internet access once the specialization dataset has been imported into the local SQL Server database.

No paid API or additional NuGet package is required for specialization matching.

---

## Philippine Address Integration

SimplusClinic supports structured Philippine addresses through Philippine Standard Geographic Code (PSGC) location data.

The address selector provides cascading location selections:

```mermaid
flowchart TD
    A[Region] --> B[Province or applicable locality]
    B --> C[City or Municipality]
    C --> D[Barangay]
    D --> E[Street and House Information]
    E --> F[Complete Address]
```

The location hierarchy adapts to the available administrative divisions.

This reduces inconsistent address formatting and improves demographic record accuracy.

---

## Database Architecture

SimplusClinic uses Microsoft SQL Server as its primary persistence layer.

### Core Database Tables

| Table | Responsibility |
| --- | --- |
| `dbo.Patients` | Patient demographic and contact records. |
| `dbo.Doctors` | Doctor information and medical specialization. |
| `dbo.MedicalRecords` | Clinical diagnoses, treatments, and prescriptions. |
| `dbo.Appointments` | Appointment scheduling and confirmed outcomes. |
| `dbo.Specializations` | Philippine medical specialization reference directory. |

Authentication, audit, and historical records are maintained through additional database objects.

### Specialization Table

| Column | Data Type |
| --- | --- |
| `Id` | INT IDENTITY |
| `Name` | NVARCHAR(120) |
| `Division` | NVARCHAR(150) |
| `Society` | NVARCHAR(300) |
| `IsActive` | BIT |

### Database Integrity

- Primary and foreign key relationships.
- Unique professional license constraints.
- Parameterized SQL queries.
- Stored procedure-based writes.
- Transaction-based scheduling operations.
- Optimistic concurrency using SQL Server rowversion.
- Archive-safe relationships.
- SQL temporal history.
- Database-enforced appointment validation.
- Operation audit records.

All database operations are performed through ADO.NET using `Microsoft.Data.SqlClient`.

---

## Search and Filtering

SimplusClinic supports simultaneous filtering by:

- Record identifier.
- Patient name.
- Doctor name.
- Medical specialization.
- Professional license number.
- Archived record visibility.

Search queries use parameterized `LIKE` expressions and SQL joins.

Wildcard characters entered by users are treated literally. Search case sensitivity follows the configured database collation.

Name searches support individual name components, first-last order, full names, and last-first order.

Search requests use asynchronous database operations, input debouncing, and stale-request cancellation to maintain application responsiveness.

---

## Security and Authentication

The system separates authentication, authorization, and database access responsibilities.

Security features include:

- PBKDF2 password hashing.
- Parameterized SQL commands.
- Session expiration.
- Authentication validation.
- Database role permissions.
- Stored procedure-based write operations.
- Optimistic concurrency validation.
- Transaction rollback on failed database operations.
- Historical record preservation.

Only procedure-based writes are permitted for the configured `clinic_staff` database role where the supplied permissions are applied.

Database owners can bypass these protections and should not be used as deployment identities.

New stored procedures and tables must receive appropriate database permissions before deployment.

---

## Record Retention and Reporting Policy

Patient, doctor, and medical record deletion is implemented through archiving.

Appointments are cancelled rather than physically deleted.

References are never cascade-deleted.

Archiving a patient or doctor requires resolving all scheduled appointments, including overdue appointments, according to the installed database procedures.

Historical medical records can retain archived patient and doctor references.

Existing archived names remain visible when inspecting linked historical records.

Restoration uses the same optimistic concurrency checks as other update operations.

### Report Definitions

**Patients per doctor** refers to distinct active patients associated with a doctor through an active medical record or any non-cancelled appointment.

**Doctors per specialization** groups active doctors according to their recorded specialization.

Directory reports display active records by default. Patient and doctor management modules provide access to archived records.

---

## User Interface

SimplusClinic features a modern dark-themed Windows Forms interface.

### Design System

| Element | Color |
| --- | --- |
| Primary background | `#1E1E2E` |
| Secondary background | `#252538` |
| Primary accent | `#00ADB5` |
| Secondary accent | `#3A86FF` |
| Primary text | `#EEEEEE` |

### Interface Features

- Sidebar navigation.
- Live dashboard metrics.
- Custom window controls.
- Responsive resize borders.
- Rounded buttons.
- Styled DataGridView controls.
- Color-coded appointment statuses.
- Scrollable entity editors.
- Keyboard-focusable controls.
- Searchable ComboBoxes.
- Dynamic field generation.
- DPI scaling.
- Appointment confirmation dialogs.

Reusable presentation components reduce duplication across the patient, doctor, medical record, and appointment modules.

---

## Technology Stack

| Technology | Purpose |
| --- | --- |
| C# | Primary programming language |
| .NET 10 | Application runtime and development framework |
| Windows Forms | Desktop presentation framework |
| Microsoft SQL Server | Relational database management |
| T-SQL | Queries, stored procedures, and database rules |
| ADO.NET | Database connectivity and command execution |
| Microsoft.Data.SqlClient | SQL Server database driver |
| JSON | Structured reference datasets |
| PSGC | Philippine geographic reference data |
| Levenshtein Distance | Intelligent spelling similarity |
| Git and GitHub | Source control and version management |
| Visual Studio | Integrated development environment |

---

## Testing and Verification

Refer to [docs/VERIFICATION.md](docs/VERIFICATION.md) for documented verification procedures and outstanding checks.

The original authentication update was cross-compiled using the .NET 10 SDK on Linux and passed 42 console-based rule and service checks.

Subsequent appointment monitoring and specialization features have been implemented and manually tested during development.

### Verification Areas

- Authentication and session management.
- Patient and doctor CRUD operations.
- Medical record retention.
- Appointment interval validation.
- Scheduling conflict detection.
- Overdue appointment detection.
- Appointment outcome confirmation.
- Dashboard refresh.
- Specialization autocomplete.
- Fuzzy spelling suggestions.
- Invalid specialization rejection.
- SQL specialization persistence.
- Existing doctor record compatibility.
- Offline specialization lookup.
- Report filtering.
- Database concurrency.

Complete the supplied Windows acceptance checklist and live SQL integration checks before using the application with real clinical data.

Manual development testing does not constitute production certification or an independent security audit.

---

## Current Development Status

| Feature | Status |
| --- | --- |
| Authentication | Implemented |
| Patient management | Implemented |
| Doctor management | Implemented |
| Medical record management | Implemented |
| Appointment scheduling | Implemented |
| Scheduling conflict detection | Implemented |
| Live appointment dashboard | Implemented |
| Automatic appointment monitoring | Implemented |
| Appointment outcome confirmation | Implemented |
| Philippine address integration | Implemented |
| Philippine specialization directory | Implemented |
| Intelligent specialization autocomplete | Implemented |
| Fuzzy spelling correction | Implemented |
| Clinical reports | Implemented |
| SQL Server persistence | Implemented |

### Potential Future Enhancements

- Doctor availability and working-hour management.
- Intelligent appointment slot recommendations.
- Multiple specializations per doctor.
- Administrator-managed specialization directory.
- Database-enforced specialization foreign keys.
- Persistent appointment reminders.
- Expanded appointment outcome audit history.
- Dedicated notification center.
- Additional role-based permissions.
- Automated database migration management.
- Expanded integration and regression testing.

---

## Project Objective

SimplusClinic demonstrates the practical application of software architecture, object-oriented programming, relational database design, asynchronous programming, intelligent search algorithms, and desktop application development in a healthcare management environment.

Its modular architecture allows individual features to be maintained, tested, and extended without unnecessarily modifying unrelated system components.

The project is intended for academic demonstration and continued software development.

---

## Repository

**GitHub:** [Lamar101214/SimplusClinic](https://github.com/Lamar101214/SimplusClinic)

**Built with C#, .NET 10, Windows Forms, and Microsoft SQL Server.**

SimplusClinic — Simplifying clinical management through intelligent, reliable, and structured software solutions.
