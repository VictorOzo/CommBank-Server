# CommBank Server

## Configuration

This API uses standard ASP.NET Core configuration providers:

- `appsettings.json`
- `appsettings.Development.json`
- environment variables

Set your Mongo connection string via environment variable:

```bash
export ConnectionStrings__CommBank='mongodb+srv://...'
```

The app fails fast on startup if `ConnectionStrings__CommBank` is not set.

A template is provided in `.env.example`.

## Seed database

Seed from local JSON data (stored in `CommBank-Server/data`):

```bash
dotnet run --project CommBank-Server -- seed
```

The seed command performs idempotent upserts by `_id`, so you can run it repeatedly.

Seed data in `CommBank-Server/data` is copied from/adapted from:
https://github.com/fencer-so/commbank-program/tree/master/data

## Run API

```bash
dotnet run --project CommBank-Server
```

See `docs/postman.md` for endpoint verification before/after the `Goal.Icon` model change.
