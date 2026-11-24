"use client";

import { useRouter } from "next/navigation";
import { useRef, useState, type FormEvent } from "react";
import { api, ApiError } from "@/lib/api";
import { imageUrl } from "@/lib/supabase";
import type { Pet, PetRequest, PetSex, PetSpecies } from "@/lib/types";
import { FormMessage } from "./AuthCard";
import { BirdFace, CatFace, DogFace, Paw } from "./Doodles";

const SPECIES: PetSpecies[] = ["Dog", "Cat", "Bird", "Rabbit", "Fish", "Other"];
const SEXES: { value: PetSex; label: string }[] = [
  { value: "Unknown", label: "Not sure" },
  { value: "Male", label: "Boy" },
  { value: "Female", label: "Girl" },
];

export function PetPhoto({ pet, size = 96 }: { pet: Pick<Pet, "name" | "species" | "photoPath">; size?: number }) {
  const url = imageUrl(pet.photoPath);
  const Face = pet.species === "Cat" ? CatFace : pet.species === "Bird" ? BirdFace : pet.species === "Dog" ? DogFace : Paw;
  return url ? (
    // eslint-disable-next-line @next/next/no-img-element
    <img src={url} alt={`${pet.name}`} style={{ width: size, height: size }} className="shrink-0 rounded-[28%] object-cover" />
  ) : (
    <span style={{ width: size, height: size }} className="grid shrink-0 place-items-center rounded-[28%] bg-mint text-green-ink" aria-hidden>
      <Face className="h-1/2 w-1/2" />
    </span>
  );
}

