"use client";

import Link from "next/link";
import { useAuth } from "@/lib/auth";
import { RequireAuth } from "@/components/RequireAuth";
import { Avatar } from "@/components/Avatar";
import { Ball, Bowl, Leash, Paw } from "@/components/Doodles";
import type { UserRole } from "@/lib/types";

type Item = { title: string; text: string; href?: string; Icon: typeof Ball };

const NEXT_STEPS: Record<UserRole, Item[]> = {
  Owner: [
    { title: "Your pets", text: "Name, breed, habits and anything a sitter should know.", href: "/pets", Icon: Ball },
    { title: "Find a caregiver", text: "Search by service, area, price and rating.", href: "/caregivers", Icon: Leash },
    { title: "Your bookings", text: "Requests, upcoming visits and past care.", href: "/bookings", Icon: Bowl },
  ],
  Caregiver: [
    { title: "Set up your profile", text: "Bio, experience, documents, and send it for checking.", href: "/caregiver/setup", Icon: Paw },
    { title: "Services and prices", text: "Choose what you offer and what it costs.", href: "/caregiver/setup", Icon: Leash },
    { title: "Weekly hours", text: "Owners can only book you inside these times.", href: "/caregiver/setup", Icon: Bowl },
    { title: "Booking requests", text: "Accept, decline, start and complete bookings.", href: "/bookings", Icon: Ball },
  ],
  Admin: [
    { title: "Review caregivers", text: "Approve or reject new verification requests.", Icon: Paw },
    { title: "Reports", text: "Things users flagged for a closer look.", Icon: Leash },
  ],
};

function HomeContent() {
  const { profile } = useAuth();
  if (!profile?.role) return null;
  const firstName = profile.fullName.split(" ")[0] || "there";

  return (
    <div className="mx-auto w-full max-w-6xl px-5 py-14">
      <div className="flex items-center gap-4">
        <Avatar name={profile.fullName} path={profile.avatarPath} size={64} />
        <div>
          <h1 className="text-[clamp(2rem,4vw,2.8rem)]">Hi {firstName}</h1>
          <p className="text-muted">
            {profile.role === "Owner" && "Here's where your pets' care lives."}
            {profile.role === "Caregiver" && "Finish these and our team will review your profile."}
            {profile.role === "Admin" && "Here's what needs your attention."}
          </p>
        </div>
      </div>

      <ul className="mt-10 grid gap-4 md:grid-cols-3">
        {NEXT_STEPS[profile.role].map(({ title, text, href, Icon }) => {
          const body = (
            <>
              <span className="grid h-12 w-12 place-items-center rounded-2xl bg-mint text-green-ink"><Icon className="h-7 w-7" /></span>
              <h2 className="mt-3 text-xl">{title}</h2>
              <p className="mt-1 text-muted">{text}</p>
              {!href && <span className="mt-3 inline-block rounded-full bg-soft px-3 py-1 text-sm text-muted ring-1 ring-line">Coming in the next update</span>}
            </>
          );
          return (
            <li key={title}>
              {href ? (
                <Link href={href} className="card block h-full p-6 transition-transform hover:-translate-y-1">{body}</Link>
              ) : (
                <div className="card h-full p-6">{body}</div>
              )}
            </li>
          );
        })}
      </ul>

      <p className="mt-8">
        <Link href="/profile" className="btn-link">Edit your profile and photo</Link>
      </p>
    </div>
  );
}

export default function HomePage() {
  return (
    <RequireAuth>
      <HomeContent />
    </RequireAuth>
  );
}
