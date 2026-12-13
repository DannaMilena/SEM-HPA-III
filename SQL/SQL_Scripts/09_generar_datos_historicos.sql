/* ==========================================================================
   MenuInteractivo - Generador de pedidos historicos ficticios
   Llena: dbo.Pedidos y dbo.DetallePedidos (todo en Estado 4 = Entregado)
   No toca: Carrito, Productos, Platillos, Bebidas ni el resto del catalogo.

   REPRODUCIBLE: no usa NEWID(); todo el "azar" sale de @Semilla. Con la misma
   semilla, los mismos parametros y el mismo dia de ejecucion se obtienen los
   mismos pedidos y productos (otro dia = mismo patron, fechas desplazadas).

   Ejecutar conectado a la base MenuInteractivo (Azure Data Studio, SSMS o
   el editor de consultas del portal). Es un solo lote, sin GO.
   ========================================================================== */
SET NOCOUNT ON;
SET XACT_ABORT ON;

/* ----------------------------- PARAMETROS -------------------------------- */
DECLARE @Dias         int = 90;   -- cuantos dias hacia atras (termina AYER) = 3 meses
DECLARE @PedidosBase  int = 40;   -- pedidos en un dia "normal" (fin de semana sube, lunes baja)
DECLARE @Semilla      int = 2026; -- misma semilla = mismos datos; cambiala para otra variante
/* -------------------------------------------------------------------------- */

DECLARE @Hoy date = CAST(SYSDATETIME() AS date);  -- misma referencia que usa sp_GenerarPedido
DECLARE @HN int;

BEGIN TRY
BEGIN TRAN;

/* Tabla de numeros auxiliar */
CREATE TABLE #Nums (n int NOT NULL PRIMARY KEY);
INSERT #Nums (n)
SELECT TOP (3000) ROW_NUMBER() OVER (ORDER BY (SELECT NULL))
FROM sys.all_objects a CROSS JOIN sys.all_objects b;

/* Distribucion de pedidos por hora (el peso = cuantas veces aparece la hora) */
CREATE TABLE #HoraPool (Idx int IDENTITY(1,1) PRIMARY KEY, Hora tinyint NOT NULL);
INSERT #HoraPool (Hora)
SELECT v.Hora
FROM (VALUES (7,4),(8,8),(9,6),(10,3),(11,6),(12,14),(13,14),(14,8),
             (15,3),(16,2),(17,3),(18,7),(19,12),(20,12),(21,8),(22,3)) v(Hora, Peso)
JOIN #Nums n ON n.n <= v.Peso;
SET @HN = @@ROWCOUNT;

/* Productos elegibles por franja (respeta Platillos.Disponibilidad; bebidas siempre) */
CREATE TABLE #Pool (Periodo nvarchar(10) NOT NULL, Idx int NOT NULL, ProductoID int NOT NULL, Cnt int NOT NULL,
                    PRIMARY KEY (Periodo, Idx));
INSERT #Pool (Periodo, Idx, ProductoID, Cnt)
SELECT x.Periodo,
       ROW_NUMBER() OVER (PARTITION BY x.Periodo ORDER BY x.ProductoID),
       x.ProductoID,
       COUNT(*)     OVER (PARTITION BY x.Periodo)
FROM (
    SELECT per.Periodo, pr.ProductoID
    FROM (VALUES (N'Desayuno'), (N'Almuerzo'), (N'Cena'), (N'Tarde')) per(Periodo)
    CROSS JOIN dbo.Productos pr
    LEFT JOIN dbo.Platillos pl
           ON pr.TipoProducto = N'Platillo' AND pl.PlatilloID = pr.ReferenciaID
    WHERE pr.TipoProducto = N'Bebida'
       OR pl.Disponibilidad IN (N'Siempre', per.Periodo)
) x;

/* Cuantos pedidos por dia: fin de semana mas alto, y el negocio "crece" con el tiempo */
CREATE TABLE #Dias (Dia date NOT NULL PRIMARY KEY, DiasAtras int NOT NULL, Cnt int NOT NULL);
INSERT #Dias (Dia, DiasAtras, Cnt)
SELECT DATEADD(day, -n.n, @Hoy), n.n,
       CAST(ROUND(
            @PedidosBase
          * CHOOSE(DATEDIFF(day, '19000101', DATEADD(day, -n.n, @Hoy)) % 7 + 1,
                   0.80, 0.85, 0.90, 1.00, 1.30, 1.50, 1.20)      -- lun..dom
          * (1.0 - 0.3 * (n.n - 1) / @Dias)                       -- dias viejos = menos ventas
          * (0.8 + 0.4 * ((CHECKSUM(@Semilla, n.n, 1) & 2147483647) % 1001) / 1000.0) -- ruido (con semilla)
       , 0) AS int)
