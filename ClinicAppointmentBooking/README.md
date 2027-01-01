# Clinic Appointment Booking System

## 1. Project Overview

Clinic Appointment Booking is an ASP.NET Core Web API project that allows patients to book appointments with doctors.

The system supports Admin, Doctor, and Patient roles.

## 2. Technologies Used

- ASP.NET Core Web API
- C#
- SQL Server
- Entity Framework Core
- JWT Authentication
- Swagger

## 3. Database ERD

The following diagram represents the database entities and their relationships.

![Clinic Appointment Booking ERD](docs/ERD.png)

## 4. Main Features

- Admin management
- Doctor registration and approval
- Patient registration and login
- Specialty management
- Appointment booking
- JWT authentication and authorization
- Password hashing

## 5. API Endpoints

Add your API endpoints here.

### Admin
- Add Admin
- Get Admins
- Update Admin
- Delete Admin

### Doctor
- Register Doctor
- Get Doctors
- Update Doctor
- Delete Doctor

### Patient
- Register Patient
- Get Patients
- Update Patient
- Delete Patient

### Appointment
- Book Appointment
- Get Appointments
- Update Appointment
- Cancel Appointment

## 6. Authentication

The project uses JWT Bearer Authentication.

Passwords are hashed before being stored in the database.

## 7. Setup and Run Instructions

1. Clone the repository.
2. Open the solution in Visual Studio.
3. Configure the SQL Server connection string using User Secrets.
4. Open Package Manager Console.
5. Run the database migrations:

```powershell
Update-Database
```

6. Run the project.
7. Open Swagger to test the API.

## 8. User Stories / Backlog

| User Story | Status |
|---|---|
| Admin can manage doctors | Complete |
| Admin can manage specialties | Complete |
| Doctor can register | Complete |
| Patient can register | Complete |
| Users can log in using JWT | Complete |
| Passwords are securely hashed | Complete |
| Patients can book appointments | Incomplete |
| Patients can view their appointments | Incomplete |
| Doctors can view their appointments | Incomplete |
| Admin can view appointment reports | Incomplete |

## 9. Demo Test Accounts

Add test account emails and safe demo credentials here before submission.

Do not include personal passwords, production credentials, or JWT secrets.

## 10. GitHub Repository

[ClinicAppointmentBooking](https://github.com/alaawer124-oss/ClinicAppointmentBooking)