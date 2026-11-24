"use client";

import { useParams } from "next/navigation";
import { useAuth } from "@/lib/auth";
import { useApi } from "@/lib/useApi";
import { formatClock, formatDate, formatPrice } from "@/lib/format";
import type { CaregiverDetail, PagedResult, Review } from "@/lib/types";
import { DAYS, SERVICE_LABELS } from "@/lib/types";
import { RequireAuth } from "@/components/RequireAuth";
import { Avatar } from "@/components/Avatar";
import { BookingForm } from "@/components/BookingForm";
import { BackLink, ErrorBox, Loading, Page, Stars } from "@/components/ui";

function CaregiverProfile() {
  const { id } = useParams<{ id: string }>();
  const { profile } = useAuth();
  const { data: c, error, loading } = useApi<CaregiverDetail>(`/caregivers/${id}`);
  const { data: reviews } = useApi<PagedResult<Review>>(`/profiles/${id}/reviews?pageSize=5`);

  return (
    <Page>
      <BackLink href="/caregivers">All caregivers</BackLink>
      {loading && <Loading />}
      {error && <div className="mt-6"><ErrorBox message={error} /></div>}
      {c && (
        <div className="mt-6 grid items-start gap-8 lg:grid-cols-[1fr_400px]">
          <div className="grid gap-6">
            <section className="card p-7">
              <div className="flex flex-wrap items-center gap-5">
                <Avatar name={c.fullName} path={c.avatarPath} size={88} />
                <div>
                  <h1 className="text-[clamp(1.9rem,4vw,2.5rem)]">{c.fullName}</h1>
                  <p className="text-muted">{[c.area, c.city].filter(Boolean).join(", ")}{c.yearsOfExperience > 0 && `, ${c.yearsOfExperience} years with animals`}</p>
                  <div className="mt-2 flex flex-wrap items-center gap-3">
                    <Stars value={c.averageRating} count={c.reviewCount} />
                    {c.verificationStatus === "Approved" && (
                      <span className="inline-flex items-center gap-1 rounded-full bg-mint px-2.5 py-0.5 text-sm font-bold text-green-ink">
                        <svg viewBox="0 0 20 20" className="h-4 w-4" aria-hidden><path d="m4.5 10.5 3.5 3.5 7.5-8" fill="none" stroke="currentColor" strokeWidth="2.6" strokeLinecap="round" strokeLinejoin="round" /></svg>
                        Checked by PetGuardian
                      </span>
                    )}
                  </div>
                </div>
              </div>
              {c.bio && <p className="mt-6 whitespace-pre-line text-lg">{c.bio}</p>}
            </section>

            <section className="card p-7">
              <h2 className="text-xl">Services and prices</h2>
              <ul className="mt-4 divide-y divide-line">
                {c.services.map((s) => (
                  <li key={s.id} className="flex flex-wrap items-baseline justify-between gap-2 py-3">
                    <span>
                      <span className="font-bold text-heading">{SERVICE_LABELS[s.serviceType]}</span>
                      {s.description && <span className="block text-sm text-muted">{s.description}</span>}
                    </span>
                    <span className="font-bold text-heading">{formatPrice(s.price, s.priceUnit)}</span>
                  </li>
                ))}
              </ul>
            </section>

            <section className="card p-7">
              <h2 className="text-xl">Weekly hours</h2>
              <ul className="mt-4 grid gap-2 sm:grid-cols-2">
                {DAYS.map((d) => {
                  const slots = c.availability.filter((a) => a.dayOfWeek === d);
                  return (
                    <li key={d} className="flex justify-between gap-3 rounded-xl bg-soft px-4 py-2.5">
                      <span className="font-semibold text-heading">{d}</span>
                      <span className={slots.length ? "" : "text-muted"}>
                        {slots.length ? slots.map((s) => `${formatClock(s.startTime)} to ${formatClock(s.endTime)}`).join(", ") : "Off"}
                      </span>
                    </li>
                  );
                })}
              </ul>
            </section>

            <section className="card p-7">
              <h2 className="text-xl">What owners say</h2>
              {!reviews || reviews.items.length === 0 ? (
                <p className="mt-3 text-muted">No reviews yet. Reviews appear after completed bookings.</p>
              ) : (
                <ul className="mt-4 grid gap-4">
                  {reviews.items.map((r) => (
                    <li key={r.id} className="rounded-2xl bg-soft p-5">
                      <div className="flex items-center justify-between gap-3">
                        <span className="font-bold text-heading">{r.reviewerName}</span>
                        <Stars value={r.rating} />
                      </div>
                      {r.comment && <p className="mt-2">{r.comment}</p>}
                      <p className="mt-2 text-sm text-muted">{formatDate(r.createdAt)}</p>
                    </li>
                  ))}
                </ul>
              )}
            </section>
          </div>

          <aside className="card p-6 lg:sticky lg:top-24">
            <h2 className="text-xl">Book {c.fullName.split(" ")[0]}</h2>
            <div className="mt-4">
              {profile?.role === "Owner" ? (
                <BookingForm caregiver={c} />
              ) : (
                <p className="text-muted">Only pet owner accounts can send booking requests.</p>
              )}
            </div>
          </aside>
        </div>
      )}
    </Page>
  );
}

export default function CaregiverPage() {
  return <RequireAuth><CaregiverProfile /></RequireAuth>;
}
