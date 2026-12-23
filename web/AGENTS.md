# Frontend agent guide

These instructions apply to `web/` and its subdirectories.

## Stack

- React + TypeScript, built with Vite.
- Mantine is the frontend component library. Use `@mantine/core` for UI
  components and `@mantine/hooks` for reusable UI behavior.
- The project currently uses Mantine 9. Check `package.json` for installed
  versions and use documentation compatible with them.
- Use npm and keep `package-lock.json` in sync when changing dependencies.
- The .NET backend lives in the sibling `api/` directory.

## Mantine conventions

- Prefer Mantine components over hand-built equivalents or another UI library.
- Use layout components such as `Container`, `Stack`, `Group`, and `Grid`
  instead of adding custom layout CSS unnecessarily.
- Prefer theme tokens for spacing, colors, typography, and radii. Avoid
  hard-coded values when a suitable token exists.
- Use Mantine props for straightforward styling and CSS Modules for custom
  component styles. Keep global CSS minimal.
- Preserve accessibility: use semantic headings, label inputs, and give
  icon-only controls accessible names.
- Consult the official documentation before using unfamiliar APIs. Do not
  copy outdated Mantine examples, such as legacy `createStyles` or `sx` usage.
- Add optional Mantine packages only when needed. Follow their installation
  requirements, including package stylesheets where required, and keep
  Mantine package versions compatible.

## Existing setup

- `src/main.tsx` imports `@mantine/core/styles.css` before local CSS and wraps
  the app in one `MantineProvider`, inside React `StrictMode`.
- Keep the provider at the application root. Apply shared theme overrides
  there rather than adding providers to individual pages.
- Mantine currently uses its default theme. Let Mantine manage global
  typography, colors, and color schemes instead of competing global rules.
- `src/index.css` only sets the root element's minimum height.
- `postcss.config.cjs` configures `postcss-preset-mantine` and
  `postcss-simple-vars`, including Mantine's default breakpoint variables.
  Keep these variables aligned if theme breakpoints change.
- The package uses ES modules; the PostCSS configuration deliberately uses
  `.cjs` for CommonJS syntax.
- `src/App.tsx` is a minimal starter screen, not a completed application.
  Its production-name input does not persist data or connect to the backend.

## Development

Run commands from `web/`:

```sh
npm install        # Install dependencies
npm run dev        # Start the Vite development server
npm run build      # Type-check and produce a production build
npm run lint       # Run ESLint
npm run preview    # Serve the production build locally
```

- Follow existing TypeScript/TSX formatting: two-space indentation, single
  quotes, and no semicolons.
- Keep changes focused on the requested feature; avoid unrelated tooling or
  architecture changes.
- Run `npm run build` and `npm run lint` after code or configuration changes.
- No automated test runner is currently configured. For UI changes, also
  check the page in a browser when possible; report any checks not performed.
  A passing build does not establish correct browser behavior.

## Official documentation

- [Vite setup](https://mantine.dev/guides/vite/)
- [Components](https://mantine.dev/core/package/)
- [MantineProvider](https://mantine.dev/theming/mantine-provider/)
- [Theme object](https://mantine.dev/theming/theme-object/)
- [CSS Modules](https://mantine.dev/styles/css-modules/)
- [Hooks](https://mantine.dev/hooks/package/)
