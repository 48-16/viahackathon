# InterestMatch backend

Backend for the mobile app with:

- ASP.NET Core Web API
- JWT auth
- SQLite for users, interests, events, registrations and stored matches
- MongoDB for 1-to-1 chat messages
- SignalR hub for real-time chat
- hierarchical slug-based interest dictionary from `interest_dictionary_v1_848_nodes.json`
- matching-engine integration where **the backend sends users to ML**, not the other way around

## What works in this archive

- `POST /api/auth/register`
- `POST /api/auth/login`
- `GET /api/profile/me`
- `PUT /api/profile/me`
- `GET /api/interests/tree`
- events CRUD + register/unregister
- `GET /api/matches/payload/{sourceUserId}?topK=1|5` for debug/manual payload view
- `POST /api/ml/matches/dispatch` -> backend loads users from DB and sends them to matching engine `/match`
- `POST /api/ml/matches/feedback` -> backend loads source/candidate users from DB and sends feedback to matching engine `/feedback`
- `POST /api/ml/matches/callback` -> optional manual fallback if you want to push already computed matches back into backend
- `GET /api/matches/me?take=1|5` -> read stored matches for current user

## Matching engine config

In `appsettings.json`:

```json
"MatchingEngine": {
  "BaseUrl": "http://localhost:8000",
  "MatchPath": "/match",
  "FeedbackPath": "/feedback"
}
```

## Matching flow

### 1. Dispatch users to ML
`POST /api/ml/matches/dispatch`

```json
{
  "sourceUserId": "GUID_HERE",
  "topK": 5,
  "excludeUserIds": []
}
```

Backend will:
- load all users with their interest slugs from DB
- build the engine payload
- call `POST {MatchingEngine.BaseUrl}/match`
- save returned matches into `stored_matches`

### 2. Send feedback to ML
`POST /api/ml/matches/feedback`

```json
{
  "sourceUserId": "GUID_HERE",
  "candidateUserId": "GUID_HERE",
  "feedback": "LIKE"
}
```

Allowed feedback values:
- `GOOD`
- `BAD`
- `LIKE`
- `DISLIKE`
- `MATCH`
- `SKIP`

## Register request compatibility

The backend accepts both:

```json
{
  "interestSlugs": ["gaming", "fps_games"]
}
```

and the frontend-compatible field:

```json
{
  "interest": ["gaming", "fps_games"]
}
```

## Run locally

### 1. MongoDB
Run MongoDB locally.

### 2. Update JWT secret
Set a real `Jwt.SecretKey` in `appsettings.json`.

### 3. Run the API
```bash
cd src/InterestMatch.Api
$env:ASPNETCORE_ENVIRONMENT="Development"
$env:ASPNETCORE_URLS="http://0.0.0.0:5000"
dotnet restore
dotnet run
```

Swagger:
`http://localhost:5000/swagger`
