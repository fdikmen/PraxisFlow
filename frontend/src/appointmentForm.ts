export type AppointmentDraft = {
  patientId: string
  doctorName: string
  date: string
  time: string
  durationMinutes: number
  reason: string
}

export function validateAppointmentDraft(draft: AppointmentDraft): string | null {
  if (!draft.patientId || !draft.doctorName || !draft.date || !draft.time || !draft.reason.trim()) return 'Bitte füllen Sie alle Pflichtfelder aus.'
  if (draft.durationMinutes <= 0) return 'Die Termindauer muss positiv sein.'
  return null
}

export function toAppointmentPayload(draft: AppointmentDraft) {
  const startsAt = new Date(`${draft.date}T${draft.time}:00`)
  const endsAt = new Date(startsAt.getTime() + draft.durationMinutes * 60_000)
  return { patientId: draft.patientId, doctorName: draft.doctorName, startsAtUtc: startsAt.toISOString(), endsAtUtc: endsAt.toISOString(), reason: draft.reason.trim(), confirmed: true }
}
