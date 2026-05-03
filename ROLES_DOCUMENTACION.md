# ?? ARCHIVO XML DE ROLES

## ?? Archivo: `data/Rol.xml`

Se ha generado un archivo XML completo con **7 roles** que agrupan los 44 permisos simples del sistema.

---

## ?? Roles Definidos

### 1. RECEPCIONISTA (ID: 100)
**Responsabilidades:** Gestionar reservas y clientes

**Permisos (8 totales):**
```
? ConsultarDisponibilidadMesas (1)
? RegistrarReserva (2)
? ModificarReserva (3)
? CancelarReserva (4)
? ConfirmarReserva (5)
? RegistrarCliente (6)
? ModificarCliente (7)
? ConsultarHistorialCliente (8)
```

**Funciones en el Sistema:**
- Consultar disponibilidad de mesas
- Crear y modificar reservas
- Registrar nuevos clientes
- Mantener historial de clientes

---

### 2. MOZO (ID: 200)
**Responsabilidades:** Servicio al cliente, gestión de mesas y pedidos

**Permisos (6 totales):**
```
? OcuparMesa (15)
? LiberarMesa (16)
? ConsultarEstadoMesas (17)
? RegistrarPedido (18)
? EntregarPedido (19)
? ConsultarPedidos (20)
```

**Funciones en el Sistema:**
- Cambiar estado de mesas
- Registrar pedidos de clientes
- Entregar pedidos preparados
- Ver estado de pedidos

---

### 3. COCINERO (ID: 300)
**Responsabilidades:** Preparación de alimentos e ingredientes

**Permisos (5 totales):**
```
? ConsultarPedidosCocinero (21)
? PreparerPedido (22)
? FinalizarPedido (23)
? DescontarInsumos (24)
? ConsultarStock (25)
```

**Funciones en el Sistema:**
- Ver pedidos para preparar
- Marcar preparación de platos
- Descontar automáticamente insumos
- Consultar disponibilidad de ingredientes

---

### 4. CAJERO (ID: 500)
**Responsabilidades:** Facturación y procesamiento de pagos

**Permisos (6 totales):**
```
? GenerarFactura (9)
? AplicarDescuentos (10)
? EmitirFactura (11)
? RegistrarPago (12)
? ValidarTransaccion (13)
? EmitirRecibo (14)
```

**Funciones en el Sistema:**
- Generar facturas de consumo
- Aplicar descuentos/promociones
- Registrar pagos (efectivo, tarjeta, transferencia)
- Emitir recibos

---

### 5. ADMINISTRADOR (ID: 400)
**Responsabilidades:** Control total del sistema

**Permisos (44 totales - TODOS):**
```
? TODOS LOS PERMISOS (1-44)
  ?? Reservas: 1-5
  ?? Recepción: 6-8
  ?? Facturación: 9-14
  ?? Mesas: 15-17
  ?? Pedidos: 18-20
  ?? Cocina: 21-23
  ?? Stock: 24-26
  ?? Insumos: 27-29
  ?? Proveedores: 30-32
  ?? Órdenes de Compra: 33-35
  ?? Reportes: 36-39
  ?? Administración: 40-44
```

**Funciones en el Sistema:**
- Acceso a TODAS las funcionalidades
- Gestión completa de sistema
- Gestión de permisos, roles y usuarios
- Auditoría del sistema

---

### 6. GERENTE (ID: 600)
**Responsabilidades:** Supervisión y toma de decisiones

**Permisos (10 totales):**
```
? ConsultarDisponibilidadMesas (1)
? ConsultarHistorialCliente (8)
? ConsultarEstadoMesas (17)
? ConsultarPedidos (20)
? ConsultarStock (25)
? ConsultarProveedores (31)
? GenerarReporteVentas (36)
? GenerarReporteStock (37)
? GenerarReporteFinanciero (38)
? GenerarReportePedidos (39)
```

**Funciones en el Sistema:**
- Consultar estado operativo del restaurante
- Acceso a todos los reportes
- Análisis de ventas, stock y finanzas
- Información para toma de decisiones

---

### 7. ENCARGADO DE COCINA (ID: 700)
**Responsabilidades:** Supervisión de cocina e inventario

**Permisos (9 totales):**
```
? ConsultarPedidosCocinero (21)
? PreparerPedido (22)
? FinalizarPedido (23)
? DescontarInsumos (24)
? ConsultarStock (25)
? GestionarAlertas (26)
? RegistrarInsumo (27)
? IngresarInsumo (28)
? ActualizarInsumo (29)
? GenerarReportePedidos (39)
```

**Funciones en el Sistema:**
- Control completo de cocina
- Gestión de inventario
- Alertas de stock bajo
- Reportes de preparación

---

### 8. ENCARGADO DE SALÓN (ID: 800)
**Responsabilidades:** Supervisión de servicio al cliente

**Permisos (15 totales):**
```
? ConsultarDisponibilidadMesas (1)
? RegistrarReserva (2)
? ModificarReserva (3)
? CancelarReserva (4)
? ConfirmarReserva (5)
? RegistrarCliente (6)
? ModificarCliente (7)
? ConsultarHistorialCliente (8)
? OcuparMesa (15)
? LiberarMesa (16)
? ConsultarEstadoMesas (17)
? RegistrarPedido (18)
? EntregarPedido (19)
? ConsultarPedidos (20)
? GenerarReporteVentas (36)
? GenerarReportePedidos (39)
```

**Funciones en el Sistema:**
- Control completo de reservas
- Gestión de mesas y clientes
- Supervisión de pedidos
- Reportes de operación

---

## ?? Comparativa de Roles

