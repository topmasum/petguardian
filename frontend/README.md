# PetGuardian frontend (Next.js)

## Run locally

```powershell
cd frontend
npm install
copy .env.example .env.local   # then fill in the values (all public)
npm run dev                    # http://localhost:3000
```

The backend API must be running at the URL in `NEXT_PUBLIC_API_URL` (default `http://localhost:5153/api/v1`).

## How it fits together

- **Sign-in / sign-up**: Supabase Auth in the browser (`src/lib/supabase.ts`).
- **All data**: our ASP.NET Core API, called with the user's token (`src/lib/api.ts`). The frontend never reads or writes the database directly.
- **Session + profile**: `src/lib/auth.tsx` (`useAuth()`), guarded pages use `<RequireAuth>`.
- **Design tokens**: `src/app/globals.css` (`@theme`). Fonts are bundled with `@fontsource`, so no external font requests.
- API reference: `../documentation/API_CONTRACT.md`.
