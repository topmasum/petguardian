"use client";

import Link from "next/link";
import { useParams, useRouter, useSearchParams } from "next/navigation";
import { Suspense, useState, type FormEvent } from "react";
import { api, ApiError } from "@/lib/api";
import { useAuth } from "@/lib/auth";
import { useApi } from "@/lib/useApi";
import { formatDateTime, formatPrice, formatTaka } from "@/lib/format";
import type { BookingDetail, Review } from "@/lib/types";
import { SERVICE_LABELS, STATUS_LABELS } from "@/lib/types";
import { RequireAuth } from "@/components/RequireAuth";
import { FormMessage } from "@/components/AuthCard";
import { BackLink, ErrorBox, Loading, Page, Stars, StatusBadge } from "@/components/ui";

type Action = { key: string; label: string; path: string; tone: "primary" | "quiet" | "danger"; askReason?: boolean };

function actionsFor(b: BookingDetail, isCaregiver: boolean): Action[] {
  const a: Action[] = [];
  if (isCaregiver) {
    if (b.status === "Pending") {
      a.push({ key: "accept", label: "Accept", path: "accept", tone: "primary" });
      a.push({ key: "reject", label: "Decline", path: "reject", tone: "danger", askReason: true });
    }
    if (b.status === "Accepted") {
      a.push({ key: "start", label: "Start the service", path: "start", tone: "primary" });
      a.push({ key: "cancel", label: "Cancel booking", path: "cancel", tone: "danger", askReason: true });
    }
    if (b.status === "InProgress") a.push({ key: "complete", label: "Mark as completed", path: "complete", tone: "primary" });
  } else if (b.status === "Pending" || b.status === "Accepted") {
    a.push({ key: "cancel", label: "Cancel booking", path: "cancel", tone: "danger", askReason: true });
  }
  return a;
}

function ReviewBox({ booking, otherName }: { booking: BookingDetail; otherName: string }) {
  const { profile } = useAuth();
  const { data: reviews, reload } = useApi<Review[]>(`/bookings/${booking.id}/reviews`);
  const [rating, setRating] = useState(5);
  const [comment, setComment] = useState("");
  const [error, setError] = useState<string | null>(null);
  const [busy, setBusy] = useState(false);

  if (!reviews) return null;
  const mine = reviews.find((r) => r.reviewerId === profile?.id);
  const theirs = reviews.find((r) => r.reviewerId !== profile?.id);

  async function onSubmit(e: FormEvent) {
    e.preventDefault();
    setBusy(true);
    setError(null);
    try {
      await api(`/bookings/${booking.id}/reviews`, { method: "POST", body: { rating, comment: comment.trim() || null } });
      reload();
    } catch (err) {
      setError(err instanceof ApiError ? err.message : "Couldn't save your review.");
    } finally {
      setBusy(false);
    }
  }

  return (
    <section className="card p-6">
      <h2 className="text-xl">Reviews</h2>
      {mine ? (
        <div className="mt-4 rounded-2xl bg-mint p-4">
          <p className="font-bold text-green-ink">Your review of {otherName}</p>
          <div className="mt-1"><Stars value={mine.rating} /></div>
          {mine.comment && <p className="mt-2">{mine.comment}</p>}
        </div>
      ) : (
        <form onSubmit={onSubmit} className="mt-4 grid gap-3">
          <fieldset>
            <legend className="mb-2 font-bold text-heading">How was {otherName}?</legend>
            <div className="flex gap-1">
              {[1, 2, 3, 4, 5].map((n) => (
                <button
                  key={n}
                  type="button"
                  onClick={() => setRating(n)}
                  aria-label={`${n} star${n > 1 ? "s" : ""}`}
                  aria-pressed={rating === n}
                  className="rounded-md p-0.5"
                >
                  <svg viewBox="0 0 20 20" className={`h-8 w-8 ${n <= rating ? "text-[#f2a91e]" : "text-line"}`} fill="currentColor" aria-hidden><path d="m10 1.8 2.5 5.2 5.7.8-4.1 4 1 5.6L10 14.7l-5.1 2.7 1-5.6-4.1-4 5.7-.8Z" /></svg>
                </button>
              ))}
            </div>
          </fieldset>
          <textarea className="input" rows={3} maxLength={1000} placeholder="What went well? Anything to improve?" value={comment} onChange={(e) => setComment(e.target.value)} aria-label="Comment" />
          {error && <FormMessage>{error}</FormMessage>}
          <button type="submit" className="btn btn-primary w-fit" disabled={busy}>{busy ? "Posting…" : "Post review"}</button>
        </form>
      )}
      {theirs && (
        <div className="mt-4 rounded-2xl bg-soft p-4">
          <p className="font-bold text-heading">{theirs.reviewerName} reviewed you</p>
          <div className="mt-1"><Stars value={theirs.rating} /></div>
          {theirs.comment && <p className="mt-2">{theirs.comment}</p>}
        </div>
      )}
    </section>
  );
}

