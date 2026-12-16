import { test, expect } from '@playwright/test';

test('login and inspect German dashboard', async ({ page }) => {
  await page.goto('/');
  await page.getByLabel('E-Mail').fill('admin@praxisflow.local');
  await page.getByLabel('Passwort').fill('PraxisFlow-Demo-2026!');
  await page.getByRole('button', { name: 'Anmelden' }).click();
  await expect(page.getByRole('heading', { name: 'Übersicht' })).toBeVisible();
  await page.getByRole('button', { name: 'KI-Rezeption', exact: true }).click();
  await expect(page.getByRole('heading', { name: 'KI-Rezeption', exact: true }).first()).toBeVisible();
});

test('AI receptionist executes a backend tool and shows the workflow', async ({ page }) => {
  await page.goto('/')
  await page.getByLabel('E-Mail').fill('admin@praxisflow.local')
  await page.getByLabel('Passwort').fill('PraxisFlow-Demo-2026!')
  await page.getByRole('button', { name: 'Anmelden' }).click()
  await expect(page.getByRole('heading', { name: 'Übersicht', exact: true })).toBeVisible()
  await page.getByRole('button', { name: 'KI-Rezeption', exact: true }).click()
  await page.getByLabel('Nachricht an die KI').fill('Wie sind die Öffnungszeiten der Praxis?')
  await page.getByRole('button', { name: 'Anfrage verarbeiten' }).click()
  await expect(page.getByText('Die Tool-Ausführung wurde abgeschlossen. Bitte prüfen Sie das Ergebnis im Workflow.')).toBeVisible()
  await expect(page.getByText('Historischer Ablauf')).toBeVisible()
  await page.reload()
  await page.getByRole('button', { name: 'KI-Rezeption', exact: true }).click()
  await expect(page.locator('.conversation-item').first()).toBeVisible()
  await page.locator('.conversation-item').first().click()
  await expect(page.locator('.bubble.user').filter({ hasText: 'Wie sind die Öffnungszeiten der Praxis?' })).toBeVisible()
  await expect(page.getByText('Historischer Ablauf')).toBeVisible()
})

test('manages a mock integration and protects unknown integration access', async ({ page }) => {
  const name = `Playwright-Integration-${Date.now()}`
  await page.goto('/')
  await page.getByLabel('E-Mail').fill('admin@praxisflow.local')
  await page.getByLabel('Passwort').fill('PraxisFlow-Demo-2026!')
  await page.getByRole('button', { name: 'Anmelden' }).click()
  await page.getByRole('button', { name: 'Integrationen', exact: true }).click()
  await page.getByLabel('Integrationsname').fill(name)
  await page.getByRole('button', { name: 'Integration anlegen' }).click()
  await expect(page.locator('.integration-row').filter({ hasText: name })).toBeVisible()
  await page.locator('.integration-row').filter({ hasText: name }).click()
  await page.getByRole('button', { name: 'Verbindung testen' }).click()
  await expect(page.getByText('Connected', { exact: true })).toBeVisible()
  await expect(page.getByText('ConnectionTest')).toBeVisible()
  const row = page.locator('.integration-row').filter({ hasText: name })
  await row.getByRole('button', { name: 'Deaktivieren' }).click()
  await expect(row.getByRole('button', { name: 'Aktivieren' })).toBeVisible()
  await row.getByRole('button', { name: 'Aktivieren' }).click()
  await expect(row.getByRole('button', { name: 'Deaktivieren' })).toBeVisible()
  const token = await page.evaluate(() => localStorage.getItem('praxisflow-token'))
  const unauthorized = await page.request.get(`http://127.0.0.1:5080/api/integrations/${crypto.randomUUID()}`, { headers: { Authorization: `Bearer ${token}` } })
  expect(unauthorized.status()).toBe(404)
})

test('creates an appointment, updates another dashboard, and handles conflicts', async ({ page, context }) => {
  const future = new Date(Date.now() + (500 + Math.floor(Math.random() * 10000)) * 24 * 60 * 60 * 1000).toISOString().slice(0, 10)
  const reason = `Playwright-Termin-${Date.now()}`
  await page.goto('/')
  await page.getByLabel('E-Mail').fill('admin@praxisflow.local')
  await page.getByLabel('Passwort').fill('PraxisFlow-Demo-2026!')
  await page.getByRole('button', { name: 'Anmelden' }).click()
  await expect(page.getByRole('heading', { name: 'Übersicht', exact: true })).toBeVisible()
  const dashboardPage = await context.newPage()
  await dashboardPage.goto('/')
  await expect(dashboardPage.getByRole('heading', { name: 'Übersicht', exact: true })).toBeVisible()
  const upcomingBefore = await dashboardPage.locator('.metrics > div').nth(2).locator('strong').innerText()

  await page.getByRole('button', { name: 'Termine', exact: true }).click()
  await page.getByLabel('Patient').selectOption({ index: 1 })
  await page.getByLabel('Arzt').selectOption('Dr. Tobias Brandt')
  await page.getByLabel('Datum').fill(future)
  await page.getByLabel('Uhrzeit').selectOption({ label: '09:00 Uhr' })
  await page.getByLabel('Anlass').fill(reason)
  let createStatus = 0
  page.on('response', response => { if (response.url().endsWith('/api/appointments') && response.request().method() === 'POST') createStatus = response.status() })
  await page.getByRole('button', { name: 'Termin bestätigen' }).click()
  await expect.poll(() => createStatus).toBe(200)
  await expect(page.getByRole('status')).toHaveText('Der Termin wurde erfolgreich angelegt.')
  await expect(page.getByText(reason)).toBeVisible()
  await expect(dashboardPage.locator('.metrics > div').nth(2).locator('strong')).not.toHaveText(upcomingBefore)

  await page.getByRole('button', { name: 'Termin bestätigen' }).click()
  await expect(page.getByRole('alert')).toHaveText('Dieser Zeitraum ist bereits vergeben. Bitte wählen Sie eine andere Uhrzeit.')
  await dashboardPage.close()
})
