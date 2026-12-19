# Infrastructure

Keep deployment infrastructure at the repository root, separate from application source. This folder is a scaffold; no Azure resources are provisioned and no deployment is configured yet.

## Planned layout

```text
infra/
  azure/
    main.bicep
    parameters/
      dev.bicepparam
```

- `azure/`: Azure Bicep templates and environment-specific parameters when deployment is implemented.
- The design targets Azure Container Apps for the API and Azure Static Web Apps for the frontend. Keep their deployment definitions here; application code lives in `services/` and `apps/`.
- PostgreSQL for the portfolio is Neon; it is not an Azure resource in this plan. Document and configure its connection separately from the Azure templates.
- Keep secrets out of source control. Use deployment configuration or environment-specific secret injection, not checked-in credentials.

See [the design document](../docs/agent-design.md) for the hosting and storage choices.