| Rol | ID | Permisos | Nivel | Módulos |
|--------|----|---------:|-------|---------|
| Recepcionista | 100 | 8 | Básico | Reservas, Clientes |
| Mozo | 200 | 6 | Básico | Mesas, Pedidos |
| Cocinero | 300 | 5 | Básico | Cocina, Stock |
| Cajero | 500 | 6 | Básico | Facturación, Pagos |
| Administrador | 400 | 44 | Total | TODOS |
| Gerente | 600 | 10 | Consultas | Reportes, Supervisión |
| Encargado Cocina | 700 | 10 | Supervisión | Cocina, Inventario |
| Encargado Salón | 800 | 16 | Supervisión | Recepción, Servicio |

---

## ?? Vista Previa del XML

```xml
<?xml version="1.0" encoding="utf-8"?>
<Rols>
  <Rol>
    <Id>100</Id>
    <Nombre>Recepcionista</Nombre>
    <Permisos>
      <Permiso>
        <Id>1</Id>
        <Nombre>ConsultarDisponibilidadMesas</Nombre>
      </Permiso>
      <!-- más permisos... -->
    </Permisos>
  </Rol>
  <!-- más roles... -->
</Rols>
```

---

## ?? Cómo Usar el Archivo

### 1. Ubicación
```
C:\Users\amiel\Visual Studio Proyects\RestFlow\data\Rol.xml
```

### 2. El archivo se carga automáticamente
```csharp
var roles = XmlManager<Rol>.LeerLista();
```

### 3. En FormPermisos

**treeViewRoles:**
- ? Muestra todos los 8 roles disponibles
- ? Cada rol en color AZUL
- ? Con su ID entre paréntesis

**treeViewPermisosPorRol:**
- ? Selecciona un rol en treeViewRoles
- ? Muestra ese rol con sus permisos
- ? Permisos simples en negro bajo el rol

### 4. Asignar Roles a Usuarios
- Los usuarios pueden tener uno o más roles
- Heredan todos los permisos del/los rol(es)
- Ejemplo: Usuario "encargado" tiene roles Recepcionista + Mozo

---

## ?? Jerarquía de Acceso

```
ADMINISTRADOR (400)
?? TODOS LOS PERMISOS (1-44)

GERENTE (600)
?? Lectura/Consultas (6 permisos)
?? Reportes (4 permisos)

ENCARGADO COCINA (700)
?? Cocina: 3 permisos
?? Stock: 3 permisos
?? Insumos: 3 permisos
?? Reportes: 1 permiso

ENCARGADO SALÓN (800)
?? Reservas: 5 permisos
?? Recepción: 3 permisos
?? Mesas: 3 permisos
?? Pedidos: 3 permisos
?? Reportes: 2 permisos

RECEPCIONISTA (100)
?? Reservas: 5 permisos
?? Recepción: 3 permisos

MOZO (200)
?? Mesas: 3 permisos
?? Pedidos: 3 permisos

COCINERO (300)
?? Cocina: 3 permisos
?? Stock: 2 permisos

CAJERO (500)
?? Facturación: 3 permisos
?? Pagos: 3 permisos
```

---

## ?? Estructura del XML

Cada rol tiene la siguiente estructura:

```xml
<Rol>
  <Id>100</Id>
  <Nombre>Recepcionista</Nombre>
  <Permisos>
    <Permiso>
      <Id>1</Id>
      <Nombre>ConsultarDisponibilidadMesas</Nombre>
    </Permiso>
    <!-- más permisos... -->
  </Permisos>
</Rol>
```

### Elementos:
- **Id:** Identificador único del rol (100-800)
- **Nombre:** Nombre del rol en PascalCase
- **Permisos:** Lista de PermisoSimple que contiene

---

## ? Características del Archivo

? **Completo** - 8 roles cubriendo todos los departamentos
? **Escalable** - Fácil agregar nuevos roles (IDs 900+)
? **Organizado** - Estructura clara y lógica
? **Documentado** - Cada rol con descripción clara
? **Flexible** - Editable manualmente si necesitas cambios
? **Válido** - XML bien formado

---

## ?? Próximos Pasos

1. **Abrir FormPermisos** - Los 8 roles aparecerán en treeViewRoles
2. **Seleccionar un rol** - En treeViewRoles
3. **Ver permisos** - En treeViewPermisosPorRol se muestran sus permisos
4. **Asignar a usuarios** - Desde la interfaz o XML de UsuarioBE

---

## ?? Estadísticas

```
Total de Roles:           8
Total de Permisos:       44
Permisos Únicos:         44
Promedio por Rol:        11
Máximo (Admin):          44
Mínimo (Cocinero):        5
```

---

## ?? Ejemplo: Flujo de Usuario

### Usuario: "admin"
```
Logon ? admin / admin
  ?
Roles asignados ? Administrador (400)
  ?
Permisos ? TODOS (1-44)
  ?
Acceso ? TODAS LAS FUNCIONALIDADES
  ?
Menú Principal muestra ? Todas las opciones
```

### Usuario: "mozo"
```
Logon ? mozo / mozo
  ?
Roles asignados ? Mozo (200)
  ?
Permisos ? OcuparMesa, LiberarMesa, ConsultarEstadoMesas,
           RegistrarPedido, EntregarPedido, ConsultarPedidos
  ?
Acceso ? Solo módulos de Mesas y Pedidos
  ?
Menú Principal muestra ? Solo Operativo (Mesas, Pedidos)
```

---

**Archivo XML de roles generado exitosamente** ?

El sistema ahora tiene una estructura completa de roles y permisos lista para usar.
