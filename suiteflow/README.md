# SuiteFlow console (Administrator and Leadership)

Static front end with no runtime dependencies and no build step. Node 20+ is only needed to serve it and run tests.

```
npm start      # http://localhost:5173
npm test       # formatting, CSV export, analytics
```

Demo sign-in: `admin@demo.com` or `leader@demo.com`, password `1234`. Demo records are synthetic and stay in this browser. Demo sign-in is not secure authentication.

## Structure

```
public/
  index.html
  css/   tokens.css (only file with raw colours)  base.css  layout.css  components.css
  js/    app.js        boot, sign-in, navigation, event wiring
         views.js      overviews, filter bar, results table
         drawers.js    detail, create/edit forms, definitions
         model.js      state, filtering, sorting, derived queues
         config.js     page names, columns, filters, role descriptions
         ui.js         logo, status tags, bars, KPI
         analytics.js  daily findings and period comparison
         format.js  export.js  api.js  data.js  auth-ui.js
  assets/architecture.svg   sign-in background only
test/
```

## Design rules

- Colour carries meaning: brand green for actions, status colours for state (approved, due, failed, informational), neutrals for everything else. Add colours in `tokens.css` only.
- Status is always shown as text first; colour is secondary.
- Solid surfaces for data. No blur, parallax, pointer effects or hover lift. Motion: drawer slide (140 ms) and mobile menu only, both disabled by `prefers-reduced-motion`.
- Suite numbers use the `.plate` style so they read as door plates everywhere.
- Radii 2/4/8 px; one shadow, used only on overlays.

## Behaviour notes

- Role gating in the UI is a convenience. The backend must enforce authorization.
- Overdue means the due date has passed and the job is not locally approved.
- Previous-period comparison uses retained records only. Missing values are shown as missing, not zero.
- CSV exports include generated time, data source and active filters above the header row. Cells that could be read as spreadsheet formulas are prefixed with an apostrophe.
- `server.mjs` sends a Content Security Policy. `connect-src` allows any http(s) origin because the sign-in screen accepts an API URL; restrict it to your API origin when deploying.
- API contracts are unchanged from the previous version (`/auth/login`, `/users`, `/templates`, `/audit-logs`, `/sync/status`, `/auth/invite`, and the password routes).
