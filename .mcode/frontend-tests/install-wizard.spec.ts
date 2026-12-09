import { test, expect, Page } from "@playwright/test";

// Unconfigured Smartstore serves the /install wizard (see QA report).

async function setNative(page: Page, selector: string, value: string) {
  // Visible selects are enhanced widgets over hidden native selects.
  await page.locator(selector).evaluate((el, v) => {
    (el as HTMLSelectElement).value = v;
    el.dispatchEvent(new Event("change", { bubbles: true }));
  }, value);
}

test.describe("Root redirect", () => {
  test("/ redirects to /install", async ({ page }) => {
    const res = await page.goto("/");
    expect(res?.status()).toBe(200);
    await expect(page).toHaveURL(/\/install$/);
    await expect(page).toHaveTitle("Installation"); // QA report said "Installation status"; served <title> is "Installation"
  });

  test("arbitrary path ends at /install", async ({ page }) => {
    await page.goto("/some/other/page");
    await expect(page).toHaveURL(/\/install$/);
  });

  test("root request answers with 302 to /install", async ({ request }) => {
    const res = await request.get("/", { maxRedirects: 0 });
    expect(res.status()).toBe(302);
    expect(res.headers()["location"]).toMatch(/\/install$/);
  });

  test("page loads without console errors or failed requests", async ({ page }) => {
    const errors: string[] = [];
    page.on("console", (m) => m.type() === "error" && errors.push(m.text()));
    page.on("response", (r) => r.status() >= 400 && errors.push(`${r.status()} ${r.url()}`));
    await page.goto("/");
    await expect(page.locator("#install-form")).toBeVisible();
    expect(errors).toEqual([]);
  });
});

test.describe("Install wizard form", () => {
  test.beforeEach(async ({ page }) => {
    await page.goto("/install");
  });

  test("renders the form and section headings", async ({ page }) => {
    await expect(page.locator("#install-form")).toBeVisible();
    await expect(page.locator("#install-form")).toHaveAttribute("method", /post/i);
    await expect(page.locator("#install-form input[name=__RequestVerificationToken]")).toHaveCount(1);
    for (const h of ["Store information", "Database information", "Options"]) {
      await expect(page.locator("h2", { hasText: h })).toBeVisible();
    }
  });

  test("admin email is prefilled and password fields are empty", async ({ page }) => {
    await expect(page.locator("input#AdminEmail")).toHaveAttribute("type", "email");
    await expect(page.locator("input#AdminEmail")).toHaveValue("admin@mystore.com");
    await expect(page.locator("input#AdminPassword")).toHaveAttribute("type", "password");
    await expect(page.locator("input#AdminPassword")).toHaveValue("");
    await expect(page.locator("input#ConfirmPassword")).toHaveAttribute("type", "password");
    await expect(page.locator("input#ConfirmPassword")).toHaveValue("");
  });

  test("install button is visible with text Install", async ({ page }) => {
    await expect(page.locator("button#install-button")).toBeVisible();
    await expect(page.locator("button#install-button")).toContainText("Install");
  });

  test("database provider options and MySQL default", async ({ page }) => {
    const sel = page.locator("select#DataProvider");
    await expect(sel).toHaveValue("mysql");
    const values = await sel.locator("option").evaluateAll((os) => os.map((o) => (o as HTMLOptionElement).value));
    expect(values).toEqual(["mysql", "sqlserver", "postgresql", "sqlite"]);
    await expect(sel.locator("option[value=sqlite]")).toHaveText(/SQLite/);
  });

  test("language and media storage options", async ({ page }) => {
    await expect(page.locator("select#PrimaryLanguage")).toHaveValue("en-US");
    await expect(page.locator("select#PrimaryLanguage option[value=de-DE]")).toHaveCount(1);
    await expect(page.locator("select#MediaStorage option")).toHaveCount(2);
    await expect(page.locator("select#UseRawConnectionString option")).toHaveCount(2);
    await expect(page.locator("input#InstallSampleData")).toHaveCount(1);
  });

  test("MySQL default shows server, name and password fields", async ({ page }) => {
    await expect(page.locator("#DbServer")).toBeVisible();
    await expect(page.locator("#DbName")).toBeVisible();
    await expect(page.locator("#DbPassword")).toBeVisible();
  });

  test("selecting SQLite hides server and password, keeps database name", async ({ page }) => {
    await setNative(page, "select#DataProvider", "sqlite");
    await expect(page.locator("#DbName")).toBeVisible();
    await expect(page.locator("#DbServer")).toBeHidden();
    await expect(page.locator("#DbPassword")).toBeHidden();
  });

  test("switching SQLite back to MySQL restores server and password fields", async ({ page }) => {
    await setNative(page, "select#DataProvider", "sqlite");
    await expect(page.locator("#DbServer")).toBeHidden();
    await setNative(page, "select#DataProvider", "mysql");
    await expect(page.locator("#DbServer")).toBeVisible();
    await expect(page.locator("#DbPassword")).toBeVisible();
  });

  test("raw connection string mode shows the textarea", async ({ page }) => {
    await setNative(page, "select#UseRawConnectionString", "True");
    await expect(page.locator("textarea#DbRawConnectionString")).toBeVisible();
  });
});

test.describe("Empty submit validation", () => {
  test("empty passwords show required errors and stay on /install", async ({ page }) => {
    await page.goto("/install");
    await page.locator("button#install-button").click();
    const errors = page.locator(".field-validation-error");
    await expect(errors.filter({ hasText: "'Admin user password' is required" })).toBeVisible();
    await expect(errors.filter({ hasText: "'Passwort confirmation' is required" })).toBeVisible();
    await expect(page).toHaveURL(/\/install$/);
  });
});
