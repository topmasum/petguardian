import Link from "next/link";
import { Hero } from "@/components/Hero";
import { Reveal } from "@/components/Reveal";
import { HomeReviews } from "@/components/HomeReviews";
import { Bowl, House, Leash, Moon, Paw, Scissors, Sun } from "@/components/Doodles";

const TICKER = ["Dog walking", "Gulshan", "Drop-in visits", "Dhanmondi", "Boarding", "Mirpur", "Grooming", "Badda", "Day care", "Uttara", "House sitting", "Bashundhara"];

const SERVICES = [
  { name: "Dog walking", text: "A proper walk while you're stuck at the office. Priced by the hour.", Icon: Leash },
  { name: "Drop-in visits", text: "Food, water, a cuddle and a litter check, once or twice a day.", Icon: Bowl },
  { name: "Day care", text: "Company all day at the caregiver's home, back by evening.", Icon: Sun },
  { name: "Boarding", text: "Overnight stays when you travel for Eid or work.", Icon: Moon },
  { name: "House sitting", text: "Someone stays at your place so your pet keeps their routine.", Icon: House },
  { name: "Grooming", text: "Bath, brush and nails without the drama.", Icon: Scissors },
];

const FEATURES = [
  { title: "Easy booking", text: "Pick a time inside the caregiver's hours and send a request." },
  { title: "Checked caregivers", text: "Our team reviews ID and profile before anyone is listed." },
  { title: "Live updates", text: "A notification when care starts, when it ends, and every new message." },
  { title: "Fair for everyone", text: "Owners and caregivers review each other after every booking." },
];

const STEPS = [
  { title: "Find someone nearby", text: "Search by service, area, price and rating." },
  { title: "Send a request", text: "Choose your pets and a time. You see the total before you send." },
  { title: "They say yes", text: "Chat in the app first if you have questions." },
  { title: "Review each other", text: "When it's done, you both leave a rating." },
];

