import { validateSlot } from './slot-validator';

describe('validateSlot', () => {
  const now = new Date('2026-03-02T09:00');

  it('accepts a slot inside working hours', () => {
    expect(validateSlot('2026-03-03', '10:00', '11:00', now)).toBeNull();
  });

  it('accepts the 08:00 and 20:00 boundaries and exactly 4 hours', () => {
    expect(validateSlot('2026-03-03', '08:00', '12:00', now)).toBeNull();
    expect(validateSlot('2026-03-03', '16:00', '20:00', now)).toBeNull();
  });

  it('rejects end before or equal to start', () => {
    expect(validateSlot('2026-03-03', '10:00', '10:00', now)).toBe('End time must be after start time.');
    expect(validateSlot('2026-03-03', '11:00', '10:00', now)).toBe('End time must be after start time.');
  });

  it('rejects a start in the past', () => {
    expect(validateSlot('2026-03-02', '08:59', '09:30', now)).toBe('A booking cannot start in the past.');
  });

  it('rejects times outside working hours', () => {
    expect(validateSlot('2026-03-03', '07:59', '09:00', now)).toContain('working hours');
    expect(validateSlot('2026-03-03', '19:00', '20:01', now)).toContain('working hours');
  });

  it('rejects bookings longer than 4 hours', () => {
    expect(validateSlot('2026-03-03', '10:00', '14:01', now)).toBe('A booking cannot be longer than 4 hours.');
  });

  it('returns null while fields are incomplete', () => {
    expect(validateSlot('2026-03-03', '', '11:00', now)).toBeNull();
  });
});
