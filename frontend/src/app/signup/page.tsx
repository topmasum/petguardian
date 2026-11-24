"use client";

import Link from "next/link";
import { useRouter, useSearchParams } from "next/navigation";
import { Suspense, useState, type FormEvent } from "react";
import { supabase } from "@/lib/supabase";
import { AuthCard, FormMessage } from "@/components/AuthCard";

function SignupForm() {
  const router = useRouter();
  const params = useSearchParams();
  const wantsCaregiver = params.get("role") === "caregiver";

  const [fullName, setFullName] = useState("");
  const [email, setEmail] = useState("");
  const [password, setPassword] = useState("");
  const [error, setError] = useState<string | null>(null);
  const [sentTo, setSentTo] = useState<string | null>(null);
  const [busy, setBusy] = useState(false);

  async function onSubmit(e: FormEvent) {
    e.preventDefault();
    if (password.length < 8) {
      setError("Use at least 8 characters for your password.");
      return;
    }
    setBusy(true);
    setError(null);

    // Remember the choice for the onboarding step.
    try { localStorage.setItem("pg-signup-role", wantsCaregiver ? "Caregiver" : "Owner"); } catch {}

    const { data, error } = await supabase.auth.signUp({
      email: email.trim(),
      password,
      options: {
        data: { full_name: fullName.trim() },
        emailRedirectTo: `${window.location.origin}/login`,
      },
    });
    setBusy(false);

    if (error) {
      setError(error.message);
      return;
    }
    if (data.session) router.replace("/onboarding");   // email confirmation is off
    else setSentTo(email.trim());                        // email confirmation is on
  }

  if (sentTo) {
    return (
      <AuthCard title="Check your inbox">
        <FormMessage tone="ok">
          We sent a confirmation link to <strong>{sentTo}</strong>. Open it, then sign in to finish setting up.
        </FormMessage>
        <Link href="/login" className="btn btn-quiet mt-5 w-full">Go to sign in</Link>
      </AuthCard>
    );
  }

  return (
    <AuthCard
      title={wantsCaregiver ? "Join as a caregiver" : "Create your account"}
      intro={wantsCaregiver ? "After this you'll set up your services, prices and hours." : "It takes a minute. You can add your pets right after."}
    >
      <form onSubmit={onSubmit} className="grid gap-4" noValidate>
        <div className="field">
          <label htmlFor="name">Your name</label>
          <input id="name" className="input" autoComplete="name" required maxLength={100} value={fullName} onChange={(e) => setFullName(e.target.value)} />
        </div>
        <div className="field">
          <label htmlFor="email">Email</label>
          <input id="email" type="email" className="input" autoComplete="email" required value={email} onChange={(e) => setEmail(e.target.value)} />
        </div>
        <div className="field">
          <label htmlFor="password">Password</label>
          <input id="password" type="password" className="input" autoComplete="new-password" required minLength={8} value={password} onChange={(e) => setPassword(e.target.value)} aria-describedby="pw-hint" />
          <span id="pw-hint" className="hint">At least 8 characters.</span>
        </div>
        {error && <FormMessage>{error}</FormMessage>}
        <button type="submit" className="btn btn-primary mt-1" disabled={busy || !fullName.trim() || !email || !password}>
          {busy ? "Creating account…" : "Create account"}
        </button>
        <p className="text-center text-muted">
          Already have an account? <Link href="/login" className="btn-link">Sign in</Link>
        </p>
      </form>
    </AuthCard>
  );
}

export default function SignupPage() {
  return (
    <Suspense>
      <SignupForm />
    </Suspense>
  );
}
