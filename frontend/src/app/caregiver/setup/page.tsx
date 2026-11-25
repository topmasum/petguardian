"use client";

import Link from "next/link";
import { useRef, useState, type FormEvent, type ReactNode } from "react";
import { api, ApiError } from "@/lib/api";
import { useApi } from "@/lib/useApi";
import type { AvailabilitySlot, CaregiverDetail, CaregiverDocument, DayOfWeek, PriceUnit, ServiceType } from "@/lib/types";
import { DAYS, PRICE_UNIT_LABELS, SERVICE_LABELS } from "@/lib/types";
import { formatDate } from "@/lib/format";
import { RequireAuth } from "@/components/RequireAuth";
import { FormMessage } from "@/components/AuthCard";
import { ErrorBox, Loading, Page, PageHeader } from "@/components/ui";

const ALL_SERVICES = Object.keys(SERVICE_LABELS) as ServiceType[];
const UNITS = Object.keys(PRICE_UNIT_LABELS) as PriceUnit[];
const DEFAULT_UNIT: Record<ServiceType, PriceUnit> = {
  DogWalking: "PerHour", DropInVisit: "PerVisit", DayCare: "PerDay", Boarding: "PerNight",
  HouseSitting: "PerNight", Grooming: "PerVisit", Training: "PerHour",
};

function Section({ title, intro, children }: { title: string; intro?: string; children: ReactNode }) {
  return (
    <section className="card p-6 sm:p-7">
      <h2 className="text-xl">{title}</h2>
      {intro && <p className="mt-1 text-muted">{intro}</p>}
      <div className="mt-5">{children}</div>
    </section>
  );
}

function errorText(e: unknown) {
  if (!(e instanceof ApiError)) return "Something went wrong.";
  const list = e.problem.errors ? Object.values(e.problem.errors).flat() : [];
  return list.length ? list.join(" ") : e.message;
}

// ---------------------------------------------------------------- status banner
function StatusBanner({ me, onSubmitted }: { me: CaregiverDetail; onSubmitted: (d: CaregiverDetail) => void }) {
  const [busy, setBusy] = useState(false);
  const [error, setError] = useState<string | null>(null);

  async function submit() {
    setBusy(true);
    setError(null);
    try {
      onSubmitted(await api<CaregiverDetail>("/caregivers/me/submit-verification", { method: "POST" }));
    } catch (e) {
      setError(errorText(e));
    } finally {
      setBusy(false);
    }
  }

  const s = me.verificationStatus;
  const box = {
    NotSubmitted: { tone: "bg-soft ring-1 ring-line", title: "Not visible to owners yet", text: "Fill in your profile, at least one service and your weekly hours, upload your ID, then send it to our team." },
    Pending: { tone: "bg-[#fff4d6]", title: "Our team is checking your profile", text: "This usually takes a day or two. You'll get a notification when it's done." },
    Approved: { tone: "bg-mint", title: "You're live", text: "Owners can find and book you. Changes you make here show up straight away." },
    Rejected: { tone: "bg-[#fdecee]", title: "Not approved yet", text: "Check your notifications for the reason, update your profile, then send it again." },
  }[s];

  return (
    <div className={`rounded-[24px] p-6 ${box.tone}`}>
      <h2 className="text-xl">{box.title}</h2>
      <p className="mt-1">{box.text}</p>
      {(s === "NotSubmitted" || s === "Rejected") && (
        <button type="button" className="btn btn-primary mt-4" onClick={submit} disabled={busy}>
          {busy ? "Sending…" : "Send for checking"}
        </button>
      )}
      {s === "Approved" && <Link href={`/caregivers/${me.id}`} className="btn btn-quiet mt-4">See your public profile</Link>}
      {error && <div className="mt-3"><FormMessage>{error}</FormMessage></div>}
    </div>
  );
}

