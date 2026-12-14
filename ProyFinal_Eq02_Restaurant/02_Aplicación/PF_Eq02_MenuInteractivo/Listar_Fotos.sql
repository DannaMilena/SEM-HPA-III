USE MenuInteractivo;
SELECT ProductoID, Nombre, Precio, DATALENGTH(Imagen) AS BytesImagen FROM dbo.vw_Menu ORDER BY ProductoID;
