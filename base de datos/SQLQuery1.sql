IF DB_ID(N'SurDigitalDB') IS NULL
    CREATE DATABASE SurDigitalDB;
GO

USE SurDigitalDB;
GO

-- Crear las tablas solo si faltan. Este script no elimina tablas ni datos.
IF OBJECT_ID(N'dbo.Cliente', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Cliente (
        IdCliente INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Cliente PRIMARY KEY,
        Cedula VARCHAR(9) NOT NULL CONSTRAINT UQ_Cliente_Cedula UNIQUE,
        Nombre VARCHAR(50) NOT NULL,
        Apellidos VARCHAR(80) NOT NULL,
        Telefono VARCHAR(8) NOT NULL,
        Correo VARCHAR(100) NULL,
        CONSTRAINT CK_Cliente_Cedula CHECK (LEN(Cedula) = 9 AND Cedula NOT LIKE '%[^0-9]%'),
        CONSTRAINT CK_Cliente_Telefono CHECK (LEN(Telefono) = 8 AND Telefono NOT LIKE '%[^0-9]%')
    );
END;
GO

IF OBJECT_ID(N'dbo.Tecnico', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Tecnico (
        IdTecnico INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Tecnico PRIMARY KEY,
        Cedula VARCHAR(9) NOT NULL CONSTRAINT UQ_Tecnico_Cedula UNIQUE,
        Nombre VARCHAR(50) NOT NULL,
        Apellidos VARCHAR(80) NOT NULL,
        Telefono VARCHAR(8) NOT NULL,
        Especialidad VARCHAR(60) NOT NULL,
        CONSTRAINT CK_Tecnico_Cedula CHECK (LEN(Cedula) = 9 AND Cedula NOT LIKE '%[^0-9]%'),
        CONSTRAINT CK_Tecnico_Telefono CHECK (LEN(Telefono) = 8 AND Telefono NOT LIKE '%[^0-9]%')
    );
END;
GO

IF OBJECT_ID(N'dbo.Equipo', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Equipo (
        IdEquipo INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Equipo PRIMARY KEY,
        IdCliente INT NOT NULL,
        TipoEquipo VARCHAR(30) NOT NULL,
        Marca VARCHAR(40) NOT NULL,
        Modelo VARCHAR(60) NOT NULL,
        CONSTRAINT FK_Equipo_Cliente FOREIGN KEY (IdCliente) REFERENCES dbo.Cliente(IdCliente),
        CONSTRAINT CK_Equipo_Tipo CHECK (TipoEquipo IN ('Laptop','PC de escritorio','Impresora','Celular','Tablet','Red','Otro'))
    );
END;
GO

IF OBJECT_ID(N'dbo.OrdenServicio', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.OrdenServicio (
        IdOrden INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_OrdenServicio PRIMARY KEY,
        IdEquipo INT NOT NULL,
        IdTecnico INT NOT NULL,
        FechaIngreso DATETIME NOT NULL CONSTRAINT DF_Orden_Ingreso DEFAULT GETDATE(),
        FechaEntrega DATETIME NULL,
        ProblemaReportado VARCHAR(300) NOT NULL,
        Estado VARCHAR(20) NOT NULL CONSTRAINT DF_Orden_Estado DEFAULT 'Recibido',
        CostoManoObra DECIMAL(10,2) NOT NULL CONSTRAINT DF_Orden_Costo DEFAULT 0,
        CONSTRAINT FK_Orden_Equipo FOREIGN KEY (IdEquipo) REFERENCES dbo.Equipo(IdEquipo),
        CONSTRAINT FK_Orden_Tecnico FOREIGN KEY (IdTecnico) REFERENCES dbo.Tecnico(IdTecnico),
        CONSTRAINT CK_Orden_Estado CHECK (Estado IN ('Recibido','En reparación','Entregado')),
        CONSTRAINT CK_Orden_Costo CHECK (CostoManoObra >= 0),
        CONSTRAINT CK_Orden_Fechas CHECK (FechaEntrega IS NULL OR FechaEntrega >= FechaIngreso)
    );
END;
GO

-- Datos de ejemplo: se insertan solo si todavía no existen.
IF NOT EXISTS (SELECT 1 FROM dbo.Cliente WHERE Cedula = '108540123')
    INSERT INTO dbo.Cliente (Cedula, Nombre, Apellidos, Telefono, Correo)
    VALUES ('108540123', N'María', N'Vargas Mora', '88451236', 'maria.vargas@example.com');
IF NOT EXISTS (SELECT 1 FROM dbo.Cliente WHERE Cedula = '204560789')
    INSERT INTO dbo.Cliente (Cedula, Nombre, Apellidos, Telefono, Correo)
    VALUES ('204560789', N'José', N'Araya Quesada', '87123456', 'jose.araya@example.com');
IF NOT EXISTS (SELECT 1 FROM dbo.Cliente WHERE Cedula = '113450987')
    INSERT INTO dbo.Cliente (Cedula, Nombre, Apellidos, Telefono, Correo)
    VALUES ('113450987', N'Karla', N'Jiménez Brenes', '83659874', NULL);
IF NOT EXISTS (SELECT 1 FROM dbo.Cliente WHERE Cedula = '305670234')
    INSERT INTO dbo.Cliente (Cedula, Nombre, Apellidos, Telefono, Correo)
    VALUES ('305670234', N'Esteban', N'Rojas Pérez', '86547123', 'esteban.rojas@example.com');
IF NOT EXISTS (SELECT 1 FROM dbo.Cliente WHERE Cedula = '107890456')
    INSERT INTO dbo.Cliente (Cedula, Nombre, Apellidos, Telefono, Correo)
    VALUES ('107890456', N'Laura', N'Mora Fallas', '84561237', 'laura.mora@example.com');

IF NOT EXISTS (SELECT 1 FROM dbo.Tecnico WHERE Cedula = '112340567')
    INSERT INTO dbo.Tecnico (Cedula, Nombre, Apellidos, Telefono, Especialidad)
    VALUES ('112340567', N'Carlos', N'Rojas Núñez', '88001122', 'Hardware y mantenimiento');
IF NOT EXISTS (SELECT 1 FROM dbo.Tecnico WHERE Cedula = '209870345')
    INSERT INTO dbo.Tecnico (Cedula, Nombre, Apellidos, Telefono, Especialidad)
    VALUES ('209870345', N'Andrea', N'Solano Cruz', '87003344', 'Redes y software');

IF NOT EXISTS (SELECT 1 FROM dbo.Equipo e JOIN dbo.Cliente c ON c.IdCliente=e.IdCliente WHERE c.Cedula='108540123' AND e.TipoEquipo='Laptop' AND e.Marca='HP' AND e.Modelo='Pavilion 15')
    INSERT INTO dbo.Equipo (IdCliente, TipoEquipo, Marca, Modelo)
    SELECT IdCliente, 'Laptop', 'HP', 'Pavilion 15' FROM dbo.Cliente WHERE Cedula='108540123';
IF NOT EXISTS (SELECT 1 FROM dbo.Equipo e JOIN dbo.Cliente c ON c.IdCliente=e.IdCliente WHERE c.Cedula='108540123' AND e.TipoEquipo='Impresora' AND e.Marca='Epson' AND e.Modelo='L3250')
    INSERT INTO dbo.Equipo (IdCliente, TipoEquipo, Marca, Modelo)
    SELECT IdCliente, 'Impresora', 'Epson', 'L3250' FROM dbo.Cliente WHERE Cedula='108540123';
IF NOT EXISTS (SELECT 1 FROM dbo.Equipo e JOIN dbo.Cliente c ON c.IdCliente=e.IdCliente WHERE c.Cedula='204560789' AND e.TipoEquipo='PC de escritorio' AND e.Marca=N'Genérica' AND e.Modelo='Torre ATX')
    INSERT INTO dbo.Equipo (IdCliente, TipoEquipo, Marca, Modelo)
    SELECT IdCliente, 'PC de escritorio', N'Genérica', 'Torre ATX' FROM dbo.Cliente WHERE Cedula='204560789';
IF NOT EXISTS (SELECT 1 FROM dbo.Equipo e JOIN dbo.Cliente c ON c.IdCliente=e.IdCliente WHERE c.Cedula='113450987' AND e.TipoEquipo='Laptop' AND e.Marca='Lenovo' AND e.Modelo='IdeaPad 3')
    INSERT INTO dbo.Equipo (IdCliente, TipoEquipo, Marca, Modelo)
    SELECT IdCliente, 'Laptop', 'Lenovo', 'IdeaPad 3' FROM dbo.Cliente WHERE Cedula='113450987';
IF NOT EXISTS (SELECT 1 FROM dbo.Equipo e JOIN dbo.Cliente c ON c.IdCliente=e.IdCliente WHERE c.Cedula='305670234' AND e.TipoEquipo='Celular' AND e.Marca='Samsung' AND e.Modelo='Galaxy A32')
    INSERT INTO dbo.Equipo (IdCliente, TipoEquipo, Marca, Modelo)
    SELECT IdCliente, 'Celular', 'Samsung', 'Galaxy A32' FROM dbo.Cliente WHERE Cedula='305670234';
IF NOT EXISTS (SELECT 1 FROM dbo.Equipo e JOIN dbo.Cliente c ON c.IdCliente=e.IdCliente WHERE c.Cedula='305670234' AND e.TipoEquipo='Red' AND e.Marca='TP-Link' AND e.Modelo='Archer C6')
    INSERT INTO dbo.Equipo (IdCliente, TipoEquipo, Marca, Modelo)
    SELECT IdCliente, 'Red', 'TP-Link', 'Archer C6' FROM dbo.Cliente WHERE Cedula='305670234';
IF NOT EXISTS (SELECT 1 FROM dbo.Equipo e JOIN dbo.Cliente c ON c.IdCliente=e.IdCliente WHERE c.Cedula='107890456' AND e.TipoEquipo='Laptop' AND e.Marca='Dell' AND e.Modelo='Inspiron 14')
    INSERT INTO dbo.Equipo (IdCliente, TipoEquipo, Marca, Modelo)
    SELECT IdCliente, 'Laptop', 'Dell', 'Inspiron 14' FROM dbo.Cliente WHERE Cedula='107890456';
GO

IF NOT EXISTS (SELECT 1 FROM dbo.OrdenServicio o JOIN dbo.Equipo e ON e.IdEquipo=o.IdEquipo WHERE e.Modelo='Pavilion 15' AND o.ProblemaReportado='Se apaga por sobrecalentamiento')
    INSERT INTO dbo.OrdenServicio (IdEquipo, IdTecnico, FechaIngreso, FechaEntrega, ProblemaReportado, Estado, CostoManoObra)
    SELECT e.IdEquipo, t.IdTecnico, '2026-10-01', '2026-10-03', 'Se apaga por sobrecalentamiento', 'Entregado', 12000.00
    FROM dbo.Equipo e CROSS JOIN dbo.Tecnico t WHERE e.Modelo='Pavilion 15' AND t.Cedula='112340567';
IF NOT EXISTS (SELECT 1 FROM dbo.OrdenServicio WHERE ProblemaReportado='No imprime en color')
    INSERT INTO dbo.OrdenServicio (IdEquipo, IdTecnico, FechaIngreso, FechaEntrega, ProblemaReportado, Estado, CostoManoObra)
    SELECT e.IdEquipo, t.IdTecnico, '2026-10-02', NULL, 'No imprime en color', 'En reparación', 8000.00
    FROM dbo.Equipo e CROSS JOIN dbo.Tecnico t WHERE e.Modelo='L3250' AND t.Cedula='209870345';
IF NOT EXISTS (SELECT 1 FROM dbo.OrdenServicio WHERE ProblemaReportado='La PC no enciende')
    INSERT INTO dbo.OrdenServicio (IdEquipo, IdTecnico, FechaIngreso, FechaEntrega, ProblemaReportado, Estado, CostoManoObra)
    SELECT e.IdEquipo, t.IdTecnico, '2026-10-05', NULL, 'La PC no enciende', 'En reparación', 10000.00
    FROM dbo.Equipo e CROSS JOIN dbo.Tecnico t WHERE e.Modelo='Torre ATX' AND t.Cedula='112340567';
IF NOT EXISTS (SELECT 1 FROM dbo.OrdenServicio WHERE ProblemaReportado='Pantalla con rayas verticales')
    INSERT INTO dbo.OrdenServicio (IdEquipo, IdTecnico, FechaIngreso, FechaEntrega, ProblemaReportado, Estado, CostoManoObra)
    SELECT e.IdEquipo, t.IdTecnico, '2026-10-06', NULL, 'Pantalla con rayas verticales', 'Recibido', 0.00
    FROM dbo.Equipo e CROSS JOIN dbo.Tecnico t WHERE e.Modelo='IdeaPad 3' AND t.Cedula='112340567';
IF NOT EXISTS (SELECT 1 FROM dbo.OrdenServicio WHERE ProblemaReportado=N'Sin señal Wi-Fi')
    INSERT INTO dbo.OrdenServicio (IdEquipo, IdTecnico, FechaIngreso, FechaEntrega, ProblemaReportado, Estado, CostoManoObra)
    SELECT e.IdEquipo, t.IdTecnico, '2026-10-08', '2026-10-09', N'Sin señal Wi-Fi', 'Entregado', 6000.00
    FROM dbo.Equipo e CROSS JOIN dbo.Tecnico t WHERE e.Modelo='Archer C6' AND t.Cedula='209870345';
IF NOT EXISTS (SELECT 1 FROM dbo.OrdenServicio WHERE ProblemaReportado='Equipo muy lento')
    INSERT INTO dbo.OrdenServicio (IdEquipo, IdTecnico, FechaIngreso, FechaEntrega, ProblemaReportado, Estado, CostoManoObra)
    SELECT e.IdEquipo, t.IdTecnico, '2026-10-12', NULL, 'Equipo muy lento', 'En reparación', 15000.00
    FROM dbo.Equipo e CROSS JOIN dbo.Tecnico t WHERE e.Modelo='Inspiron 14' AND t.Cedula='112340567';
GO

SELECT o.IdOrden, c.Nombre + ' ' + c.Apellidos AS Cliente, e.TipoEquipo, e.Marca,
       t.Nombre AS Tecnico, o.Estado, o.CostoManoObra
FROM dbo.OrdenServicio o
JOIN dbo.Equipo e ON e.IdEquipo=o.IdEquipo
JOIN dbo.Cliente c ON c.IdCliente=e.IdCliente
JOIN dbo.Tecnico t ON t.IdTecnico=o.IdTecnico;
GO
