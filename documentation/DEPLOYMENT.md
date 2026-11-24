# PetGuardian deployment

| Part | Where | Notes |
|---|---|---|
| Backend API (ASP.NET Core, .NET 10) | **Render**, Docker web service | `backend/Dockerfile` |
| Frontend (Next.js) | **Vercel** | built by the frontend developer |
| Database, Auth, Storage, Realtime | **Supabase** | the same project as development |

## 1. Render: create the API service

1. Go to render.com, **New > Web Service**, connect GitHub and pick `topmasum/petguardian`.
2. Settings:

   | Field | Value |
   |---|---|
   | Language / Runtime | **Docker** |
   | Branch | `main` |
   | Root Directory | `backend` |
   | Dockerfile Path | `./Dockerfile` (relative to `backend`) |
   | Instance type | Free (sleeps after 15 min idle; the first request then takes a while) |
   | Health Check Path | `/health/ready` |

3. **Environment variables** (Advanced > Environment). In ASP.NET Core, `__` (two underscores) means a nested setting.

   | Key | Value |
   |---|---|
   | `ConnectionStrings__Database` | the same connection string as in user-secrets (Supabase **Session pooler**, .NET format) |
   | `Supabase__SecretKey` | `sb_secret_...` |
   | `Cors__AllowedOrigins__0` | `https://<frontend>.vercel.app` (exact origin, no trailing `/`) |
   | `Cors__AllowedOrigins__1` | `http://localhost:3000` (optional, for local frontend development against the live API) |
   | `Swagger__Enabled` | `true` only while you want the Swagger UI online, otherwise leave it out |

   `Supabase__Url` and `Supabase__JwtAudience` are already in `appsettings.json` (they are not secret).
   `PORT` is set by Render; the container listens on it automatically.

4. **Create Web Service**. When the deploy finishes, check:
   - `https://<service>.onrender.com/health` returns `Healthy`
   - `https://<service>.onrender.com/health/ready` returns `Healthy` (the database connection works)

## 2. Supabase settings for production

- **Auth > URL Configuration**: set **Site URL** to the Vercel URL, and add it to **Redirect URLs** (needed for email confirmation and password reset links).
- Storage buckets: already created by `backend/database/storage_buckets.sql`.
- Realtime: already enabled for `messages` and `notifications` by the migrations.

## 3. Vercel (frontend) environment variables

| Key | Value |
|---|---|
| `NEXT_PUBLIC_API_URL` | `https://<service>.onrender.com/api/v1` |
| `NEXT_PUBLIC_SUPABASE_URL` | `https://dvyxubxyrkjzkdiigpuu.supabase.co` |
| `NEXT_PUBLIC_SUPABASE_PUBLISHABLE_KEY` | `sb_publishable_...` (public by design) |

The frontend must **never** get the secret key or the database password.

## 4. Database migrations

The migrations are already applied to the Supabase database. For a future migration, run it from a developer machine **before** deploying the code that needs it:

```powershell
cd backend
dotnet ef migrations add <Name> --project src/PetGuardian.Infrastructure --startup-project src/PetGuardian.API --output-dir Persistence/Migrations
dotnet ef database update --project src/PetGuardian.Infrastructure --startup-project src/PetGuardian.API
```

Add only columns or tables that the running version can ignore, so the old version keeps working until Render finishes the new deploy.

## 5. Go-live security checklist

- [ ] **Reset the Supabase database password** (it was shared during development). Then update `ConnectionStrings__Database` on Render and in your local user-secrets.
- [ ] **Delete or change the test users** (`owner.rahim`, `owner.nadia`, `caregiver.karim`, `caregiver.sumi`, `admin@example.com`, `new.user`): their passwords were shared during development. Create the real admin account and set its role in SQL:
      `UPDATE public.profiles SET role = 'Admin' WHERE email = '<real admin email>';`
- [ ] If the secret key was ever shown or pasted anywhere, create a new one in Supabase (**Settings > API Keys**), update Render, then delete the old one.
- [ ] `Cors__AllowedOrigins__0` is the exact Vercel URL (no `*`).
- [ ] `Swagger__Enabled` is not set (or `false`).
- [ ] Supabase **Database > Backups**: the free plan keeps daily backups for a limited time. For an extra copy, run `pg_dump` with the connection string from time to time.
- [ ] Check that RLS is still enabled on every table (`SELECT tablename, rowsecurity FROM pg_tables WHERE schemaname = 'public';` should show `true` everywhere).

## 6. Troubleshooting

| Symptom | Cause |
|---|---|
| Deploy fails with "No open ports detected" | the container didn't start; open **Logs** and look for the exception (usually a missing environment variable) |
| `/health/ready` is `Unhealthy` | wrong `ConnectionStrings__Database`, or the password was reset and not updated |
| Browser shows a CORS error | `Cors__AllowedOrigins__0` doesn't exactly match the frontend origin |
| Uploads return 500 | `Supabase__SecretKey` is missing or wrong (the log line names it) |
| First request after a while is slow | the free instance was asleep (normal) |