// ---------------------------------------------------------------- profile
function ProfileSection({ me, onSaved }: { me: CaregiverDetail; onSaved: (d: CaregiverDetail) => void }) {
  const [bio, setBio] = useState(me.bio);
  const [years, setYears] = useState(me.yearsOfExperience);
  const [city, setCity] = useState(me.city || "Dhaka");
  const [area, setArea] = useState(me.area ?? "");
  const [msg, setMsg] = useState<{ ok: boolean; text: string } | null>(null);
  const [busy, setBusy] = useState(false);

  async function onSubmit(e: FormEvent) {
    e.preventDefault();
    setBusy(true);
    setMsg(null);
    try {
      onSaved(await api<CaregiverDetail>("/caregivers/me", { method: "PUT", body: { bio: bio.trim(), yearsOfExperience: years, city: city.trim(), area: area.trim() || null } }));
      setMsg({ ok: true, text: "Saved." });
    } catch (err) {
      setMsg({ ok: false, text: errorText(err) });
    } finally {
      setBusy(false);
    }
  }

  return (
    <Section title="About you" intro="Owners read this first. Say who you are, which animals you know, and what a day with you looks like.">
      <form onSubmit={onSubmit} className="grid gap-4" noValidate>
        <div className="field">
          <label htmlFor="bio">Bio</label>
          <textarea id="bio" rows={5} maxLength={2000} className="input" value={bio} onChange={(e) => setBio(e.target.value)} />
          <span className="hint">{bio.length}/2000</span>
        </div>
        <div className="grid gap-4 sm:grid-cols-3">
          <div className="field">
            <label htmlFor="years">Years of experience</label>
            <input id="years" type="number" min={0} max={80} className="input" value={years} onChange={(e) => setYears(Number(e.target.value))} />
          </div>
          <div className="field">
            <label htmlFor="city">City</label>
            <input id="city" className="input" value={city} onChange={(e) => setCity(e.target.value)} />
          </div>
          <div className="field">
            <label htmlFor="area">Area</label>
            <input id="area" className="input" placeholder="e.g. Dhanmondi" value={area} onChange={(e) => setArea(e.target.value)} />
          </div>
        </div>
        {msg && <FormMessage tone={msg.ok ? "ok" : "bad"}>{msg.text}</FormMessage>}
        <button type="submit" className="btn btn-primary w-fit" disabled={busy}>{busy ? "Saving…" : "Save profile"}</button>
      </form>
    </Section>
  );
}

// ---------------------------------------------------------------- services
type Row = { serviceType: ServiceType; price: string; priceUnit: PriceUnit; description: string };

function ServicesSection({ me, onSaved }: { me: CaregiverDetail; onSaved: (d: CaregiverDetail) => void }) {
  const [rows, setRows] = useState<Row[]>(me.services.map((s) => ({ serviceType: s.serviceType, price: String(s.price), priceUnit: s.priceUnit, description: s.description ?? "" })));
  const [msg, setMsg] = useState<{ ok: boolean; text: string } | null>(null);
  const [busy, setBusy] = useState(false);
  const unused = ALL_SERVICES.filter((t) => !rows.some((r) => r.serviceType === t));

  const update = (i: number, patch: Partial<Row>) => setRows((rs) => rs.map((r, j) => (j === i ? { ...r, ...patch } : r)));

  async function save() {
    setBusy(true);
    setMsg(null);
    try {
      onSaved(await api<CaregiverDetail>("/caregivers/me/services", {
        method: "PUT",
        body: { services: rows.map((r) => ({ serviceType: r.serviceType, price: Number(r.price), priceUnit: r.priceUnit, description: r.description.trim() || null })) },
      }));
      setMsg({ ok: true, text: "Services saved." });
    } catch (err) {
      setMsg({ ok: false, text: errorText(err) });
    } finally {
      setBusy(false);
    }
  }

  return (
    <Section title="Services and prices" intro="Owners see the total before they book. Existing bookings keep the price they were made with.">
      {rows.length === 0 && <p className="text-muted">No services yet. Add the first one below.</p>}
      <ul className="grid gap-3">
        {rows.map((r, i) => (
          <li key={r.serviceType} className="grid gap-3 rounded-2xl bg-soft p-4 ring-1 ring-line sm:grid-cols-[1.3fr_0.8fr_1fr_auto] sm:items-end">
            <div className="field">
              <label htmlFor={`t${i}`}>Service</label>
              <select id={`t${i}`} className="input" value={r.serviceType} onChange={(e) => update(i, { serviceType: e.target.value as ServiceType })}>
                {[r.serviceType, ...unused].map((t) => <option key={t} value={t}>{SERVICE_LABELS[t]}</option>)}
              </select>
            </div>
            <div className="field">
              <label htmlFor={`p${i}`}>Price (Tk)</label>
              <input id={`p${i}`} type="number" min={1} className="input" value={r.price} onChange={(e) => update(i, { price: e.target.value })} />
            </div>
            <div className="field">
              <label htmlFor={`u${i}`}>Charged</label>
              <select id={`u${i}`} className="input" value={r.priceUnit} onChange={(e) => update(i, { priceUnit: e.target.value as PriceUnit })}>
                {UNITS.map((u) => <option key={u} value={u}>{PRICE_UNIT_LABELS[u]}</option>)}
              </select>
            </div>
            <button type="button" className="btn btn-link text-bad sm:mb-3" onClick={() => setRows((rs) => rs.filter((_, j) => j !== i))}>Remove</button>
            <div className="field sm:col-span-4">
              <label htmlFor={`d${i}`}>Short note <span className="font-normal text-muted">(optional)</span></label>
              <input id={`d${i}`} className="input" maxLength={1000} placeholder="e.g. Up to two dogs, includes photos" value={r.description} onChange={(e) => update(i, { description: e.target.value })} />
            </div>
          </li>
        ))}
      </ul>
      <div className="mt-4 flex flex-wrap gap-3">
        {unused.length > 0 && (
          <button type="button" className="btn btn-quiet" onClick={() => setRows((rs) => [...rs, { serviceType: unused[0], price: "", priceUnit: DEFAULT_UNIT[unused[0]], description: "" }])}>
            Add a service
          </button>
        )}
        <button type="button" className="btn btn-primary" onClick={save} disabled={busy}>{busy ? "Saving…" : "Save services"}</button>
      </div>
      {msg && <div className="mt-3"><FormMessage tone={msg.ok ? "ok" : "bad"}>{msg.text}</FormMessage></div>}
    </Section>
  );
}

