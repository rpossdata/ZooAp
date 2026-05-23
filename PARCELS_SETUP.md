# System działek rolnych – instrukcja uruchomienia

Moduł działek wymaga **PostgreSQL z rozszerzeniem PostGIS**. Geometrie są przechowywane jako typy spatial (`geometry(Polygon,4326)`), obsługiwane przez **NetTopologySuite** i **Npgsql**.

## 1. Uruchomienie bazy (Docker)

```bash
docker compose up -d
```

**Development (domyślnie):** SQLite (`zoo.db`) – inwentarz i logowanie działają bez Dockera.

**PostgreSQL + PostGIS (mapa działek, produkcja):** w `appsettings.Development.json` ustaw:

```json
"Database": { "Provider": "Postgres" },
"ConnectionStrings": {
  "DefaultConnection": "Host=localhost;Port=5432;Database=zooapi_dev;Username=postgres;Password=postgres"
}
```

Następnie: `docker compose up -d` → `dotnet ef database update` → `dotnet run`.

## 2. Backend

```bash
dotnet restore
dotnet ef database update
dotnet run
```

API: http://localhost:5065  
Swagger: http://localhost:5065/swagger

Przy starcie aplikacja:
- włącza rozszerzenie `postgis`
- stosuje migracje EF
- seeduje przykładowe działki (jeśli tabela `Parcels` jest pusta)

> **Uwaga:** Projekt używa wyłącznie **PostgreSQL** (migracja `InitialPostgres`). Stare migracje SQLite są w `Migrations/Legacy/` (nieużywane). Przy pierwszym uruchomieniu utwórz czystą bazę w Dockerze.

### Czysta instalacja bazy

```bash
docker compose down -v
docker compose up -d
dotnet ef database update
```

Projekt docelowo na **.NET 8**.

## 3. Frontend

```bash
cd zoo-frontend
npm install
npm run dev
```

Aplikacja: http://127.0.0.1:5173

Zaloguj się (np. `admin` / `admin123`), przejdź do widoku **Mapa działek**.

W mapie możesz:
- **Import GeoJSON** (przycisk w nagłówku, wymaga uprawnienia `CanAdd` lub roli Właściciel)
- **Przypisać działkę** do gospodarstwa (kliknij polygon → panel boczny)

## 4. Przykładowy plik GeoJSON

`Data/Sample/parcels-sample.geojson` – gotowy do importu przez Swagger lub Postman.

## 5. Przykładowe requesty

### Logowanie (JWT)

```http
POST http://localhost:5065/api/auth/login
Content-Type: application/json

{
  "username": "admin",
  "password": "admin123"
}
```

Skopiuj `token` z odpowiedzi. W Swagger: **Authorize** → wpisz sam token (bez słowa Bearer).

### Pobranie działek (GeoJSON dla Leaflet)

```http
GET http://localhost:5065/api/parcels
Authorization: Bearer <token>
```

Odpowiedź: `FeatureCollection` z polami `id`, `parcelNumber`, `regionName`, `areaHa` w `properties`.

### Import GeoJSON

```http
POST http://localhost:5065/api/parcels/import
Authorization: Bearer <token>
Content-Type: multipart/form-data

file: parcels-sample.geojson
```

W Swagger: wybierz endpoint **import**, pole `file`, prześlij plik z `Data/Sample/parcels-sample.geojson`.

### Lista gospodarstw

```http
GET http://localhost:5065/api/farms
Authorization: Bearer <token>
```

### Przypisanie działki do gospodarstwa

```http
POST http://localhost:5065/api/farm-parcels
Authorization: Bearer <token>
Content-Type: application/json

{
  "farmId": 1,
  "parcelId": 1,
  "cropType": "Pszenica ozima"
}
```

Walidacja:
- `farmId` musi istnieć (seed: 1, 2)
- `parcelId` musi istnieć
- duplikat `(farmId, parcelId)` → **409 Conflict**

## 6. Architektura modułu

```
Controllers/     ParcelsController, FarmParcelsController
Services/        ParcelService, FarmParcelService
Repositories/    ParcelRepository, FarmRepository, FarmParcelRepository
Models/          Entities (Parcel, Farm, FarmParcel), DTO
Mapping/         ParcelGeoJsonMapper, GeometryHelper
Data/            Configurations, Seeding, Sample GeoJSON
```

## 7. Pakiety NuGet

- `Npgsql.EntityFrameworkCore.PostgreSQL`
- `Npgsql.EntityFrameworkCore.PostgreSQL.NetTopologySuite`
- `NetTopologySuite`
- `NetTopologySuite.IO.GeoJSON4STJ`
