-- Ejecutar en SSMS sobre la base existente. No borra datos. SQL Server 2016 SP1 o superior.
USE MenuInteractivo;
GO
CREATE OR ALTER PROCEDURE dbo.sp_MI_Carrito @e int
AS
BEGIN
    SET NOCOUNT ON;
    SELECT c.*, m.Imagen
                                FROM dbo.vw_Carrito c
                                LEFT JOIN dbo.vw_Menu m
                                ON m.ProductoID = c.ProductoID
                                WHERE c.NumeroEquipo = @e
                                ORDER BY c.ItemCarritoID;
END;
GO

CREATE OR ALTER PROCEDURE dbo.sp_MI_Ingredientes 
AS
BEGIN
    SET NOCOUNT ON;
    SELECT Nombre FROM dbo.Ingredientes ORDER BY Nombre;
END;
GO

CREATE OR ALTER PROCEDURE dbo.sp_MI_Dietas 
AS
BEGIN
    SET NOCOUNT ON;
    SELECT Nombre FROM dbo.Dietas ORDER BY Nombre;
END;
GO

CREATE OR ALTER PROCEDURE dbo.sp_MI_Contador @e int
AS
BEGIN
    SET NOCOUNT ON;
    SELECT ISNULL(SUM(Unidades),0) FROM dbo.Carrito WHERE NumeroEquipo=@e;
END;
GO

CREATE OR ALTER PROCEDURE dbo.sp_MI_Menu @h nvarchar(100), @c nvarchar(100), @d nvarchar(100), @ex xml
AS
BEGIN
    SET NOCOUNT ON;
    SELECT m.*
                    FROM dbo.vw_Menu m
                    WHERE
                    (
                        @h = ''
                        OR m.Disponibilidad IN (@h, N'Siempre')
                        OR m.TipoProducto = N'Bebida'
                    )
                    AND
                    (
                        @c = ''
                        OR (@c = N'Bebida' AND m.TipoProducto = N'Bebida')
                        OR
                        (
                            @c <> N'Bebida'
                            AND m.TipoProducto = N'Platillo'
                            AND m.Categoria = @c
                        )
                    )
                    AND
                    (
                        @d = ''
                        OR EXISTS
                        (
                            SELECT 1
                            FROM dbo.ProductoDieta pd
                            JOIN dbo.Dietas d
                            ON d.DietaID = pd.DietaID
                            WHERE pd.ProductoID = m.ProductoID
                            AND d.Nombre = @d
                        )
                    )
 AND NOT EXISTS (
    SELECT 1 FROM @ex.nodes('/ingredientes/i') AS x(n)
    WHERE EXISTS (SELECT 1 FROM dbo.ProductoIngrediente pi JOIN dbo.Ingredientes i ON i.IngredienteID=pi.IngredienteID WHERE pi.ProductoID=m.ProductoID AND i.Nombre=x.n.value('(text())[1]','nvarchar(4000)'))
    OR CHARINDEX(x.n.value('(text())[1]','nvarchar(4000)'),ISNULL(m.Ingredientes,''))>0
 ) ORDER BY m.TipoProducto DESC,m.Categoria,m.Nombre;
END;
GO

CREATE OR ALTER PROCEDURE dbo.sp_MI_Cocina 
AS
BEGIN
    SET NOCOUNT ON;
    SELECT PedidoID, NumeroEquipo, Estado,
                                           FechaPedido, PrecioTotal, MetodoPago
                                    FROM dbo.Pedidos
                                    WHERE Estado = 1
                                    ORDER BY FechaPedido, PedidoID;
END;
GO

CREATE OR ALTER PROCEDURE dbo.sp_MI_Mesero 
AS
BEGIN
    SET NOCOUNT ON;
    SELECT PedidoID, NumeroEquipo, Estado,
                                           FechaPedido, PrecioTotal, MetodoPago
                                    FROM dbo.Pedidos
                                    WHERE Estado IN (2, 3)
                                    ORDER BY FechaPedido, PedidoID;
