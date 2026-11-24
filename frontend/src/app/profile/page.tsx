"use client";

import { useRef, useState, type FormEvent } from "react";
import { api, ApiError } from "@/lib/api";
import { useAuth } from "@/lib/auth";
import type { Profile } from "@/lib/types";
import { RequireAuth } from "@/components/RequireAuth";
import { Avatar } from "@/components/Avatar";
import { FormMessage } from "@/components/AuthCard";

function ProfileForm({ profile }: { profile: Profile }) {
  const { refreshProfile } = useAuth();
  const fileRef = useRef<HTMLInputElement>(null);

  const [fullName, setFullName] = useState(profile.fullName);
  const [phone, setPhone] = useState(profile.phoneNumber ?? "");
  const [city, setCity] = useState(profile.city ?? "");
  const [area, setArea] = useState(profile.area ?? "");
  const [error, setError] = useState<ApiError | null>(null);
  const [saved, setSaved] = useState(false);
  const [busy, setBusy] = useState(false);
  const [photoBusy, setPhotoBusy] = useState(false);
  const [photoError, setPhotoError] = useState<string | null>(null);

  async function onSave(e: FormEvent) {
    e.preventDefault();
    setBusy(true);
    setError(null);
    setSaved(false);
    try {
      await api<Profile>("/profiles/me", {
        method: "PUT",
        body: { fullName: fullName.trim(), phoneNumber: phone.trim() || null, city: city.trim() || null, area: area.trim() || null },
      });
      await refreshProfile();
      setSaved(true);
    } catch (err) {
      setError(err instanceof ApiError ? err : null);
    } finally {
      setBusy(false);
    }
  }

  async function onPhoto(file: File | undefined) {
    if (!file) return;
    setPhotoError(null);
    if (file.size > 5 * 1024 * 1024) {
      setPhotoError("That photo is over 5 MB. Choose a smaller one.");
      return;
    }
    setPhotoBusy(true);
    try {
      const form = new FormData();
      form.append("file", file);
      await api("/profiles/me/avatar", { method: "PUT", body: form });
      await refreshProfile();
    } catch (err) {
      setPhotoError(err instanceof ApiError ? err.field("file") ?? err.message : "Upload failed.");
    } finally {
      setPhotoBusy(false);
      if (fileRef.current) fileRef.current.value = "";
    }
  }

  async function removePhoto() {
    setPhotoBusy(true);
    try {
      await api("/profiles/me/avatar", { method: "DELETE" });
      await refreshProfile();
    } finally {
      setPhotoBusy(false);
    }
  }

  const fieldError = (n: string) => error?.field(n);

  return (
    <div className="mx-auto w-full max-w-2xl px-5 py-12">
      <h1 className="text-[clamp(2rem,4vw,2.6rem)]">Your profile</h1>
      <p className="mt-1 text-muted">{profile.email} <span className="ml-2 rounded-full bg-mint px-2.5 py-0.5 text-sm font-bold text-green-ink">{profile.role}</span></p>

      <section className="mt-8 flex flex-wrap items-center gap-5 card p-6" aria-labelledby="photo-h">
        <Avatar name={profile.fullName} path={profile.avatarPath} size={88} />
        <div className="grid gap-2">
          <h2 id="photo-h" className="text-xl">Photo</h2>
          <p className="text-sm text-muted">JPEG, PNG or WebP, up to 5 MB. A clear face helps people trust you.</p>
          <div className="flex flex-wrap gap-3">
            <label className={`btn btn-quiet min-h-10 ${photoBusy ? "pointer-events-none opacity-60" : ""}`}>
              {photoBusy ? "Uploading…" : profile.avatarPath ? "Change photo" : "Upload photo"}
              <input ref={fileRef} type="file" accept="image/jpeg,image/png,image/webp" className="sr-only" onChange={(e) => onPhoto(e.target.files?.[0])} />
            </label>
            {profile.avatarPath && (
              <button type="button" className="btn-link btn" onClick={removePhoto} disabled={photoBusy}>Remove photo</button>
            )}
          </div>
          {photoError && <span className="text-sm text-bad" role="alert">{photoError}</span>}
        </div>
      </section>

      <form onSubmit={onSave} className="mt-6 grid gap-4 card p-6" noValidate>
        <h2 className="text-xl">Details</h2>
        <div className="field">
          <label htmlFor="name">Full name</label>
          <input id="name" className="input" value={fullName} onChange={(e) => setFullName(e.target.value)} aria-invalid={!!fieldError("fullName")} />
          {fieldError("fullName") && <span className="error">{fieldError("fullName")}</span>}
        </div>
        <div className="field">
          <label htmlFor="phone">Phone number</label>
          <input id="phone" type="tel" className="input" placeholder="+8801XXXXXXXXX" value={phone} onChange={(e) => setPhone(e.target.value)} aria-invalid={!!fieldError("phoneNumber")} />
          {fieldError("phoneNumber") && <span className="error">{fieldError("phoneNumber")}</span>}
        </div>
        <div className="grid gap-4 sm:grid-cols-2">
          <div className="field">
            <label htmlFor="city">City</label>
            <input id="city" className="input" value={city} onChange={(e) => setCity(e.target.value)} />
          </div>
          <div className="field">
            <label htmlFor="area">Area</label>
            <input id="area" className="input" value={area} onChange={(e) => setArea(e.target.value)} />
          </div>
        </div>
        {error && !error.problem.errors && <FormMessage>{error.message}</FormMessage>}
        {saved && <FormMessage tone="ok">Saved.</FormMessage>}
        <div>
          <button type="submit" className="btn btn-primary" disabled={busy || !fullName.trim()}>
            {busy ? "Saving…" : "Save changes"}
          </button>
        </div>
      </form>
    </div>
  );
}

function ProfileLoader() {
  const { profile } = useAuth();
  return profile ? <ProfileForm key={profile.id} profile={profile} /> : null;
}

export default function ProfilePage() {
  return (
    <RequireAuth>
      <ProfileLoader />
    </RequireAuth>
  );
}
