"use client";

import Link from "next/link";
import { RequireAuth } from "@/components/RequireAuth";
import { PetPhoto } from "@/components/PetForm";
import { EmptyState, ErrorBox, Loading, Page, PageHeader } from "@/components/ui";
import { useApi } from "@/lib/useApi";
import type { Pet } from "@/lib/types";

function age(dob: string | null) {
  if (!dob) return null;
  const months = Math.floor((Date.now() - new Date(dob).getTime()) / (30.44 * 86_400_000));
  if (months < 12) return `${Math.max(months, 0)} mo`;
  return `${Math.floor(months / 12)} yr`;
}

function PetsList() {
  const { data: pets, error, loading, reload } = useApi<Pet[]>("/pets");

  return (
    <Page>
      <PageHeader
        title="Your pets"
        intro="Caregivers see these details when you book, so they know who they're looking after."
        action={<Link href="/pets/new" className="btn btn-primary">Add a pet</Link>}
      />
      <div className="mt-10">
        {loading && <Loading />}
        {error && <ErrorBox message={error} onRetry={reload} />}
        {pets && pets.length === 0 && (
          <EmptyState title="No pets yet" text="Add your first pet to start booking walks, visits and stays." action={<Link href="/pets/new" className="btn btn-primary">Add a pet</Link>} />
        )}
        {pets && pets.length > 0 && (
          <ul className="grid gap-5 sm:grid-cols-2 lg:grid-cols-3">
            {pets.map((p) => (
              <li key={p.id}>
                <Link href={`/pets/${p.id}`} className="card flex h-full items-center gap-4 p-5 transition-transform hover:-translate-y-1">
                  <PetPhoto pet={p} size={80} />
                  <div className="min-w-0">
                    <h2 className="truncate text-xl">{p.name}</h2>
                    <p className="text-muted">{[p.breed || p.species, age(p.dateOfBirth)].filter(Boolean).join(", ")}</p>
                    {p.isVaccinated && <span className="mt-2 inline-block rounded-full bg-mint px-2.5 py-0.5 text-xs font-bold text-green-ink">Vaccinated</span>}
                  </div>
                </Link>
              </li>
            ))}
          </ul>
        )}
      </div>
    </Page>
  );
}

export default function PetsPage() {
  return <RequireAuth roles={["Owner"]}><PetsList /></RequireAuth>;
}
