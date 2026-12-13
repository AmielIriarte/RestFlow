# RestFlow

RestFlow es una aplicación de escritorio para administrar las operaciones de un restaurante. Reúne en una sola herramienta la atención de pedidos, la gestión de mesas y reservas, el control de cocina y las tareas administrativas.

## Funcionalidades

- Gestión de clientes, usuarios, roles y permisos.
- Administración de mesas, reservas, pedidos y cocina.
- Gestión de artículos del menú, recetas e insumos.
- Control de stock, proveedores y órdenes de compra.
- Facturación y registro de pagos.
- Reportes y bitácora de actividad.
- Copias de seguridad y restauración de datos.

## Tecnologías

- C# y Windows Forms
- .NET Framework 4.8
- Persistencia local en archivos XML
- MaterialSkin 2 para componentes visuales
- iTextSharp para generación de documentos PDF

## Requisitos

- Windows
- .NET Framework 4.8
- Visual Studio 2022 (o compatible) con el paquete de desarrollo de .NET Framework 4.8, o el SDK de .NET con las herramientas de compilación para .NET Framework

## Configuración y ejecución

1. Clona el repositorio y abre `RestFlow.sln` en Visual Studio.
2. Restaura los paquetes NuGet si Visual Studio no lo hace automáticamente.
3. Configura `UI` como proyecto de inicio y ejecuta la solución.

También puedes compilar desde una terminal de desarrollador en Windows:

```powershell
dotnet restore RestFlow.sln
dotnet build RestFlow.sln --configuration Debug
```

Al iniciar, RestFlow crea los archivos XML necesarios y prepara los permisos y roles predeterminados. Si todavía no hay usuarios, crea una cuenta inicial con usuario `admin` y contraseña `admin`; cambia esa contraseña al iniciar sesión por primera vez.

## Datos y configuración

Los datos se guardan en archivos XML bajo `data/` y las copias de seguridad en `data/backups/`. En la configuración de desarrollo actual, la carpeta `data/` se crea en la raíz del repositorio. Estos datos son locales y no están versionados.

El envío de correo está deshabilitado de forma predeterminada. Para habilitarlo, configura las opciones SMTP de `UI/App.config` (`CorreoHabilitado`, `SmtpHost`, `SmtpPuerto`, `SmtpSsl`, `SmtpUsuario`, `SmtpClave` y `CorreoRemitente`). No guardes credenciales reales en el repositorio.

## Estructura de la solución

| Proyecto | Responsabilidad |
| --- | --- |
| `UI` | Formularios Windows Forms y presentación |
| `CTRL_UI` | Coordinación entre la interfaz y la lógica de negocio |
| `BLL` | Reglas de negocio y operaciones de la aplicación |
| `Mapper` | Acceso y persistencia de datos XML |
| `BE` | Entidades y objetos de datos |
| `Services` | Interfaces y servicios compartidos |
