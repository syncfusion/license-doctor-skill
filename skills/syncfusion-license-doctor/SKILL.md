---
name: syncfusion-license-doctor
description: Diagnose and fix Syncfusion licensing problems on every platform — React, Angular, Vue, JavaScript/CDN, Blazor, ASP.NET Core, ASP.NET/MVC, .NET MAUI, Xamarin, Flutter, WPF, WinForms, WinUI, UWP, Java, Document SDK and PDF Viewer SDK. Use whenever a user reports an unexplained banner or popup in a Syncfusion project, even without the word "license", or mentions a Syncfusion license popup, trial banner, "license key is invalid", version or platform mismatch, "valid only for the UI Components/SDK", "Created with a trial version" text or a watermark in a downloaded, printed, saved or exported PDF or Excel file, a licensing warning only in CI or after an upgrade, npx syncfusion-license errors, "RegisterLicense does not exist", "Could not load Syncfusion.Licensing", or says the key is registered but the message will not go away. Use it before suggesting that anyone regenerate or re-register a key.
metadata:
  author: "Syncfusion Inc"
  version: "1.0.0"
---

# Syncfusion license doctor

Most failed licensing fixes repair the wrong layer: a new key is generated when the message actually comes from a second copy of the license code, a separate web service, a missing edition, or registration that runs too late. Regenerating a key fixes none of those. So check the project first and change keys last.

## When this skill applies: judge the meaning, not the words

Use this skill whenever the user describes something unwanted that appears in a page, app or file and could come from Syncfusion. They will rarely say "license". Treat all of these as licensing reports:

- "trial banner", "trial message", "trial version text", "evaluation banner"
- "a popup keeps showing", "red or yellow bar at the top or bottom of my page", "overlay on my grid"
- "my PDF or Excel has a watermark", "Created with a trial version"
- "the component says to buy or register", "key is not working", "message after upgrade"
- Any short question such as "why is this banner here?" in a project that references `Syncfusion`, `@syncfusion/*` or `ej2` (check `*.csproj`, `package.json`, script tags).

Do not wait for the words "license" or "Syncfusion". If the project uses Syncfusion and the user reports an unexplained banner, popup or watermark, assume licensing and start Step 0.

## Scope — what this skill does and does not do

This skill **confirms and reports**. It does three things: (1) run the project and capture the exact banner or error, (2) validate that the customer's key is syntactically valid, compatible with the installed version and not expired, using Syncfusion's validator (Step 2), and (3) report which of these is the issue: key validity, edition compatibility, registration configuration (wrong place, late registration, empty server key), package duplication (duplicate `ej2-base`), platform mismatch, a demo service URL, or related licensing configuration. Where a cause cannot be confirmed, say so. A valid key does not prove licensing will succeed, and the validator does not check editions. 

It cannot resolve key-related issues: an invalid, expired, wrong-version or wrong-edition key, or which editions the customer bought. When the cause is the key, say plainly "this is a key issue I cannot resolve; check or regenerate the key in your Syncfusion account, or contact Syncfusion support", and stop. Do not ask the user questions that only they could answer about their key (which editions they selected, which keys they own, whether to add another key). The only thing you may ask for is the key file in Step 2.

**Exception — the key validates cleanly.** When the Step 2 check shows the key is valid for the project's version and not expired (and no other key problem), the key itself is not the cause. Then look for how the key is registered (place, timing, duplicates, wrong platform call, a global override, several keys not joined with `;`, a key left commented out, server-side vs client-side registration) and suggest solutions. Report the finding and the proposed registration fix first (see Step 3). Even then, never print key values, and never swap in a different key or add a key you were not given.

If validation reports a problem (wrong version, expired, not valid, platform-specific key), the key is the cause: report it and stop, as above.

Otherwise, do not change key registration to "try" a different key: do not uncomment, swap, join, add or remove keys in code. You may fix registration structure that is not about the key's value (place, timing, duplicates).

