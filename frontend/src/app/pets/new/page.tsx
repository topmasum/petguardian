"use client";

import { RequireAuth } from "@/components/RequireAuth";
import { PetForm } from "@/components/PetForm";
import { BackLink, Page, PageHeader } from "@/components/ui";

export default function NewPetPage() {
  return (
    <RequireAuth roles={["Owner"]}>
      <Page narrow>
        <BackLink href="/pets">Your pets</BackLink>
        <div className="mt-4"><PageHeader title="Add a pet" intro="Only the name and kind of pet are required. You can fill in the rest later." /></div>
        <PetForm />
      </Page>
    </RequireAuth>
  );
}
