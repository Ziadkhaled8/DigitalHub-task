import { AbstractControl, ValidationErrors, ValidatorFn } from '@angular/forms';
import { combineLocal } from './time';

/** Mirrors the API's office rules so most mistakes are caught before a request is sent. */
export const OFFICE_RULES = {
  openTime: '08:00',
  closeTime: '20:00',
  maxDurationHours: 4,
} as const;

/**
 * Checks a slot made of `yyyy-MM-dd` + `HH:mm` + `HH:mm` (browser local time).
 * Returns a user-facing message, or null when the slot is valid.
 * Start and end always share the date, so the "same day" rule holds by construction.
 */
export function validateSlot(date: string, startTime: string, endTime: string, now = new Date()): string | null {
  const start = combineLocal(date, startTime);
  const end = combineLocal(date, endTime);
  if (!start || !end) {
    return null;
  }
  if (end <= start) {
    return 'End time must be after start time.';
  }
  if (start < now) {
    return 'A booking cannot start in the past.';
  }
  if (startTime < OFFICE_RULES.openTime || endTime > OFFICE_RULES.closeTime) {
    return `Bookings must fall within working hours (${OFFICE_RULES.openTime} to ${OFFICE_RULES.closeTime}).`;
  }
  if (end.getTime() - start.getTime() > OFFICE_RULES.maxDurationHours * 60 * 60 * 1000) {
    return `A booking cannot be longer than ${OFFICE_RULES.maxDurationHours} hours.`;
  }
  return null;
}

/** Group validator for a form with `date`, `startTime` and `endTime` controls. Sets `{ slot: message }`. */
export function slotValidator(now: () => Date = () => new Date()): ValidatorFn {
  return (group: AbstractControl): ValidationErrors | null => {
    const { date, startTime, endTime } = group.value as { date?: string; startTime?: string; endTime?: string };
    const message = validateSlot(date ?? '', startTime ?? '', endTime ?? '', now());
    return message ? { slot: message } : null;
  };
}
