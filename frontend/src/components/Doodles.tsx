// Small hand-drawn style line illustrations. They inherit color from `currentColor`.
type P = { className?: string; title?: string } & Omit<React.SVGProps<SVGSVGElement>, "children">;

const stroke = { fill: "none", stroke: "currentColor", strokeWidth: 3, strokeLinecap: "round", strokeLinejoin: "round" } as const;

function Svg({ className, title, children, viewBox = "0 0 64 64", ...rest }: P & { children: React.ReactNode; viewBox?: string }) {
  return (
    <svg viewBox={viewBox} className={className} role={title ? "img" : undefined} aria-hidden={title ? undefined : true} {...rest}>
      {title && <title>{title}</title>}
      {children}
    </svg>
  );
}

export function Paw(props: P) {
  return (
    <Svg {...props}>
      <g fill="currentColor">
        <ellipse cx="32" cy="42" rx="12" ry="10" />
        <ellipse cx="16" cy="28" rx="5" ry="6.5" transform="rotate(-18 16 28)" />
        <ellipse cx="26" cy="19" rx="5" ry="7" transform="rotate(-6 26 19)" />
        <ellipse cx="38" cy="19" rx="5" ry="7" transform="rotate(6 38 19)" />
        <ellipse cx="48" cy="28" rx="5" ry="6.5" transform="rotate(18 48 28)" />
      </g>
    </Svg>
  );
}

export function DogFace(props: P) {
  return (
    <Svg {...props}>
      <path {...stroke} d="M18 22c-6-2-10 4-9 12 1 6 5 9 8 7M46 22c6-2 10 4 9 12-1 6-5 9-8 7" />
      <path {...stroke} d="M18 24c2-7 8-11 14-11s12 4 14 11c2 8 1 18-4 23-3 3-6 4-10 4s-7-1-10-4c-5-5-6-15-4-23Z" />
      <circle cx="25" cy="31" r="2.2" fill="currentColor" />
      <circle cx="39" cy="31" r="2.2" fill="currentColor" />
      <path {...stroke} d="M28 40c2 2 6 2 8 0" />
      <ellipse cx="32" cy="37" rx="3.5" ry="2.5" fill="currentColor" />
    </Svg>
  );
}

export function CatFace(props: P) {
  return (
    <Svg {...props}>
      <path {...stroke} d="M14 26 13 9l13 9M50 26l1-17-13 9" />
      <path {...stroke} d="M14 26c0-5 8-9 18-9s18 4 18 9v8c0 10-8 17-18 17s-18-7-18-17Z" />
      <path {...stroke} d="M23 31c1.5-1.5 3.5-1.5 5 0M36 31c1.5-1.5 3.5-1.5 5 0" />
      <path {...stroke} d="M30 38h4l-2 2.5ZM32 40.5c-1 2-3 3-5 2M32 40.5c1 2 3 3 5 2" />
      <path {...stroke} d="M8 36l10 1M8 42l10-2M56 36l-10 1M56 42l-10-2" />
    </Svg>
  );
}

export function BirdFace(props: P) {
  return (
    <Svg {...props}>
      <path {...stroke} d="M20 46c-6-6-6-18 2-25 6-5 16-5 21 1 4 4 5 10 4 15" />
      <path {...stroke} d="M47 37 58 40l-11 4c-2 5-8 9-15 9-5 0-9-2-12-7" />
      <circle cx="38" cy="30" r="2.2" fill="currentColor" />
      <path {...stroke} d="M26 14c2-4 6-6 9-5" />
    </Svg>
  );
}

export function Leash(props: P) {
  return (
    <Svg {...props} viewBox="0 0 64 64">
      <path {...stroke} d="M10 54c10-6 14-18 22-26s16-10 22-16" />
      <circle {...stroke} cx="54" cy="12" r="5" />
      <path {...stroke} d="M10 54l-2 4M10 54l4 2" />
    </Svg>
  );
}

export function House(props: P) {
  return (
    <Svg {...props}>
      <path {...stroke} d="M10 30 32 12l22 18M16 26v24h32V26" />
      <path {...stroke} d="M27 50V38h10v12" />
    </Svg>
  );
}

export function Sun(props: P) {
  return (
    <Svg {...props}>
      <circle {...stroke} cx="32" cy="32" r="10" />
      <path {...stroke} d="M32 10v6M32 48v6M10 32h6M48 32h6M16.5 16.5l4 4M43.5 43.5l4 4M47.5 16.5l-4 4M20.5 43.5l-4 4" />
    </Svg>
  );
}

export function Moon(props: P) {
  return (
    <Svg {...props}>
      <path {...stroke} d="M42 46c-12 2-23-7-23-19 0-6 3-11 7-14-9 1-16 9-16 19 0 11 9 20 20 20 6 0 11-2 14-6" />
      <path {...stroke} d="M44 16l1.5 3.5L49 21l-3.5 1.5L44 26l-1.5-3.5L39 21l3.5-1.5Z" />
    </Svg>
  );
}

export function Bowl(props: P) {
  return (
    <Svg {...props}>
      <path {...stroke} d="M10 34h44c-1 10-10 16-22 16S11 44 10 34Z" />
      <path {...stroke} d="M20 34c0-5 3-8 6-8s4 3 6 3 3-5 7-5 6 4 6 10" />
    </Svg>
  );
}

export function Scissors(props: P) {
  return (
    <Svg {...props}>
      <circle {...stroke} cx="18" cy="46" r="7" />
      <circle {...stroke} cx="46" cy="46" r="7" />
      <path {...stroke} d="M23 41 46 12M41 41 18 12" />
    </Svg>
  );
}

export function Ball(props: P) {
  return (
    <Svg {...props}>
      <circle {...stroke} cx="32" cy="32" r="20" />
      <path {...stroke} d="M15 22c8 4 10 16 4 26M49 22c-8 4-10 16-4 26" />
    </Svg>
  );
}
