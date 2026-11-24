"use client";

import { usePathname, useRouter } from "next/navigation";
import { useEffect, type ReactNode } from "react";
import { useAuth } from "@/lib/auth";
import type { UserRole } from "@/lib/types";
import { Paw } from "./Doodles";

/**
 * Client-side guard for app pages. The API enforces every rule anyway;
 * this only sends people to the right page.
 */
export function RequireAuth({
  children,
  onboarded = true,
  roles,
}: {
  children: ReactNode;
  /** false for the onboarding page itself */
  onboarded?: boolean;
  roles?: UserRole[];
}) {
  const { loading, session, profile, profileError, refreshProfile, signOut } = useAuth();
  const router = useRouter();
  const pathname = usePathname();

  const needsLogin = !loading && !session;
  const needsOnboarding = !loading && !!session && !!profile && onboarded && !profile.isOnboarded;
  const wrongRole = !loading && !!profile?.role && !!roles && !roles.includes(profile.role);

  useEffect(() => {
    if (needsLogin) router.replace(`/login?next=${encodeURIComponent(pathname)}`);
    else if (needsOnboarding) router.replace("/onboarding");
    else if (wrongRole) router.replace("/home");
  }, [needsLogin, needsOnboarding, wrongRole, pathname, router]);

  if (!loading && session && !profile && profileError) {
    return (
      <div className="mx-auto grid max-w-md flex-1 content-center gap-4 px-5 py-24 text-center">
        <h1 className="text-2xl">We couldn&rsquo;t open your account</h1>
        <p className="text-muted">{profileError}</p>
        <div className="flex justify-center gap-3">
          <button type="button" className="btn btn-primary" onClick={() => void refreshProfile()}>
            Try again
          </button>
          <button type="button" className="btn btn-quiet" onClick={() => void signOut()}>
            Sign out
          </button>
        </div>
      </div>
    );
  }

  if (loading || needsLogin || needsOnboarding || wrongRole || (session && !profile)) {
    return (
      <div className="grid flex-1 place-items-center py-24" role="status">
        <Paw className="h-10 w-10 animate-pulse text-green" />
        <span className="sr-only">Loading</span>
      </div>
    );
  }
  return <>{children}</>;
}
