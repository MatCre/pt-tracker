# PT Tracker

Personal gym workout tracker for my PT plan. A Blazor WebAssembly PWA (.NET 10) that installs to the phone's home screen and works offline.

Live app: https://matcre.github.io/pt-tracker/

## How it works

- **Data:** everything is stored on the device in `localStorage` (keys `pt-logs` and `pt-ui`). Nothing is sent anywhere. Use **Export backup** / **Import backup** at the bottom of the app to save or restore a JSON file. Import merges: a workout already on the phone is only replaced if the file's copy is newer.
- **Offline:** the service worker (`wwwroot/service-worker.published.js`) caches the app on first load. After you push an update, open the app, then close and reopen it to get the new version.
- **Deploy:** every push to `main` builds and publishes to GitHub Pages via `.github/workflows/deploy.yml`.

## Where things are

| File | What it does |
| --- | --- |
| `Models/Plan.cs` | The PT plan: sessions, warm-ups, exercises, sets×reps per week, rest times. Edit this to change the programme. Keep exercise `Id`s stable, since history is keyed by them. |
| `Models/WorkoutLog.cs` | Saved data shapes (short JSON names match the original Claude artifact, so old backups import). |
| `Services/LogStore.cs` | Load/save to `localStorage`, export and import. |
| `Pages/Home.razor` | The whole UI: session/week picker, barbell progress, exercise card, rest timer, history, backup. |
| `wwwroot/css/app.css` | Styles. |
| `wwwroot/js/app.js` | Small JS helpers (storage, vibrate, file download). |

## Run locally

```bash
dotnet watch
```

Then open the URL it prints. The service worker only caches in Release builds, so local dev always shows fresh changes.
