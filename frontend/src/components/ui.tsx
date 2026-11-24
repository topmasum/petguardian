import Link from "next/link";
import type { ReactNode } from "react";
import type { BookingStatus } from "@/lib/types";
import { STATUS_LABELS } from "@/lib/types";
import { Paw } from "./Doodles";

export function PageHeader({ title, intro, action }: { title: string; intro?: ReactNode; action?: ReactNode }) {
  return (
    <div className="flex flex-wrap items-end justify-between gap-4">
      <div>
        <h1 className="text-[clamp(2rem,4vw,2.7rem)]">{title}</h1>
        {intro && <p className="mt-2 max-w-2xl text-muted">{intro}</p>}
      </div>
      {action}
    </div>
  );
}

export function Page({ children, narrow }: { children: ReactNode; narrow?: boolean }) {
  return <div className={`mx-auto w-full ${narrow ? "max-w-3xl" : "max-w-6xl"} px-5 py-12`}>{children}</div>;
}

export function Loading({ label = "Loading" }: { label?: string }) {
  return (
    <div className="grid place-items-center py-20" role="status">
      <Paw className="h-9 w-9 animate-pulse text-green" />
      <span className="sr-only">{label}</span>
    </div>
  );
}

export function EmptyState({ title, text, action }: { title: string; text: string; action?: ReactNode }) {
  return (
    <div className="rounded-[24px] bg-soft px-6 py-14 text-center ring-1 ring-line">
      <span className="mx-auto grid h-14 w-14 place-items-center rounded-2xl bg-mint text-green-ink"><Paw className="h-7 w-7" /></span>
      <h2 className="mt-4 text-xl">{title}</h2>
      <p className="mx-auto mt-2 max-w-md text-muted">{text}</p>
      {action && <div className="mt-5 flex justify-center">{action}</div>}
    </div>
  );
}

export function ErrorBox({ message, onRetry }: { message: string; onRetry?: () => void }) {
  return (
    <div role="alert" className="rounded-2xl bg-[#fdecee] px-5 py-4 text-bad">
      <p>{message}</p>
      {onRetry && <button type="button" className="btn-link btn mt-2 text-bad" onClick={onRetry}>Try again</button>}
    </div>
  );
}

const STATUS_STYLE: Record<BookingStatus, string> = {
  Pending: "bg-[#fff4d6] text-[#7a5300]",
  Accepted: "bg-mint text-green-ink",
  InProgress: "bg-[#e2ecff] text-[#2848a8]",
  Completed: "bg-soft text-heading ring-1 ring-line",
  Rejected: "bg-[#fdecee] text-bad",
  Cancelled: "bg-[#fdecee] text-bad",
  Expired: "bg-soft text-muted ring-1 ring-line",
};

export function StatusBadge({ status }: { status: BookingStatus }) {
  return <span className={`inline-block rounded-full px-3 py-1 text-sm font-bold ${STATUS_STYLE[status]}`}>{STATUS_LABELS[status]}</span>;
}

export function Stars({ value, count }: { value: number; count?: number }) {
  if (count === 0) return <span className="text-sm text-muted">New, no reviews yet</span>;
  return (
    <span className="inline-flex items-center gap-1 text-sm">
      <svg viewBox="0 0 20 20" className="h-4 w-4 text-[#f2a91e]" fill="currentColor" aria-hidden><path d="m10 1.8 2.5 5.2 5.7.8-4.1 4 1 5.6L10 14.7l-5.1 2.7 1-5.6-4.1-4 5.7-.8Z" /></svg>
      <span className="font-bold text-heading">{value.toFixed(1)}</span>
      {count !== undefined && <span className="text-muted">({count} {count === 1 ? "review" : "reviews"})</span>}
    </span>
  );
}

export function BackLink({ href, children }: { href: string; children: ReactNode }) {
  return (
    <Link href={href} className="inline-flex items-center gap-1 rounded-md font-semibold text-muted hover:text-heading">
      <svg viewBox="0 0 20 20" className="h-4 w-4" fill="none" stroke="currentColor" strokeWidth="2.2" strokeLinecap="round" aria-hidden><path d="M12.5 4.5 7 10l5.5 5.5" /></svg>
      {children}
    </Link>
  );
}
