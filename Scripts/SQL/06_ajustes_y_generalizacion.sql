/* =====================================================================
   06 ajustes y generalizacion.sql
   Generaliza y ajusta la base de datos MenuInteractivo a partir
   de la estructura creada con los scripts anteriores.

   CAMBIOS:
   1) Tabla general Productos con ProductoID unico para platillos/bebidas.
   2) Platillos y Bebidas quedan relacionados con Productos.
   3) Relaciones generales ProductoIngrediente y ProductoDieta.
   4) Migra y elimina las relaciones antiguas Platillo/Bebida-Ingrediente/Dieta.
   5) Carrito independiente por NumeroEquipo (1 a 4).
   6) Pedidos con NumeroEquipo, MetodoPago y Estado.
   7) DetallePedidos conserva una fotografia historica del pedido.
   8) Procedimientos y vistas actualizados para trabajar con ProductoID.

   USO:
   - Si la BD YA existe: ejecutar este archivo despues de los scripts 01-04.
   - Si es una instalacion nueva: ejecutar 01, 02, 03, 04 y luego este archivo.
   - No volver a ejecutar 01_esquema_y_datos.sql despues de este ajuste:
     ese script elimina y recrea tablas.
   - Este archivo puede ejecutarse nuevamente: las tablas antiguas se migran
     solo si existen y se eliminan al final.
   - Los carritos anteriores se asignan al equipo 1 por defecto.
   - Los pedidos anteriores conservan NumeroEquipo/MetodoPago en NULL,
     porque esos datos no pueden reconstruirse retrospectivamente.
   ===================================================================== */
USE [MenuInteractivo];
GO
SET NOCOUNT ON;
GO

/* ---------------------------------------------------------------------
   1. CATALOGO GENERAL DE PRODUCTOS
   ReferenciaID conserva el ID que ya tenia el producto en Platillos o
   Bebidas. ProductoID es el nuevo identificador global.
   --------------------------------------------------------------------- */
IF OBJECT_ID('dbo.Productos', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Productos
    (
        ProductoID INT IDENTITY(1,1) NOT NULL
            CONSTRAINT PK_Productos PRIMARY KEY,
        TipoProducto NVARCHAR(10) NOT NULL,
        ReferenciaID INT NOT NULL,
        Nombre NVARCHAR(100) NOT NULL,
        Precio DECIMAL(8,2) NOT NULL,
        CONSTRAINT CK_Productos_Tipo CHECK (TipoProducto IN (N'Platillo', N'Bebida')),
        CONSTRAINT CK_Productos_Precio CHECK (Precio >= 0),
        CONSTRAINT UQ_Productos_Tipo_Referencia UNIQUE (TipoProducto, ReferenciaID)
    );
END;
GO

/* Agregar a Productos cualquier platillo/bebida que todavía no exista. */
INSERT dbo.Productos (TipoProducto, ReferenciaID, Nombre, Precio)
SELECT N'Platillo', p.PlatilloID, p.Nombre, p.Precio
FROM dbo.Platillos AS p
WHERE NOT EXISTS
(
    SELECT 1 FROM dbo.Productos AS pr
    WHERE pr.TipoProducto = N'Platillo' AND pr.ReferenciaID = p.PlatilloID
);

INSERT dbo.Productos (TipoProducto, ReferenciaID, Nombre, Precio)
SELECT N'Bebida', b.BebidaID, b.Nombre, b.Precio
FROM dbo.Bebidas AS b
WHERE NOT EXISTS
(
    SELECT 1 FROM dbo.Productos AS pr
    WHERE pr.TipoProducto = N'Bebida' AND pr.ReferenciaID = b.BebidaID
);
GO

/* Agregar ProductoID a las tablas especializadas y enlazarlas. */
IF COL_LENGTH('dbo.Platillos', 'ProductoID') IS NULL
    ALTER TABLE dbo.Platillos ADD ProductoID INT NULL;
IF COL_LENGTH('dbo.Bebidas', 'ProductoID') IS NULL
    ALTER TABLE dbo.Bebidas ADD ProductoID INT NULL;
GO

UPDATE p
SET ProductoID = pr.ProductoID
FROM dbo.Platillos AS p
JOIN dbo.Productos AS pr
  ON pr.TipoProducto = N'Platillo' AND pr.ReferenciaID = p.PlatilloID
WHERE p.ProductoID IS NULL OR p.ProductoID <> pr.ProductoID;

UPDATE b
SET ProductoID = pr.ProductoID
FROM dbo.Bebidas AS b
JOIN dbo.Productos AS pr
  ON pr.TipoProducto = N'Bebida' AND pr.ReferenciaID = b.BebidaID
WHERE b.ProductoID IS NULL OR b.ProductoID <> pr.ProductoID;
GO

IF EXISTS (SELECT 1 FROM dbo.Platillos WHERE ProductoID IS NULL)
    THROW 50100, N'No se pudo relacionar uno o mas platillos con Productos.', 1;
IF EXISTS (SELECT 1 FROM dbo.Bebidas WHERE ProductoID IS NULL)
    THROW 50101, N'No se pudo relacionar una o mas bebidas con Productos.', 1;
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID('dbo.Platillos') AND name = 'UX_Platillos_ProductoID')
    CREATE UNIQUE INDEX UX_Platillos_ProductoID ON dbo.Platillos(ProductoID);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID('dbo.Bebidas') AND name = 'UX_Bebidas_ProductoID')
    CREATE UNIQUE INDEX UX_Bebidas_ProductoID ON dbo.Bebidas(ProductoID);