export default function LandingPage() {
  return (
    <>
      <Hero />

      {/* Ticker */}
      <div className="overflow-hidden border-y border-line bg-soft py-4" aria-label="Services and areas we cover">
        <div className="marquee gap-10 text-lg font-bold text-heading">
          {[...TICKER, ...TICKER].map((word, i) => (
            <span key={i} className="flex items-center gap-10 whitespace-nowrap" aria-hidden={i >= TICKER.length}>
              {word}
              <Paw className="h-4 w-4 text-green" />
            </span>
          ))}
        </div>
      </div>

      {/* Services */}
      <section id="services" className="mx-auto max-w-6xl scroll-mt-24 px-5 py-24">
        <Reveal className="mx-auto max-w-2xl text-center">
          <p className="font-bold text-green-ink">What you can book</p>
          <h2 className="mt-2 text-[clamp(2rem,4.4vw,3rem)]">Care for every kind of day, from people nearby</h2>
        </Reveal>
        <ul className="mt-14 grid gap-5 sm:grid-cols-2 lg:grid-cols-3">
          {SERVICES.map(({ name, text, Icon }, i) => (
            <Reveal as="li" key={name} from={i % 2 === 0 ? "left" : "right"} delay={(i % 3) * 90} className="card p-7 hover:-translate-y-1">
              <span className="grid h-14 w-14 place-items-center rounded-2xl bg-mint text-green-ink">
                <Icon className="h-8 w-8" />
              </span>
              <h3 className="mt-5 text-xl">{name}</h3>
              <p className="mt-2 text-muted">{text}</p>
            </Reveal>
          ))}
        </ul>
      </section>

      {/* Navy feature band */}
      <section className="bg-[#0b0830] text-white">
        <ul className="mx-auto grid max-w-6xl gap-8 px-5 py-14 sm:grid-cols-2 lg:grid-cols-4">
          {FEATURES.map((f, i) => (
            <Reveal as="li" key={f.title} from="up" delay={i * 90}>
              <h3 className="text-lg text-white">{f.title}</h3>
              <p className="mt-1.5 text-[0.95rem] text-white/75">{f.text}</p>
            </Reveal>
          ))}
        </ul>
      </section>

      {/* How it works */}
      <section id="how" className="mx-auto max-w-6xl scroll-mt-24 px-5 py-24">
        <Reveal className="mx-auto max-w-2xl text-center">
          <p className="font-bold text-green-ink">How it works</p>
          <h2 className="mt-2 text-[clamp(2rem,4.4vw,3rem)]">Booked in four simple steps</h2>
        </Reveal>
        <ol className="mt-14 grid gap-5 sm:grid-cols-2 lg:grid-cols-4">
          {STEPS.map((s, i) => (
            <Reveal as="li" key={s.title} from="left" delay={i * 110} className="rounded-[24px] bg-soft p-7 ring-1 ring-line">
              <span className="grid h-11 w-11 place-items-center rounded-full bg-navy text-lg font-extrabold text-on-navy">{i + 1}</span>
              <h3 className="mt-5 text-xl">{s.title}</h3>
              <p className="mt-2 text-muted">{s.text}</p>
            </Reveal>
          ))}
        </ol>
      </section>

      {/* Trust */}
      <section id="trust" className="scroll-mt-24 bg-soft">
        <div className="mx-auto grid max-w-6xl items-center gap-12 px-5 py-24 md:grid-cols-[1fr_1.1fr]">
          <Reveal from="left">
            <p className="font-bold text-green-ink">Why owners trust it</p>
            <h2 className="mt-2 text-[clamp(2rem,4.4vw,3rem)]">Checked care that still feels personal</h2>
            <p className="mt-4 max-w-md text-lg text-muted">
              Every caregiver is a real person in your city, with a profile you can read, prices you can see and reviews
              from owners who booked before you.
            </p>
          </Reveal>
          <ul className="grid gap-4">
            {[
              { t: "Reviewed before listing", d: "ID and profile are checked by our team. Documents stay private." },
              { t: "No surprise prices", d: "The total is worked out before you send a request and never changes after." },
              { t: "Help when you need it", d: "Report a profile, review or message and an admin looks into it." },
            ].map((x, i) => (
              <Reveal as="li" key={x.t} from="right" delay={i * 110} className="card flex gap-4 p-6">
                <span className="grid h-10 w-10 shrink-0 place-items-center rounded-full bg-mint text-green-ink">
                  <svg viewBox="0 0 20 20" className="h-5 w-5" aria-hidden><path d="m4.5 10.5 3.5 3.5 7.5-8" fill="none" stroke="currentColor" strokeWidth="2.6" strokeLinecap="round" strokeLinejoin="round" /></svg>
                </span>
                <span>
                  <h3 className="text-lg">{x.t}</h3>
                  <p className="mt-1 text-[0.95rem] text-muted">{x.d}</p>
                </span>
              </Reveal>
            ))}
          </ul>
        </div>
      </section>

      {/* Real reviews (hidden until there are some) */}
      <HomeReviews />

      {/* Closing call to action */}
      <section className="mx-auto w-full max-w-6xl px-5 py-24">
        <Reveal from="up" className="relative overflow-hidden rounded-[32px] bg-[#0b0830] px-8 py-14 text-center text-white sm:px-14">
          <div className="pointer-events-none absolute -bottom-24 -right-24 h-72 w-72 rounded-full bg-[#22c55e] opacity-25 blur-2xl" aria-hidden />
          <h2 className="relative mx-auto max-w-2xl text-[clamp(1.9rem,4vw,2.8rem)] text-white">Ready for a calmer week? Your pet will be fine.</h2>
          <p className="relative mx-auto mt-4 max-w-xl text-white/75">Create a free account, add your pet, and send your first request in a few minutes.</p>
          <div className="relative mt-8 flex flex-wrap justify-center gap-3">
            <Link href="/signup" className="btn bg-[#22c55e] text-[#06210f] hover:-translate-y-px">Book a caregiver</Link>
            <Link href="/signup?role=caregiver" className="btn text-white ring-1 ring-white/40 hover:ring-white">Become a caregiver</Link>
          </div>
        </Reveal>
      </section>
    </>
  );
}
