# CeplanTest — Prueba técnica (Login + Activación + Perfil de usuario)

Réplica funcional del flujo de login, activación de cuenta y gestión de perfil de usuario del diseño de Figma (CEPLAN), desarrollada en **ASP.NET Core 10 MVC + Bootstrap 5 + SQL Server (EF Core)**.

> Nota: el proyecto apunta a `net10.0` porque es la versión de .NET instalada en el equipo de desarrollo (verificado con `dotnet --list-runtimes`). Si usas otra versión del SDK, ajusta `<TargetFramework>` en `CeplanTest.csproj`.

## Tecnologías utilizadas

- **ASP.NET Core 10 MVC** (C#)
- **Entity Framework Core** (Code First + migraciones) sobre **SQL Server**
- **Bootstrap 5** + **Bootstrap Icons** (vía CDN)
- **JavaScript** vanilla del lado del cliente (sin frameworks adicionales)
- Autenticación por **cookies** (`Microsoft.AspNetCore.Authentication.Cookies`)
- Hashing de contraseñas con **PBKDF2 (SHA-256)** nativo de .NET (`System.Security.Cryptography`), sin dependencias externas

## Requisitos previos

- .NET 10 SDK (o la versión configurada en `CeplanTest.csproj`)
- SQL Server Express, LocalDB o una instancia local de SQL Server
- `dotnet-ef` instalado globalmente (`dotnet tool install --global dotnet-ef`)

## Pasos para correr el proyecto en local

1. **Clonar / abrir la carpeta del proyecto**
   ```
   cd CeplanTest
   ```

2. **Restaurar paquetes NuGet**
   ```
   dotnet restore
   ```

3. **Revisar la cadena de conexión**
   En `appsettings.json` ya está configurada para una instancia por defecto de SQL Server:
   ```
   Server=localhost;Database=CeplanTestDB;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True
   ```
   Si usas una instancia con nombre (ej. `SQLEXPRESS`), cambia `Server=localhost` por `Server=localhost\SQLEXPRESS`.

4. **Aplicar las migraciones** (crea la base de datos `CeplanTestDB`, la tabla `Usuarios` con todos sus campos, e inserta el usuario semilla)
   ```
   dotnet ef database update
   ```
   No hace falta crear la base de datos a mano ni generar migraciones nuevas: ya están incluidas en la carpeta `Migrations/`.

5. **Correr la aplicación**
   ```
   dotnet run
   ```
   o, para que recargue automáticamente al guardar cambios:
   ```
   dotnet watch run
   ```

6. Abre el navegador en la URL que indique la terminal (normalmente `https://localhost:5001`). La aplicación abre directamente en la pantalla de **Activación de cuenta**.

## Usuario de prueba (seed)

| Campo | Valor |
|---|---|
| Tipo de documento | DNI |
| Usuario | `jmendoza` |
| Contraseña | `Prueba123!` |

Este usuario ya tiene cargados todos los campos del perfil (nombre, documento, fecha de nacimiento, correo, teléfono, tipo de contratación, etc.) para que la pantalla de "Perfil de usuario" se vea completa desde el primer login.

## Flujo implementado

1. **`/Account/Activacion`** (pantalla de inicio) — confirmación de cuenta activada, con botón para ir al login.
2. **`/Account/Login`** — pantalla de inicio de sesión, con todos los estados que contempla el diseño de Figma:
   - Estado vacío / botón "Ingresar" deshabilitado hasta completar ambos campos.
   - Toggle DNI / CE.
   - Error de **usuario incorrecto** (usuario inexistente o inactivo).
   - Error de **contraseña incorrecta**.
   - **Bloqueo temporal de la cuenta** tras 5 intentos fallidos consecutivos (15 minutos de bloqueo), con pantalla dedicada.
   - **Toast de sesión expirada** cuando se vuelve al login tras cerrarse la sesión por inactividad.
3. **`/Usuarios`** (Perfil de usuario, requiere sesión iniciada) — réplica de la pantalla "Gestión de usuarios" del Figma:
   - Sidebar de navegación con iconos del sistema de diseño.
   - Header con notificaciones, ayuda y datos del usuario en sesión.
   - Tarjeta de perfil con avatar, estado ("Activo"/"Inactivo"), cargo y dependencia.
   - Tabs (Información básica / Responsabilidades / Historial de responsabilidades).
   - Formulario con los ~15 campos del perfil (algunos editables, otros de solo lectura).
   - **Diálogo de "sesión a punto de expirar"** con cuenta regresiva y botón para extender la sesión.

## Lógica de negocio y control de errores

- **Validación de credenciales**: se verifica que el usuario exista, esté activo y que la contraseña coincida (hash PBKDF2), devolviendo mensajes de error específicos por campo.
- **Bloqueo por intentos fallidos (CVF)**: cada intento fallido incrementa un contador (`IntentosFallidos`) en la base de datos; al llegar a 5, la cuenta queda bloqueada 15 minutos (`BloqueadoHasta`) y se muestra la pantalla de bloqueo en vez del formulario.
- **Expiración de sesión por inactividad**: la cookie de autenticación usa `SlidingExpiration` con 20 minutos de vigencia. Del lado del cliente, un script en `site.js` detecta inactividad (sin mouse/teclado) y, un minuto antes de que expire la sesión, muestra el diálogo de aviso con cuenta regresiva. Si el usuario no responde, se cierra la sesión automáticamente y se redirige al login con el aviso correspondiente; si presiona "Extender sesión", se renueva la cookie sin recargar la página.
- **Cierre de sesión manual** ("Salir") está separado del cierre por inactividad, para no mostrarle al usuario un mensaje de "tu sesión expiró" cuando en realidad cerró sesión a propósito.

## Interacciones del lado del cliente (JavaScript)

En `wwwroot/js/site.js`:
- Toggle DNI/CE sin recargar la página.
- Mostrar/ocultar contraseña.
- Habilitar el botón "Ingresar" solo cuando ambos campos tienen contenido.
- Detección de inactividad + diálogo de sesión por expirar con cuenta regresiva en vivo y extensión de sesión vía `fetch`.

## Estructura del proyecto

```
Controllers/    AccountController (login/activación/logout), UsuariosController (perfil), HomeController (errores)
Models/         Usuario, LoginViewModel, ErrorViewModel
Data/           AppDbContext (EF Core + seed), PasswordHelper (hashing PBKDF2)
Migrations/     Migraciones de EF Core (InitialCreate, AddPerfilUsuarioFields)
Views/          Account/ (Login, Activacion), Usuarios/ (Index = Perfil de usuario), Home/ (Error)
wwwroot/css/    site.css — paleta de colores y estilos propios del diseño CEPLAN
wwwroot/js/     site.js — interacciones del cliente
wwwroot/img/    Assets exportados directamente del archivo de Figma (logo, ilustraciones, iconos del sistema de diseño)
```

## Notas de fidelidad visual respecto al Figma

- El diseño visual (colores, layout, iconografía) se extrajo directamente del archivo de Figma vía su API (colores exactos, medidas, textos e iconos SVG del sistema de diseño interno de CEPLAN).
- La tipografía original del diseño (Qanelas) no está disponible públicamente, por lo que se usa la fuente del sistema (`Segoe UI` / Roboto / Arial) como alternativa visualmente similar, tal como permiten las instrucciones de la prueba.
- El logo institucional de CEPLAN y el sello de PERÚ sí son los assets reales exportados desde Figma (no texto ni aproximaciones).

## Manejo de errores en producción

Fuera del entorno de `Development`, las excepciones no controladas se redirigen a `/Home/Error` (`HomeController` + `Views/Home/Error.cshtml`), evitando exponer detalles internos del stack trace.