GO

IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = 'FK_Platillos_Productos')
    ALTER TABLE dbo.Platillos ADD CONSTRAINT FK_Platillos_Productos
        FOREIGN KEY (ProductoID) REFERENCES dbo.Productos(ProductoID);
IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = 'FK_Bebidas_Productos')
    ALTER TABLE dbo.Bebidas ADD CONSTRAINT FK_Bebidas_Productos
        FOREIGN KEY (ProductoID) REFERENCES dbo.Productos(ProductoID);
GO

/* Mantener Nombre y Precio sincronizados en el catalogo general. */
UPDATE pr
SET pr.Nombre = p.Nombre, pr.Precio = p.Precio
FROM dbo.Productos pr
JOIN dbo.Platillos p ON p.ProductoID = pr.ProductoID;
UPDATE pr
SET pr.Nombre = b.Nombre, pr.Precio = b.Precio
FROM dbo.Productos pr
JOIN dbo.Bebidas b ON b.ProductoID = pr.ProductoID;
GO

/* ---------------------------------------------------------------------
   2. RELACIONES GENERALES PRODUCTO-INGREDIENTE Y PRODUCTO-DIETA
   Se conservan las tablas antiguas como respaldo; se copian sus relaciones.
   --------------------------------------------------------------------- */
IF OBJECT_ID('dbo.ProductoIngrediente', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.ProductoIngrediente
    (
        ProductoID INT NOT NULL,
        IngredienteID INT NOT NULL,
        CONSTRAINT PK_ProductoIngrediente PRIMARY KEY (ProductoID, IngredienteID),
        CONSTRAINT FK_ProductoIngrediente_Producto FOREIGN KEY (ProductoID)
            REFERENCES dbo.Productos(ProductoID),
        CONSTRAINT FK_ProductoIngrediente_Ingrediente FOREIGN KEY (IngredienteID)
            REFERENCES dbo.Ingredientes(IngredienteID)
    );
END;

IF OBJECT_ID('dbo.ProductoDieta', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.ProductoDieta
    (
        ProductoID INT NOT NULL,
        DietaID INT NOT NULL,
        CONSTRAINT PK_ProductoDieta PRIMARY KEY (ProductoID, DietaID),
        CONSTRAINT FK_ProductoDieta_Producto FOREIGN KEY (ProductoID)
            REFERENCES dbo.Productos(ProductoID),
        CONSTRAINT FK_ProductoDieta_Dieta FOREIGN KEY (DietaID)
            REFERENCES dbo.Dietas(DietaID)
    );
END;
GO

/* Migrar relaciones antiguas solo cuando las tablas de origen existan.
   Se usa SQL dinamico para permitir volver a ejecutar este archivo despues
   de que las tablas antiguas hayan sido eliminadas. */
IF OBJECT_ID('dbo.PlatilloIngrediente', 'U') IS NOT NULL
BEGIN
    EXEC sys.sp_executesql N'
        INSERT dbo.ProductoIngrediente (ProductoID, IngredienteID)
        SELECT p.ProductoID, pi.IngredienteID
        FROM dbo.PlatilloIngrediente pi
        JOIN dbo.Platillos p ON p.PlatilloID = pi.PlatilloID
        WHERE NOT EXISTS
        (
            SELECT 1 FROM dbo.ProductoIngrediente x
            WHERE x.ProductoID = p.ProductoID
              AND x.IngredienteID = pi.IngredienteID
        );';
END;

IF OBJECT_ID('dbo.BebidaIngrediente', 'U') IS NOT NULL
BEGIN
    EXEC sys.sp_executesql N'
        INSERT dbo.ProductoIngrediente (ProductoID, IngredienteID)
        SELECT b.ProductoID, bi.IngredienteID
        FROM dbo.BebidaIngrediente bi
        JOIN dbo.Bebidas b ON b.BebidaID = bi.BebidaID
        WHERE NOT EXISTS
        (
            SELECT 1 FROM dbo.ProductoIngrediente x
            WHERE x.ProductoID = b.ProductoID
              AND x.IngredienteID = bi.IngredienteID
        );';
END;

IF OBJECT_ID('dbo.PlatilloDieta', 'U') IS NOT NULL
BEGIN
    EXEC sys.sp_executesql N'
        INSERT dbo.ProductoDieta (ProductoID, DietaID)
        SELECT p.ProductoID, pd.DietaID
        FROM dbo.PlatilloDieta pd
        JOIN dbo.Platillos p ON p.PlatilloID = pd.PlatilloID
        WHERE NOT EXISTS
        (
            SELECT 1 FROM dbo.ProductoDieta x
            WHERE x.ProductoID = p.ProductoID
              AND x.DietaID = pd.DietaID
        );';
END;

IF OBJECT_ID('dbo.BebidaDieta', 'U') IS NOT NULL
BEGIN
    EXEC sys.sp_executesql N'
        INSERT dbo.ProductoDieta (ProductoID, DietaID)
        SELECT b.ProductoID, bd.DietaID
        FROM dbo.BebidaDieta bd
        JOIN dbo.Bebidas b ON b.BebidaID = bd.BebidaID
        WHERE NOT EXISTS
        (
            SELECT 1 FROM dbo.ProductoDieta x
            WHERE x.ProductoID = b.ProductoID
              AND x.DietaID = bd.DietaID
        );';
END;
GO

/* ---------------------------------------------------------------------
   3. PEDIDOS: equipo, metodo de pago y estado
   Estado: 1 Pendiente, 2 En preparacion, 3 Listo, 4 Entregado.
   --------------------------------------------------------------------- */
IF COL_LENGTH('dbo.Pedidos', 'NumeroEquipo') IS NULL
    ALTER TABLE dbo.Pedidos ADD NumeroEquipo TINYINT NULL;
IF COL_LENGTH('dbo.Pedidos', 'MetodoPago') IS NULL
    ALTER TABLE dbo.Pedidos ADD MetodoPago NVARCHAR(30) NULL;
IF COL_LENGTH('dbo.Pedidos', 'Estado') IS NULL
    ALTER TABLE dbo.Pedidos ADD Estado TINYINT NOT NULL
        CONSTRAINT DF_Pedidos_Estado DEFAULT (1) WITH VALUES;
GO

IF NOT EXISTS (SELECT 1 FROM sys.check_constraints WHERE name = 'CK_Pedidos_NumeroEquipo')
    ALTER TABLE dbo.Pedidos ADD CONSTRAINT CK_Pedidos_NumeroEquipo
        CHECK (NumeroEquipo IS NULL OR NumeroEquipo BETWEEN 1 AND 4);
IF NOT EXISTS (SELECT 1 FROM sys.check_constraints WHERE name = 'CK_Pedidos_Estado')
    ALTER TABLE dbo.Pedidos ADD CONSTRAINT CK_Pedidos_Estado CHECK (Estado BETWEEN 1 AND 4);
GO

/* ---------------------------------------------------------------------
   4. CARRITO: equipo y ProductoID global
   Los registros antiguos se asignan al equipo 1. Antes de cambiar el ID,
   se convierte desde el ID local de Platillos/Bebidas al ProductoID global.
   --------------------------------------------------------------------- */
IF COL_LENGTH('dbo.Carrito', 'NumeroEquipo') IS NULL
    ALTER TABLE dbo.Carrito ADD NumeroEquipo TINYINT NOT NULL
        CONSTRAINT DF_Carrito_NumeroEquipo DEFAULT (1) WITH VALUES;
GO

UPDATE c
SET c.ProductoID = pr.ProductoID
FROM dbo.Carrito c
JOIN dbo.Productos pr
  ON pr.TipoProducto = c.TipoProducto
 AND pr.ReferenciaID = c.ProductoID
WHERE c.ProductoID <> pr.ProductoID;
GO

IF NOT EXISTS (SELECT 1 FROM sys.check_constraints WHERE name = 'CK_Carrito_NumeroEquipo')
    ALTER TABLE dbo.Carrito ADD CONSTRAINT CK_Carrito_NumeroEquipo
        CHECK (NumeroEquipo BETWEEN 1 AND 4);
GO

IF EXISTS (SELECT 1 FROM sys.key_constraints WHERE name = 'UQ_Carrito_Producto')
    ALTER TABLE dbo.Carrito DROP CONSTRAINT UQ_Carrito_Producto;
IF EXISTS (SELECT 1 FROM sys.key_constraints WHERE name = 'UQ_Carrito_EquipoProducto')
    ALTER TABLE dbo.Carrito DROP CONSTRAINT UQ_Carrito_EquipoProducto;
IF NOT EXISTS (SELECT 1 FROM sys.key_constraints WHERE name = 'UQ_Carrito_EquipoProducto')
    ALTER TABLE dbo.Carrito ADD CONSTRAINT UQ_Carrito_EquipoProducto
        UNIQUE (NumeroEquipo, ProductoID);
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID('dbo.Carrito') AND name = 'IX_Carrito_NumeroEquipo')
    CREATE INDEX IX_Carrito_NumeroEquipo ON dbo.Carrito(NumeroEquipo);
GO

/* ---------------------------------------------------------------------
   5. DETALLEPEDIDOS: cada pedido guarda sus lineas y precios historicos.
   --------------------------------------------------------------------- */
IF OBJECT_ID('dbo.DetallePedidos', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.DetallePedidos
    (
        DetallePedidoID INT IDENTITY(1,1) NOT NULL
            CONSTRAINT PK_DetallePedidos PRIMARY KEY,
        PedidoID INT NOT NULL,
        TipoProducto NVARCHAR(10) NOT NULL,
        ProductoID INT NOT NULL,
        NombreProducto NVARCHAR(100) NOT NULL,
        Unidades INT NOT NULL,
        PrecioUnitario DECIMAL(8,2) NOT NULL,
        Subtotal AS (CONVERT(DECIMAL(10,2), Unidades * PrecioUnitario)) PERSISTED,
        CONSTRAINT FK_DetallePedidos_Pedidos FOREIGN KEY (PedidoID)
            REFERENCES dbo.Pedidos(PedidoID) ON DELETE CASCADE,
        CONSTRAINT CK_DetallePedidos_Tipo CHECK (TipoProducto IN (N'Platillo', N'Bebida')),
        CONSTRAINT CK_DetallePedidos_Unidades CHECK (Unidades > 0),
        CONSTRAINT CK_DetallePedidos_Precio CHECK (PrecioUnitario >= 0)
    );
END;
GO

/* Si DetallePedidos ya existia por la adaptacion anterior, convertir sus
   IDs locales a ProductoID global. Las columnas de nombre/precio no cambian. */
IF OBJECT_ID('dbo.DetallePedidos', 'U') IS NOT NULL
BEGIN
    UPDATE dp
    SET dp.ProductoID = pr.ProductoID
    FROM dbo.DetallePedidos dp
    JOIN dbo.Productos pr
      ON pr.TipoProducto = dp.TipoProducto
     AND pr.ReferenciaID = dp.ProductoID
    WHERE dp.ProductoID <> pr.ProductoID;
END;
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID('dbo.DetallePedidos') AND name = 'IX_DetallePedidos_PedidoID')
    CREATE INDEX IX_DetallePedidos_PedidoID ON dbo.DetallePedidos(PedidoID);
GO

/* Restricciones de tipo para que TipoProducto corresponda al ProductoID. */
IF NOT EXISTS (SELECT 1 FROM sys.key_constraints WHERE name = 'UQ_Productos_Producto_Tipo')
    ALTER TABLE dbo.Productos ADD CONSTRAINT UQ_Productos_Producto_Tipo UNIQUE (ProductoID, TipoProducto);
GO

IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = 'FK_Carrito_Productos')
    ALTER TABLE dbo.Carrito ADD CONSTRAINT FK_Carrito_Productos
        FOREIGN KEY (ProductoID, TipoProducto) REFERENCES dbo.Productos(ProductoID, TipoProducto);
IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = 'FK_DetallePedidos_Productos')
    ALTER TABLE dbo.DetallePedidos ADD CONSTRAINT FK_DetallePedidos_Productos
        FOREIGN KEY (ProductoID, TipoProducto) REFERENCES dbo.Productos(ProductoID, TipoProducto);
GO

/* ---------------------------------------------------------------------
   6. VISTAS
   --------------------------------------------------------------------- */
CREATE OR ALTER VIEW dbo.vw_Menu
AS
SELECT pr.TipoProducto, pr.ProductoID, pr.Nombre,
       p.Disponibilidad, p.Tipo AS Categoria, p.Ingredientes,
       p.Calorias, pr.Precio, p.Imagen,
       (SELECT STRING_AGG(d.Nombre, N', ')
        FROM dbo.ProductoDieta pd
        JOIN dbo.Dietas d ON d.DietaID = pd.DietaID
        WHERE pd.ProductoID = pr.ProductoID) AS Dietas
FROM dbo.Productos pr
JOIN dbo.Platillos p ON p.ProductoID = pr.ProductoID
WHERE pr.TipoProducto = N'Platillo'
UNION ALL
SELECT pr.TipoProducto, pr.ProductoID, pr.Nombre,
       N'Siempre' AS Disponibilidad, b.Tipo AS Categoria, b.Ingredientes,
       b.Calorias, pr.Precio, b.Imagen,
       (SELECT STRING_AGG(d.Nombre, N', ')
        FROM dbo.ProductoDieta pd
        JOIN dbo.Dietas d ON d.DietaID = pd.DietaID
        WHERE pd.ProductoID = pr.ProductoID) AS Dietas
