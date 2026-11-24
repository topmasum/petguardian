"use client";

import { useRouter } from "next/navigation";
import { useEffect, useState, type FormEvent } from "react";
import { api, ApiError } from "@/lib/api";
import { useAuth } from "@/lib/auth";
import type { Profile, UserRole } from "@/lib/types";
import { AuthCard, FormMessage } from "@/components/AuthCard";
import { RequireAuth } from "@/components/RequireAuth";
import { Ball, Leash } from "@/components/Doodles";

const CHOICES: { role: UserRole; title: string; text: string; Icon: typeof Ball }[] = [
  { role: "Owner", title: "I have a pet", text: "Find and book care for my pet.", Icon: Ball },
  { role: "Caregiver", title: "I look after pets", text: "Offer walks, visits, stays or grooming.", Icon: Leash },
];

function OnboardingForm() {
  const router = useRouter();
  const { session, profile, refreshProfile } = useAuth();

  // Prefill from sign-up (this form only mounts in the browser, after the auth check).
  const [role, setRole] = useState<UserRole>(() => {
    try {
      return localStorage.getItem("pg-signup-role") === "Caregiver" ? "Caregiver" : "Owner";
    } catch {
      return "Owner";
    }
  });
  const [fullName, setFullName] = useState(
    () => profile?.fullName || (session?.user.user_metadata?.full_name as string | undefined) || "",
  );
  const [phone, setPhone] = useState("");
  const [city, setCity] = useState("Dhaka");
  const [area, setArea] = useState("");
  const [error, setError] = useState<ApiError | null>(null);
  const [busy, setBusy] = useState(false);

  // Already onboarded? Nothing to do here.
  useEffect(() => {
    if (profile?.isOnboarded) router.replace("/home");
  }, [profile, router]);

  async function onSubmit(e: FormEvent) {
    e.preventDefault();
    setBusy(true);
    setError(null);
    try {
      await api<Profile>("/profiles/me/onboarding", {
        method: "POST",
        body: { role, fullName: fullName.trim(), phoneNumber: phone.trim() || null, city: city.trim() || null, area: area.trim() || null },
      });
      try { localStorage.removeItem("pg-signup-role"); } catch {}
      await refreshProfile();
      router.replace("/home");
    } catch (err) {
      setError(err instanceof ApiError ? err : new ApiError(0, { title: "Something went wrong" }));
      setBusy(false);
    }
  }

  const fieldError = (name: string) => error?.field(name);

  return (
    <AuthCard title="Tell us about you" intro="You choose this once. It decides what you see in the app.">
      <form onSubmit={onSubmit} className="grid gap-5" noValidate>
        <fieldset>
          <legend className="mb-2 font-bold">I&rsquo;m here because</legend>
          <div className="grid gap-3 sm:grid-cols-2">
            {CHOICES.map(({ role: r, title, text, Icon }) => (
              <label
                key={r}
                className={`flex cursor-pointer flex-col gap-2 rounded-2xl p-4 ring-2 transition-colors has-[:focus-visible]:outline has-[:focus-visible]:outline-3 has-[:focus-visible]:outline-green ${
                  role === r ? "bg-mint ring-green" : "bg-surface ring-line hover:ring-heading"
                }`}
              >
                <input type="radio" name="role" value={r} checked={role === r} onChange={() => setRole(r)} className="sr-only" />
                <Icon className="h-9 w-9 text-green-ink" />
                <span className="text-lg font-extrabold text-heading">{title}</span>
                <span className="text-sm text-muted">{text}</span>
              </label>
            ))}
          </div>
        </fieldset>

        <div className="field">
          <label htmlFor="name">Full name</label>
          <input id="name" className="input" autoComplete="name" value={fullName} onChange={(e) => setFullName(e.target.value)} aria-invalid={!!fieldError("fullName")} />
          {fieldError("fullName") && <span className="error">{fieldError("fullName")}</span>}
        </div>
        <div className="field">
          <label htmlFor="phone">Phone number <span className="font-normal text-muted">(optional)</span></label>
          <input id="phone" type="tel" className="input" autoComplete="tel" placeholder="+8801XXXXXXXXX" value={phone} onChange={(e) => setPhone(e.target.value)} aria-invalid={!!fieldError("phoneNumber")} />
          {fieldError("phoneNumber") && <span className="error">{fieldError("phoneNumber")}</span>}
        </div>
        <div className="grid gap-4 sm:grid-cols-2">
          <div className="field">
            <label htmlFor="city">City{role === "Caregiver" && <span className="sr-only"> (required)</span>}</label>
            <input id="city" className="input" autoComplete="address-level2" value={city} onChange={(e) => setCity(e.target.value)} aria-invalid={!!fieldError("city")} />
            {fieldError("city") && <span className="error">{fieldError("city")}</span>}
          </div>
          <div className="field">
            <label htmlFor="area">Area</label>
            <input id="area" className="input" placeholder="e.g. Badda" value={area} onChange={(e) => setArea(e.target.value)} />
          </div>
        </div>

        {error && !error.problem.errors && <FormMessage>{error.message}</FormMessage>}
        <button type="submit" className="btn btn-primary" disabled={busy || !fullName.trim()}>
          {busy ? "Saving…" : role === "Caregiver" ? "Continue as a caregiver" : "Continue as a pet owner"}
        </button>
      </form>
    </AuthCard>
  );
}

export default function OnboardingPage() {
  return (
    <RequireAuth onboarded={false}>
      <OnboardingForm />
    </RequireAuth>
  );
}
