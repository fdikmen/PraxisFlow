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