FROM dbo.Productos pr
JOIN dbo.Bebidas b ON b.ProductoID = pr.ProductoID
WHERE pr.TipoProducto = N'Bebida';
GO

CREATE OR ALTER VIEW dbo.vw_Carrito
AS
SELECT ItemCarritoID, NumeroEquipo, TipoProducto, ProductoID,
       NombreProducto, Unidades, PrecioUnitario, Subtotal
FROM dbo.Carrito;
GO

CREATE OR ALTER VIEW dbo.vw_PedidosActivos
AS
SELECT PedidoID, NumeroEquipo, FechaPedido, PrecioTotal,
       MetodoPago, Estado, DetallePedido
FROM dbo.Pedidos
WHERE Estado IN (1, 2, 3);
GO

/* ---------------------------------------------------------------------
   7. PROCEDIMIENTOS DEL CARRITO
   --------------------------------------------------------------------- */
CREATE OR ALTER PROCEDURE dbo.sp_AgregarAlCarrito
    @NumeroEquipo TINYINT,
    @ProductoID INT,
    @Unidades INT = 1
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    IF @NumeroEquipo IS NULL OR @NumeroEquipo NOT BETWEEN 1 AND 4
        THROW 50110, N'Numero de equipo invalido. Use un valor del 1 al 4.', 1;
    IF @Unidades IS NULL OR @Unidades <= 0
        THROW 50111, N'Las unidades deben ser mayores que cero.', 1;

    DECLARE @TipoProducto NVARCHAR(10), @Nombre NVARCHAR(100), @Precio DECIMAL(8,2);
    SELECT @TipoProducto = TipoProducto, @Nombre = Nombre, @Precio = Precio
    FROM dbo.Productos WHERE ProductoID = @ProductoID;

    IF @TipoProducto IS NULL
        THROW 50112, N'El ProductoID indicado no existe.', 1;

    BEGIN TRY
        BEGIN TRAN;
        UPDATE dbo.Carrito WITH (UPDLOCK, HOLDLOCK)
        SET Unidades = Unidades + @Unidades,
            NombreProducto = @Nombre,
            PrecioUnitario = @Precio
        WHERE NumeroEquipo = @NumeroEquipo AND ProductoID = @ProductoID;

        IF @@ROWCOUNT = 0
            INSERT dbo.Carrito
                (NumeroEquipo, TipoProducto, ProductoID, NombreProducto, Unidades, PrecioUnitario)
            VALUES
                (@NumeroEquipo, @TipoProducto, @ProductoID, @Nombre, @Unidades, @Precio);
        COMMIT;
    END TRY
    BEGIN CATCH
        IF XACT_STATE() <> 0 ROLLBACK;
        THROW;
    END CATCH;
