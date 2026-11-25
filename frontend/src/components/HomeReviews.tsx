"use client";

import { useEffect, useState } from "react";
import { api } from "@/lib/api";
import { timeAgo } from "@/lib/format";
import type { FeaturedReview, ReviewHighlights } from "@/lib/types";
import { SERVICE_LABELS } from "@/lib/types";
import { Avatar } from "./Avatar";
import { Reveal } from "./Reveal";

type Filter = "all" | "Owner" | "Caregiver";

function StarRow({ value, size = "h-4 w-4" }: { value: number; size?: string }) {
  return (
    <span className="inline-flex gap-0.5" role="img" aria-label={`${value} out of 5 stars`}>
      {[1, 2, 3, 4, 5].map((n) => (
        <svg key={n} viewBox="0 0 20 20" className={`${size} ${n <= Math.round(value) ? "text-[#f2a91e]" : "text-line"}`} fill="currentColor" aria-hidden>
          <path d="m10 1.8 2.5 5.2 5.7.8-4.1 4 1 5.6L10 14.7l-5.1 2.7 1-5.6-4.1-4 5.7-.8Z" />
        </svg>
      ))}
    </span>
  );
}

function ReviewCard({ r }: { r: FeaturedReview }) {
  const byOwner = r.reviewerRole === "Owner";
  return (
    <figure className="card flex h-full flex-col p-6">
      <div className="flex items-center justify-between gap-3">
        <StarRow value={r.rating} />
        <span className={`rounded-full px-2.5 py-0.5 text-xs font-bold ${byOwner ? "bg-mint text-green-ink" : "bg-soft text-heading ring-1 ring-line"}`}>
          {byOwner ? "Pet owner" : "Caregiver"}
        </span>
      </div>
      <blockquote className="mt-4 flex-1 text-[1.02rem] leading-relaxed text-ink">
        <p>&ldquo;{r.comment}&rdquo;</p>
      </blockquote>
      <figcaption className="mt-5 flex items-center gap-3 border-t border-line pt-4">
        <Avatar name={r.reviewerName} size={38} />
        <span className="min-w-0 text-sm">
          <span className="block font-bold text-heading">{r.reviewerName}</span>
          <span className="block truncate text-muted">
            {SERVICE_LABELS[r.serviceType]} with {r.revieweeName}, {timeAgo(r.createdAt)}
          </span>
        </span>
      </figcaption>
    </figure>
  );
}

/**
 * Real reviews from completed bookings, loaded from the public API.
 * Shows nothing at all when there are no reviews yet, so the page never displays made-up quotes.
 */
export function HomeReviews() {
  const [data, setData] = useState<ReviewHighlights | null>(null);
  const [filter, setFilter] = useState<Filter>("all");

  useEffect(() => {
    let alive = true;
    api<ReviewHighlights>("/public/reviews?limit=6")
      .then((d) => { if (alive) setData(d); })
      .catch(() => { /* the section simply stays hidden */ });
    return () => { alive = false; };
  }, []);

  if (!data || data.items.length === 0) return null;

  const hasBoth = data.items.some((r) => r.reviewerRole === "Owner") && data.items.some((r) => r.reviewerRole === "Caregiver");
  const shown = filter === "all" ? data.items : data.items.filter((r) => r.reviewerRole === filter);

  return (
    <section id="reviews" className="mx-auto max-w-6xl scroll-mt-24 px-5 py-24" aria-labelledby="reviews-title">
      <div className="grid gap-10 lg:grid-cols-[0.8fr_2fr]">
        <Reveal from="left" className="lg:sticky lg:top-28 lg:self-start">
          <p className="font-bold text-green-ink">Reviews</p>
          <h2 id="reviews-title" className="mt-2 text-[clamp(2rem,4.4vw,2.8rem)]">What people say after a booking</h2>

          <div className="mt-6 rounded-[24px] bg-[#0b0830] p-6 text-white">
            <div className="flex items-end gap-3">
              <span className="text-5xl font-extrabold leading-none text-white">{data.averageRating.toFixed(1)}</span>
              <span className="pb-1 text-white/70">out of 5</span>
            </div>
            <div className="mt-3"><StarRow value={data.averageRating} size="h-5 w-5" /></div>
            <dl className="mt-5 grid grid-cols-2 gap-4 border-t border-white/15 pt-5 text-sm">
              <div>
                <dt className="text-white/65">Reviews</dt>
                <dd className="text-xl font-bold text-white">{data.totalReviews}</dd>
              </div>
              <div>
                <dt className="text-white/65">Verified caregivers</dt>
                <dd className="text-xl font-bold text-white">{data.verifiedCaregivers}</dd>
              </div>
            </dl>
          </div>
          <p className="mt-4 text-sm text-muted">
            Only people who finished a booking together can review each other, and owners and caregivers both leave reviews.
          </p>
        </Reveal>

        <div>
          {hasBoth && (
            <div className="mb-5 flex flex-wrap gap-2" role="group" aria-label="Show reviews from">
              {([["all", "All reviews"], ["Owner", "From pet owners"], ["Caregiver", "From caregivers"]] as const).map(([key, label]) => (
                <button
                  key={key}
                  type="button"
                  aria-pressed={filter === key}
                  onClick={() => setFilter(key)}
                  className={`rounded-full px-4 py-2 text-sm font-bold transition ${filter === key ? "bg-heading text-surface" : "bg-soft text-heading ring-1 ring-line hover:ring-heading"}`}
                >
                  {label}
                </button>
              ))}
            </div>
          )}
          <ul className="grid gap-5 sm:grid-cols-2">
            {shown.map((r, i) => (
              <Reveal as="li" key={r.id} from={i % 2 === 0 ? "left" : "right"} delay={(i % 2) * 90}>
                <ReviewCard r={r} />
              </Reveal>
            ))}
          </ul>
        </div>
      </div>
    </section>
  );
}
