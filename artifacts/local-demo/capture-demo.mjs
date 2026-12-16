import { chromium } from '../../frontend/node_modules/playwright/index.mjs';
import fs from 'node:fs/promises';

const output = new URL('./screenshots/', import.meta.url);
await fs.mkdir(output, { recursive: true });
const browser = await chromium.launch({ headless: true });
const page = await browser.newPage({ viewport: { width: 1440, height: 900 }, deviceScaleFactor: 1 });

await page.goto('http://127.0.0.1:5173/', { waitUntil: 'networkidle' });
await page.getByLabel('E-Mail').fill('admin@praxisflow.local');
await page.getByLabel('Passwort').fill('PraxisFlow-Demo-2026!');
await page.getByRole('button', { name: 'Anmelden' }).click();
await page.waitForTimeout(500);

const screens = [
  ['01-login-dashboard.png', 'Übersicht'],
  ['02-patienten.png', 'Patienten'],
  ['03-termine.png', 'Termine'],
  ['04-ki-rezeption.png', 'KI-Rezeption'],
  ['05-ki-workflow.png', 'KI-Workflow'],
  ['06-integrationen.png', 'Integrationen'],
  ['07-aktivitaet.png', 'Aktivität'],
];

for (const [file, navigation] of screens) {
  await page.getByRole('button', { name: navigation, exact: true }).click();
  await page.waitForTimeout(250);
  await page.screenshot({ path: new URL(file, output).pathname, fullPage: true });
}

await browser.close();
