"use client";

import { useEffect, useState } from "react";

/** Light/dark switch. The choice is saved in the browser; the first visit follows the system setting. */
export function ThemeToggle() {
  const [dark, setDark] = useState(false);

  // Read what the inline script in layout.tsx already applied.
  useEffect(() => {
    setDark(document.documentElement.dataset.theme === "dark"); // eslint-disable-line react-hooks/set-state-in-effect
  }, []);

  function toggle() {
    const next = !dark;
    setDark(next);
    document.documentElement.dataset.theme = next ? "dark" : "light";
    try { localStorage.setItem("pg-theme", next ? "dark" : "light"); } catch {}
  }

  return (
    <button
      type="button"
      onClick={toggle}
      role="switch"
      aria-checked={dark}
      aria-label="Dark mode"
      className="relative h-8 w-14 shrink-0 rounded-full bg-soft ring-1 ring-line transition-colors"
    >
      <span
        className={`absolute top-1 grid h-6 w-6 place-items-center rounded-full bg-surface shadow transition-transform ${dark ? "translate-x-7" : "translate-x-1"}`}
        aria-hidden
      >
        {dark ? (
          <svg viewBox="0 0 24 24" className="h-3.5 w-3.5" fill="none" stroke="currentColor" strokeWidth="2.4" strokeLinecap="round"><path d="M20 14.5A8 8 0 0 1 9.5 4a8 8 0 1 0 10.5 10.5Z" /></svg>
        ) : (
          <svg viewBox="0 0 24 24" className="h-3.5 w-3.5" fill="none" stroke="currentColor" strokeWidth="2.4" strokeLinecap="round"><circle cx="12" cy="12" r="4" /><path d="M12 2v2M12 20v2M2 12h2M20 12h2M5 5l1.4 1.4M17.6 17.6 19 19M19 5l-1.4 1.4M6.4 17.6 5 19" /></svg>
        )}
      </span>
    </button>
  );
}

/** Runs before the page paints, so there's no light flash in dark mode. */
export const themeScript = `(function(){try{var t=localStorage.getItem('pg-theme');if(!t){t=matchMedia('(prefers-color-scheme: dark)').matches?'dark':'light'}document.documentElement.dataset.theme=t}catch(e){}document.documentElement.classList.add('js')})();`;
