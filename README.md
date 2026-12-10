# ReUse — API

Backend ASP.NET Core de ReUse : dons, prêts et échanges d'objets.

## Contrat de l'API (design-first)

Le contrat est écrit à la main dans [`openapi.yaml`](openapi.yaml) (OpenAPI 3.1). Le code le respecte, pas l'inverse.

- **Servi par l'API :** le contrat sur `/openapi.yaml` et une documentation interactive (Scalar) sur `/docs`, par exemple http://localhost:5242/docs en local.
- **Documentation publiée :** https://edgouille.github.io/ReUse_Back/ (Redoc, régénérée à chaque push sur `main`).
- **Lint :** `npx @stoplight/spectral-cli lint openapi.yaml` applique [`.spectral.yaml`](.spectral.yaml) (règles standard + règles de l'équipe). Objectif : 0 error ; la CI bloque sinon.
- **Aperçu local de la doc :** `npx @redocly/cli build-docs openapi.yaml -o doc.html`, puis ouvrir `doc.html`.
- **Faux serveur (mock) :** `npx @stoplight/prism-cli mock openapi.yaml` répond avec les exemples du contrat.

## Lancer l'API

```bash
dotnet run --project src/ReUse.API   # http://localhost:5242
dotnet test                          # dont les tests de conformité au contrat
```
