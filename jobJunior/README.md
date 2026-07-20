# JobJunior

A full-stack job board application for **junior hi-tech job seekers** — helping first-timers find their first step in tech.

---

## Tech Stack

| Layer | Technology |
|-------|-----------|
| Frontend | Angular 17+ (Standalone Components) |
| Backend | ASP.NET Core 8.0 REST API |
| Database | SQL Server + Entity Framework Core |
| Styling | CSS Variables + Responsive Design |

---

## Features

- Browse junior hi-tech job listings
- Filter jobs by category and sub-category
- User registration and login
- Personalized job feed based on user preferences
- User profile management (update details, CV)
- Session state management

---

## Project Structure

```
jobJunior/
├── jobJunior/               # Angular frontend (port 4200)
│   └── src/app/
│       ├── component/
│       │   ├── pages/       # jobs-board, login, user-profile
│       │   └── features/    # job, filters, auth-buttons, user-connected
│       ├── models/          # TypeScript interfaces
│       └── services/        # HTTP + session services
│
└── jobJuniorServer/         # ASP.NET Core backend (port 5000/7000)
    ├── Controllers/         # Users, Jobs, Categories, Employers...
    ├── Models/              # EF Core entities
    ├── DTOs/                # Request/Response DTOs
    ├── Data/                # AppDbContext + SeedData
    └── Migrations/
```

---

## Getting Started

### Prerequisites
- Node.js 18+
- .NET 8 SDK
- SQL Server (local)

### Backend
```bash
cd jobJuniorServer
dotnet restore
dotnet ef database update
dotnet run
```

### Frontend
```bash
cd jobJunior
npm install
ng serve -o
```

---

## API Endpoints

| Method | Endpoint | Description |
|--------|----------|-------------|
| GET | `/api/jobs` | All jobs |
| GET | `/api/categories` | All categories + subcategories |
| POST | `/api/users` | Register user |
| POST | `/api/users/login` | Login |
| GET | `/api/users/{id}` | Get user with settings |
| PUT | `/api/users/{id}` | Update user |

---

## Seed Data

The database is seeded automatically on first run with:
- 6 hi-tech categories (פיתוח, עיצוב מוצר, דאטה ו-AI, DevOps, סייבר, ניהול מוצר)
- 6 employers (Wix, Monday, Fiverr, Amdocs, Elementor, Taboola)
- 13 junior job listings — all entry-level, no experience required

---

## Notes

> ⚠️ Passwords are stored as plain text — **not production ready**. Hash with BCrypt before deploying.

- Email uniqueness is enforced at the database level (unique index)
- CORS is configured for `localhost:4200`

To build the project run:

```bash
ng build
```

This will compile your project and store the build artifacts in the `dist/` directory. By default, the production build optimizes your application for performance and speed.

## Running unit tests

To execute unit tests with the [Karma](https://karma-runner.github.io) test runner, use the following command:

```bash
ng test
```

## Running end-to-end tests

For end-to-end (e2e) testing, run:

```bash
ng e2e
```

Angular CLI does not come with an end-to-end testing framework by default. You can choose one that suits your needs.

## Additional Resources

For more information on using the Angular CLI, including detailed command references, visit the [Angular CLI Overview and Command Reference](https://angular.dev/tools/cli) page.