function BookingView() {
  const { id } = useParams<{ id: string }>();
  const params = useSearchParams();
  const router = useRouter();
  const { profile } = useAuth();
  const { data: b, error, loading, setData } = useApi<BookingDetail>(`/bookings/${id}`);
  const [busy, setBusy] = useState<string | null>(null);
  const [actionError, setActionError] = useState<string | null>(null);
  const [asking, setAsking] = useState<Action | null>(null);
  const [reason, setReason] = useState("");

  if (loading && !b) return <Page narrow><Loading /></Page>;
  if (error || !b) return <Page narrow><ErrorBox message={error ?? "Booking not found."} /></Page>;

  const isCaregiver = profile?.id === b.caregiverId;
  const otherName = isCaregiver ? b.ownerName : b.caregiverName;

  function choose(a: Action) {
    setActionError(null);
    if (a.askReason) {
      setReason("");
      setAsking(a);
    } else {
      void run(a);
    }
  }

  async function run(a: Action) {
    setBusy(a.key);
    setActionError(null);
    try {
      const updated = await api<BookingDetail>(`/bookings/${b!.id}/${a.path}`, {
        method: "POST",
        body: a.askReason ? { reason: reason.trim() || null } : undefined,
      });
      setData(updated);
      setAsking(null);
    } catch (err) {
      setActionError(err instanceof ApiError ? err.message : "That didn't work. Try again.");
    } finally {
      setBusy(null);
    }
  }

  const actions = actionsFor(b, isCaregiver);

  async function openChat() {
    setBusy("chat");
    try {
      const c = await api<{ id: string }>("/conversations", { method: "POST", body: { bookingId: b!.id } });
      router.push(`/messages/${c.id}`);
    } catch (err) {
      setActionError(err instanceof ApiError ? err.message : "Couldn't open the chat.");
      setBusy(null);
    }
  }

  return (
    <Page narrow>
      <BackLink href="/bookings">All bookings</BackLink>

      {params.get("new") && b.status === "Pending" && (
        <div className="mt-6"><FormMessage tone="ok">Request sent. {b.caregiverName} will accept or decline it, and you&rsquo;ll get a notification.</FormMessage></div>
      )}

      <div className="mt-6 flex flex-wrap items-start justify-between gap-4">
        <div>
          <h1 className="text-[clamp(1.8rem,4vw,2.4rem)]">{SERVICE_LABELS[b.serviceType]} for {b.pets.map((p) => p.name).join(", ")}</h1>
          <p className="mt-1 text-muted">{isCaregiver ? `Owner: ${b.ownerName}` : `Caregiver: ${b.caregiverName}`}</p>
        </div>
        <StatusBadge status={b.status} />
      </div>

      <section className="card mt-6 grid gap-4 p-6 sm:grid-cols-2">
        <div><p className="text-sm text-muted">Starts</p><p className="font-bold text-heading">{formatDateTime(b.startsAt)}</p></div>
        <div><p className="text-sm text-muted">Ends</p><p className="font-bold text-heading">{formatDateTime(b.endsAt)}</p></div>
        <div><p className="text-sm text-muted">Price</p><p className="font-bold text-heading">{formatPrice(b.unitPrice, b.priceUnit)}</p></div>
        <div><p className="text-sm text-muted">Total</p><p className="text-2xl font-extrabold text-heading">{formatTaka(b.totalAmount)}</p></div>
        {b.ownerNotes && <div className="sm:col-span-2"><p className="text-sm text-muted">Notes from the owner</p><p>{b.ownerNotes}</p></div>}
        {b.cancellationReason && <div className="sm:col-span-2"><p className="text-sm text-muted">Reason given</p><p>{b.cancellationReason}</p></div>}
      </section>

      {(
        <div className="mt-6 flex flex-wrap gap-3">
          {actions.map((a) => (
            <button
              key={a.key}
              type="button"
              onClick={() => choose(a)}
              disabled={busy !== null || asking !== null}
              className={`btn ${a.tone === "primary" ? "btn-primary" : a.tone === "danger" ? "btn-quiet text-bad" : "btn-quiet"}`}
            >
              {busy === a.key ? "Working…" : a.label}
            </button>
          ))}
          <button type="button" onClick={openChat} disabled={busy !== null || asking !== null} className="btn btn-quiet">
            {busy === "chat" ? "Opening…" : `Message ${otherName.split(" ")[0]}`}
          </button>
        </div>
      )}
      {asking && (
        <form
          className="card mt-4 grid gap-3 p-5"
          onSubmit={(e) => { e.preventDefault(); void run(asking); }}
        >
          <label htmlFor="action-reason" className="font-bold text-heading">
            {asking.key === "reject" ? `Decline ${otherName.split(" ")[0]}'s request?` : "Cancel this booking?"}
          </label>
          <p className="-mt-2 text-sm text-muted">
            Add a short reason for {otherName.split(" ")[0]} (optional). They&rsquo;ll see it on the booking.
          </p>
          <textarea
            id="action-reason"
            className="input"
            rows={2}
            maxLength={500}
            autoFocus
            placeholder={asking.key === "reject" ? "e.g. I'm away that day" : "e.g. My plans changed"}
            value={reason}
            onChange={(e) => setReason(e.target.value)}
          />
          <div className="flex flex-wrap gap-3">
            <button type="submit" className="btn btn-primary bg-bad! text-white!" disabled={busy !== null}>
              {busy ? "Working…" : asking.key === "reject" ? "Decline request" : "Cancel booking"}
            </button>
            <button type="button" className="btn btn-quiet" disabled={busy !== null} onClick={() => setAsking(null)}>
              {asking.key === "reject" ? "Keep request" : "Keep booking"}
            </button>
          </div>
        </form>
      )}
      {actionError && <div className="mt-4"><FormMessage>{actionError}</FormMessage></div>}

      {b.status === "Completed" && <div className="mt-6"><ReviewBox booking={b} otherName={otherName} /></div>}

      <section className="card mt-6 p-6">
        <h2 className="text-xl">Timeline</h2>
        <ol className="mt-4 grid gap-3 border-l-2 border-line pl-5">
          {b.history.map((h, i) => (
            <li key={i} className="relative">
              <span className="absolute -left-[27px] top-1.5 h-3 w-3 rounded-full bg-green ring-4 ring-surface" aria-hidden />
              <p className="font-bold text-heading">{STATUS_LABELS[h.toStatus]}</p>
              <p className="text-sm text-muted">{formatDateTime(h.at)}{h.reason && `: ${h.reason}`}</p>
            </li>
          ))}
        </ol>
      </section>

      {!isCaregiver && (
        <p className="mt-6 text-muted">
          Want to book {b.caregiverName.split(" ")[0]} again? <Link href={`/caregivers/${b.caregiverId}`} className="btn-link">See their profile</Link>
        </p>
      )}
    </Page>
  );
}

export default function BookingPage() {
  return (
    <RequireAuth roles={["Owner", "Caregiver"]}>
      <Suspense><BookingView /></Suspense>
    </RequireAuth>
  );
}
