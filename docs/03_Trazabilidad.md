# 3. Trazabilidad

Leyenda de capas: **C** = controlador en `MiCholo.Web/Controllers`, **S** = servicio en `MiCholo.Negocio`, **T** = tabla creada por la migración.

| RF | UML | Pantalla / C | S | T (BD) | Prueba |
|---|---|---|---|---|---|
| RF-01 | CU-01 | Login / `LoginController` | `AutenticacionService`, `Seguridad`, `ControlIntentos` | USUARIO | `PruebasSeguridad`, `PruebasBloqueo`; CP-01, CP-02 |
| RF-02 | CU-03, estados | Producto / `ProductoController` | `CatalogoService` | PRODUCTO, PRODUCTO_TIENDA | CP-04, CP-05 |
| RF-03 | CU-03 | Categoria | `CatalogoService` | CATEGORIA | manual |
| RF-04 | CU-03 | Proveedor | `CatalogoService` | PROVEEDOR | manual |
| RF-05 | CU-03 | Cliente | `CatalogoService` (DNI 8 / RUC 11) | CLIENTE | manual |
| RF-06 | CU-06, secuencia, actividades | Venta/Crear / `VentaController` | `VentaService.RegistrarAsync` | VENTA, DETALLE_VENTA | CP-06, CP-07, CP-12 |
| RF-07 | CU-06 | Venta/Crear, Documento | `Calculos.SepararIgv` | VENTA.Subtotal/Igv/Total | `PruebasIgv`; CP-08 |
| RF-08 | CU-06 | Venta/Documento | `VentaService.ObtenerDetalleAsync` | VENTA, DETALLE_VENTA | manual |
| RF-09 | CU-09 | Compra/Crear / `CompraController` | `CompraService.RegistrarAsync` | COMPRA, DETALLE_COMPRA, MOVIMIENTO_INVENTARIO | CP-09 |
| RF-10 | CU-06, kardex | (dentro de la venta) | `VentaService` | PRODUCTO_TIENDA, MOVIMIENTO_INVENTARIO | CP-06, CP-12 |
| RF-11 | CU-10 | Ajuste/Crear / `AjusteController` | `InventarioService.RegistrarAjusteAsync` | MOVIMIENTO_INVENTARIO | `PruebasAjustes` |
| RF-12 | CU-11, estados | Inicio, Stock/Alertas / `StockController` | `InventarioService.ContarAlertasAsync` | PRODUCTO_TIENDA.StockMinimo | CP-10 |
| RF-13 | CU-11 | Stock/Consultar | `InventarioService.ConsultarStockAsync` | PRODUCTO_TIENDA | CP-13 |
| RF-14 | CU-13 | Reporte/Ventas / `ReporteController` | `ReporteService.VentasAsync` | VENTA, DETALLE_VENTA | CP-11 |
| RF-15 | CU-13 | Reporte/Existencias, Rentabilidad | `ReporteService` | PRODUCTO_TIENDA, DETALLE_VENTA | manual |
| RF-16 | CU-02 | Usuario, Rol | `UsuarioService` | USUARIO, ROL | CP-03 |
| RF-17 | CU-02 | Todas / `PermisoControladorFilter` | `AutenticacionService.ControladoresPermitidosAsync` | PERMISO, SUBMENU | CP-03 |

| RNF | Medida en el código |
|---|---|
| RNF-01 | Índice único (IdProducto, IdTienda) en PRODUCTO_TIENDA |
| RNF-02 | Una sola transacción por venta |
| RNF-03 | Índices `IX_VENTA_FechaRegistro`, `IX_COMPRA_FechaRegistro`, kardex (producto, tienda, fecha) |
| RNF-05 | `Seguridad.HashClave` (PBKDF2-SHA256, 100 000 iteraciones, sal 16 B) |
| RNF-08 | `ProductoTienda.RowVersion` + transacción |

## Casos de prueba manuales
| CP | Pasos | Resultado esperado |
|---|---|---|
| CP-01 | Login con admin@micholo.com / Admin#2026 | Entra al Inicio |
| CP-02 | 5 claves erróneas seguidas | Mensaje de bloqueo 10 min |
| CP-03 | Entrar como vendedor y abrir `/Usuario/Crear` | Acceso denegado |
| CP-04/05 | Crear producto; repetir el nombre | Se crea con código correlativo; el repetido se rechaza |
| CP-06 | Vender 2 unidades con stock suficiente | Stock baja 2 y aparece en el kardex |
| CP-07 | Vender más que el stock | Rechaza, no cambia nada |
| CP-08 | Vender total S/ 118.00 | Subtotal 100.00, IGV 18.00 |
| CP-09 | Registrar compra de 10 unidades | Stock sube 10; kardex ENTRADA |
| CP-10 | Dejar un producto en su mínimo | Aparece en Alertas y en el Inicio |
| CP-11 | Reporte de ventas con rango de fechas | Totales coinciden con las ventas |
| CP-12 | Dos ventanas vendiendo el último producto a la vez | Solo una se registra |
| CP-13 | Consultar stock | Responde en menos de 2 s |
