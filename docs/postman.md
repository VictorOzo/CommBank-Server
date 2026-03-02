# Postman verification - Goals endpoint

## Request

- Method: `GET`
- URL: `https://localhost:7026/api/Goal`
- Headers: `Accept: application/json`

> Port may vary by your local launch profile.

## BEFORE `Goal.Icon` field

Expected response shape from the same endpoint did **not** include `icon`:

```json
[
  {
    "id": "64f000000000000000000021",
    "name": "House Down Payment",
    "targetAmount": 80000,
    "targetDate": "2027-12-31T00:00:00Z",
    "balance": 22500,
    "created": "2024-01-01T00:00:00Z",
    "transactionIds": ["64f000000000000000000041"],
    "tagIds": ["64f000000000000000000031"],
    "userId": "64f000000000000000000001"
  }
]
```

## AFTER `Goal.Icon` field

1. Seed data:

```bash
dotnet run --project CommBank-Server -- seed
```

2. Run API and send the same request:

```json
[
  {
    "id": "64f000000000000000000021",
    "name": "House Down Payment",
    "targetAmount": 80000,
    "targetDate": "2027-12-31T00:00:00Z",
    "balance": 22500,
    "icon": "house",
    "created": "2024-01-01T00:00:00Z",
    "transactionIds": ["64f000000000000000000041"],
    "tagIds": ["64f000000000000000000031"],
    "userId": "64f000000000000000000001"
  }
]
```

`icon` should now be present for seeded goals.