END;
GO

CREATE OR ALTER PROCEDURE dbo.sp_VerCarrito
    @NumeroEquipo TINYINT
AS
BEGIN
    SET NOCOUNT ON;
    IF @NumeroEquipo IS NULL OR @NumeroEquipo NOT BETWEEN 1 AND 4
        THROW 50110, N'Numero de equipo invalido. Use un valor del 1 al 4.', 1;

    SELECT ItemCarritoID, NumeroEquipo, TipoProducto, ProductoID,
           NombreProducto, Unidades, PrecioUnitario, Subtotal
    FROM dbo.Carrito
    WHERE NumeroEquipo = @NumeroEquipo
    ORDER BY ItemCarritoID;

    SELECT ISNULL(SUM(Subtotal), 0) AS TotalCarrito
    FROM dbo.Carrito WHERE NumeroEquipo = @NumeroEquipo;
END;
GO

CREATE OR ALTER PROCEDURE dbo.sp_ActualizarUnidadesCarrito
    @NumeroEquipo TINYINT,
    @ItemCarritoID INT,
    @Unidades INT
AS
BEGIN
    SET NOCOUNT ON;
    IF @NumeroEquipo IS NULL OR @NumeroEquipo NOT BETWEEN 1 AND 4
        THROW 50110, N'Numero de equipo invalido. Use un valor del 1 al 4.', 1;

    IF NOT EXISTS (SELECT 1 FROM dbo.Carrito
                   WHERE ItemCarritoID = @ItemCarritoID AND NumeroEquipo = @NumeroEquipo)
        THROW 50113, N'El item no existe en el carrito de este equipo.', 1;

    IF @Unidades IS NULL OR @Unidades <= 0
        DELETE dbo.Carrito WHERE ItemCarritoID = @ItemCarritoID AND NumeroEquipo = @NumeroEquipo;
    ELSE
        UPDATE dbo.Carrito SET Unidades = @Unidades
        WHERE ItemCarritoID = @ItemCarritoID AND NumeroEquipo = @NumeroEquipo;
