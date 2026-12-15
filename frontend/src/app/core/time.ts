/** Formats a Date as `yyyy-MM-dd` in the browser's local time (the format of `<input type="date">`). */
export function toDateInputValue(date: Date): string {
  const pad = (n: number) => String(n).padStart(2, '0');
  return `${date.getFullYear()}-${pad(date.getMonth() + 1)}-${pad(date.getDate())}`;
}

export function todayDateInputValue(): string {
  return toDateInputValue(new Date());
}

/**
 * Combines `yyyy-MM-dd` and `HH:mm` (browser local time) into a Date.
 * Returns null if either part is missing or invalid.
 */
export function combineLocal(date: string, time: string): Date | null {
  if (!date || !time) {
    return null;
  }
  const result = new Date(`${date}T${time}`);
  return Number.isNaN(result.getTime()) ? null : result;
}

export function hasEnded(booking: { endTime: string }, now = new Date()): boolean {
  return new Date(booking.endTime).getTime() <= now.getTime();
}

export function isInProgress(booking: { startTime: string; endTime: string }, now = new Date()): boolean {
  return new Date(booking.startTime).getTime() <= now.getTime() && !hasEnded(booking, now);
}
