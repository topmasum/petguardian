"use client";

import { useParams } from "next/navigation";
import { RequireAuth } from "@/components/RequireAuth";
import { PetForm } from "@/components/PetForm";
import { BackLink, ErrorBox, Loading, Page, PageHeader } from "@/components/ui";
import { useApi } from "@/lib/useApi";
import type { Pet } from "@/lib/types";

function EditPet() {
  const { id } = useParams<{ id: string }>();
  const { data: pet, error, loading } = useApi<Pet>(`/pets/${id}`);

  return (
    <Page narrow>
      <BackLink href="/pets">Your pets</BackLink>
      {loading && <Loading />}
      {error && <div className="mt-6"><ErrorBox message={error} /></div>}
      {pet && (
        <>
          <div className="mt-4"><PageHeader title={pet.name} intro="Keep these details up to date before each booking." /></div>
          <PetForm key={pet.id} pet={pet} />
        </>
      )}
    </Page>
  );
}

export default function EditPetPage() {
  return <RequireAuth roles={["Owner"]}><EditPet /></RequireAuth>;
}
