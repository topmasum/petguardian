# PetGuardian

A pet-care marketplace for Dhaka. Pet owners find verified caregivers for walks, visits, day care, boarding and grooming, book them, chat before the visit, and review each other when the job is done.

**Live demo:** https://petguardian-black.vercel.app

> The API runs on Render's free plan, which sleeps after 15 minutes without traffic. If the site is slow to load data, wait up to a minute for the API to wake up.

## What it does

**Pet owners**
- Add pets with a photo, breed, vaccination status and care notes
- Search caregivers by service, area, price and rating
- Book a caregiver for a date and time; the price is shown before booking
- Chat with the caregiver about a booking and get live notifications
- Review the caregiver after the service is completed

**Caregivers**
- Set up a profile with services, prices and weekly working hours
- Upload ID or certificates for verification (stored privately)
- Accept or decline requests, start and complete bookings
- Review the owner after the service

**Admins** (API only for now)
- Approve or reject caregiver verification
- Suspend and reactivate users
- Hide reviews and handle user reports; every admin action is logged

---

## Tech stack

| Part | Technology |
|---|---|
| Frontend | Next.js 16, React 19, TypeScript, Tailwind CSS 4 |
| Backend | ASP.NET Core (.NET 10), Entity Framework Core, FluentValidation, Serilog |
| Database | PostgreSQL on Supabase |
| Auth, storage, live updates | Supabase Auth, Supabase Storage, Supabase Realtime |
| Testing | xUnit (193 unit and integration tests) |
| Deployment | Docker on Render (API), Vercel (frontend) |

---

## How it works

```
Browser (Next.js on Vercel)
   │  sign-in / sign-up ────────────► Supabase Auth
   │  live chat & notifications ◄──── Supabase Realtime (read-only)
   │
   │  every data request, with the user's token
   ▼
ASP.NET Core API (Docker on Render)
   │  checks the token, role and account status on every request
   ▼
PostgreSQL + Storage (Supabase)
```

The browser never writes to the database directly. All reads and writes go through the API, which checks who the user is and what they are allowed to do. Supabase is used from the browser only for signing in and for receiving live updates.

### Some decisions worth mentioning

- **No double bookings.** A PostgreSQL exclusion constraint stops two active bookings from overlapping for the same caregiver, even if two requests arrive at the same moment.
- **Prices come from the server.** The client never sends a price. The API calculates it from the caregiver's service and the booking length.
- **Safe status changes.** Bookings follow a fixed flow (Pending → Accepted → In progress → Completed). Optimistic concurrency returns a clear error if two people change the same booking at once.
- **Secure by default.** Every endpoint requires a logged-in, active user unless it is explicitly marked public. Roles are read from the database, not from the token, and a suspended user is blocked on their next request.
- **Checked uploads.** Images and documents are checked by their actual file bytes, not their name. Verification documents are private and opened through links that expire after 10 minutes.
- **Row-level security** is enabled on every table. Realtime only gets read access to a user's own messages and notifications.
- **Unanswered requests expire.** A background job marks pending bookings as expired once their start time passes and tells the owner.

---

## Project structure

```
petguardian/
├── backend/
│   ├── src/
│   │   ├── PetGuardian.Domain/          entities, enums, business rules
│   │   ├── PetGuardian.Application/     services, DTOs, validators
│   │   ├── PetGuardian.Infrastructure/  EF Core, migrations, Supabase Storage
│   │   └── PetGuardian.API/             controllers, auth, background job
│   ├── tests/
│   │   ├── PetGuardian.UnitTests/
│   │   └── PetGuardian.IntegrationTests/
│   ├── database/                        storage buckets SQL, dev seed data
│   └── Dockerfile
├── frontend/
│   └── src/
│       ├── app/                         pages (Next.js App Router)
│       ├── components/
│       └── lib/                         API client, auth, Supabase client
└── documentation/
    ├── API_CONTRACT.md                  every endpoint, rule and error code
    └── DEPLOYMENT.md                    Render, Vercel and Supabase setup
```

---

## Run it locally

### Requirements
- .NET 10 SDK
- Node.js 20.9 or newer
- A Supabase project

### 1. Backend

Store your secrets with user-secrets (they are never committed):

```bash
cd backend/src/PetGuardian.API
dotnet user-secrets set "ConnectionStrings:Database" "Host=<pooler-host>;Port=5432;Database=postgres;Username=postgres.<project-ref>;Password=<password>;SSL Mode=Require"
dotnet user-secrets set "Supabase:SecretKey" "<your sb_secret_ key>"
```

Use the **Session pooler** connection details from Supabase (Connect → Session pooler). Set `Supabase:Url` in `appsettings.json` to your own project URL.

Apply the database migrations and run the API:

```bash
cd backend
dotnet ef database update --project src/PetGuardian.Infrastructure --startup-project src/PetGuardian.API
dotnet run --project src/PetGuardian.API
```

Then run `backend/database/storage_buckets.sql` once in the Supabase SQL Editor to create the storage buckets.

The API runs at `http://localhost:5153`. Check `http://localhost:5153/health/ready`; Swagger UI is at `/swagger` in development.

### 2. Frontend

```bash
cd frontend
npm install
cp .env.example .env.local
```

Fill in `.env.local`:

```
NEXT_PUBLIC_API_URL=http://localhost:5153/api/v1
NEXT_PUBLIC_SUPABASE_URL=https://<project-ref>.supabase.co
NEXT_PUBLIC_SUPABASE_PUBLISHABLE_KEY=<your sb_publishable_ key>
```

```bash
npm run dev
```

Open `http://localhost:3000`.

### 3. Tests

```bash
cd backend
dotnet test
```

---

## Deployment

- **API:** Docker web service on Render (root directory `backend`, health check `/health/ready`)
- **Frontend:** Vercel (root directory `frontend`)
- **Database, auth, storage:** Supabase

Step-by-step instructions, environment variables and a go-live checklist are in [documentation/DEPLOYMENT.md](documentation/DEPLOYMENT.md).

## API documentation

All endpoints, request rules, error codes and examples are in [documentation/API_CONTRACT.md](documentation/API_CONTRACT.md).

---

## Planned

- Admin dashboard in the frontend
- Password reset page
- Caregiver time-off management
- Better mobile navigation for signed-in users

## Author

**Masum Billah**
GitHub: [@topmasum](https://github.com/topmasum) · LinkedIn: [masum-billah-6b1813339](https://www.linkedin.com/in/masum-billah-6b1813339/)
