import { defineConfig } from '@playwright/test';

export default defineConfig({
  testDir: './tests',
  testMatch: '**/*.spec.ts',
  use: {
    baseURL: 'http://127.0.0.1:3017',
    channel: process.platform === 'win32' ? 'msedge' : 'chromium',
  },
  webServer: {
    command: 'npm run dev -- --port 3017 --host 127.0.0.1',
    url: 'http://127.0.0.1:3017',
    reuseExistingServer: false,
  },
});
