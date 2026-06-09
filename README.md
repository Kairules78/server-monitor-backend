# Linux Server Monitoring Dashboard

Et enkelt webbasert dashboard for overvåkning av Linux-servere bygget med ASP.NET Core Web API.

## Oversikt

Dette prosjektet er en lettvekts overvåkningsapplikasjon som henter og eksponerer grunnleggende Linux-systeminformasjon gjennom REST API-endepunkter. Målet er å bygge et praktisk backend-fokusert prosjekt som viser API-utvikling, arbeid med Linux-systemdata og etter hvert et enkelt frontend-dashboard.

## Funksjoner

- Health check-endepunkt
- Hostname
- System uptime
- Minnebruk
- Diskbruk
- Prosessliste kommer i neste steg

## Teknologistack

- ASP.NET Core Web API
- C#
- Linux / WSL
- REST API
- Git

## API-endepunkter

### `GET /api/health`
Returnerer en enkel status for applikasjonen.

Eksempel på respons:

```json
{
  "status": "ok",
  "timestamp": "2026-06-09T12:00:00Z"
}
