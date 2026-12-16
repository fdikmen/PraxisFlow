<script setup lang="ts">
import { computed, onMounted, ref } from 'vue'
import { HubConnectionBuilder } from '@microsoft/signalr'
import { isAxiosError } from 'axios'
import { api, type Appointment, type ConversationDetail, type ConversationMessage, type ConversationSummary, type Integration, type IntegrationDetail, type Patient } from './api'
import { toAppointmentPayload, validateAppointmentDraft } from './appointmentForm'
import logoUrl from './assets/praxisflow-logo.svg'

type WorkflowStep = { atUtc: string; step: string; status: string; detail: string; durationMs?: number; payload?: string }
type Dashboard = { totalPatients: number; todayAppointments: number; upcomingAppointments: number; cancelledAppointments: number }

const token = ref(localStorage.getItem('praxisflow-token'))
const email = ref('admin@praxisflow.local')
const password = ref('PraxisFlow-Demo-2026!')
const loginError = ref('')
const section = ref('dashboard')
const patients = ref<Patient[]>([])
const appointments = ref<Appointment[]>([])
const dashboard = ref<Dashboard>({ totalPatients: 0, todayAppointments: 0, upcomingAppointments: 0, cancelledAppointments: 0 })
const search = ref('')
const aiMessage = ref('Ich möchte nächste Woche einen Termin. Welche Termine sind verfügbar?')
const aiReply = ref('')
const workflow = ref<WorkflowStep[]>([])
const aiLoading = ref(false)
const aiError = ref('')
const conversations = ref<ConversationSummary[]>([])
const selectedConversationId = ref<string | null>(null)
const conversationMessages = ref<ConversationMessage[]>([])
const conversationWorkflows = ref<ConversationDetail['workflows']>([])
const conversationLoading = ref(false)
const integrations = ref<Integration[]>([])
const integrationDetail = ref<IntegrationDetail | null>(null)
const integrationName = ref('Demo Kalender')
const integrationType = ref('Mock')
const integrationLoading = ref(false)
const integrationError = ref('')
const loading = ref(false)
const formLoading = ref(false)
const formError = ref('')
const formSuccess = ref('')
const newPatientId = ref('')
const newDoctor = ref('Dr. Miriam Keller')
const newDate = ref('')
const newTime = ref('09:00')
const newDuration = ref('30')
const newReason = ref('Kontrolltermin')

const doctors = ['Dr. Miriam Keller', 'Dr. Tobias Brandt']
const timeSlots = ['08:00', '08:30', '09:00', '09:30', '10:00', '10:30', '11:00', '11:30', '14:00', '14:30', '15:00', '15:30', '16:00', '16:30', '17:00']
const isLoggedIn = computed(() => Boolean(token.value))
const title = computed(() => ({ dashboard: 'Übersicht', patients: 'Patienten', appointments: 'Termine', ai: 'KI-Rezeption', workflow: 'KI-Workflow', integrations: 'Integrationen', activity: 'Aktivitätsprotokoll' } as Record<string, string>)[section.value])
const minimumDate = computed(() => new Date().toISOString().slice(0, 10))

async function login() {
  try {
    const response = await api.post('/auth/login', { email: email.value, password: password.value })
    token.value = response.data.token as string
    localStorage.setItem('praxisflow-token', token.value)
    await load()
  } catch {
    loginError.value = 'Anmeldung fehlgeschlagen.'
  }
}

async function load() {
  if (!token.value) return
  loading.value = true
  try {
    const [dashboardResponse, patientsResponse, appointmentsResponse] = await Promise.all([api.get('/dashboard'), api.get('/patients'), api.get('/appointments')])
    dashboard.value = dashboardResponse.data as Dashboard
    patients.value = patientsResponse.data as Patient[]
    appointments.value = appointmentsResponse.data as Appointment[]
    await loadConversations()
    await loadIntegrations()
  } finally {
    loading.value = false
  }
}

