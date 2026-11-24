import type { ReactNode } from "react";
import { CatFace, DogFace } from "./Doodles";

/** Shared frame for sign-in, sign-up and onboarding. */
export function AuthCard({ title, intro, children }: { title: string; intro?: ReactNode; children: ReactNode }) {
  return (
    <div className="flex flex-1 justify-center bg-soft px-5 py-12 sm:py-16">
      <div className="relative w-full max-w-md">
        <DogFace className="absolute -top-10 left-6 h-12 w-12 -rotate-6 text-green-ink" />
        <CatFace className="absolute -top-9 right-8 h-11 w-11 rotate-6 text-green-ink" />
        <div className="card relative p-6 sm:p-8">
          <h1 className="text-3xl">{title}</h1>
          {intro && <p className="mt-2 text-muted">{intro}</p>}
          <div className="mt-6">{children}</div>
        </div>
      </div>
    </div>
  );
}

export function FormMessage({ tone = "bad", children }: { tone?: "bad" | "ok"; children: ReactNode }) {
  return (
    <p
      role={tone === "bad" ? "alert" : "status"}
      className={`rounded-2xl px-4 py-3 text-[0.95rem] ${tone === "bad" ? "bg-[#fdecee] text-bad" : "bg-mint text-green-ink"}`}
    >
      {children}
    </p>
  );
}
