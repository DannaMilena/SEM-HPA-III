USE MenuInteractivo;
GO
SELECT TipoProducto, COUNT(*) AS Cantidad FROM dbo.vw_Menu GROUP BY TipoProducto;
SELECT TOP 10 ProductoID, Nombre, Disponibilidad, Categoria, Ingredientes, Calorias, Precio, Dietas, DATALENGTH(Imagen) AS BytesImagen FROM dbo.vw_Menu ORDER BY ProductoID;
SELECT Nombre FROM dbo.Ingredientes ORDER BY Nombre;
SELECT Nombre FROM dbo.Dietas ORDER BY Nombre;
SELECT PedidoID, NumeroEquipo, FechaPedido, PrecioTotal, MetodoPago, Estado FROM dbo.Pedidos ORDER BY PedidoID DESC;
SELECT name FROM sys.procedures WHERE name IN ('sp_AgregarAlCarrito','sp_ActualizarUnidadesCarrito','sp_GenerarPedido','usp_ActualizarEstadoPedido');
GO