async function loadIntegrations() { integrations.value = (await api.get('/integrations')).data as Integration[] }
async function createIntegration() {
  integrationError.value = ''
  try { const created = (await api.post('/integrations', { name: integrationName.value, providerType: integrationType.value, configuration: integrationType.value === 'Webhook' ? { secret: 'synthetic-webhook-secret-1234' } : { environment: 'demo' }, enabled: true })).data as Integration; integrations.value = [created, ...integrations.value]; await inspectIntegration(created.id) } catch { integrationError.value = 'Die Integration konnte nicht angelegt werden.' }
}
async function inspectIntegration(id: string) { integrationLoading.value = true; try { integrationDetail.value = (await api.get(`/integrations/${id}`)).data as IntegrationDetail } finally { integrationLoading.value = false } }
async function testIntegration(id: string) { integrationLoading.value = true; try { integrationDetail.value = (await api.post(`/integrations/${id}/test`)).data as IntegrationDetail; await loadIntegrations() } catch { integrationError.value = 'Der Verbindungstest ist fehlgeschlagen.' } finally { integrationLoading.value = false } }
async function toggleIntegration(integration: Integration) { const endpoint = integration.enabled ? 'disable' : 'enable'; await api.post(`/integrations/${integration.id}/${endpoint}`); await loadIntegrations(); if (integrationDetail.value?.integration.id === integration.id) await inspectIntegration(integration.id) }

async function loadConversations() {
  conversations.value = (await api.get('/conversations')).data as ConversationSummary[]
}

async function openConversation(id: string) {
  conversationLoading.value = true
  try {
    const detail = (await api.get(`/conversations/${id}`)).data as ConversationDetail
    selectedConversationId.value = id
    conversationMessages.value = detail.messages
    conversationWorkflows.value = detail.workflows
    aiReply.value = detail.messages.filter(message => message.role === 'assistant').at(-1)?.content ?? ''
    const latest = detail.workflows[0]
    workflow.value = latest ? [{ atUtc: latest.startedAtUtc, step: 'Persisted workflow', status: latest.status, detail: latest.error ?? 'Historischer Ablauf', durationMs: latest.durationMs ?? 0 }] : []
  } finally { conversationLoading.value = false }
}

async function newConversation() {
  const summary = (await api.post('/conversations')).data as ConversationSummary
  conversations.value = [summary, ...conversations.value]
  selectedConversationId.value = summary.id
  conversationMessages.value = []
  conversationWorkflows.value = []
  aiReply.value = ''
  workflow.value = []
}

async function archiveConversation() {
  if (!selectedConversationId.value) return
  await api.post(`/conversations/${selectedConversationId.value}/archive`)
  conversations.value = conversations.value.filter(item => item.id !== selectedConversationId.value)
  selectedConversationId.value = null
  conversationMessages.value = []
  conversationWorkflows.value = []
}

async function findPatients() {
  patients.value = (await api.get('/patients', { params: { search: search.value } })).data as Patient[]
}

async function createAppointment() {
  formError.value = ''
  formSuccess.value = ''
  const draft = { patientId: newPatientId.value, doctorName: newDoctor.value, date: newDate.value, time: newTime.value, durationMinutes: Number(newDuration.value), reason: newReason.value }
  const validationError = validateAppointmentDraft(draft)
  if (validationError) {
    formError.value = validationError
    return
  }
  formLoading.value = true
  try {
    await api.post('/appointments', toAppointmentPayload(draft))
    formSuccess.value = 'Der Termin wurde erfolgreich angelegt.'
    // The write result is authoritative; a refresh failure must not hide a successful booking.
    try { await load() } catch { /* The SignalR update or a later refresh can recover the list. */ }
  } catch (error: unknown) {
    if (isAxiosError(error) && error.response?.status === 409) formError.value = 'Dieser Zeitraum ist bereits vergeben. Bitte wählen Sie eine andere Uhrzeit.'
    else if (isAxiosError(error) && typeof error.response?.data?.detail === 'string') formError.value = error.response.data.detail as string
    else formError.value = 'Der Termin konnte nicht angelegt werden. Bitte prüfen Sie Ihre Eingaben.'
  } finally {
    formLoading.value = false
  }
}

const confirmationPending = computed(() => workflow.value.some(step => step.status === 'waiting'))

