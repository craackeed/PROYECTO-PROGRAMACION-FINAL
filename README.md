# SurDigital
## Sistema de gestión de servicios técnicos

## Integrantes

- Cristhofer Vega Ureña
- Danny Solis Reyes

## Descripción

SurDigital es un sistema de escritorio desarrollado en C# con Windows Forms para gestionar la información de un taller de servicios técnicos. Utiliza una base de datos relacional en SQL Server para almacenar clientes, técnicos, equipos y órdenes de servicio.

## Funcionalidades

- Registrar, consultar, buscar, modificar y eliminar clientes.
- Registrar, consultar, buscar, modificar y eliminar técnicos.
- Registrar, consultar, buscar, modificar y eliminar equipos asociados a un cliente.
- Validar datos ingresados en los formularios y mostrar mensajes al usuario.
- Navegar entre los módulos desde el menú principal.
- La interfaz de Órdenes de servicio está creada; falta completar su lógica de operaciones con la base de datos.

## Programación y base de datos

- Aplicación organizada en formularios, entidades y acceso a datos.
- Clase base `Persona`, heredada por `Cliente` y `Tecnico`.
- Consultas SQL parametrizadas para acceder a la base de datos.
- Base de datos relacional `SurDigitalDB`, con las tablas Cliente, Tecnico, Equipo y OrdenServicio.
- Llaves primarias y foráneas para relacionar clientes, equipos, técnicos y órdenes.
- Script SQL con datos de ejemplo.

## Requisitos

- Windows.
- Visual Studio compatible con .NET 10.
- Carga de trabajo **Desarrollo de escritorio de .NET** en Visual Studio.
- .NET 10 SDK.
- Microsoft SQL Server, por ejemplo SQL Server Express.
- SQL Server Management Studio (SSMS) para preparar y consultar la base de datos.

## Configurar la base de datos

1. Abre SSMS y conéctate a tu instancia de SQL Server con autenticación de Windows.
2. Abre el archivo `base de datos/SQLQuery1.sql`.
3. Ejecuta el script para crear la base de datos, las tablas y los datos de ejemplo.
4. Puedes usar `base de datos/SQLQuery2.sql` para consultar algunos registros.

El script crea las tablas que faltan y evita volver a insertar los datos de ejemplo que ya existen.

## Configurar la conexión

En `Datos/ConexionBD.cs`, revisa el nombre de la instancia en la constante `Servidor`. Actualmente está configurada así:

```csharp
private const string Servidor = "MSI\\SQLEXPRESS";