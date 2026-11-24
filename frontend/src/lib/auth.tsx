"use client";

import { createContext, useCallback, useContext, useEffect, useState, type ReactNode } from "react";
import type { Session } from "@supabase/supabase-js";
import { supabase } from "./supabase";
import { api, ApiError } from "./api";
import type { Profile } from "./types";

interface AuthState {
  /** true until the first session check finishes */
  loading: boolean;
  session: Session | null;
  profile: Profile | null;
  /** Why the profile couldn't be loaded (server down, account suspended...). */
  profileError: string | null;
  /** Reload the profile from the API (after onboarding, edits, avatar change). */
  refreshProfile: () => Promise<Profile | null>;
  signOut: () => Promise<void>;
}

const AuthContext = createContext<AuthState | null>(null);

export function AuthProvider({ children }: { children: ReactNode }) {
  const [loading, setLoading] = useState(true);
  const [session, setSession] = useState<Session | null>(null);
  const [profile, setProfile] = useState<Profile | null>(null);
  const [profileError, setProfileError] = useState<string | null>(null);

  const refreshProfile = useCallback(async () => {
    try {
      const p = await api<Profile>("/profiles/me");
      setProfile(p);
      setProfileError(null);
      return p;
    } catch (e) {
      setProfile(null);
      if (e instanceof ApiError && e.status === 403) {
        setProfileError("This account is suspended. Contact PetGuardian support if you think this is a mistake.");
      } else if (e instanceof ApiError && e.status === 401) {
        setProfileError("Your session has ended. Please sign in again.");
      } else {
        setProfileError(e instanceof Error ? e.message : "Couldn't load your profile.");
      }
      return null;
    }
  }, []);

  useEffect(() => {
    let active = true;

    supabase.auth.getSession().then(async ({ data }) => {
      if (!active) return;
      setSession(data.session);
      if (data.session) await refreshProfile();
      if (active) setLoading(false);
    });

    const { data: sub } = supabase.auth.onAuthStateChange((event, newSession) => {
      setSession(newSession);
      if (event === "SIGNED_OUT") {
        setProfile(null);
        setProfileError(null);
      }
      if (event === "SIGNED_IN") void refreshProfile();
    });

    return () => {
      active = false;
      sub.subscription.unsubscribe();
    };
  }, [refreshProfile]);

  const signOut = useCallback(async () => {
    await supabase.auth.signOut();
    setProfile(null);
    setProfileError(null);
  }, []);

  return (
    <AuthContext.Provider value={{ loading, session, profile, profileError, refreshProfile, signOut }}>
      {children}
    </AuthContext.Provider>
  );
}

export function useAuth() {
  const ctx = useContext(AuthContext);
  if (!ctx) throw new Error("useAuth must be used inside <AuthProvider>");
  return ctx;
}
