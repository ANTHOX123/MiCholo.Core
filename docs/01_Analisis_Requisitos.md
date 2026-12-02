# 1. Análisis del informe y requisitos

## 1.1 Contexto
Mi Cholo SAC vende abarrotes y bebidas en tiendas de Cajamarca. Hoy controla stock y ventas de forma manual. El sistema propuesto centraliza inventario, compras, ventas y reportes por tienda, con acceso según rol.

## 1.2 Actores
| Actor | Responsabilidad |
|---|---|
| Administrador | Usuarios, roles/permisos, catálogos, compras, ajustes, reportes de todas las tiendas |
| Vendedor | Registrar ventas, consultar stock y comprobantes de su tienda |
| Sistema | Calcula IGV, descuenta stock, genera kardex, emite alertas |

## 1.3 Requisitos funcionales
| Id | Requisito |
|---|---|
| RF-01 | Inicio de sesión con correo y clave |
| RF-02 | Gestión de productos (alta, edición, baja lógica, consulta) |
| RF-03 | Gestión de categorías |
| RF-04 | Gestión de proveedores |
| RF-05 | Gestión de clientes (DNI/RUC) |
| RF-06 | Registrar venta con varios productos |
| RF-07 | Calcular subtotal, IGV y total |
| RF-08 | Comprobante imprimible |
| RF-09 | Entrada de inventario por compras |
| RF-10 | Salida automática de inventario por venta |
| RF-11 | Ajustes de inventario (merma, devolución, corrección) |
| RF-12 | Alertas de stock mínimo |
| RF-13 | Consulta de stock en tiempo real |
| RF-14 | Reporte de ventas por fecha, producto y vendedor |
| RF-15 | Reporte de existencias (rotación y valorización) |
| RF-16 | Gestión de usuarios y roles |
| RF-17 | Control de acceso por rol |

## 1.4 Requisitos no funcionales
| Id | Requisito | Cómo se cumple |
|---|---|---|
| RNF-01 | Consulta de stock ≤ 2 s | Índice único (producto, tienda) |
| RNF-02 | Venta ≤ 5 s | Una transacción, una ida a la base |
| RNF-03 | Reportes ≤ 10 s | Índices por fecha; filtros obligatorios por rango |
| RNF-05 | Contraseñas cifradas | PBKDF2-SHA256 con sal |
| RNF-06 | Ley 29733 de protección de datos | Acceso por rol; falta política de privacidad (tarea documental) |
| RNF-07 | Interfaz intuitiva | Menú por rol, mensajes claros, alertas visibles |
| RNF-08 | 5 usuarios concurrentes | RowVersion + transacción en ventas y ajustes |
| RNF-09 | Respaldo diario | Tarea de SQL Server Agent / `BACKUP DATABASE` programado (fuera de la app) |
| RNF-10 | Windows 10+ | .NET 8 + Kestrel / IIS Express |

## 1.5 Reglas de negocio decididas
1. Los precios de venta **incluyen IGV 18 %**: Subtotal = Total / 1.18, IGV = Total − Subtotal. Configurable en `appsettings.json` (`Negocio:TasaIgv`).
2. Una boleta de S/ 700 o más exige cliente identificado (DNI) según normativa SUNAT.
3. No se vende sin stock; el stock nunca queda negativo (restricción CHECK + validación).
4. Todo movimiento de stock deja una fila en el kardex (cantidad con signo y stock resultante).
5. No se borra información: productos, clientes, etc. se desactivan (baja lógica).
6. Dos ventas simultáneas del mismo producto no pueden dejar stock inconsistente (transacción + RowVersion).

## 1.6 Observaciones al informe (a corregir o aclarar)
1. La matriz de trazabilidad cita CU-05, CU-07, CU-08 y CU-14, pero solo se especifican CU-01, 02, 06, 09, 11 y 12.
2. RF-05 (clientes) está ligado a HU-05, que trata de consultar stock (RF-13).
3. La matriz omite RF-03, RF-04, RF-07, RF-09, RF-10, RF-11, RF-15 y RF-17.
4. RF-08: se emite comprobante propio; la boleta electrónica SUNAT es una integración futura.
5. Falta definir si los precios del informe incluyen IGV (aquí se asume que sí).

## 1.7 Supuestos
Una tienda por vendedor; el administrador ve todas. Sin facturación electrónica ni pasarela de pago. Moneda: soles.