// ---------------------------------------------------------------- weekly hours
type DayRow = { on: boolean; start: string; end: string };

function HoursSection({ me, onSaved }: { me: CaregiverDetail; onSaved: (d: CaregiverDetail) => void }) {
  const [days, setDays] = useState<Record<DayOfWeek, DayRow>>(() => {
    const init = {} as Record<DayOfWeek, DayRow>;
    for (const d of DAYS) {
      const slot = me.availability.find((a) => a.dayOfWeek === d);
      init[d] = slot ? { on: true, start: slot.startTime.slice(0, 5), end: slot.endTime.slice(0, 5) } : { on: false, start: "09:00", end: "18:00" };
    }
    return init;
  });
  const [msg, setMsg] = useState<{ ok: boolean; text: string } | null>(null);
  const [busy, setBusy] = useState(false);

  async function save() {
    setBusy(true);
    setMsg(null);
    const slots: AvailabilitySlot[] = DAYS.filter((d) => days[d].on).map((d) => ({ dayOfWeek: d, startTime: `${days[d].start}:00`, endTime: `${days[d].end}:00` }));
    try {
      onSaved(await api<CaregiverDetail>("/caregivers/me/availability", { method: "PUT", body: { slots } }));
      setMsg({ ok: true, text: "Hours saved." });
    } catch (err) {
      setMsg({ ok: false, text: errorText(err) });
    } finally {
      setBusy(false);
    }
  }

  return (
    <Section title="Weekly hours" intro="Owners can only book you inside these times (Dhaka time).">
      <ul className="grid gap-2">
        {DAYS.map((d) => {
          const row = days[d];
          const set = (patch: Partial<DayRow>) => setDays((all) => ({ ...all, [d]: { ...all[d], ...patch } }));
          return (
            <li key={d} className="flex flex-wrap items-center gap-3 rounded-2xl bg-soft px-4 py-3 ring-1 ring-line">
              <label className="flex w-36 cursor-pointer items-center gap-3 font-bold text-heading">
                <input type="checkbox" className="h-5 w-5 accent-[var(--green)]" checked={row.on} onChange={(e) => set({ on: e.target.checked })} />
                {d}
              </label>
              {row.on ? (
                <div className="flex items-center gap-2">
                  <input type="time" step={900} aria-label={`${d} start`} className="input min-h-10 w-[9.5rem] px-3" value={row.start} onChange={(e) => set({ start: e.target.value })} />
                  <span className="text-muted">to</span>
                  <input type="time" step={900} aria-label={`${d} end`} className="input min-h-10 w-[9.5rem] px-3" value={row.end} onChange={(e) => set({ end: e.target.value })} />
                </div>
              ) : (
                <span className="text-muted">Day off</span>
              )}
            </li>
          );
        })}
      </ul>
      <button type="button" className="btn btn-primary mt-4" onClick={save} disabled={busy}>{busy ? "Saving…" : "Save hours"}</button>
      {msg && <div className="mt-3"><FormMessage tone={msg.ok ? "ok" : "bad"}>{msg.text}</FormMessage></div>}
    </Section>
  );
}

// ---------------------------------------------------------------- documents (private)
const DOC_LABELS = { NationalId: "National ID", Certificate: "Certificate", Other: "Other" } as const;

