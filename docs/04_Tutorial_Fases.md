# 4. Fases de construcción (resumen para el informe)

| Fase | Qué se hace | Cómo verificar |
|---|---|---|
| 1. Análisis | Requisitos y reglas (docs/01) | Revisión con el informe |
| 2. Diseño | UML y ER (docs/02) | Los diagramas se renderizan |
| 3. Solución | 5 proyectos y referencias | Compila (Ctrl+Mayús+B) |
| 4. Entidades | Clases del dominio | Compila |
| 5. DbContext | Tablas, índices, restricciones | `Add-Migration` genera la carpeta Migrations |
| 6. Migración | `Update-Database` | En SSMS existen las tablas de DBMICHOLO y `__EFMigrationsHistory` |
| 7. Negocio | Servicios y reglas | Pruebas unitarias en verde |
| 8. Seguridad | Cookies, hash, filtros, CSRF | CP-01 a CP-03 |
| 9. Interfaz | Vistas y estilos | Recorrer el menú |
| 10. Pruebas | Unitarias + manuales CP | Tabla de docs/03 |
| 11. Entrega | Informe con UML, matriz y capturas | — |

## Errores comunes
- **Orden:** primero `Update-Database`, después F5.
- **Proyecto predeterminado** de la consola distinto de `MiCholo.Datos` → "No DbContext was found".
- **Cambió una entidad:** `Add-Migration NombreCambio -StartupProject MiCholo.Web` y luego `Update-Database`.
- **Para ver el SQL:** `Script-Migration -StartupProject MiCholo.Web`.