FROM #Nums n
WHERE n.n <= @Dias;

/* Un renglon por pedido, con numeros aleatorios ya "congelados" */
CREATE TABLE #Ped (
    Num int IDENTITY(1,1) PRIMARY KEY,
    Dia date NOT NULL,
    R1 int, R2 int, R3 int, R4 int, R5 int,
    Hora tinyint NULL, Fecha datetime2(0) NULL, Equipo tinyint NULL,
    Metodo nvarchar(30) NULL, Periodo nvarchar(10) NULL, NLineas tinyint NULL
);
INSERT #Ped (Dia, R1, R2, R3, R4, R5)
SELECT d.Dia,
       (CHECKSUM(@Semilla, d.DiasAtras, n.n, 11) & 2147483647) % 3600,
       (CHECKSUM(@Semilla, d.DiasAtras, n.n, 12) & 2147483647) % 1000000,
       (CHECKSUM(@Semilla, d.DiasAtras, n.n, 13) & 2147483647) % 1000000,
       (CHECKSUM(@Semilla, d.DiasAtras, n.n, 14) & 2147483647) % 1000000,
       (CHECKSUM(@Semilla, d.DiasAtras, n.n, 15) & 2147483647) % 1000000
FROM #Dias d
JOIN #Nums n ON n.n <= d.Cnt
ORDER BY d.DiasAtras DESC, n.n;   -- del dia mas viejo al mas reciente: Num queda fijo

UPDATE p
SET Hora    = h.Hora,
    Fecha   = DATEADD(second, h.Hora * 3600 + p.R1, CAST(p.Dia AS datetime2(0))),
    Equipo  = p.R3 % 4 + 1,                                   -- equipos 1..4
    Metodo  = CASE WHEN p.R4 % 100 < 45 THEN N'Efectivo'
                   WHEN p.R4 % 100 < 85 THEN N'Tarjeta'
                   ELSE N'Transferencia' END,
    Periodo = CASE WHEN h.Hora BETWEEN 7  AND 10 THEN N'Desayuno'
                   WHEN h.Hora BETWEEN 11 AND 15 THEN N'Almuerzo'
                   WHEN h.Hora BETWEEN 18 AND 22 THEN N'Cena'
                   ELSE N'Tarde' END,
    NLineas = CASE WHEN p.R5 % 100 < 20 THEN 1
                   WHEN p.R5 % 100 < 55 THEN 2
                   WHEN p.R5 % 100 < 80 THEN 3
                   WHEN p.R5 % 100 < 93 THEN 4
                   ELSE 5 END
FROM #Ped p
JOIN #HoraPool h ON h.Idx = p.R2 % @HN + 1;

/* ----------------------------- PEDIDOS ----------------------------------- */
CREATE TABLE #Map (PedidoID int NOT NULL PRIMARY KEY, Num int NOT NULL);

INSERT dbo.Pedidos (DetallePedido, PrecioTotal, FechaPedido, NumeroEquipo, MetodoPago, Estado)
OUTPUT inserted.PedidoID, CAST(SUBSTRING(inserted.DetallePedido, 6, 12) AS int) INTO #Map (PedidoID, Num)
SELECT CONCAT(N'#GEN-', Num), 0, Fecha, Equipo, Metodo, 4
FROM #Ped
ORDER BY Fecha, Num;

/* ----------------------------- DETALLE ----------------------------------- */
CREATE TABLE #Lin (PedidoID int NOT NULL, Linea tinyint NOT NULL, Periodo nvarchar(10) NOT NULL,
                   R1 int NOT NULL, R2 int NOT NULL);
INSERT #Lin (PedidoID, Linea, Periodo, R1, R2)
SELECT m.PedidoID, n.n, p.Periodo,
       (CHECKSUM(@Semilla, p.Num, n.n, 21) & 2147483647) % 1000000,
       (CHECKSUM(@Semilla, p.Num, n.n, 22) & 2147483647) % 100
FROM #Map m
JOIN #Ped p  ON p.Num = m.Num
JOIN #Nums n ON n.n <= p.NLineas;