END;
GO

CREATE OR ALTER PROCEDURE dbo.sp_MI_Detalle @id int
AS
BEGIN
    SET NOCOUNT ON;
    SELECT d.NombreProducto AS Producto, d.Unidades AS Cantidad, m.Ingredientes FROM dbo.DetallePedidos d LEFT JOIN dbo.vw_Menu m ON m.ProductoID=d.ProductoID WHERE d.PedidoID=@id;
END;
GO

CREATE OR ALTER PROCEDURE dbo.sp_MI_DetalleMesero @id int
AS
BEGIN
    SET NOCOUNT ON;
    SELECT DetallePedido AS Orden FROM dbo.Pedidos WHERE PedidoID=@id;
END;
GO

CREATE OR ALTER PROCEDURE dbo.sp_MI_Avanzar @id int, @actual int
AS
BEGIN
    SET NOCOUNT ON;
    IF @actual NOT BETWEEN 1 AND 3 THROW 50001, 'Estado invalido.', 1;
    UPDATE dbo.Pedidos SET Estado=@actual+1 WHERE PedidoID=@id AND Estado=@actual;
    IF @@ROWCOUNT<>1 THROW 50002, 'La orden ya cambio de estado. Actualice la lista.', 1;
END;
GO

CREATE OR ALTER PROCEDURE dbo.sp_MI_Ingresos 
AS
BEGIN
    SET NOCOUNT ON;
    SELECT
                        ISNULL(SUM(
                            CASE
                                WHEN FechaPedido >= CAST(GETDATE() AS date)
                                AND FechaPedido < DATEADD(day, 1, CAST(GETDATE() AS date))
                                THEN PrecioTotal
                                ELSE 0
                            END), 0) AS Hoy,

                        ISNULL(SUM(
                            CASE
                                WHEN FechaPedido >= DATEFROMPARTS(
                                    YEAR(GETDATE()), MONTH(GETDATE()), 1)
                                AND FechaPedido < DATEADD(month, 1,
                                    DATEFROMPARTS(YEAR(GETDATE()), MONTH(GETDATE()), 1))
                                THEN PrecioTotal
                                ELSE 0
                            END), 0) AS Mes,

                        COUNT(*) AS Pedidos

                    FROM dbo.Pedidos
                    WHERE Estado = 4;
END;
GO

CREATE OR ALTER PROCEDURE dbo.sp_MI_Platos 
AS
BEGIN
    SET NOCOUNT ON;
    SELECT TOP 10
                        NombreProducto,
                        SUM(Unidades) AS Cantidad

                    FROM dbo.DetallePedidos d

                    WHERE TipoProducto = N'Platillo'
                    AND EXISTS
                    (
                        SELECT 1
                        FROM dbo.Pedidos p
                        WHERE p.PedidoID = d.PedidoID
                        AND p.Estado = 4
                    )

                    GROUP BY NombreProducto
                    ORDER BY Cantidad DESC, NombreProducto;
END;
GO

CREATE OR ALTER PROCEDURE dbo.sp_MI_Dias 
AS
BEGIN
    SET NOCOUNT ON;
    SELECT
                        CAST(FechaPedido AS date) AS Dia,
                        SUM(PrecioTotal) AS Total

                    FROM dbo.Pedidos

                    WHERE Estado = 4
                    AND FechaPedido >= DATEADD(day, -6, CAST(GETDATE() AS date))
                    AND FechaPedido < DATEADD(day, 1, CAST(GETDATE() AS date))

                    GROUP BY CAST(FechaPedido AS date);
END;
GO

CREATE OR ALTER PROCEDURE dbo.sp_MI_Historial 
AS
BEGIN
    SET NOCOUNT ON;
    SELECT PedidoID, NumeroEquipo, FechaPedido,
                           MetodoPago, Estado, PrecioTotal

                    FROM dbo.Pedidos

                    ORDER BY FechaPedido DESC;
END;
GO
