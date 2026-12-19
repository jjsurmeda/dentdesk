# Workbench guidance

- Use the existing React, TypeScript and Vite setup. Keep browser/API types aligned with the .NET contracts; the API serializes enum values as strings.
- The workbench is an adjuster-facing operational interface. Show evidence and open questions alongside recommendations; present flags as review signals, not accusations.
- Keep controls accessible: labels for fields, visible keyboard focus, meaningful button names and status feedback. Do not imply a decision was approved or sent unless a real approval action exists.
- Vite proxies `/api` and `/health` to `http://localhost:5000` during development. Use `npm --prefix apps/workbench run build` from the repository root to validate frontend changes; start the API separately when exercising the integration.
