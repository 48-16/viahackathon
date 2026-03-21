# Quick Start (Windows)

## Install
- .NET 8 SDK x64
- MongoDB Community Server

## Before first run
Open `appsettings.json` and set `Jwt.SecretKey` to a real value.

## Run locally
```powershell
cd src\InterestMatch.Api
dotnet restore
dotnet run
```

## Run for phone / same Wi-Fi
```powershell
cd src\InterestMatch.Api
$env:ASPNETCORE_ENVIRONMENT="Development"
$env:ASPNETCORE_URLS="http://0.0.0.0:5000"
dotnet run
```

Then open:
- `http://localhost:5000/swagger`
- or `http://YOUR_PC_IP:5000/swagger`

## Frontend register payload compatibility
The backend accepts both:
```json
{
  "interestSlugs": ["gaming", "fps_games"]
}
```
and
```json
{
  "interest": ["gaming", "fps_games"]
}
```


### Matching engine
Run the Python matching engine from the uploaded archive on `http://localhost:8000`, then use `POST /api/ml/matches/dispatch`.