function DocumentsSection() {
  const { data: docs, reload } = useApi<CaregiverDocument[]>("/caregivers/me/documents");
  const [type, setType] = useState<keyof typeof DOC_LABELS>("NationalId");
  const [busy, setBusy] = useState(false);
  const [error, setError] = useState<string | null>(null);
  const fileRef = useRef<HTMLInputElement>(null);

  async function upload(file: File | undefined) {
    if (!file) return;
    setError(null);
    if (file.size > 10 * 1024 * 1024) return setError("That file is over 10 MB.");
    setBusy(true);
    try {
      const form = new FormData();
      form.append("file", file);
      form.append("documentType", type);
      await api("/caregivers/me/documents", { method: "POST", body: form });
      reload();
    } catch (err) {
      setError(err instanceof ApiError ? err.field("file") ?? errorText(err) : "Upload failed.");
    } finally {
      setBusy(false);
      if (fileRef.current) fileRef.current.value = "";
    }
  }

  async function open(id: string) {
    const win = window.open("", "_blank");   // open first, so pop-up blockers allow it
    try {
      const { url } = await api<{ url: string }>(`/documents/${id}/url`);
      if (win) win.location.href = url; else window.location.assign(url);
    } catch {
      win?.close();
      setError("Couldn't open the document.");
    }
  }

  async function remove(id: string) {
    if (!confirm("Delete this document?")) return;
    try {
      await api(`/caregivers/me/documents/${id}`, { method: "DELETE" });
      reload();
    } catch (err) {
      setError(errorText(err));
    }
  }

  return (
    <Section title="ID and documents" intro="Private. Only you and our review team can open these. PDF, JPEG or PNG, up to 10 MB.">
      <div className="flex flex-wrap items-end gap-3">
        <div className="field">
          <label htmlFor="doctype">Document type</label>
          <select id="doctype" className="input" value={type} onChange={(e) => setType(e.target.value as keyof typeof DOC_LABELS)}>
            {Object.entries(DOC_LABELS).map(([k, v]) => <option key={k} value={k}>{v}</option>)}
          </select>
        </div>
        <label className={`btn btn-quiet ${busy ? "pointer-events-none opacity-60" : ""}`}>
          {busy ? "Uploading…" : "Upload a file"}
          <input ref={fileRef} type="file" accept="application/pdf,image/jpeg,image/png" className="sr-only" onChange={(e) => upload(e.target.files?.[0])} />
        </label>
      </div>
      {error && <div className="mt-3"><FormMessage>{error}</FormMessage></div>}
      {docs && docs.length > 0 && (
        <ul className="mt-5 divide-y divide-line">
          {docs.map((d) => (
            <li key={d.id} className="flex flex-wrap items-center justify-between gap-3 py-3">
              <span>
                <span className="font-bold text-heading">{DOC_LABELS[d.documentType]}</span>
                <span className="ml-2 text-muted">{d.originalFileName}, {formatDate(d.createdAt)}</span>
                {d.rejectionReason && <span className="block text-sm text-bad">{d.rejectionReason}</span>}
              </span>
              <span className="flex items-center gap-4">
                <span className="text-sm font-bold text-muted">{d.status === "Approved" ? "Approved" : d.status === "Rejected" ? "Not accepted" : "Waiting for review"}</span>
                <button type="button" className="btn btn-link" onClick={() => open(d.id)}>View</button>
                {d.status !== "Approved" && <button type="button" className="btn btn-link text-bad" onClick={() => remove(d.id)}>Delete</button>}
              </span>
            </li>
          ))}
        </ul>
      )}
    </Section>
  );
}

// ---------------------------------------------------------------- page
function Setup() {
  const { data: me, error, loading, setData } = useApi<CaregiverDetail>("/caregivers/me");

  if (loading && !me) return <Page><Loading /></Page>;
  if (error || !me) return <Page><ErrorBox message={error ?? "Couldn't load your caregiver profile."} /></Page>;

  return (
    <Page narrow>
      <PageHeader title="Your caregiver profile" intro="Everything owners see before they book you." />
      <div className="mt-8 grid gap-6">
        <StatusBanner me={me} onSubmitted={setData} />
        <ProfileSection me={me} onSaved={setData} />
        <ServicesSection me={me} onSaved={setData} />
        <HoursSection me={me} onSaved={setData} />
        <DocumentsSection />
      </div>
    </Page>
  );
}

export default function CaregiverSetupPage() {
  return <RequireAuth roles={["Caregiver"]}><Setup /></RequireAuth>;
}
