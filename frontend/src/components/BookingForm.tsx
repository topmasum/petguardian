"use client";

import Link from "next/link";
import { useRouter } from "next/navigation";
import { useMemo, useState, type FormEvent } from "react";
import { api, ApiError } from "@/lib/api";
import { useApi } from "@/lib/useApi";
import { dhakaIso, estimateTotal, formatPrice, formatTaka, todayInDhaka } from "@/lib/format";
import type { BookingDetail, CaregiverDetail, Pet } from "@/lib/types";
import { SERVICE_LABELS } from "@/lib/types";
import { FormMessage } from "./AuthCard";

/** Owners book a caregiver here. The server re-checks hours, overlaps and price. */
export function BookingForm({ caregiver }: { caregiver: CaregiverDetail }) {
  const router = useRouter();
  const { data: pets } = useApi<Pet[]>("/pets");

  const [serviceId, setServiceId] = useState(caregiver.services[0]?.id ?? "");
  const [startDate, setStartDate] = useState(todayInDhaka(1));
  const [startTime, setStartTime] = useState("10:00");
  const [endDate, setEndDate] = useState(todayInDhaka(1));
  const [endTime, setEndTime] = useState("12:00");
  const [petIds, setPetIds] = useState<string[]>([]);
  const [notes, setNotes] = useState("");
  const [error, setError] = useState<ApiError | null>(null);
  const [busy, setBusy] = useState(false);

  const service = caregiver.services.find((s) => s.id === serviceId);
  const multiDay = service?.priceUnit === "PerDay" || service?.priceUnit === "PerNight";

  const estimate = useMemo(() => {
    if (!service) return null;
    const start = new Date(dhakaIso(startDate, startTime));
    const end = new Date(dhakaIso(multiDay ? endDate : startDate, endTime));
    return estimateTotal(service.priceUnit, service.price, start, end);
  }, [service, startDate, startTime, endDate, endTime, multiDay]);

  async function onSubmit(e: FormEvent) {
    e.preventDefault();
    setBusy(true);
    setError(null);
    try {
      const booking = await api<BookingDetail>("/bookings", {
        method: "POST",
        body: {
          caregiverId: caregiver.id,
          serviceId,
          startsAt: dhakaIso(startDate, startTime),
          endsAt: dhakaIso(multiDay ? endDate : startDate, endTime),
          petIds,
          notes: notes.trim() || null,
        },
      });
      router.push(`/bookings/${booking.id}?new=1`);
    } catch (err) {
      setError(err instanceof ApiError ? err : null);
      setBusy(false);
    }
  }

  if (caregiver.services.length === 0) return <p className="text-muted">This caregiver hasn&rsquo;t listed any services yet.</p>;

  const allErrors = error?.problem.errors ? Object.values(error.problem.errors).flat() : [];

  return (
    <form onSubmit={onSubmit} className="grid gap-4" noValidate>
      <div className="field">
        <label htmlFor="svc">Service</label>
        <select id="svc" className="input" value={serviceId} onChange={(e) => setServiceId(e.target.value)}>
          {caregiver.services.map((s) => (
            <option key={s.id} value={s.id}>{SERVICE_LABELS[s.serviceType]}: {formatPrice(s.price, s.priceUnit)}</option>
          ))}
        </select>
      </div>

      {multiDay ? (
        <div className="grid gap-3">
          <div className="grid grid-cols-[minmax(0,1.5fr)_minmax(0,1fr)] gap-3">
            <div className="field">
              <label htmlFor="sd">Drop-off</label>
              <input id="sd" type="date" className="input px-3" min={todayInDhaka()} value={startDate} onChange={(e) => { setStartDate(e.target.value); if (e.target.value > endDate) setEndDate(e.target.value); }} />
            </div>
            <div className="field">
              <label htmlFor="st">Time</label>
              <input id="st" type="time" className="input px-3" step={900} value={startTime} onChange={(e) => setStartTime(e.target.value)} />
            </div>
          </div>
          <div className="grid grid-cols-[minmax(0,1.5fr)_minmax(0,1fr)] gap-3">
            <div className="field">
              <label htmlFor="ed">Pick-up</label>
              <input id="ed" type="date" className="input px-3" min={startDate} value={endDate} onChange={(e) => setEndDate(e.target.value)} />
            </div>
            <div className="field">
              <label htmlFor="et">Time</label>
              <input id="et" type="time" className="input px-3" step={900} value={endTime} onChange={(e) => setEndTime(e.target.value)} />
            </div>
          </div>
        </div>
      ) : (
        <div className="grid gap-3">
          <div className="field">
            <label htmlFor="sd">Date</label>
            <input id="sd" type="date" className="input" min={todayInDhaka()} value={startDate} onChange={(e) => setStartDate(e.target.value)} />
          </div>
          <div className="grid grid-cols-2 gap-3">
            <div className="field">
              <label htmlFor="st">From</label>
              <input id="st" type="time" className="input px-3" step={900} value={startTime} onChange={(e) => setStartTime(e.target.value)} />
            </div>
            <div className="field">
              <label htmlFor="et">To</label>
              <input id="et" type="time" className="input px-3" step={900} value={endTime} onChange={(e) => setEndTime(e.target.value)} />
            </div>
          </div>
        </div>
      )}
      <p className="-mt-1 text-sm text-muted">Times are Dhaka time. They must fit the caregiver&rsquo;s weekly hours.</p>

      <fieldset>
        <legend className="mb-2 text-[0.95rem] font-bold text-heading">Who&rsquo;s coming</legend>
        {pets === null ? null : pets.length === 0 ? (
          <p className="text-muted">You haven&rsquo;t added a pet yet. <Link href="/pets/new" className="btn-link">Add one first</Link>.</p>
        ) : (
          <div className="flex flex-wrap gap-2">
            {pets.map((p) => {
              const on = petIds.includes(p.id);
              return (
                <label key={p.id} className={`cursor-pointer rounded-full px-4 py-2 font-semibold ring-1 has-[:focus-visible]:outline has-[:focus-visible]:outline-3 has-[:focus-visible]:outline-green ${on ? "bg-navy text-on-navy ring-navy" : "ring-line hover:ring-heading"}`}>
                  <input type="checkbox" className="sr-only" checked={on} onChange={() => setPetIds((ids) => (on ? ids.filter((i) => i !== p.id) : [...ids, p.id]))} />
                  {p.name}
                </label>
              );
            })}
          </div>
        )}
      </fieldset>

      <div className="field">
        <label htmlFor="notes">Anything they should know? <span className="font-normal text-muted">(optional)</span></label>
        <textarea id="notes" rows={2} className="input" maxLength={1000} value={notes} onChange={(e) => setNotes(e.target.value)} />
      </div>

      <div className="flex items-center justify-between rounded-2xl bg-mint px-4 py-3">
        <span className="font-semibold text-green-ink">Estimated total</span>
        <span className="text-xl font-extrabold text-heading">{estimate !== null ? formatTaka(estimate) : "–"}</span>
      </div>

      {error && (
        <FormMessage>
          {allErrors.length > 0 ? (
            <ul className="list-inside list-disc">{allErrors.map((m) => <li key={m}>{m}</li>)}</ul>
          ) : error.message}
        </FormMessage>
      )}
      <button type="submit" className="btn btn-primary" disabled={busy || petIds.length === 0 || !serviceId}>
        {busy ? "Sending…" : "Send booking request"}
      </button>
      <p className="text-center text-sm text-muted">You won&rsquo;t be charged in the app. Pay the caregiver as you agree.</p>
    </form>
  );
}
