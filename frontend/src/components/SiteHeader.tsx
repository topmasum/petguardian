"use client";

import Link from "next/link";
import { usePathname, useRouter } from "next/navigation";
import { useEffect, useRef, useState } from "react";
import { useAuth } from "@/lib/auth";
import { Avatar } from "./Avatar";
import { Logo } from "./Logo";
import { ThemeToggle } from "./ThemeToggle";
import { NotificationBell } from "./NotificationBell";

const PUBLIC_LINKS = [
  { href: "/#services", label: "Services" },
  { href: "/#how", label: "How it works" },
  { href: "/#trust", label: "Safety" },
  { href: "/signup?role=caregiver", label: "Become a caregiver" },
];

const APP_LINKS: Record<string, { href: string; label: string }[]> = {
  Owner: [{ href: "/caregivers", label: "Find care" }, { href: "/pets", label: "My pets" }, { href: "/bookings", label: "Bookings" }, { href: "/messages", label: "Messages" }],
  Caregiver: [{ href: "/bookings", label: "Bookings" }, { href: "/messages", label: "Messages" }, { href: "/caregiver/setup", label: "My profile" }],
  Admin: [],
};

export function SiteHeader() {
  const { session, profile, loading, signOut } = useAuth();
  const router = useRouter();
  const pathname = usePathname();
  const [menuOpen, setMenuOpen] = useState(false);   // account menu
  const [navOpen, setNavOpen] = useState(false);     // mobile nav
  const menuRef = useRef<HTMLDivElement>(null);

  // Close menus on outside click / Escape.
  useEffect(() => {
    if (!menuOpen) return;
    const onClick = (e: MouseEvent) => { if (!menuRef.current?.contains(e.target as Node)) setMenuOpen(false); };
    const onKey = (e: KeyboardEvent) => e.key === "Escape" && setMenuOpen(false);
    document.addEventListener("mousedown", onClick);
    document.addEventListener("keydown", onKey);
    return () => { document.removeEventListener("mousedown", onClick); document.removeEventListener("keydown", onKey); };
  }, [menuOpen]);

  // Close the mobile nav after navigating.
  useEffect(() => { setNavOpen(false); }, [pathname]); // eslint-disable-line react-hooks/set-state-in-effect

  const signedIn = !!session;

  return (
    <header className="sticky top-0 z-30 border-b border-line bg-bg/85 backdrop-blur-md">
      <div className="mx-auto flex h-[72px] max-w-6xl items-center justify-between gap-4 px-5">
        <Logo href={signedIn ? "/home" : "/"} />

        {signedIn && profile?.role && (
          <nav className="hidden items-center gap-7 font-semibold text-ink md:flex" aria-label="App">
            {APP_LINKS[profile.role].map((l) => (
              <Link key={l.href} href={l.href} aria-current={pathname.startsWith(l.href) ? "page" : undefined} className={`rounded-md hover:text-green-ink ${pathname.startsWith(l.href) ? "text-green-ink" : ""}`}>{l.label}</Link>
            ))}
          </nav>
        )}

        {!signedIn && (
          <nav className="hidden items-center gap-7 font-semibold text-ink lg:flex" aria-label="Main">
            {PUBLIC_LINKS.map((l) => (
              <Link key={l.href} href={l.href} className="rounded-md hover:text-green-ink">{l.label}</Link>
            ))}
          </nav>
        )}

        <div className="flex items-center gap-3">
          <ThemeToggle />
          {loading ? (
            <span className="h-10 w-28" />
          ) : signedIn ? (
            <>
            {profile?.isOnboarded && <NotificationBell userId={profile.id} />}
            <div className="relative" ref={menuRef}>
              <button
                type="button"
                onClick={() => setMenuOpen((o) => !o)}
                aria-expanded={menuOpen}
                aria-haspopup="menu"
                className="flex items-center gap-2 rounded-full py-1 pl-1 pr-3 ring-1 ring-line hover:ring-heading"
              >
                <Avatar name={profile?.fullName || session.user.email || "?"} path={profile?.avatarPath} size={34} />
                <span className="hidden max-w-[10rem] truncate font-bold text-heading sm:inline">{profile?.fullName?.split(" ")[0] || "Account"}</span>
              </button>
              {menuOpen && (
                <div role="menu" className="card absolute right-0 mt-2 w-52 overflow-hidden p-1.5">
                  <MenuLink href="/home" onClick={() => setMenuOpen(false)}>Home</MenuLink>
                  {profile?.role && APP_LINKS[profile.role].map((l) => (
                    <MenuLink key={l.href} href={l.href} onClick={() => setMenuOpen(false)}>{l.label}</MenuLink>
                  ))}
                  <MenuLink href="/profile" onClick={() => setMenuOpen(false)}>Profile</MenuLink>
                  <button
                    role="menuitem"
                    type="button"
                    className="w-full rounded-xl px-3 py-2 text-left hover:bg-soft"
                    onClick={async () => { setMenuOpen(false); await signOut(); router.push("/"); }}
                  >
                    Sign out
                  </button>
                </div>
              )}
            </div>
            </>
          ) : (
            <>
              <Link href="/login" className="hidden rounded-full px-3 py-2 font-bold text-heading hover:text-green-ink sm:inline-block">Sign in</Link>
              <Link href="/signup" className="btn btn-primary hidden min-h-11 sm:inline-flex">Book a caregiver</Link>
              <button
                type="button"
                className="grid h-11 w-11 place-items-center rounded-full ring-1 ring-line lg:hidden"
                aria-expanded={navOpen}
                aria-controls="mobile-nav"
                aria-label="Menu"
                onClick={() => setNavOpen((o) => !o)}
              >
                <svg viewBox="0 0 24 24" className="h-5 w-5" fill="none" stroke="currentColor" strokeWidth="2.2" strokeLinecap="round" aria-hidden>
                  {navOpen ? <path d="M6 6l12 12M18 6 6 18" /> : <path d="M4 7h16M4 12h16M4 17h16" />}
                </svg>
              </button>
            </>
          )}
        </div>
      </div>

      {!signedIn && navOpen && (
        <nav id="mobile-nav" className="border-t border-line px-5 pb-5 pt-2 lg:hidden" aria-label="Mobile">
          {PUBLIC_LINKS.map((l) => (
            <Link key={l.href} href={l.href} className="block rounded-xl px-2 py-3 font-semibold hover:bg-soft">{l.label}</Link>
          ))}
          <div className="mt-3 flex gap-3">
            <Link href="/login" className="btn btn-quiet flex-1">Sign in</Link>
            <Link href="/signup" className="btn btn-primary flex-1">Book a caregiver</Link>
          </div>
        </nav>
      )}
    </header>
  );
}

function MenuLink({ href, onClick, children }: { href: string; onClick: () => void; children: React.ReactNode }) {
  return <Link role="menuitem" href={href} onClick={onClick} className="block rounded-xl px-3 py-2 hover:bg-soft">{children}</Link>;
}
