import type { PriceUnit } from "./types";
import { PRICE_UNIT_LABELS } from "./types";

/** All times are shown in Dhaka time, whatever the viewer's computer is set to. */
const TZ = "Asia/Dhaka";

export const formatTaka = (amount: number) => `Tk ${Math.round(amount).toLocaleString("en-US")}`;

export const formatPrice = (amount: number, unit: PriceUnit) => `${formatTaka(amount)} ${PRICE_UNIT_LABELS[unit]}`;

export const formatDate = (iso: string) =>
  new Date(iso).toLocaleDateString("en-GB", { timeZone: TZ, weekday: "short", day: "numeric", month: "short" });

export const formatTime = (iso: string) =>
  new Date(iso).toLocaleTimeString("en-US", { timeZone: TZ, hour: "numeric", minute: "2-digit" });

export const formatDateTime = (iso: string) => `${formatDate(iso)}, ${formatTime(iso)}`;

/** "09:00:00" -> "9:00 AM" */
export function formatClock(time: string) {
  const [h, m] = time.split(":").map(Number);
  const suffix = h >= 12 ? "PM" : "AM";
  const hour = h % 12 === 0 ? 12 : h % 12;
  return `${hour}:${String(m).padStart(2, "0")} ${suffix}`;
}

/** Same rules as the server (BookingPricing.cs), only for showing an estimate before sending. */
export function estimateTotal(unit: PriceUnit, price: number, start: Date, end: Date): number | null {
  const hours = (end.getTime() - start.getTime()) / 3_600_000;
  if (!(hours > 0)) return null;
  const units =
    unit === "PerHour" ? Math.max(1, Math.ceil(hours)) :
    unit === "PerVisit" ? 1 :
    Math.max(1, Math.ceil(hours / 24));
  return units * price;
}

/** Build an ISO string in Dhaka time from <input type=date> and <input type=time> values. */
export const dhakaIso = (date: string, time: string) => `${date}T${time}:00+06:00`;

export function todayInDhaka(offsetDays = 0) {
  const d = new Date(Date.now() + offsetDays * 86_400_000);
  return d.toLocaleDateString("en-CA", { timeZone: TZ }); // YYYY-MM-DD
}

/** "just now", "5 min ago", "3 h ago", else the date. */
export function timeAgo(iso: string) {
  const s = (Date.now() - new Date(iso).getTime()) / 1000;
  if (s < 60) return "just now";
  if (s < 3600) return `${Math.floor(s / 60)} min ago`;
  if (s < 86400) return `${Math.floor(s / 3600)} h ago`;
  return formatDate(iso);
}
