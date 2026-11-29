"use client";

import Link from "next/link";
import { useRouter, useSearchParams } from "next/navigation";
import { Suspense, useState, type FormEvent } from "react";
import { supabase } from "@/lib/supabase";
import { useAuth } from "@/lib/auth";
import { AuthCard, FormMessage } from "@/components/AuthCard";

function LoginForm() {
  const router = useRouter();
  const params = useSearchParams();
  const { refreshProfile } = useAuth();
  const [email, setEmail] = useState("");
  const [password, setPassword] = useState("");
  const [error, setError] = useState<string | null>(null);
  const [busy, setBusy] = useState(false);

  async function onSubmit(e: FormEvent) {
    e.preventDefault();
    setBusy(true);
    setError(null);

    const { error } = await supabase.auth.signInWithPassword({ email: email.trim(), password });
    if (error) {
      setBusy(false);
      setError(
        error.message.toLowerCase().includes("email not confirmed")
          ? "Confirm your email first. We sent you a link when you signed up."
          : "That email and password don't match. Check them and try again.",
      );
      return;
    }

    const profile = await refreshProfile();
    const next = params.get("next");
    router.replace(profile && !profile.isOnboarded ? "/onboarding" : next && next.startsWith("/") && !next.startsWith("//") ? next : "/home");
  }

  return (
    <AuthCard title="Welcome back" intro="Sign in to see your bookings and messages.">
      <form onSubmit={onSubmit} className="grid gap-4" noValidate>
        <div className="field">
          <label htmlFor="email">Email</label>
          <input id="email" type="email" className="input" autoComplete="email" required value={email} onChange={(e) => setEmail(e.target.value)} />
        </div>
        <div className="field">
          <label htmlFor="password">Password</label>
          <input id="password" type="password" className="input" autoComplete="current-password" required value={password} onChange={(e) => setPassword(e.target.value)} />
        </div>
        {error && <FormMessage>{error}</FormMessage>}
        <button type="submit" className="btn btn-primary mt-1" disabled={busy || !email || !password}>
          {busy ? "Signing in…" : "Sign in"}
        </button>
        <p className="text-center text-muted">
          New here? <Link href="/signup" className="btn-link">Create an account</Link>
        </p>
      </form>
    </AuthCard>
  );
}

export default function LoginPage() {
  return (
    <Suspense>
      <LoginForm />
    </Suspense>
  );
}
