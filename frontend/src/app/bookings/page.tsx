"use client";

import Link from "next/link";
import { useState } from "react";
import { useAuth } from "@/lib/auth";
import { useApi } from "@/lib/useApi";
import { formatDate, formatTaka, formatTime } from "@/lib/format";
import type { BookingStatus, BookingSummary, PagedResult } from "@/lib/types";
import { SERVICE_LABELS } from "@/lib/types";
import { RequireAuth } from "@/components/RequireAuth";
import { EmptyState, ErrorBox, Loading, Page, PageHeader, StatusBadge } from "@/components/ui";

const TABS: { label: string; status?: BookingStatus }[] = [
  { label: "All" },
  { label: "Waiting", status: "Pending" },
  { label: "Confirmed", status: "Accepted" },
  { label: "Now", status: "InProgress" },
  { label: "Completed", status: "Completed" },
  { label: "Cancelled", status: "Cancelled" },
];

function BookingsList() {
  const { profile } = useAuth();
  const isCaregiver = profile?.role === "Caregiver";
  const [tab, setTab] = useState(0);
  const [page, setPage] = useState(1);
  const status = TABS[tab].status;
  const { data, error, loading, reload } = useApi<PagedResult<BookingSummary>>(
    `/bookings?page=${page}&pageSize=10${status ? `&status=${status}` : ""}`,
  );

  return (
    <Page>
      <PageHeader
        title="Bookings"
        intro={isCaregiver ? "Requests from owners and your upcoming care." : "Your requests, upcoming care and past bookings."}
        action={!isCaregiver ? <Link href="/caregivers" className="btn btn-primary">Book a caregiver</Link> : undefined}
      />

      <div className="mt-8 flex gap-2 overflow-x-auto pb-1" role="tablist" aria-label="Filter by status">
        {TABS.map((t, i) => (
          <button
            key={t.label}
            type="button"
            role="tab"
            aria-selected={tab === i}
            onClick={() => { setTab(i); setPage(1); }}
            className={`shrink-0 rounded-full px-4 py-2 font-semibold ring-1 ${tab === i ? "bg-navy text-on-navy ring-navy" : "ring-line hover:ring-heading"}`}
          >
            {t.label}
          </button>
        ))}
      </div>

      <div className="mt-6">
        {loading && !data && <Loading />}
        {error && <ErrorBox message={error} onRetry={reload} />}
        {data && data.items.length === 0 && (
          <EmptyState
            title="Nothing here yet"
            text={isCaregiver ? "When an owner books you, the request shows up here." : "Find someone nearby and send your first request."}
            action={!isCaregiver ? <Link href="/caregivers" className="btn btn-primary">Find a caregiver</Link> : undefined}
          />
        )}
        {data && data.items.length > 0 && (
          <ul className="grid gap-4">
            {data.items.map((b) => (
              <li key={b.id}>
                <Link href={`/bookings/${b.id}`} className="card flex flex-wrap items-center gap-x-6 gap-y-3 p-5 transition-transform hover:-translate-y-0.5">
                  <div className="w-20 shrink-0 rounded-2xl bg-mint py-2 text-center text-green-ink">
                    <span className="block text-sm font-bold">{formatDate(b.startsAt).split(" ")[0]}</span>
                    <span className="block text-2xl font-extrabold leading-none">{formatDate(b.startsAt).split(" ")[1]}</span>
                    <span className="block text-sm font-bold">{formatDate(b.startsAt).split(" ")[2]}</span>
                  </div>
                  <div className="min-w-0 flex-1">
                    <h2 className="text-lg">{SERVICE_LABELS[b.serviceType]} for {b.petNames.join(", ")}</h2>
                    <p className="text-muted">
                      {formatTime(b.startsAt)} to {formatTime(b.endsAt)}, {isCaregiver ? `owner ${b.ownerName}` : `with ${b.caregiverName}`}
                    </p>
                  </div>
                  <div className="flex items-center gap-4">
                    <span className="font-extrabold text-heading">{formatTaka(b.totalAmount)}</span>
                    <StatusBadge status={b.status} />
                  </div>
                </Link>
              </li>
            ))}
          </ul>
        )}
        {data && data.totalPages > 1 && (
          <nav className="mt-8 flex items-center justify-center gap-3" aria-label="Pages">
            <button type="button" className="btn btn-quiet" disabled={page <= 1} onClick={() => setPage((p) => p - 1)}>Previous</button>
            <span className="text-muted">Page {data.page} of {data.totalPages}</span>
            <button type="button" className="btn btn-quiet" disabled={page >= data.totalPages} onClick={() => setPage((p) => p + 1)}>Next</button>
          </nav>
        )}
      </div>
    </Page>
  );
}

export default function BookingsPage() {
  return <RequireAuth roles={["Owner", "Caregiver"]}><BookingsList /></RequireAuth>;
}
