"use client";

import Link from "next/link";
import { useId, useState } from "react";
import { BirdFace, CatFace, DogFace } from "./Doodles";

type Kind = "dog" | "cat" | "bird";
const FACES = { dog: DogFace, cat: CatFace, bird: BirdFace };
const DEFAULT_NAME: Record<Kind, string> = { dog: "Bruno", cat: "Mimi", bird: "Tweety" };

function Check() {
  return (
    <svg viewBox="0 0 20 20" className="h-4 w-4 text-green-ink" aria-hidden>
      <path d="m4.5 10.5 3.5 3.5 7.5-8" fill="none" stroke="currentColor" strokeWidth="2.6" strokeLinecap="round" strokeLinejoin="round" />
    </svg>
  );
}

/** Hero: type your pet's name and it shows up in the headline and on the tag. */
export function Hero() {
  const inputId = useId();
  const [name, setName] = useState("");
  const [kind, setKind] = useState<Kind>("dog");

  const shown = name.trim() || DEFAULT_NAME[kind];
  const Face = FACES[kind];
  const engraveSize = shown.length <= 6 ? 44 : shown.length <= 9 ? 34 : shown.length <= 12 ? 27 : 22;

  return (
    <section className="relative overflow-hidden">
      {/* soft mint glow, like a sunny corner */}
      <div className="pointer-events-none absolute -right-40 -top-40 h-[560px] w-[560px] rounded-full bg-mint opacity-70 blur-3xl" aria-hidden />

      <div className="relative mx-auto grid max-w-6xl items-center gap-12 px-5 pb-20 pt-12 md:grid-cols-[1.05fr_0.95fr] md:pt-20">
        <div>
          <p className="inline-flex items-center gap-2 rounded-full bg-mint px-4 py-1.5 text-sm font-bold text-green-ink">
            <span className="h-2 w-2 rounded-full bg-green" aria-hidden />
            Checked caregivers across Dhaka
          </p>

          <h1 className="mt-6 text-[clamp(2.6rem,6.4vw,4.5rem)]">
            <span className="break-words">{shown}</span> is in <span className="text-green">good hands.</span>
          </h1>

          <p className="mt-6 max-w-[33rem] text-lg text-muted">
            Book a walker, sitter or groomer who lives near you. See the full price first, chat before you say yes,
            and get a notification when the care starts and ends.
          </p>

          <div className="mt-8 flex flex-wrap gap-3">
            <Link href="/signup" className="btn btn-primary">Book a caregiver</Link>
            <Link href="/signup?role=caregiver" className="btn btn-quiet">Become a caregiver</Link>
          </div>

          <ul className="mt-7 flex flex-wrap gap-x-6 gap-y-2 text-sm font-semibold text-ink">
            <li className="flex items-center gap-1.5"><Check />ID checked by our team</li>
            <li className="flex items-center gap-1.5"><Check />Price before you book</li>
            <li className="flex items-center gap-1.5"><Check />Reviews both ways</li>
          </ul>

          {/* the playful bit */}
          <div className="mt-8 flex max-w-md flex-wrap items-center gap-2 rounded-full bg-soft p-1.5 pl-4 ring-1 ring-line">
            <label htmlFor={inputId} className="text-sm font-bold text-heading">Your pet</label>
            <input
              id={inputId}
              className="min-w-0 flex-1 rounded-full bg-surface px-3 py-2 text-sm ring-1 ring-line focus:outline-none focus:ring-2 focus:ring-green"
              maxLength={16}
              placeholder={DEFAULT_NAME[kind]}
              value={name}
              onChange={(e) => setName(e.target.value)}
              autoComplete="off"
            />
            <div className="flex gap-1" role="group" aria-label="Kind of pet">
              {(Object.keys(FACES) as Kind[]).map((k) => {
                const F = FACES[k];
                return (
                  <button
                    key={k}
                    type="button"
                    onClick={() => setKind(k)}
                    aria-pressed={kind === k}
                    aria-label={k}
                    className={`grid h-9 w-9 place-items-center rounded-full transition-colors ${kind === k ? "bg-navy text-on-navy" : "text-muted hover:bg-surface"}`}
                  >
                    <F className="h-5 w-5" />
                  </button>
                );
              })}
            </div>
          </div>
        </div>

        {/* Visual: mint blob, swinging pet tag, live update card */}
        <div className="relative mx-auto w-full max-w-[460px]" aria-hidden>
          <div className="aspect-[1/1.05] rounded-[46%_54%_48%_52%/52%_46%_54%_48%] bg-mint" />
          <svg viewBox="0 0 320 380" className="absolute inset-x-[12%] top-[2%] w-[76%]">
            <circle cx="160" cy="34" r="24" fill="none" stroke="var(--heading)" strokeWidth="6" />
            <g className="tag-swing" style={{ transformOrigin: "160px 58px" }}>
              <circle cx="160" cy="76" r="14" fill="none" stroke="var(--heading)" strokeWidth="5" />
              <circle cx="160" cy="228" r="130" fill="var(--brass)" stroke="var(--heading)" strokeWidth="5" />
              <circle cx="160" cy="228" r="112" fill="none" stroke="#c99a2e" strokeWidth="3" strokeDasharray="2 7" strokeLinecap="round" />
              <circle cx="160" cy="112" r="7" fill="var(--mint)" stroke="var(--heading)" strokeWidth="4" />
              <text x="160" y="222" textAnchor="middle" fontFamily="var(--font-sans)" fontWeight="800" fontSize={engraveSize} fill="#5b4210" letterSpacing="-0.5">
                {shown}
              </text>
              <text x="160" y="256" textAnchor="middle" fontFamily="var(--font-sans)" fontSize="15" fill="#6d5217">If I look lost, I&rsquo;m</text>
              <text x="160" y="276" textAnchor="middle" fontFamily="var(--font-sans)" fontSize="15" fill="#6d5217">out with my sitter.</text>
              <g color="#5b4210"><Face x={136} y={290} width={48} height={48} /></g>
            </g>
          </svg>

          <div className="pop card absolute -left-2 bottom-[12%] flex items-center gap-3 px-4 py-3 sm:-left-8">
            <span className="grid h-10 w-10 place-items-center rounded-2xl bg-green text-white">
              <svg viewBox="0 0 24 24" className="h-5 w-5" fill="none" stroke="currentColor" strokeWidth="2.6" strokeLinecap="round" strokeLinejoin="round"><path d="m5 12 5 5 9-10" /></svg>
            </span>
            <span>
              <span className="block font-bold text-heading">Walk update</span>
              <span className="block text-sm text-muted">{shown} is out with Karim</span>
            </span>
          </div>
        </div>
      </div>
    </section>
  );
}
