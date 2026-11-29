# IPIC – Control de acceso y seguimiento escolar (base: historias 01, 02 y 03)

Esta versión cumple solo tres historias de usuario, en backend y frontend:

| Historia | Qué incluye |
|----------|-------------|
| 01 – Inicio de sesión | Usuario, contraseña y perfil; campos vacíos; bloqueo tras 3 intentos fallidos; sin conexión a la base de datos |
| 02 – Validación de credenciales | Credenciales válidas, contraseña incorrecta, usuario inexistente, perfil no coincidente, lector desconectado |
| 03 – Panel principal según el rol | Panel de directivo, administrativo y estudiante; rol no reconocido sin permisos |

## Estructura

```
IPIC_base/
├─ backend/    .NET por capas (Domain, Application, Infrastructure, WebAPI) – IPIC.BackendApp.slnx
└─ frontend/   Angular 20 (standalone, signals)
```

## Ejecutar

Backend (Visual Studio, perfil `http`, o por consola):

```
cd backend/src/IPIC.WebAPI
dotnet run
```

API en `http://localhost:5086` (Swagger en la raíz). La base SQLite y los datos de ejemplo se crean solos en desarrollo.

Frontend:

```
cd frontend
npm install
npm start
```

Abrir `http://localhost:4200`.

## Usuarios de prueba (contraseña `123`)

| Usuario | Perfil |
|---------|--------|
| juan_alumno, ana_alumna | Estudiante |
| maria_admin | Administrativo |
| carlos_directivo | Directivo |
| lector_puerta1 | Lector de puerta |

## Cómo probar cada escenario

- **Bloqueo (01):** 3 contraseñas incorrectas seguidas con el mismo usuario.
- **Sin base de datos (01):** entra como `maria_admin`, pulsa "Simular caída de la base de datos", cierra sesión e intenta iniciar sesión con otro usuario. Restablece desde el mismo panel (solo en desarrollo).
- **Perfil no coincidente (02):** entra con `juan_alumno` eligiendo el perfil Directivo.
- **Lector desconectado (02):** el panel de administrativo y directivo muestra "no está disponible" hasta que `lector_puerta1` inicie sesión (envía señal cada 30 s) y vuelve a mostrarlo tras 60 s sin señal.

## Configuración y seguridad

- La llave JWT está en `appsettings.json` solo para desarrollo. En producción usa `Jwt__Key` o user-secrets.
- Los parámetros de la escuela están en la sección `School` de `appsettings.json`.