END;
GO

CREATE OR ALTER PROCEDURE dbo.sp_QuitarDelCarrito
    @NumeroEquipo TINYINT,
    @ItemCarritoID INT
AS
BEGIN
    SET NOCOUNT ON;
    IF @NumeroEquipo IS NULL OR @NumeroEquipo NOT BETWEEN 1 AND 4
        THROW 50110, N'Numero de equipo invalido. Use un valor del 1 al 4.', 1;

    DELETE dbo.Carrito WHERE ItemCarritoID = @ItemCarritoID AND NumeroEquipo = @NumeroEquipo;
    IF @@ROWCOUNT = 0
        THROW 50113, N'El item no existe en el carrito de este equipo.', 1;
END;
GO

CREATE OR ALTER PROCEDURE dbo.sp_VaciarCarrito
    @NumeroEquipo TINYINT
AS
BEGIN
    SET NOCOUNT ON;
    IF @NumeroEquipo IS NULL OR @NumeroEquipo NOT BETWEEN 1 AND 4
        THROW 50110, N'Numero de equipo invalido. Use un valor del 1 al 4.', 1;

    DELETE dbo.Carrito WHERE NumeroEquipo = @NumeroEquipo;
END;
GO

/* ---------------------------------------------------------------------
   8. GENERAR PEDIDO INDEPENDIENTE POR EQUIPO
   Cada confirmacion crea un pedido y vacia unicamente ese carrito.
   --------------------------------------------------------------------- */
