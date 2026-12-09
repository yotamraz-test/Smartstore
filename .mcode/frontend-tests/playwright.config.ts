import { defineConfig } from "@playwright/test";

const chromePath = process.env.CHROME_PATH; // optional: use a preinstalled Chrome

const mcodeDir = process.env.MCODE_DIR || ".";

export default defineConfig({
  testDir: ".",
  timeout: 30000,
  retries: 1,
  workers: 1,
  use: {
    baseURL: process.env.BASE_URL || "http://localhost:5080",
    headless: true,
    screenshot: "on",
    video: process.env.PW_VIDEO === "1" ? "retain-on-failure" : "off", // needs ffmpeg
    trace: "retain-on-failure",
    launchOptions: {
      executablePath: chromePath,
      args: ["--no-sandbox", "--no-zygote", "--disable-gpu", "--disable-dev-shm-usage"],
    },
  },
  reporter: [
    ["list"],
    ["json", { outputFile: `${mcodeDir}/fe_testing/playwright-results.json` }],
  ],
});
