# IPIC – Control de entrada/salida con QR

Sistema para una preparatoria que registra la entrada y salida de alumnos mediante QR.
Se usa en navegador (resolución mínima 1366x768).

## Estructura

```
IPIC_base/
├─ backend/    .NET por capas (Domain, Application, Infrastructure, WebAPI) – IPIC.BackendApp.slnx
└─ frontend/   Angular 20 (standalone, signals)
```

## Requisitos

- .NET SDK 10
- Node.js LTS + npm

## Ejecutar

**Backend** (Visual Studio, perfil `http`, o por consola):

```
cd backend/src/IPIC.WebAPI
dotnet run
```

API en `http://localhost:5086`. La base SQLite se crea sola en `backend/src/IPIC.WebAPI/Data/` al iniciar.

**Frontend:**

```
cd frontend
npm install
npm start
```

Abrir `http://localhost:4200`. La URL de la API se cambia en `frontend/src/app/core/api.config.ts`.

## Roles

Alumno, Administrativo, Directivo, ScannerDevice (lector de la puerta).

## Configuración y seguridad

- La llave JWT está en `appsettings.json` solo para desarrollo. En producción usa la variable de entorno `Jwt__Key` o user-secrets.
- Los parámetros de la escuela (horarios, tolerancias, bloqueos) están en la sección `School` de `appsettings.json`.