/** Add or edit a pet. PUT is a full replacement, so every field is always sent. */
export function PetForm({ pet }: { pet?: Pet }) {
  const router = useRouter();
  const fileRef = useRef<HTMLInputElement>(null);
  const [form, setForm] = useState<PetRequest>({
    name: pet?.name ?? "",
    species: pet?.species ?? null,
    breed: pet?.breed ?? "",
    sex: pet?.sex ?? "Unknown",
    dateOfBirth: pet?.dateOfBirth ?? "",
    weightKg: pet?.weightKg ?? null,
    isVaccinated: pet?.isVaccinated ?? false,
    medicalNotes: pet?.medicalNotes ?? "",
    behaviorNotes: pet?.behaviorNotes ?? "",
  });
  const [photoPath, setPhotoPath] = useState(pet?.photoPath ?? null);
  const [pendingPhoto, setPendingPhoto] = useState<File | null>(null);
  const [error, setError] = useState<ApiError | null>(null);
  const [photoError, setPhotoError] = useState<string | null>(null);
  const [busy, setBusy] = useState(false);

  const set = <K extends keyof PetRequest>(key: K, value: PetRequest[K]) => setForm((f) => ({ ...f, [key]: value }));
  const fe = (n: string) => error?.field(n);

  async function uploadPhoto(petId: string, file: File) {
    const body = new FormData();
    body.append("file", file);
    const media = await api<{ path: string }>(`/pets/${petId}/photo`, { method: "PUT", body });
    setPhotoPath(media.path);
  }

  async function onPhotoChosen(file: File | undefined) {
    if (!file) return;
    setPhotoError(null);
    if (file.size > 5 * 1024 * 1024) return setPhotoError("That photo is over 5 MB. Choose a smaller one.");
    if (!pet) return setPendingPhoto(file);   // new pet: upload after it's created
    try {
      setBusy(true);
      await uploadPhoto(pet.id, file);
    } catch (e) {
      setPhotoError(e instanceof ApiError ? e.field("file") ?? e.message : "Upload failed.");
    } finally {
      setBusy(false);
      if (fileRef.current) fileRef.current.value = "";
    }
  }

  async function onSubmit(e: FormEvent) {
    e.preventDefault();
    setBusy(true);
    setError(null);
    const body = {
      ...form,
      name: form.name.trim(),
      breed: form.breed?.trim() || null,
      dateOfBirth: form.dateOfBirth || null,
      medicalNotes: form.medicalNotes?.trim() || null,
      behaviorNotes: form.behaviorNotes?.trim() || null,
    };
    try {
      const saved = pet
        ? await api<Pet>(`/pets/${pet.id}`, { method: "PUT", body })
        : await api<Pet>("/pets", { method: "POST", body });
      if (!pet && pendingPhoto) {
        try { await uploadPhoto(saved.id, pendingPhoto); } catch { /* the pet is saved; the photo can be added later */ }
      }
      router.push("/pets");
    } catch (err) {
      setError(err instanceof ApiError ? err : null);
      setBusy(false);
    }
  }

  async function onDelete() {
    if (!pet || !confirm(`Remove ${pet.name}? Past bookings keep their history.`)) return;
    setBusy(true);
    try {
      await api(`/pets/${pet.id}`, { method: "DELETE" });
      router.push("/pets");
    } catch (err) {
      setError(err instanceof ApiError ? err : null);
      setBusy(false);
    }
  }

  const previewName = form.name.trim() || "your pet";

  return (
    <form onSubmit={onSubmit} className="mt-8 grid gap-6" noValidate>
      <section className="card flex flex-wrap items-center gap-5 p-6">
        {pendingPhoto ? (
          // eslint-disable-next-line @next/next/no-img-element
          <img src={URL.createObjectURL(pendingPhoto)} alt="" className="h-24 w-24 rounded-[28%] object-cover" />
        ) : (
          <PetPhoto pet={{ name: previewName, species: form.species ?? "Other", photoPath }} />
        )}
        <div className="grid gap-2">
          <h2 className="text-lg">Photo</h2>
          <p className="text-sm text-muted">JPEG, PNG or WebP, up to 5 MB. Helps the caregiver recognise {previewName}.</p>
          <label className={`btn btn-quiet min-h-10 w-fit ${busy ? "pointer-events-none opacity-60" : ""}`}>
            {photoPath || pendingPhoto ? "Change photo" : "Add a photo"}
            <input ref={fileRef} type="file" accept="image/jpeg,image/png,image/webp" className="sr-only" onChange={(e) => onPhotoChosen(e.target.files?.[0])} />
          </label>
          {photoError && <span className="text-sm text-bad" role="alert">{photoError}</span>}
        </div>
      </section>

      <section className="card grid gap-5 p-6">
        <h2 className="text-lg">About {previewName}</h2>
        <div className="grid gap-4 sm:grid-cols-2">
          <div className="field">
            <label htmlFor="name">Name</label>
            <input id="name" className="input" maxLength={50} value={form.name} onChange={(e) => set("name", e.target.value)} aria-invalid={!!fe("name")} />
            {fe("name") && <span className="error">{fe("name")}</span>}
          </div>
          <div className="field">
            <label htmlFor="species">Kind of pet</label>
            <select id="species" className="input" value={form.species ?? ""} onChange={(e) => set("species", (e.target.value || null) as PetSpecies | null)} aria-invalid={!!fe("species")}>
              <option value="">Choose…</option>
              {SPECIES.map((s) => <option key={s} value={s}>{s}</option>)}
            </select>
            {fe("species") && <span className="error">{fe("species")}</span>}
          </div>
          <div className="field">
            <label htmlFor="breed">Breed <span className="font-normal text-muted">(optional)</span></label>
            <input id="breed" className="input" maxLength={100} value={form.breed ?? ""} onChange={(e) => set("breed", e.target.value)} />
          </div>
          <fieldset className="field">
            <legend className="mb-1.5 text-[0.95rem] font-bold text-heading">Boy or girl</legend>
            <div className="flex gap-2">
              {SEXES.map((s) => (
                <label key={s.value} className={`cursor-pointer rounded-full px-4 py-2 text-sm font-semibold ring-1 has-[:focus-visible]:outline has-[:focus-visible]:outline-3 has-[:focus-visible]:outline-green ${form.sex === s.value ? "bg-navy text-on-navy ring-navy" : "ring-line hover:ring-heading"}`}>
                  <input type="radio" name="sex" className="sr-only" checked={form.sex === s.value} onChange={() => set("sex", s.value)} />
                  {s.label}
                </label>
              ))}
            </div>
          </fieldset>
          <div className="field">
            <label htmlFor="dob">Birthday <span className="font-normal text-muted">(optional)</span></label>
            <input id="dob" type="date" className="input" value={form.dateOfBirth ?? ""} max={new Date().toISOString().slice(0, 10)} onChange={(e) => set("dateOfBirth", e.target.value)} aria-invalid={!!fe("dateOfBirth")} />
            {fe("dateOfBirth") && <span className="error">{fe("dateOfBirth")}</span>}
          </div>
          <div className="field">
            <label htmlFor="weight">Weight in kg <span className="font-normal text-muted">(optional)</span></label>
            <input id="weight" type="number" step="0.1" min="0" className="input" value={form.weightKg ?? ""} onChange={(e) => set("weightKg", e.target.value === "" ? null : Number(e.target.value))} aria-invalid={!!fe("weightKg")} />
            {fe("weightKg") && <span className="error">{fe("weightKg")}</span>}
          </div>
        </div>
        <label className="flex w-fit cursor-pointer items-center gap-3 font-semibold">
          <input type="checkbox" className="h-5 w-5 accent-[var(--green)]" checked={form.isVaccinated} onChange={(e) => set("isVaccinated", e.target.checked)} />
          Vaccinations are up to date
        </label>
      </section>

      <section className="card grid gap-5 p-6">
        <h2 className="text-lg">Notes for the caregiver</h2>
        <div className="field">
          <label htmlFor="behavior">Habits and personality</label>
          <textarea id="behavior" rows={3} className="input" maxLength={2000} placeholder="Pulls on the leash, scared of motorbikes, loves belly rubs…" value={form.behaviorNotes ?? ""} onChange={(e) => set("behaviorNotes", e.target.value)} />
        </div>
        <div className="field">
          <label htmlFor="medical">Health and medicine</label>
          <textarea id="medical" rows={3} className="input" maxLength={2000} placeholder="Allergies, medicine times, vet's number…" value={form.medicalNotes ?? ""} onChange={(e) => set("medicalNotes", e.target.value)} />
        </div>
      </section>

      {error && !error.problem.errors && <FormMessage>{error.message}</FormMessage>}
      <div className="flex flex-wrap items-center justify-between gap-3">
        <button type="submit" className="btn btn-primary" disabled={busy || !form.name.trim()}>
          {busy ? "Saving…" : pet ? "Save changes" : `Add ${form.name.trim() || "pet"}`}
        </button>
        {pet && <button type="button" className="btn btn-link text-bad" onClick={onDelete} disabled={busy}>Remove {pet.name}</button>}
      </div>
    </form>
  );
}
