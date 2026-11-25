"use client";

import { useEffect, useRef, type ElementType, type ReactNode } from "react";

type From = "left" | "right" | "up";

/**
 * Slides its content in from the side the first time it scrolls into view.
 * Content is only hidden when JavaScript is running (the `js` class on <html>),
 * and stays still for people who turned on "reduce motion".
 */
export function Reveal({
  children,
  from = "up",
  delay = 0,
  as: Tag = "div",
  className = "",
}: {
  children: ReactNode;
  from?: From;
  delay?: number;
  as?: ElementType;
  className?: string;
}) {
  const ref = useRef<HTMLElement>(null);

  useEffect(() => {
    const el = ref.current;
    if (!el) return;
    const observer = new IntersectionObserver(
      ([entry]) => {
        if (entry.isIntersecting) {
          el.classList.add("is-visible");
          observer.disconnect(); // animate once
        }
      },
      { threshold: 0.15, rootMargin: "0px 0px -40px 0px" },
    );
    observer.observe(el);
    return () => observer.disconnect();
  }, []);

  return (
    <Tag ref={ref} data-reveal={from} className={className} style={{ "--reveal-delay": `${delay}ms` } as React.CSSProperties}>
      {children}
    </Tag>
  );
}
