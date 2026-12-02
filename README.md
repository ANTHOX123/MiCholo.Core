# Mi Cholo SAC – Sistema de gestión de inventarios y ventas (ASP.NET Core MVC + EF Core)

Curso: Diseño y Arquitectura de Software · UPN Cajamarca · Base de datos: `DBMICHOLO` en SQL Server.

## 1. Requisitos
- Windows 10/11, **Visual Studio 2022** con la carga de trabajo *ASP.NET y desarrollo web*.
- **.NET 8 SDK** (viene con VS 2022 17.8 o superior; si no, instálelo desde dot.net).
- **SQL Server Express** (instancia `LAPTOP-2RENCCA4\SQLEXPRESS`) y SSMS (opcional).

## 2. Paquetes NuGet (se restauran solos al abrir la solución)
| Proyecto | Paquete | Versión | Para qué |
|---|---|---|---|
| MiCholo.Datos | Microsoft.EntityFrameworkCore.SqlServer | 8.0.11 | EF Core + proveedor SQL Server |
| MiCholo.Web | Microsoft.EntityFrameworkCore.Tools | 8.0.11 | `Add-Migration` / `Update-Database` |
| MiCholo.Pruebas | Microsoft.NET.Test.Sdk, xunit, xunit.runner.visualstudio | 17.11.1 / 2.9.2 / 2.8.2 | Pruebas unitarias |

Si algún día los instala a mano: `Install-Package Microsoft.EntityFrameworkCore.SqlServer -Version 8.0.11 -ProjectName MiCholo.Datos`.

## 3. Puesta en marcha (paso a paso)
1. Descomprima el zip (por ejemplo en `C:\Proyectos\MiCholoCore`) y abra **`MiCholo.Core.sln`** con Visual Studio 2022.
2. Espere a que termine "Restaurando paquetes NuGet" (barra inferior).
3. Abra `MiCholo.Web\appsettings.json` y revise la cadena de conexión. Por defecto:
   `Server=LAPTOP-2RENCCA4\SQLEXPRESS;Database=DBMICHOLO;Trusted_Connection=True;TrustServerCertificate=True`
   Si su equipo se llama distinto, cambie solo el nombre del servidor (en JSON las barras van dobles `\\`).
4. En el Explorador de soluciones: clic derecho en **MiCholo.Web → Establecer como proyecto de inicio**.
5. Menú **Herramientas → Administrador de paquetes NuGet → Consola del Administrador de paquetes**.
   En la lista desplegable *Proyecto predeterminado* elija **MiCholo.Datos**.
6. Ejecute, **uno por uno**:
   ```powershell
   Add-Migration InitialCreate -StartupProject MiCholo.Web
   Update-Database -StartupProject MiCholo.Web
   ```
   Debe ver "Done." y se crea la carpeta `MiCholo.Datos\Migrations` y la base `DBMICHOLO`.
7. Pulse **F5**. Al arrancar, la aplicación carga los datos iniciales (roles, menús, usuarios, productos) si la base está vacía.
8. Ingrese con:

| Rol | Correo | Clave |
|---|---|---|
| Administrador | admin@micholo.com | Admin#2026 |
| Vendedor | vendedor@micholo.com | Vendedor#2026 |

Cambie estas claves en Mantenedor → Usuarios antes de usar el sistema de verdad.

## 4. Ejecutar las pruebas
Menú **Prueba → Explorador de pruebas → Ejecutar todas las pruebas** (proyecto `MiCholo.Pruebas`), o en la consola: `dotnet test`.

## 5. Arquitectura
`MiCholo.Entidades` (clases del modelo) → `MiCholo.Datos` (DbContext, migraciones) → `MiCholo.Negocio` (reglas y servicios) → `MiCholo.Web` (controladores, vistas, seguridad). Detalle en `docs/`.

## 6. Documentación
- `docs/01_Analisis_Requisitos.md` – análisis del informe, RF/RNF, actores, supuestos y observaciones.
- `docs/02_UML.md` – casos de uso, clases, secuencia, actividades, estados, componentes, despliegue y modelo ER (Mermaid).
- `docs/03_Trazabilidad.md` – matriz RF/RNF → UML → arquitectura → BD → código → pruebas.
- `docs/04_Tutorial_Fases.md` – fases de construcción y verificación, y errores comunes.

## 7. Seguridad aplicada
Contraseñas con PBKDF2-SHA256 + sal; bloqueo tras 5 intentos fallidos (10 min); cookies HttpOnly; token antifalsificación (CSRF) en todos los POST; autorización por rol y por pantalla en cada petición (no solo ocultando el menú); consultas parametrizadas por EF Core; validación en servidor; cabeceras de seguridad; los precios siempre se leen de la base (no del navegador).

## 8. Solución de problemas
| Síntoma | Solución |
|---|---|
| `Add-Migration` no se reconoce | Abrir la consola desde *Herramientas → Administrador de paquetes NuGet*, no la de PowerShell común. |
| "Your startup project doesn't reference Microsoft.EntityFrameworkCore.Design" | Falta el paquete Tools en MiCholo.Web; compruebe que restauró NuGet. |
| "Build failed" al migrar | Compile primero (Ctrl+Mayús+B) y corrija el error mostrado. |
| "A network-related or instance-specific error" | Servicio *SQL Server (SQLEXPRESS)* detenido o nombre de servidor incorrecto en `appsettings.json`. |
| "The certificate chain was issued by an authority that is not trusted" | La cadena de conexión debe llevar `TrustServerCertificate=True`. |
| Login dice que no hay datos | Ejecutó la app antes de `Update-Database`; ejecute el comando y reinicie (F5). |
| Para empezar de cero | `Drop-Database -StartupProject MiCholo.Web` y luego `Update-Database`. |
