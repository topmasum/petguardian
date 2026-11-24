import Link from "next/link";
import { Paw } from "./Doodles";

export function Logo({ href = "/" }: { href?: string }) {
  return (
    <Link href={href} className="inline-flex items-center gap-2.5 rounded-xl" aria-label="PetGuardian home">
      <span className="grid h-10 w-10 place-items-center rounded-2xl bg-mint text-green-ink">
        <Paw className="h-5 w-5" />
      </span>
      <span className="leading-tight">
        <span className="block text-lg font-extrabold tracking-tight text-heading">PetGuardian</span>
        <span className="block text-xs text-muted">Pet care in Dhaka</span>
      </span>
    </Link>
  );
}