## Step 0 — Get the exact banner text first

Do not suggest any fix, and do not say what is wrong, until you know the exact message the user sees. Until then you may share only neutral facts (detected platform, Syncfusion version, where a license is registered).

**Order is mandatory: try to capture the message yourself first. Ask the user only after a real capture attempt has failed.** Never ask the user for the message as your first reply unless they have told you not to run the project. If they have said so, respect that and ask for the text instead.

1. **Message already given?** If the user pasted an error, log line, screenshot text or banner wording, use it as `--message` and go to Step 1.
2. **Capture it yourself.** Tell the user what you are doing ("Starting your app to read the banner…"), then run the project. You may start a dev server in the background without asking, and stop it afterwards.
   - **Web (React, Angular, Vue, JavaScript/CDN):** first map where Syncfusion is used, then run those pages.
     1. Search the source for imports from `@syncfusion/*` (and CDN script tags). List each file and the component it uses.
     2. Read the router (`<Route>`, `createBrowserRouter`, Angular routes, Vue router, page files) and map each component file to the URL that renders it. Include lazy-loaded and nested routes.
     3. Start the dev server. If one is already running (for example Vite reports "Found another Vite dev process"), reuse its port.
     4. Open **every discoverable mapped URL** that contains a Syncfusion component in a fresh headless session. In large apps (many routes, login, dynamic menus, feature flags) you may not reach them all: open what you can, then list the routes you could not reach and say the result does not cover them. Use a fresh headless session (Playwright, Puppeteer or installed Chrome), not just `/`. Wait until the component has rendered, then read the banner text, the DOM and the browser console. Note which component showed it; only the first failing component shows a banner.
     - Detect the banner by its DOM element (a class containing `license`, such as `sf-license-validation-banner`) and read its text, instead of searching the page for keywords.
     - Read the whole rendered banner text, not just the first characters of the page.
     5. A page with no Syncfusion component proves nothing. Report "no banner" only for pages that render a component, and list those pages in your message.
     6. Components that fail only on an action (PDF Viewer save/print, Spreadsheet save) need that action triggered, or say it was not tested.
   - **Blazor, ASP.NET Core, ASP.NET/MVC:** run the server, load every page that renders a Syncfusion component in a headless browser (wait for network idle plus a few seconds; Blazor Server renders over SignalR), and read the rendered banner, the browser console and the server log.
     1. **Primary check:** look for an element whose class or id contains `license` and read its text.
     2. **Fallback (mandatory when the primary check finds nothing):** do not stop at "no banner". Read the whole visible text of the page (`document.body.innerText`, plus the text of any dialog, overlay or `position: fixed` element) and match it against the stable message fragments in `references/messages.md` (for example "trial version", "valid license key", "license key is invalid", "has expired", "not compatible with this platform", "Platform mismatch", "valid only for the", "key and package versions do not match"). Match case-insensitively and ignore whitespace differences. Do the same for the console messages and the server log.
     3. Report the result as one of: banner found by element (quote the text), banner found by text match (quote the matched text and the `messages.md` row), or no match by either method. List the pages checked, and say which components were on them.
     4. Also try the actions that can fail silently: Grid Excel/PDF/CSV export and any save or print. Open the exported file and look for trial or "wrong key" text, since no banner appears for those.
   - **Desktop and mobile (WPF, WinForms, WinUI, UWP, MAUI, Xamarin, Flutter) and Java:** do not build or run the app to capture the message. These apps show the licensing message in a native popup or window that cannot be read from the shell, and there is no page to inspect. Skip the capture attempt and go straight to item 3: ask the user directly for the exact message (pasted text or a screenshot) and when it appears. Then validate their key (Step 2, with the project's own platform name, for example `WinUI`) and report the result to them.
   - **File watermark (PDF, Excel):** if the export or download can be triggered by a script, trigger it and extract the text from the file.
   - **CI-only or after-upgrade problems:** these usually cannot be reproduced locally; go to item 3.
   - Never print or log the license key while doing this.
3. **Ask once, clearly, when capture failed or does not apply.** For desktop, mobile and Java apps, ask straight away (item 2 says not to attempt capture). For other platforms you must have actually tried item 2 first (started the app and read the page or console, or explain why it cannot run here). Say what you tried and why it did not show the banner. Then ask for the exact wording (pasted text or a screenshot) and where it appears: a startup popup, a browser banner, or inside a downloaded or exported file. Add a short tip on where to look (top or bottom of the page, the browser console, the first page of the PDF, the CI log line). Do not paraphrase, guess or move on without it.
4. **Quote it back.** Write "I saw: '<exact text>'", look the text up in `references/messages.md` before doing anything else, then pass it to the scanner as `--message` with `--symptom popup|banner|file-watermark|ci-only|after-upgrade`.
5. **If the user cannot provide the text,** say the diagnosis is unconfirmed. You may then show the scanner findings, each labelled "found in your code, not confirmed as the cause of your message". Still do not suggest regenerating a key.

## Step 1 — Run the scanner

Run the scanner on the repository root (Node.js 18+, read-only, offline, never prints keys):

```bash
node <skill-dir>/scripts/sf-license-doctor.mjs <project-root> --message "<error text the user already shared, if any>"
```

Add `--json` when you want to read fields such as `detection`, `editions` and `keyCheck`.

- Pass any message, screenshot text or log line the user already gave as `--message`. `references/messages.md` explains every known message.
- The scanner detects the platforms and the possible symptoms. If only one symptom is possible (a WinForms app can only show a popup) it uses that.
- If the PDF Viewer's web service or the .NET server lives in another repository, the scanner says so (`SERVER-NOT-IN-WORKSPACE`); ask for that project and scan it too.

If the output says `ASK USER` (`detection.needToAsk`), the symptom is still unclear. Follow Step 0 item 3 to ask for the exact banner text and where it appears, then re-run with `--symptom popup|banner|file-watermark|ci-only|after-upgrade`.

Facts to keep in mind while reading the results:

- In EJ2 v35 a failed check while the **PDF Viewer saves/downloads/prints** or the **Spreadsheet saves** shows **no banner**; only the file is stamped. A clean screen does not prove the download path is licensed. Grid/Chart/Pivot/Maps exports have no client-side license check.
- The browser shows **one banner per page** — only the first failing component. More may be failing behind it.
- Blazor and server-wrapped EJ2 (ASP.NET Core/MVC tag helpers) are licensed by .NET `RegisterLicense`; a JavaScript `registerLicense` does nothing there.

### Avoid false diagnoses: client-registered key, server-converted file

Typical case: a PDF Viewer app where the user uploads a Word/Excel/PowerPoint/image file, a local .NET web service converts it to PDF, and the PDF shows "Created with a trial version of Syncfusion PDF library". The key in the browser (`registerLicense`) is valid, so models wrongly blame the client key, a version mismatch, or `ej2-base`. Follow these rules:

1. **Find which process wrote the file.** Trace the upload: read the client code for the URL it posts the file to (for example `.../pdfviewer/LoadFile`), then open that service's startup file (`Program.cs`/`Startup.cs`). The process that creates the file is the one that needs the key.
2. **Read the server registration literally.** Check the argument given to `SyncfusionLicenseProvider.RegisterLicense`. An empty string, an unset or unread environment variable, a placeholder, or a commented-out call means the server has no key. Do not assume a variable holds a value; check where it is set.
3. **A valid client key does not license the server.** Never conclude "the key is fine so the problem is elsewhere" from a working client registration alone.
4. **Do not blame the wrong layer.** For this text, do not suggest regenerating the key, changing the npm version, or adding `ej2-base` fixes unless the scanner finds them in the user's own project and the server registration is already proven correct.
5. **Validate the key per server platform (Step 2)** using the platforms the server actually uses (for example `PDF`, `WordToPDF`, `ExcelToPDF`, `PowerPointToPDF`). A "not valid" line for a platform the server does not use (for example `Blazor`) is not the cause; say so rather than reporting the key as broken.
6. **Never write the key into code.** Supply it to the server from an environment variable or secret store. A code change alone does not fix anything, so do not edit the registration until you know where the key will come from:
   - **Check first whether the user already has the variable or secret.** Check by name only, in a way that never outputs a value. For the shell, use a test that prints only the word set or not set (PowerShell: `if ($env:NAME) {'set'} else {'not set'}`; bash: `[ -n "${NAME:-}" ] && echo set || echo "not set"`). Never run `echo %NAME%`, `echo $NAME`, `printenv`, `set` or `env`. For `launchSettings.json`, `appsettings*.json` and `.env` files, do not open or display them; search for the variable name with `grep -l` or `grep -c` (file names or counts only, never matching lines). Do not run `dotnet user-secrets list`; ask the user whether the secret exists. Report only "set" or "not set". If a key value ever appears in tool output, do not repeat it and tell the user to rotate that key.
   - **Already set under a name the user uses:** wire the registration to that exact name. Do not invent a new name.
   - **Not set, or you cannot tell:** do not assume. Either leave the code unchanged and give the instructions below, or ask the user which approach they prefer before editing. If you do edit (for example with a name you chose), say clearly that you chose the name and that the fix does nothing until the user sets it.
   - **Always tell the user the next steps in the same message**, because they cannot know them from the code change:
     1. The exact variable name the code reads.
     2. How to set it with their own key for their setup, for example Windows `setx NAME "<your key>"` then reopen the terminal or Visual Studio; Visual Studio `launchSettings.json` `environmentVariables`; `dotnet user-secrets set`; macOS/Linux `export NAME="<your key>"`; IIS, Docker or Azure application settings. Use a placeholder, never their key.
     3. That the service must be restarted so it reads the variable.
     4. That an unset variable leaves the key empty, so the watermark will remain.
     5. To upload a document again and report whether the watermark is gone.
   - Do not claim the issue is fixed until the user confirms that re-test.

## Step 2 — Validate the key with Syncfusion's own validator (MANDATORY)

This step is required for every licensing report that involves a key, whether or not the banner already seems to explain the cause. Run it right after Step 1 and before you tell the user what the error means or what is wrong. Until it has run, label every conclusion "unconfirmed" and do not state a cause, an edition problem or a fix as fact. Do not wait for the problem to "still fail" before running it. Never read, print or ask for the key in the chat, and never print key values in tool output.

If the user declines or cannot provide the key, say plainly that the diagnosis is unconfirmed because the key was not validated, show scanner findings labelled "not confirmed", and stop short of a verdict. A decline is not permission to confirm the cause.

**Web (npm projects) — you run the check and create the empty file; the user only pastes the key into it:**

1. Find the installed Syncfusion version yourself (from `node_modules` or the scanner). Do not ask the user about versions, and do not explain key versions to them.
2. Always validate from a temporary folder, never from the project root, so the project is not changed. Create an empty folder named `.sf-license-check` **inside the project root**, so the user can open the file in their editor. It must not contain `node_modules`. Before asking for the key, confirm `syncfusion-license.txt` is covered by `.gitignore` (add the line only if it is missing), and give the user the project-relative path `.sf-license-check/syncfusion-license.txt`.
   - If the project has a `syncfusion-license.txt`, copy it into the temporary folder. Never move, edit or delete the original, and do not ask before copying.
   - If the key is in the `SYNCFUSION_LICENSE` environment variable, leave the temporary folder empty; the CLI reads the variable.
   - You create the folder and the file yourself. Never ask the user to create a folder or file.
   - Never extract or copy a key out of source or config files (`registerLicense("...")`, `RegisterLicense("...")`, `appsettings*.json`, `.env`) into the temporary file. The user always pastes the key.
   - Otherwise create an empty `syncfusion-license.txt` in the temporary folder yourself and ask: "Please paste the license key your project uses into `<full temp path>/syncfusion-license.txt` and save it. Reply **yes** when done, or **no** if you would rather not." Do not open, print or quote the file.
3. When a file is used, check only that it is not empty.
4. Run the project's own CLI from inside the temporary folder and read only its output: `node <project>/node_modules/@syncfusion/ej2-base/bin/syncfusion-license.js activate`. The CLI uses `./syncfusion-license.txt` first, then `SYNCFUSION_LICENSE`, then a path argument, so always run it from the temporary folder instead of passing a path. It writes to `./node_modules/...` relative to the working folder, so the project's `node_modules` is not modified.
5. Delete the `.sf-license-check` folder and confirm it is gone. The project's own `syncfusion-license.txt` is never deleted.
6. **Count the result lines.** Count the result lines in the CLI output (`(INFO)`, `(Error)` and the other messages in the table below). One line means one key. More than one line means the file holds several keys joined with `;`: tell the user plainly, for example "your file has 2 keys". The CLI does not label its lines, so report them by position, in the order printed (result 1, result 2), which follows the order of the keys in the file. Do not open the file to match a line to a key text. Never edit, remove or reorder keys to test them one at a time.
7. Report the confirmed result in plain words. Quote the CLI line, then explain it, using the exact versions you found. Give one row per result line, in the order printed. Use this layout for any number of keys, with the explanation for each line taken from the table below:

| Position | CLI line (quoted) | Report |
|---|---|---|
| 1 | `<first line of the CLI output>` | <Report text of the matching row in the table below> |
| 2 | `<second line of the CLI output>` | <Report text of the matching row in the table below> |
| ... | one row for each further line | ... |

With a single line, the table has one row (position 1).

| CLI output | Report to the user |
|---|---|
| `The key entered is for NN.*.* version, please enter the key for V.*.* version.` | Confirmed: your key is for version NN, but this project uses V. Generate a key for V in your Syncfusion account. |
| `The key entered is for the X platform…` / `…X NN.*.* platform…` | Confirmed: this is an old platform-specific key. Generate the current edition key for your installed version. |
| `The included Syncfusion license key has expired.` | Confirmed: the key has expired. Renew it or generate a new one. |
| `(Error) License key is not valid.` | The key text is incomplete or copied wrongly. Copy it again from your account. |
| `Please add the syncfusion-license.txt file…` | The file was empty or in the wrong folder. Fix it and run again. |
| `(INFO) Syncfusion License imported successfully.` | The key is valid for this version and not expired. This does **not** mean the project is fully licensed. It does not check editions, and a key passed to `registerLicense` in your code takes priority over this one, so keep looking at duplicate `ej2-base`, the key in code, the editions and registration timing. |

If the user answers no, report the diagnosis as unconfirmed (see the start of this step) and go to Step 5 only if the problem remains.

**ASP.NET Core and ASP.NET MVC (including EJ2 tag helpers): no .NET validator, use the same npx check as Web.** The .NET validator has no platform for these two, so never run it with `ASPNETCore`, `ASPNETMVC` or `UIComponent` for them. Check their keys with the JavaScript CLI, following the Web steps above. Take the version from the project's `Syncfusion.*` package references (or from `ej2-base` if it ships through npm, libman or CDN). If the project has no `node_modules/@syncfusion/ej2-base`, install the same version into a throw-away folder outside the project (`npm i @syncfusion/ej2-base@<version>`), run the CLI from `.sf-license-check` using that copy, and delete the throw-away folder afterwards. Report the result with the Web table. Document and viewer SDK packages the project uses (`PDF`, `Word`, `Excel`, `PowerPoint`, `…ToPDF`, `PDFViewer`, `WordEditor`, `SpreadsheetEditor`) can still be checked with the .NET validator below.

**.NET desktop, mobile and Blazor, plus document and viewer SDKs: you run the check and create the empty file; the user only pastes the key into it (same flow as Web):**

1. Find the installed Syncfusion version and `keyCheck.dotnet.platforms` from the scanner's JSON. The only UI platform names the .NET validator supports are `Blazor`, `MAUI`, `UWP`, `WindowsForms`, `WPF` and `WinUI`; pass one only when the project references a control package of that platform (a grid or a ribbon, for example), see "Choosing the platform parameters". Pass document and viewer SDK names (`PDF`, `Word`, `Excel`, `PowerPoint`, `WordToPDF`, `ExcelToPDF`, `PowerPointToPDF`, `PDFViewer`, `WordEditor`, `SpreadsheetEditor`) for the packages actually used. Use `UIComponent` only for a plain .NET project with no UI platform. Names differ for older versions, see `references/edition-matrix.md`. Do not ask the user about versions.
2. Create an empty `.sf-license-check` folder inside the project root and confirm `.sf-license-check/` is covered by `.gitignore` (add it only if missing). You create the folder and file yourself; never ask the user to create them. If the project has a `syncfusion-license.txt`, copy it there; never move, edit or delete the original. Never extract or copy a key from source or config files (`RegisterLicense("...")`, `appsettings*.json`, `.env`). Otherwise create an empty `syncfusion-license.txt` there yourself and ask: "Please paste the license key your project uses into `<full temp path>/syncfusion-license.txt` and save it. Reply **yes** when done, or **no** if you would rather not." Do not open, print or quote the file. Check only that it is not empty. The validator reads only this file, not environment variables.
3. Run from inside `.sf-license-check`: `dotnet run --project <skill>/scripts/validate-key-templates/dotnet -p:SyncfusionVersion=<installed version> -- <platforms>` and read only its output.
4. Delete the `.sf-license-check` folder, even if the run failed, and confirm it is gone.
5. Report the VALID / NOT VALID lines in plain words.

**Choosing the platform parameters (per Syncfusion's CI license validation docs):**

- Pass only platforms for Syncfusion libraries the project actually references, and pass the installed `Syncfusion.Licensing` version as `SyncfusionVersion`. Do not run every platform name; a "not valid" line for a platform the project does not use is noise, not a finding.
- **Use only the scanner's list.** Pass the names in `keyCheck.dotnet.platforms` and nothing else. Do not add, rename or guess a name. If the list is empty or missing, say the platform could not be determined and ask the user which Syncfusion package they use.
- **The package decides the platform, not the host app.** A WinForms, WPF or MAUI app is only a host. These packages are checked under their own name, even when the package name ends in `.Windows`, `.WinForms` or `.WPF`:

  | Package contains | Platform name |
  |---|---|
  | `Spreadsheet` | `SpreadsheetEditor` |
  | `PdfViewer` | `PDFViewer` |
  | `DocumentEditor` | `WordEditor` |
  | `PptxEditor` | `PowerPoint` |

  Example: a WinForms app whose only Syncfusion packages are `Syncfusion.Spreadsheet.Windows` and `Syncfusion.Licensing` is checked with `SpreadsheetEditor` only. Do not add `WindowsForms` or `Excel`.
- **The UI platform name is for UI controls only.** `WindowsForms`, `WPF`, `WinUI`, `UWP`, `MAUI` and `Blazor` are used only when the project references a control package of that platform.
- **Report only what you ran.** If every line is VALID, say "the key is valid for the components your project uses, so the key is not the cause", then look at registration (see Scope, "Exception"). Never mention a platform you did not run.
- **v34.1.29 and later:** specific platform names (`PDF`, `Word`, `Excel`, `PowerPoint`, `WordToPDF`, `ExcelToPDF`, `PowerPointToPDF`, `PDFViewer`, `UIComponent`, or the project's UI platform: `Blazor`, `MAUI`, `UWP`, `WindowsForms`, `WPF`, `WinUI`). The template uses the array overload `ValidateLicense(new[] { platform }, out message)`.
- **v31.1.17 to v33.2.3:** the same specific names. The template uses the scalar overload `ValidateLicense(platform, out message)`. `FileFormats` is not supported from v31.1.17 onwards.
- **Before v31.1.17:** use `FileFormats` for document libraries, or the UI platform name.
- A service that only converts documents to PDF (for example Word/Excel/PowerPoint to PDF) is checked with `PDF` plus the matching `…ToPDF` names. Add `UIComponent` only for a plain .NET project that renders Syncfusion UI components. An ASP.NET Core or ASP.NET MVC UI key is checked with the npx command, not this validator.
- The CI docs also describe `LicenseKeyValidatorConsole.exe /platform:"<name>" /version:"<version>" /licensekey:"<key>"`. Do not use it here, because it takes the key on the command line. Use the template, which reads the key from the temporary file and never prints it.

**What a result means:** `VALID` means the key is syntactically valid, matches the installed version for that platform, and has not expired. It does **not** prove the project is fully licensed: it does not verify the customer's editions cover every component used, that registration happens early enough, that there is no duplicate `ej2-base`, that the server process is the one holding the key, or that every deployment and CI environment has the key. `NOT VALID` for a platform the project uses means the key does not cover that version or platform; for a platform it does not use, say it is not relevant.

## Step 3 — Report first; fix only when the user asks or approves

### Report first, then ask before changing anything

The default is read-only. Diagnosing (running the app, the scanner and the key check) needs no permission. Modifying the user's files does.

1. After the Step 2 key check, send a diagnosis message and **end your turn**. It contains: the exact message you saw, the confirmed cause (or "unconfirmed" and why), the evidence (file and line, never key values), the key-check result with its limits, and the exact change you propose (file, what changes, why).
2. Ask plainly: "Do you want me to apply this change?" Wait for a yes. A request such as "fix it" or "why do I get this watermark" before the diagnosis is not permission for a specific edit; show the proposal first.
3. Apply only the approved change. If you find a second problem while editing, report it and ask again. Do not widen the change.
4. Never edit code, config, `.gitignore`, `package.json` or environment settings in the same turn as the diagnosis. The only files you may create or edit without asking are the Step 2 temporary folder and its `.gitignore` entry.
5. If you edited without asking, say so at once, list every file changed, and offer to revert. Do not just apologise.

Fix critical findings first, then errors, then warnings. For each:

1. Explain the evidence line in plain words (what is wrong and why it causes the symptom). Use `references/findings.md` for detail and `references/registration-by-platform.md` for the correct registration place.
2. Edit only as the rules above allow, and never delete `node_modules`, lockfiles or caches, or edit files outside the project, yourself; give the user the commands to run.
3. Re-run the scanner. Because only one banner shows at a time, repeat until no blocking finding remains.

Then report the `EDITIONS-NEEDED` result if present: list which components need which edition (`references/edition-matrix.md`) as information only. Do not ask which editions the user selected, and never ask for the key itself. Whether the key has those editions is a key issue the user checks in their Syncfusion account.

## Step 4 — Re-test the original symptom

A clean scan is not proof. Only the original symptom disappearing is proof.

1. **Re-test it yourself first.** Repeat the Step 0 capture on the same mapped set of pages (run the app, reload the page in a fresh headless session, trigger the export if you can) and compare the new banner text with the one you quoted. Report "the banner is gone" or "it now says '<text>'".
2. **Ask the user to re-test only what you cannot observe:** a download or watermark you cannot trigger, a CI job, a desktop popup you cannot see, or a change only the user can make (such as a new key). Give the instruction as a plain message ("Replace the key, reload `/grid` in a fresh browser session, then tell me what you see") and end your turn. Do not open a blocking question form, and do not ask about a result that has not happened yet.
3. **Do not give the user a diagnosis of the error until the Step 2 key check has run.** Run it first, so any key or edition advice rests on a confirmed result. Banner wording about an edition stays "from the banner, not yet confirmed" even after the check, because the CLI check does not test editions; say so, list the editions the used components need, and tell the user to confirm their key's editions in their Syncfusion account. Do not ask them which editions they chose.
4. Report a stored key found in source (`SEC-KEY-IN-SOURCE`) as one separate short note after the main result. The scanner skips this finding when `.gitignore` already lists `syncfusion-license.txt`. Never tell the user to add that entry again, and never add a duplicate line.

### JavaScript platforms: clear caches before you reactivate the key

After you fix the cause on a JavaScript platform (Web, Angular, React, Vue, Next.js and similar), tell the user to clear the build caches before they reactivate the key or re-test. Bundlers keep compiled copies of `@syncfusion/*` packages. A stale copy can keep the old registration or the old banner even though the source is now correct, and `npx syncfusion-license activate` patches only the files currently in `node_modules`.

Give the user these steps, in this order:

1. Stop the dev server.
2. Delete the tool caches that apply to the project: `node_modules/.cache`, `node_modules/.vite`, `.angular`, `.next`, `.parcel-cache`. Delete only the ones that exist.
3. If the fix changed which `@syncfusion/*` packages or versions are installed, reinstall so `node_modules` is rebuilt (`npm ci`, or delete `node_modules` and run `npm install`).
4. Run the key activation again (`npx syncfusion-license activate`), or start the app if the key is registered with `registerLicense`.
5. Start the app and reload in a fresh browser session (hard refresh or a private window).

You do not run these deletions, reinstalls or environment changes (`setx`, `export`, `dotnet user-secrets set`) yourself. Show the exact commands and let the user run them. On Windows, the same folders can be removed in File Explorer or with `rmdir /s /q <folder>`.

## Step 5 — Hand over to support

If one full pass (capture → scan → key check → fix → re-test) does not solve it, stop retrying. Give the user the scanner's key-free support bundle (printed at the end, or `supportBundle` in JSON), add the validator result and the editions they selected, and direct them to https://support.syncfusion.com/. Do not suggest generating another key.

## Rules

- Never ask for, guess, print, log, store or commit a license key, and never hide or suppress a licensing banner or watermark. The only way a key reaches you is a file in the Step 2 temporary folder (a copy of the project's own `syncfusion-license.txt`, or pasted by the user into the empty file you created; never extracted from source or config files); never open or quote it, and delete the temporary folder after the check. Never delete the project's own `syncfusion-license.txt`.
- Never conclude "cannot reproduce" from a page that has no Syncfusion component. Map components to routes and run those pages first.
- No fix suggestions until the exact banner text is known (Step 0). The only exception is the labelled fallback in Step 0 item 5.
- Never tell the user what the licensing error means, or state its cause as confirmed, before the Step 2 key validation has run. If it has not run, say the diagnosis is unconfirmed and ask for the key file (Step 2).
- Never suggest regenerating or re-registering a key before Steps 1, 3 and 4 and the Step 2 key check have confirmed the key is the problem.
- Never print key values in tool output. Do not search with commands that echo matching lines from files that may contain keys (for example `findstr` or `grep` for `registerLicense`); list file names or line numbers only.
- Unless the Step 2 check found the key valid, never edit key values or which keys are registered (including commented-out keys) to make a banner go away. If the key validated cleanly, registration problems are yours to find and suggest fixes for (see Scope).
- Do not ask the user key-related questions you cannot act on (editions chosen, number of keys, which key to use). Report the finding and that key issues are for the user and Syncfusion support to resolve.
- Never say the problem is fixed until the original symptom has been re-tested, by you where you can observe it and by the user where you cannot.
- Flutter 18.3+ and `Syncfusion.Maui.Toolkit` need no key — do not add one.
