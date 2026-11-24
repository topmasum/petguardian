import Link from "next/link";
import { Logo } from "./Logo";

export function SiteFooter() {
  return (
    <footer className="mt-auto border-t border-line bg-soft">
      <div className="mx-auto grid max-w-6xl gap-8 px-5 py-12 sm:grid-cols-[1.4fr_1fr_1fr]">
        <div>
          <Logo />
          <p className="mt-3 max-w-xs text-muted">Checked walkers, sitters and groomers across Dhaka, booked in a few taps.</p>
        </div>
        <nav aria-label="Explore">
          <h2 className="text-base font-extrabold tracking-normal">Explore</h2>
          <ul className="mt-3 space-y-2 text-muted">
            <li><Link href="/#services" className="hover:text-green-ink">Services</Link></li>
            <li><Link href="/#how" className="hover:text-green-ink">How it works</Link></li>
            <li><Link href="/#trust" className="hover:text-green-ink">Safety</Link></li>
          </ul>
        </nav>
        <nav aria-label="Account">
          <h2 className="text-base font-extrabold tracking-normal">Get started</h2>
          <ul className="mt-3 space-y-2 text-muted">
            <li><Link href="/signup" className="hover:text-green-ink">Book a caregiver</Link></li>
            <li><Link href="/signup?role=caregiver" className="hover:text-green-ink">Become a caregiver</Link></li>
            <li><Link href="/login" className="hover:text-green-ink">Sign in</Link></li>
          </ul>
        </nav>
      </div>
      <p className="border-t border-line py-5 text-center text-sm text-muted">Made in Dhaka for pets and the people who love them.</p>
    </footer>
  );
}
