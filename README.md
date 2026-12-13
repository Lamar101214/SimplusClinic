<div align="center">
  <h1>SimplusClinic</h1>
  <p><strong>A Desktop Clinic Management System with Layered Clean Architecture and Role-Based Workflows</strong></p>
  <p>
    <a href="https://github.com/Lamar101214/SimplusClinic">Repository</a> ·
    <a href="#-architecture--project-structure">Architecture</a> ·
    <a href="#-run-on-your-computer">Setup</a>
  </p>
</div>

## Overview

**A streamlined desktop operations platform for outpatient clinics.** Built with C# (.NET Windows Forms) and Microsoft SQL Server, SimplusClinic centralizes patient records, doctor directories, medical histories, Philippine Standard Geographic Code (PSGC) address lookups, and live appointment monitoring into a cohesive, role-based desktop application.

## Collaborators

<div align="center">
  <table>
    <tr>
      <td align="center">
        <a href="https://github.com/Lamar101214">
          <img src="https://github.com/Lamar101214.png" width="100px;" alt="Laurenz Marion S. Talabucon"/><br />
          <sub><b>@Lamar101214</b></sub>
        </a>
      </td>
      <td align="center">
        <a href="https://github.com/Huyoa123">
          <img src="https://github.com/Huyoa123.png" width="100px;" alt="Aeirouz Q. Huyoa"/><br />
          <sub><b>@Huyoa123</b></sub>
        </a>
      </td>
      <td align="center">
        <a href="https://github.com/Uncletylr">
          <img src="https://github.com/Uncletylr.png" width="100px;" alt="Jofred Miguel B. Lacanilao"/><br />
          <sub><b>@Uncletylr</b></sub>
        </a>
      </td>
      <td align="center">
        <a href="https://github.com/chyloumerced662-a11y">
          <img src="https://github.com/chyloumerced662-a11y.png" width="100px;" alt="Chylou E. Merced"/><br />
          <sub><b>@chyloumerced662-a11y</b></sub>
        </a>
      </td>
    </tr>
  </table>
  <p>Developed by a four-member BSIT development team at STI College Balagtas.</p>
</div>

## Project Context

**Bachelor of Science in Information Technology** — Developed at STI College Balagtas.

## Architecture & Project Structure

SimplusClinic follows a multi-tier Clean Architecture separating business rules, data persistence, and presentation logic:

- **`src/SimplusClinic.Domain`** — Core entities (`Patient`, `Doctor`, `Appointment`, `MedicalRecord`), domain validation rules (`AppointmentRules`), and search criteria models.
- **`src/SimplusClinic.Application`** — Business services (`AuthenticationService`, `EntityService`, `LocationService`), repository interfaces, input validators, and credential hashing (`PasswordHasher`).
- **`src/SimplusClinic.Infrastructure`** — SQL Server data access repositories (`PatientRepository`, `DoctorRepository`, `AppointmentRepository`, `MedicalRecordRepository`, `OverviewRepository`) and database connection management (`DatabaseHelper`).
- **`src/SimplusClinic.WinForms`** — Custom-themed Windows Forms UI featuring live appointment monitoring (`AppointmentMonitorService`), interactive PSGC location selectors (`psgc.json`), doctor specialization search, and administrative reporting.
- **`Database/`** — Sequential SQL setup scripts (`01_CreateDatabase.sql` through `04_Specializations.sql` and `SimplusClinic_Database.sql`) for tables, stored procedures, permissions, and seed data.
- **`tests/SimplusClinic.Tests`** — Automated unit and integration test suite (`AuthTests.cs`, `AuthIntegration.cs`) alongside source verification scripts (`verify_source.py`).

## Core Features

- **Role-Based Workflows & Security:** Dedicated operational views and access controls for Clinic Administrators, Front-Desk Staff, and Physicians backed by hashed passwords and SQL stored procedures.
- **Live Appointment Monitoring:** Real-time scheduling, confirmation dialogs, and automated appointment status tracking (`AppointmentMonitorService`).
- **Patient & Medical Record Management:** End-to-end patient registration with built-in Philippine address lookup (`psgc.json`), doctor specialization directories, and consultation histories.
- **Administrative Overview & Reporting:** Clinic-wide metrics dashboard, user account management, and summary reporting (`ReportsPage.cs`).

## Run on your computer

### Prerequisites
- **Windows OS** with **.NET Desktop SDK**
- **Microsoft SQL Server** (LocalDB, Express, or Developer Edition)
- **Visual Studio** or **Visual Studio Code** (with C# Dev Kit)