CREATE OR ALTER PROCEDURE dbo.sp_GenerarPedido
    @NumeroEquipo TINYINT,
    @MetodoPago NVARCHAR(30),
    @PedidoID INT = NULL OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    IF @NumeroEquipo IS NULL OR @NumeroEquipo NOT BETWEEN 1 AND 4
        THROW 50110, N'Numero de equipo invalido. Use un valor del 1 al 4.', 1;
    IF @MetodoPago IS NULL OR LEN(LTRIM(RTRIM(@MetodoPago))) = 0
        THROW 50114, N'Debe indicar un metodo de pago.', 1;

    DECLARE @NL NVARCHAR(2) = NCHAR(13) + NCHAR(10);
    DECLARE @Linea NVARCHAR(50) = REPLICATE(N'-', 50);
    DECLARE @Fecha DATETIME2(0) = SYSDATETIME();
    DECLARE @Total DECIMAL(10,2), @Items INT, @Detalle NVARCHAR(MAX);

    BEGIN TRY
        BEGIN TRAN;

        SELECT @Total = ISNULL(SUM(Subtotal), 0), @Items = COUNT(*)
        FROM dbo.Carrito WITH (UPDLOCK, HOLDLOCK)
        WHERE NumeroEquipo = @NumeroEquipo;

        IF @Items = 0
            THROW 50115, N'El carrito de este equipo esta vacio.', 1;

        INSERT dbo.Pedidos
            (DetallePedido, PrecioTotal, FechaPedido, NumeroEquipo, MetodoPago, Estado)
        VALUES
            (N'', @Total, @Fecha, @NumeroEquipo, LTRIM(RTRIM(@MetodoPago)), 1);

        SET @PedidoID = CONVERT(INT, SCOPE_IDENTITY());

        INSERT dbo.DetallePedidos
            (PedidoID, TipoProducto, ProductoID, NombreProducto, Unidades, PrecioUnitario)
        SELECT @PedidoID, TipoProducto, ProductoID, NombreProducto, Unidades, PrecioUnitario
        FROM dbo.Carrito
        WHERE NumeroEquipo = @NumeroEquipo;

        SELECT @Detalle = STRING_AGG(
            CAST(CONCAT(Unidades, N' x ', NombreProducto, N' (', TipoProducto, N')',
                        N'  $', CAST(PrecioUnitario AS NVARCHAR(20)),
                        N' c/u = $', CAST(Subtotal AS NVARCHAR(20))) AS NVARCHAR(MAX)),
            @NL) WITHIN GROUP (ORDER BY ItemCarritoID)
        FROM dbo.Carrito
        WHERE NumeroEquipo = @NumeroEquipo;

        SET @Detalle = CONCAT(
            N'FACTURA - PEDIDO No. ', @PedidoID, @NL,
            N'Equipo/Mesa: ', @NumeroEquipo, @NL,
            N'Metodo de pago: ', LTRIM(RTRIM(@MetodoPago)), @NL,
            N'Fecha: ', CONVERT(NVARCHAR(19), @Fecha, 120), @NL,
            @Linea, @NL, @Detalle, @NL, @Linea, @NL,
            N'TOTAL A PAGAR: $', CAST(@Total AS NVARCHAR(20)));

        UPDATE dbo.Pedidos SET DetallePedido = @Detalle WHERE PedidoID = @PedidoID;
        DELETE dbo.Carrito WHERE NumeroEquipo = @NumeroEquipo;

        COMMIT;
    END TRY
    BEGIN CATCH
        IF XACT_STATE() <> 0 ROLLBACK;
        THROW;
    END CATCH;

    SELECT PedidoID, NumeroEquipo, MetodoPago, Estado,
           DetallePedido, PrecioTotal, FechaPedido
    FROM dbo.Pedidos WHERE PedidoID = @PedidoID;

    SELECT DetallePedidoID, PedidoID, TipoProducto, ProductoID,
           NombreProducto, Unidades, PrecioUnitario, Subtotal
    FROM dbo.DetallePedidos WHERE PedidoID = @PedidoID
    ORDER BY DetallePedidoID;