async function ask(confirmed = false) {
  aiLoading.value = true
  aiError.value = ''
  try {
    const response = await api.post('/ai/chat', { message: aiMessage.value, confirmed, conversationId: selectedConversationId.value, requestId: crypto.randomUUID() })
    aiReply.value = response.data.reply as string
    workflow.value = response.data.workflow as WorkflowStep[]
    selectedConversationId.value = response.data.conversationId as string
    await loadConversations()
    await openConversation(selectedConversationId.value)
  } catch {
    aiError.value = 'Die KI-Rezeption ist momentan nicht erreichbar.'
  } finally {
    aiLoading.value = false
  }
}

function logout() {
  localStorage.removeItem('praxisflow-token')
  token.value = null
}

onMounted(async () => {
  await load()
  if (!token.value) return
  const connection = new HubConnectionBuilder().withUrl('http://127.0.0.1:5080/hubs/updates', { accessTokenFactory: () => token.value ?? '' }).withAutomaticReconnect().build()
  connection.on('appointmentChanged', () => load())
  await connection.start().catch(() => undefined)
})
</script>

<template>
  <div v-if="!isLoggedIn" class="login"><div class="login-card"><div class="brand"><img :src="logoUrl" alt="" />PraxisFlow</div><h1>Digitale Rezeption</h1><p class="muted">Sichere Demo-Umgebung für Praxisteams</p><form @submit.prevent="login"><label>E-Mail<input v-model="email" type="email" /></label><label>Passwort<input v-model="password" type="password" /></label><button>Anmelden</button><small v-if="loginError" class="error">{{ loginError }}</small></form></div></div>
  <div v-else class="app-shell">
    <aside><div class="brand"><img :src="logoUrl" alt="" />PraxisFlow</div><div class="practice">Praxis am Stadtpark<br /><small>Berlin · Demo</small></div><nav><button v-for="(label, key) in { dashboard: 'Übersicht', patients: 'Patienten', appointments: 'Termine', ai: 'KI-Rezeption', workflow: 'KI-Workflow', integrations: 'Integrationen', activity: 'Aktivität' }" :key="key" :class="{ active: section === key }" @click="section = key">{{ label }}</button></nav><button class="logout" @click="logout">Abmelden</button></aside>
    <main><header><div><span class="eyebrow">PRAXISBETRIEB</span><h1>{{ title }}</h1></div><div class="user">AS <span>Admin</span></div></header><div v-if="loading" class="notice">Daten werden geladen …</div>
      <section v-if="section === 'dashboard'"><div class="hero"><div><span class="eyebrow">PRAXIS AM STADTPARK · BERLIN</span><h2>Guten Morgen, Praxis-Team.</h2><p>Behalten Sie Termine und Patientenanfragen im Blick.</p></div><button @click="section = 'appointments'">Termin anlegen →</button></div><div class="metrics"><div><span>Patienten gesamt</span><strong>{{ dashboard.totalPatients }}</strong><em>Synthetische Demo-Daten</em></div><div><span>Termine heute</span><strong>{{ dashboard.todayAppointments }}</strong><em>Live aus PostgreSQL</em></div><div><span>Kommende Termine</span><strong>{{ dashboard.upcomingAppointments }}</strong><em>Geplante Termine</em></div><div><span>Abgesagt</span><strong>{{ dashboard.cancelledAppointments }}</strong><em>Aktueller Zeitraum</em></div></div><div class="grid"><div class="panel"><div class="panel-title"><h3>Nächste Termine</h3><button class="link" @click="section = 'appointments'">Alle anzeigen</button></div><div v-for="appointment in appointments.slice(0, 5)" :key="appointment.id" class="row"><div class="date">{{ new Date(appointment.startsAtUtc).toLocaleDateString('de-DE', { day: '2-digit', month: 'short' }) }}</div><div><strong>{{ appointment.patientName }}</strong><small>{{ appointment.doctorName }} · {{ appointment.reason }}</small></div><span class="status">Geplant</span></div></div><div class="panel accent"><span class="eyebrow">ASSISTENZ</span><h3>Natürlich kommunizieren.</h3><p>Die KI-Rezeption führt geprüfte Geschäftsprozesse über sichere Backend-Tools aus.</p><button @click="section = 'ai'">Anfrage starten →</button></div></div></section>
      <section v-else-if="section === 'patients'" class="panel page"><div class="panel-title"><div><span class="eyebrow">PATIENTENVERWALTUNG</span><h2>Patienten</h2></div><input v-model="search" placeholder="Name suchen …" @input="findPatients" /></div><div class="table"><div class="thead"><span>Name</span><span>Geburtsdatum</span><span>Kontakt</span></div><div v-for="patient in patients" :key="patient.id" class="trow"><strong>{{ patient.firstName }} {{ patient.lastName }}</strong><span>{{ patient.birthDate }}</span><span>{{ patient.email }}<small>{{ patient.phone }}</small></span></div></div></section>
      <section v-else-if="section === 'appointments'" class="panel page"><span class="eyebrow">PLANUNG</span><h2>Termin anlegen</h2><p class="muted">Die finale Verfügbarkeit wird vom Backend geprüft. Konflikte werden sicher mit HTTP 409 abgewiesen.</p><form class="appointment-form" @submit.prevent="createAppointment"><label>Patient<select v-model="newPatientId" required><option value="" disabled>Patient auswählen</option><option v-for="patient in patients" :key="patient.id" :value="patient.id">{{ patient.firstName }} {{ patient.lastName }}</option></select></label><label>Arzt<select v-model="newDoctor" required><option v-for="doctor in doctors" :key="doctor">{{ doctor }}</option></select></label><label>Datum<input v-model="newDate" :min="minimumDate" required type="date" /></label><label>Uhrzeit<select v-model="newTime" required><option v-for="slot in timeSlots" :key="slot" :value="slot">{{ slot }} Uhr</option></select></label><label>Dauer<select v-model="newDuration"><option value="30">30 Minuten</option><option value="60">60 Minuten</option></select></label><label>Anlass<input v-model="newReason" required maxlength="240" /></label><button :disabled="formLoading" type="submit">{{ formLoading ? 'Wird gespeichert …' : 'Termin bestätigen' }}</button></form><div v-if="formSuccess" class="success" role="status">{{ formSuccess }}</div><div v-if="formError" class="error-box" role="alert">{{ formError }}</div><div class="panel-title table-heading"><h3>Bestehende Termine</h3></div><div class="table"><div class="thead"><span>Patient</span><span>Zeit</span><span>Arzt / Anlass</span></div><div v-for="appointment in appointments" :key="appointment.id" class="trow"><strong>{{ appointment.patientName }}</strong><span>{{ new Date(appointment.startsAtUtc).toLocaleString('de-DE', { dateStyle: 'medium', timeStyle: 'short' }) }}</span><span>{{ appointment.doctorName }}<small>{{ appointment.reason }}</small></span></div></div></section>
      <section v-else-if="section === 'ai'" class="ai-grid"><div class="panel conversation-sidebar"><div class="panel-title"><h3>Unterhaltungen</h3><button class="link" @click="newConversation">+ Neu</button></div><button v-for="conversation in conversations" :key="conversation.id" class="conversation-item" :class="{ active: selectedConversationId === conversation.id }" @click="openConversation(conversation.id)">{{ conversation.preview }}<small>{{ new Date(conversation.updatedAtUtc).toLocaleString('de-DE') }}</small></button><p v-if="!conversations.length" class="muted">Noch keine Unterhaltungen.</p></div><div class="panel chat"><span class="eyebrow">{{ aiLoading ? 'LLM-ANFRAGE LÄUFT' : 'PERSISTENTE KI-REZEPTION' }}</span><div class="panel-title"><div><h2>KI-Rezeption</h2><p v-if="selectedConversationId" class="muted">Unterhaltung gespeichert</p></div><button v-if="selectedConversationId" class="secondary" @click="archiveConversation">Archivieren</button></div><div v-if="conversationLoading" class="notice">Unterhaltung wird geladen …</div><div v-for="message in conversationMessages" :key="message.sequence" class="bubble" :class="message.role === 'user' ? 'user' : 'assistant'">{{ message.content }}</div><textarea v-model="aiMessage" rows="4" aria-label="Nachricht an die KI"></textarea><button :disabled="aiLoading" @click="ask()">{{ aiLoading ? 'Wird verarbeitet …' : 'Anfrage verarbeiten →' }}</button><div v-if="confirmationPending" class="confirmation-box"><strong>Bestätigung erforderlich</strong><p>Diese Aktion verändert Praxisdaten. Möchten Sie sie wirklich ausführen?</p><button @click="ask(true)">Aktion bestätigen</button><button class="secondary" @click="workflow = []">Ablehnen</button></div><div v-if="aiError" class="error-box" role="alert">{{ aiError }}</div></div><div class="panel"><span class="eyebrow">WORKFLOW INSPECTOR</span><h3>Kontrollierte Ausführung</h3><div v-for="(step, index) in workflow" :key="`${step.atUtc}-${step.step}-${index}`" class="step"><span class="dot">✓</span><div><strong>{{ step.step }}</strong><small>{{ step.status }} · {{ step.detail }}<template v-if="step.durationMs"> · {{ step.durationMs }} ms</template></small><small v-if="step.payload">Payload: {{ step.payload }}</small></div></div><p v-if="!workflow.length" class="muted">Die Ausführungsschritte erscheinen hier.</p><div v-for="execution in conversationWorkflows" :key="execution.id" class="history-workflow"><strong>{{ execution.status }}</strong><small>{{ new Date(execution.startedAtUtc).toLocaleString('de-DE') }} · {{ execution.durationMs ?? 0 }} ms</small><small v-for="tool in execution.toolExecutions" :key="tool.toolCallId">{{ tool.toolName }} · {{ tool.status }}</small></div></div></section>
      <section v-else-if="section === 'integrations'" class="integration-page"><div class="panel page"><div class="panel-title"><div><span class="eyebrow">VERBINDUNGEN</span><h2>Integration Hub</h2></div><span class="muted">Mock und signierte Webhooks</span></div><div class="integration-form"><input v-model="integrationName" aria-label="Integrationsname" placeholder="Name der Integration" /><select v-model="integrationType" aria-label="Integrationstyp"><option value="Mock">Mock-Provider</option><option value="Webhook">Generischer Webhook</option></select><button @click="createIntegration">Integration anlegen</button></div><div v-if="integrationError" class="error-box" role="alert">{{ integrationError }}</div><p v-if="!integrations.length" class="muted">Noch keine Integrationen angelegt.</p><div v-for="integration in integrations" :key="integration.id" class="integration-row" @click="inspectIntegration(integration.id)"><div><strong>{{ integration.name }}</strong><small>{{ integration.providerType }} · {{ integration.status }}</small></div><span class="status">{{ integration.enabled ? 'Aktiv' : 'Deaktiviert' }}</span><button class="secondary" @click.stop="toggleIntegration(integration)">{{ integration.enabled ? 'Deaktivieren' : 'Aktivieren' }}</button></div></div><div v-if="integrationDetail" class="panel page"><div class="panel-title"><div><span class="eyebrow">DETAILS</span><h3>{{ integrationDetail.integration.name }}</h3></div><button :disabled="integrationLoading || !integrationDetail.integration.enabled" @click="testIntegration(integrationDetail.integration.id)">{{ integrationLoading ? 'Prüfe …' : 'Verbindung testen' }}</button></div><p>Status: <strong>{{ integrationDetail.integration.status }}</strong></p><p v-if="integrationDetail.integration.lastSuccessfulSyncUtc" class="muted">Letzter erfolgreicher Test: {{ new Date(integrationDetail.integration.lastSuccessfulSyncUtc).toLocaleString('de-DE') }}</p><p v-if="integrationDetail.integration.lastError" class="error-box">{{ integrationDetail.integration.lastError }}</p><h3>Ausführungshistorie</h3><div v-for="execution in integrationDetail.executions" :key="execution.id" class="execution-row"><strong>{{ execution.operation }}</strong><span>{{ execution.status }} · {{ execution.durationMs ?? 0 }} ms</span><small v-if="execution.detail">{{ execution.detail }}</small><small v-if="execution.error" class="error">{{ execution.error }}</small></div></div></section><section v-else class="panel page"><span class="eyebrow">STATUS</span><h2>{{ title }}</h2><p>Dieser Bereich zeigt ausschließlich echte Backend-Ereignisse.</p></section>
    </main>
  </div>
</template>
