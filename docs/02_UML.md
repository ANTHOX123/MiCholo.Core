# 2. Diagramas UML y modelo de datos

Los diagramas están en Mermaid: se ven directamente en GitHub, en VS Code (extensión *Markdown Preview Mermaid Support*) o pegando el bloque en https://mermaid.live para exportarlos como imagen para el informe.

## 2.1 Casos de uso
```mermaid
flowchart LR
    A([Administrador]) --- CU01
    V([Vendedor]) --- CU01
    subgraph Sistema Mi Cholo
        CU01(CU-01 Iniciar sesión)
        CU02(CU-02 Gestionar usuarios y permisos)
        CU03(CU-03 Gestionar catálogos:<br/>productos, categorías, clientes, proveedores)
        CU06(CU-06 Registrar venta)
        CU09(CU-09 Registrar compra)
        CU10(CU-10 Ajustar inventario)
        CU11(CU-11 Consultar stock y alertas)
        CU12(CU-12 Ver kardex)
        CU13(CU-13 Emitir reportes)
    end
    A --- CU02 & CU03 & CU09 & CU10 & CU12 & CU13
    A --- CU06 & CU11
    V --- CU06 & CU11
```

## 2.2 Clases (dominio)
```mermaid
classDiagram
    class Rol { IdRol; Descripcion }
    class Tienda { IdTienda; Nombre; Ruc }
    class Usuario { IdUsuario; Nombres; Correo; ClaveHash; Activo }
    class Menu { IdMenu; Nombre }
    class SubMenu { IdSubMenu; Nombre; Controlador; Vista }
    class Permiso { IdPermiso; Activo }
    class Categoria { IdCategoria; Descripcion }
    class Producto { IdProducto; Codigo; Nombre; Activo }
    class ProductoTienda { Stock; StockMinimo; PrecioCompra; PrecioVenta; RowVersion }
    class Cliente { TipoDocumento; NumeroDocumento; Nombre }
    class Proveedor { Ruc; RazonSocial }
    class Compra { FechaRegistro; MontoTotal }
    class DetalleCompra { Cantidad; PrecioCompra }
    class Venta { Codigo; TipoDocumento; Subtotal; Igv; Total }
    class DetalleVenta { Cantidad; PrecioVenta; CostoUnidad }
    class MovimientoInventario { Tipo; Cantidad; StockResultante; Motivo }
    Rol "1" --> "*" Usuario
    Rol "1" --> "*" Permiso
    Menu "1" --> "*" SubMenu
    SubMenu "1" --> "*" Permiso
    Tienda "1" --> "*" Usuario
    Categoria "1" --> "*" Producto
    Producto "1" --> "*" ProductoTienda
    Tienda "1" --> "*" ProductoTienda
    Proveedor "1" --> "*" Compra
    Compra "1" *-- "1..*" DetalleCompra
    Cliente "1" --> "*" Venta
    Usuario "1" --> "*" Venta
    Venta "1" *-- "1..*" DetalleVenta
    Producto "1" --> "*" DetalleVenta
    ProductoTienda "1" --> "*" MovimientoInventario
```

## 2.3 Secuencia: registrar venta
```mermaid
sequenceDiagram
    actor V as Vendedor
    participant UI as Venta/Crear (JS)
    participant F as Filtros (sesión, permiso, CSRF)
    participant C as VentaController
    participant S as VentaService
    participant DB as MiCholoContext / SQL Server
    V->>UI: agrega productos y pulsa Registrar
    UI->>F: POST /Venta/Guardar + token
    F->>C: autorizado
    C->>S: RegistrarAsync(solicitud, idUsuario, idTienda)
    S->>DB: BEGIN TRANSACTION
    S->>DB: lee precios y stock (precio nunca viene del navegador)
    S->>S: valida stock, boleta ≥ 700, calcula IGV
    S->>DB: inserta Venta + Detalles, descuenta stock, inserta kardex
    S->>DB: SaveChanges + COMMIT (RowVersion detecta concurrencia)
    S-->>C: Resultado (Id, alertas de stock mínimo)
    C-->>UI: JSON
    UI-->>V: abre el comprobante
```

