import { describe, expect, it } from 'vitest'
import { toAppointmentPayload, validateAppointmentDraft } from '../src/appointmentForm'

describe('appointment form contract', () => {
  it('creates a UTC payload with the requested duration', () => {
    const payload = toAppointmentPayload({ patientId: 'patient-1', doctorName: 'Dr. Miriam Keller', date: '2035-05-10', time: '09:00', durationMinutes: 60, reason: 'Kontrolle' })
    expect(payload.startsAtUtc).toBe('2035-05-10T07:00:00.000Z')
    expect(payload.endsAtUtc).toBe('2035-05-10T08:00:00.000Z')
    expect(payload.confirmed).toBe(true)
  })

  it('rejects missing required fields before making an API request', () => {
    expect(validateAppointmentDraft({ patientId: '', doctorName: 'Dr. Test', date: '2035-05-10', time: '09:00', durationMinutes: 30, reason: 'Kontrolle' })).toBe('Bitte füllen Sie alle Pflichtfelder aus.')
  })
})
