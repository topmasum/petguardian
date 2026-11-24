"use client";

import Link from "next/link";
import { useState, type FormEvent } from "react";
import { RequireAuth } from "@/components/RequireAuth";
import { Avatar } from "@/components/Avatar";
import { EmptyState, ErrorBox, Loading, Page, PageHeader, Stars } from "@/components/ui";
import { useApi } from "@/lib/useApi";
import { formatTaka } from "@/lib/format";
import type { CaregiverSummary, PagedResult, ServiceType } from "@/lib/types";
import { SERVICE_LABELS } from "@/lib/types";

type Filters = { service: string; area: string; minRating: string; sort: string };
const EMPTY: Filters = { service: "", area: "", minRating: "", sort: "rating" };

function toQuery(f: Filters, page: number) {
  const q = new URLSearchParams({ page: String(page), pageSize: "12", sort: f.sort });
  if (f.service) q.set("service", f.service);
  if (f.area.trim()) q.set("area", f.area.trim());
  if (f.minRating) q.set("minRating", f.minRating);
  return `/caregivers?${q}`;
}

function Search() {
  const [draft, setDraft] = useState<Filters>(EMPTY);
  const [applied, setApplied] = useState<Filters>(EMPTY);
  const [page, setPage] = useState(1);
  const { data, error, loading, reload } = useApi<PagedResult<CaregiverSummary>>(toQuery(applied, page));

  function onSubmit(e: FormEvent) {
    e.preventDefault();
    setApplied(draft);
    setPage(1);
  }

  return (
    <Page>
      <PageHeader title="Find a caregiver" intro="Everyone here has been checked by our team. Prices are per hour, visit, day or night." />

      <form onSubmit={onSubmit} className="card mt-8 grid gap-4 p-5 sm:grid-cols-2 lg:grid-cols-[1.2fr_1.2fr_1fr_1fr_auto] lg:items-end">
        <div className="field">
          <label htmlFor="service">Service</label>
          <select id="service" className="input" value={draft.service} onChange={(e) => setDraft({ ...draft, service: e.target.value })}>
            <option value="">Any service</option>
            {(Object.keys(SERVICE_LABELS) as ServiceType[]).map((s) => <option key={s} value={s}>{SERVICE_LABELS[s]}</option>)}
          </select>
        </div>
        <div className="field">
          <label htmlFor="area">Area</label>
          <input id="area" className="input" placeholder="e.g. Dhanmondi" value={draft.area} onChange={(e) => setDraft({ ...draft, area: e.target.value })} />
        </div>
        <div className="field">
          <label htmlFor="rating">Rating</label>
          <select id="rating" className="input" value={draft.minRating} onChange={(e) => setDraft({ ...draft, minRating: e.target.value })}>
            <option value="">Any</option>
            <option value="4">4 and up</option>
            <option value="4.5">4.5 and up</option>
          </select>
        </div>
        <div className="field">
          <label htmlFor="sort">Sort by</label>
          <select id="sort" className="input" value={draft.sort} onChange={(e) => setDraft({ ...draft, sort: e.target.value })}>
            <option value="rating">Best rated</option>
            <option value="price">Lowest price</option>
            <option value="experience">Most experience</option>
          </select>
        </div>
        <button type="submit" className="btn btn-primary">Search</button>
      </form>

      <div className="mt-8">
        {loading && !data && <Loading />}
        {error && <ErrorBox message={error} onRetry={reload} />}
        {data && data.items.length === 0 && (
          <EmptyState title="Nobody matches yet" text="Try another service or area, or clear the rating filter." action={<button type="button" className="btn btn-quiet" onClick={() => { setDraft(EMPTY); setApplied(EMPTY); setPage(1); }}>Clear filters</button>} />
        )}
        {data && data.items.length > 0 && (
          <>
            <p className="mb-4 text-muted" aria-live="polite">{data.totalCount} {data.totalCount === 1 ? "caregiver" : "caregivers"} found</p>
            <ul className="grid gap-5 sm:grid-cols-2 lg:grid-cols-3">
              {data.items.map((c) => (
                <li key={c.id}>
                  <Link href={`/caregivers/${c.id}`} className="card flex h-full flex-col p-6 transition-transform hover:-translate-y-1">
                    <div className="flex items-center gap-4">
                      <Avatar name={c.fullName} path={c.avatarPath} size={60} />
                      <div className="min-w-0">
                        <h2 className="truncate text-xl">{c.fullName}</h2>
                        <p className="text-muted">{[c.area, c.city].filter(Boolean).join(", ")}</p>
                      </div>
                    </div>
                    <div className="mt-4"><Stars value={c.averageRating} count={c.reviewCount} /></div>
                    <ul className="mt-4 flex flex-wrap gap-1.5">
                      {c.services.map((s) => <li key={s} className="rounded-full bg-soft px-3 py-1 text-sm ring-1 ring-line">{SERVICE_LABELS[s]}</li>)}
                    </ul>
                    <p className="mt-auto pt-5 text-muted">
                      {c.lowestPrice !== null && <>From <span className="text-lg font-extrabold text-heading">{formatTaka(c.lowestPrice)}</span></>}
                      {c.yearsOfExperience > 0 && <span className="ml-3">{c.yearsOfExperience} yr experience</span>}
                    </p>
                  </Link>
                </li>
              ))}
            </ul>
            {data.totalPages > 1 && (
              <nav className="mt-8 flex items-center justify-center gap-3" aria-label="Pages">
                <button type="button" className="btn btn-quiet" disabled={page <= 1} onClick={() => setPage((p) => p - 1)}>Previous</button>
                <span className="text-muted">Page {data.page} of {data.totalPages}</span>
                <button type="button" className="btn btn-quiet" disabled={page >= data.totalPages} onClick={() => setPage((p) => p + 1)}>Next</button>
              </nav>
            )}
          </>
        )}
      </div>
    </Page>
  );
}

export default function CaregiversPage() {
  return <RequireAuth><Search /></RequireAuth>;
}