## 2.4 Actividades: registrar venta
```mermaid
flowchart TD
    I([Inicio]) --> A[Elegir cliente y tipo de documento]
    A --> B[Agregar producto y cantidad]
    B --> C{¿Hay stock?}
    C -- No --> B
    C -- Sí --> D{¿Más productos?}
    D -- Sí --> B
    D -- No --> E[Registrar]
    E --> F{¿Boleta ≥ S/700 sin cliente?}
    F -- Sí --> G[Rechazar: pedir DNI] --> A
    F -- No --> H[Calcular subtotal e IGV]
    H --> J[Guardar venta, descontar stock, escribir kardex]
    J --> K{¿Stock ≤ mínimo?}
    K -- Sí --> L[Mostrar alerta]
    K -- No --> M[Mostrar comprobante]
    L --> M --> Z([Fin])
```

## 2.5 Estados: producto en una tienda
```mermaid
stateDiagram-v2
    [*] --> SinIniciar: producto creado
    SinIniciar --> Disponible: asignar a tienda con stock inicial
    Disponible --> Alerta: stock ≤ mínimo
    Alerta --> Disponible: compra / devolución
    Disponible --> Agotado: stock = 0
    Alerta --> Agotado: stock = 0
    Agotado --> Disponible: compra
    Disponible --> Inactivo: baja lógica
    Alerta --> Inactivo: baja lógica
    Agotado --> Inactivo: baja lógica
```

## 2.6 Componentes
```mermaid
flowchart LR
    subgraph Web[MiCholo.Web]
        CT[Controladores] --- VW[Vistas Razor] --- FL[Filtros de seguridad]
    end
    subgraph Neg[MiCholo.Negocio]
        SV[Servicios: Autenticación, Usuario, Catálogo, Inventario, Venta, Compra, Reporte] --- SG[Seguridad / Cálculos]
    end
    subgraph Dat[MiCholo.Datos]
        CX[MiCholoContext + Migrations]
    end
    ENT[MiCholo.Entidades]
    Web --> Neg --> Dat
    Web -.-> ENT
    Neg -.-> ENT
    Dat -.-> ENT
    PR[MiCholo.Pruebas] --> Neg
    CX --> DB[(SQL Server DBMICHOLO)]
```

## 2.7 Despliegue
```mermaid
flowchart LR
    N[PC de la tienda<br/>Navegador] -- HTTPS --> S
    subgraph S[Servidor Windows]
        K[Kestrel / IIS<br/>ASP.NET Core 8]
        D[(SQL Server Express<br/>DBMICHOLO)]
        K -- EF Core / TCP 1433 --> D
    end
    D -. BACKUP diario .-> R[(Disco externo / nube)]
```

## 2.8 Modelo entidad-relación
```mermaid
erDiagram
    ROL ||--o{ USUARIO : tiene
    ROL ||--o{ PERMISO : recibe
    SUBMENU ||--o{ PERMISO : asigna
    MENU ||--o{ SUBMENU : contiene
    TIENDA ||--o{ USUARIO : emplea
    CATEGORIA ||--o{ PRODUCTO : clasifica
    PRODUCTO ||--o{ PRODUCTO_TIENDA : "se asigna"
    TIENDA ||--o{ PRODUCTO_TIENDA : almacena
    PROVEEDOR ||--o{ COMPRA : abastece
    TIENDA ||--o{ COMPRA : recibe
    COMPRA ||--|{ DETALLE_COMPRA : incluye
    CLIENTE ||--o{ VENTA : compra
    USUARIO ||--o{ VENTA : registra
    TIENDA ||--o{ VENTA : en
    VENTA ||--|{ DETALLE_VENTA : incluye
    PRODUCTO ||--o{ DETALLE_VENTA : vendido
    PRODUCTO ||--o{ MOVIMIENTO_INVENTARIO : registra
    TIENDA ||--o{ MOVIMIENTO_INVENTARIO : registra
    USUARIO ||--o{ MOVIMIENTO_INVENTARIO : realiza
```