END;
GO

CREATE OR ALTER PROCEDURE dbo.sp_ObtenerPedido
    @PedidoID INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT PedidoID, NumeroEquipo, MetodoPago, Estado,
           FechaPedido, PrecioTotal, DetallePedido
    FROM dbo.Pedidos WHERE PedidoID = @PedidoID;

    SELECT DetallePedidoID, PedidoID, TipoProducto, ProductoID,
           NombreProducto, Unidades, PrecioUnitario, Subtotal
    FROM dbo.DetallePedidos WHERE PedidoID = @PedidoID
    ORDER BY DetallePedidoID;
END;
GO

CREATE OR ALTER PROCEDURE dbo.usp_ActualizarEstadoPedido
    @PedidoID INT,
    @Estado TINYINT
AS
BEGIN
    SET NOCOUNT ON;
    IF @Estado IS NULL OR @Estado NOT BETWEEN 1 AND 4
        THROW 50116, N'Estado invalido. Use 1 Pendiente, 2 En preparacion, 3 Listo o 4 Entregado.', 1;

    UPDATE dbo.Pedidos SET Estado = @Estado WHERE PedidoID = @PedidoID;
    IF @@ROWCOUNT = 0
        THROW 50117, N'El pedido indicado no existe.', 1;

    SELECT PedidoID, NumeroEquipo, Estado, FechaPedido
    FROM dbo.Pedidos WHERE PedidoID = @PedidoID;
END;
GO

/* ---------------------------------------------------------------------
   9. ELIMINAR TABLAS ANTIGUAS
   Las relaciones ya fueron migradas y vw_Menu ya utiliza ProductoDieta.
   En los scripts del proyecto, 03_carrito_pedidos_y_vistas.sql contiene
   la vista antigua: no debe ejecutarse despues de este archivo.
   --------------------------------------------------------------------- */
DROP TABLE IF EXISTS dbo.PlatilloIngrediente;
DROP TABLE IF EXISTS dbo.BebidaIngrediente;
DROP TABLE IF EXISTS dbo.PlatilloDieta;
DROP TABLE IF EXISTS dbo.BebidaDieta;
GO

/* ---------------------------------------------------------------------
   10. COMPROBACIONES FINALES
   --------------------------------------------------------------------- */
SELECT N'Productos' AS Tabla, COUNT(*) AS Registros FROM dbo.Productos
UNION ALL SELECT N'ProductoIngrediente', COUNT(*) FROM dbo.ProductoIngrediente
UNION ALL SELECT N'ProductoDieta', COUNT(*) FROM dbo.ProductoDieta
UNION ALL SELECT N'Carrito', COUNT(*) FROM dbo.Carrito
UNION ALL SELECT N'Pedidos', COUNT(*) FROM dbo.Pedidos;
GO

/* EJEMPLOS (descomentar para probar; no se ejecutan automaticamente):
   EXEC dbo.sp_AgregarAlCarrito @NumeroEquipo=1, @ProductoID=1, @Unidades=2;
   EXEC dbo.sp_AgregarAlCarrito @NumeroEquipo=2, @ProductoID=1, @Unidades=1;
   EXEC dbo.sp_VerCarrito @NumeroEquipo=1;

   DECLARE @NuevoPedido INT;
   EXEC dbo.sp_GenerarPedido
       @NumeroEquipo=1,
       @MetodoPago=N'Efectivo',
       @PedidoID=@NuevoPedido OUTPUT;
   SELECT @NuevoPedido AS PedidoGenerado;

   EXEC dbo.sp_ActualizarEstadoPedido @PedidoID=1, @Estado=2;
   EXEC dbo.sp_ObtenerPedido @PedidoID=1;
*/