CREATE TABLE #Det (PedidoID int NOT NULL, Linea tinyint NOT NULL, ProductoID int NOT NULL, Unidades int NOT NULL);
INSERT #Det (PedidoID, Linea, ProductoID, Unidades)
SELECT l.PedidoID, l.Linea, pl.ProductoID,
       CASE WHEN l.R2 < 60 THEN 1 WHEN l.R2 < 90 THEN 2 ELSE 3 END
FROM #Lin l
JOIN #Pool pl ON pl.Periodo = l.Periodo AND pl.Idx = l.R1 % pl.Cnt + 1;

/* Sin productos repetidos dentro del mismo pedido */
;WITH d AS (
    SELECT ROW_NUMBER() OVER (PARTITION BY PedidoID, ProductoID ORDER BY Linea) AS rn FROM #Det
)
DELETE FROM d WHERE rn > 1;

INSERT dbo.DetallePedidos (PedidoID, TipoProducto, ProductoID, NombreProducto, Unidades, PrecioUnitario)
SELECT d.PedidoID, pr.TipoProducto, pr.ProductoID, pr.Nombre, d.Unidades, pr.Precio
FROM #Det d
JOIN dbo.Productos pr ON pr.ProductoID = d.ProductoID
ORDER BY d.PedidoID, d.Linea;

/* ------------- Total y texto de factura (mismo formato que sp_GenerarPedido) ------------- */
DECLARE @NL    nvarchar(2)  = NCHAR(13) + NCHAR(10);
DECLARE @Linea nvarchar(50) = REPLICATE(N'-', 50);

UPDATE p
SET PrecioTotal   = t.Total,
    DetallePedido = CONCAT(
        N'FACTURA - PEDIDO No. ', p.PedidoID, @NL,
        N'Equipo/Mesa: ', p.NumeroEquipo, @NL,
        N'Metodo de pago: ', p.MetodoPago, @NL,
        N'Fecha: ', CONVERT(nvarchar(19), p.FechaPedido, 120), @NL,
        @Linea, @NL, t.Lineas, @NL, @Linea, @NL,
        N'TOTAL A PAGAR: $', CAST(t.Total AS nvarchar(20)))
FROM dbo.Pedidos p
JOIN (
    SELECT dp.PedidoID,
           SUM(dp.Subtotal) AS Total,
           STRING_AGG(CAST(CONCAT(dp.Unidades, N' x ', dp.NombreProducto, N' (', dp.TipoProducto, N')',
                                  N'  $', CAST(dp.PrecioUnitario AS nvarchar(20)),
                                  N' c/u = $', CAST(dp.Subtotal AS nvarchar(20))) AS nvarchar(max)),
                      @NL) WITHIN GROUP (ORDER BY dp.DetallePedidoID) AS Lineas
    FROM dbo.DetallePedidos dp
    WHERE dp.PedidoID IN (SELECT PedidoID FROM #Map)
    GROUP BY dp.PedidoID
) t ON t.PedidoID = p.PedidoID;

/* ----------------------------- RESUMEN ----------------------------------- */
SELECT COUNT(*)                AS PedidosCreados,
       MIN(PedidoID)           AS PrimerPedidoID,
       MAX(PedidoID)           AS UltimoPedidoID,
       MIN(FechaPedido)        AS DesdeFecha,
       MAX(FechaPedido)        AS HastaFecha,
       SUM(PrecioTotal)        AS IngresosTotales,
       AVG(PrecioTotal)        AS TicketPromedio
FROM dbo.Pedidos
WHERE PedidoID IN (SELECT PedidoID FROM #Map);

SELECT COUNT(*) AS LineasDeDetalleCreadas
FROM dbo.DetallePedidos
WHERE PedidoID IN (SELECT PedidoID FROM #Map);

COMMIT;
END TRY
BEGIN CATCH
    IF XACT_STATE() <> 0 ROLLBACK;
    THROW;
END CATCH;

/* ==========================================================================
   PARA DESHACER (borra solo lo generado; usa PrimerPedidoID y UltimoPedidoID
   del resumen). Ejecutar aparte, y solo si en ese rango no hay pedidos reales:

   DELETE FROM dbo.DetallePedidos WHERE PedidoID BETWEEN <primero> AND <ultimo>;
   DELETE FROM dbo.Pedidos        WHERE PedidoID BETWEEN <primero> AND <ultimo>;
   ========================================================================== */
