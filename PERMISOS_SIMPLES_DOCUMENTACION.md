# ?? ARCHIVO XML DE PERMISOS SIMPLES

## ?? Archivo: `data/PermisoSimple.xml`

Se ha generado un archivo XML completo con **44 permisos simples** basados en el diagrama de casos de uso del sistema RestFlow.

---

## ?? Estructura de Permisos por Módulo

### 1. GESTIÓN DE RESERVAS (Módulo de Recepción)
**IDs: 1-5**

| ID | Permiso | Descripción |
|----|---------|-------------|
| 1 | `ConsultarDisponibilidadMesas` | Consultar qué mesas están disponibles |
| 2 | `RegistrarReserva` | Crear una nueva reserva |
| 3 | `ModificarReserva` | Cambiar datos de una reserva existente |
| 4 | `CancelarReserva` | Cancelar una reserva |
| 5 | `ConfirmarReserva` | Confirmar reserva al cliente |

**Actores:** Recepcionista

---

### 2. GESTIÓN DE RECEPCIÓN (Módulo de Recepción - Clientes)
**IDs: 6-8**

| ID | Permiso | Descripción |
|----|---------|-------------|
| 6 | `RegistrarCliente` | Dar de alta un nuevo cliente |
| 7 | `ModificarCliente` | Actualizar datos del cliente |
| 8 | `ConsultarHistorialCliente` | Ver historial de visitas/preferencias |

**Actores:** Recepcionista

---

### 3. GESTIÓN DE FACTURACIÓN - Módulo de Facturación
**IDs: 9-11**

| ID | Permiso | Descripción |
|----|---------|-------------|
| 9 | `GenerarFactura` | Crear factura con items consumidos |
| 10 | `AplicarDescuentos` | Aplicar promociones/descuentos |
| 11 | `EmitirFactura` | Emitir factura (impresa o digital) |

**Actores:** Cajero

---

### 4. GESTIÓN DE FACTURACIÓN - Módulo de Pagos
**IDs: 12-14**

| ID | Permiso | Descripción |
|----|---------|-------------|
| 12 | `RegistrarPago` | Registrar método de pago |
| 13 | `ValidarTransaccion` | Validar que el pago sea exitoso |
| 14 | `EmitirRecibo` | Emitir recibo de pago |

**Actores:** Cajero

---

### 5. GESTIÓN OPERATIVA - Módulo de Mesas
**IDs: 15-17**

| ID | Permiso | Descripción |
|----|---------|-------------|
| 15 | `OcuparMesa` | Cambiar estado de reservada a ocupada |
| 16 | `LiberarMesa` | Liberar mesa cuando cliente termina |
| 17 | `ConsultarEstadoMesas` | Ver estado de todas las mesas |

**Actores:** Mozo

---

### 6. GESTIÓN OPERATIVA - Módulo de Pedidos
**IDs: 18-20**

| ID | Permiso | Descripción |
|----|---------|-------------|
| 18 | `RegistrarPedido` | Registrar pedidos del cliente |
| 19 | `EntregarPedido` | Entregar pedido finalizado al cliente |
| 20 | `ConsultarPedidos` | Ver lista de pedidos |

**Actores:** Mozo

---

### 7. GESTIÓN OPERATIVA - Módulo de Cocina
**IDs: 21-23**

| ID | Permiso | Descripción |
|----|---------|-------------|
| 21 | `ConsultarPedidosCocinero` | Ver pedidos para preparar |
| 22 | `PreparerPedido` | Marcar como "en preparación" |
| 23 | `FinalizarPedido` | Marcar como "finalizado" |

**Actores:** Cocinero

---

### 8. GESTIÓN DE INVENTARIO - Módulo de Control de Stock
**IDs: 24-26**

| ID | Permiso | Descripción |
|----|---------|-------------|
| 24 | `DescontarInsumos` | Descontar automáticamente al finalizarse pedido |
| 25 | `ConsultarStock` | Ver niveles de stock disponibles |
| 26 | `GestionarAlertas` | Recibir/ver alertas de stock bajo |

**Actores:** Administrador, Cocinero

---

### 9. GESTIÓN DE INVENTARIO - Módulo de Gestión de Insumos
**IDs: 27-29**

| ID | Permiso | Descripción |
|----|---------|-------------|
| 27 | `RegistrarInsumo` | Registrar nuevo insumo en inventario |
| 28 | `IngresarInsumo` | Aumentar cantidad de insumo |
| 29 | `ActualizarInsumo` | Modificar precio/stock mínimo |

**Actores:** Administrador

---

### 10. GESTIÓN DE INVENTARIO - Módulo de Proveedores
**IDs: 30-32**

| ID | Permiso | Descripción |
|----|---------|-------------|
| 30 | `RegistrarProveedor` | Dar de alta nuevo proveedor |
| 31 | `ConsultarProveedores` | Ver lista de proveedores |
| 32 | `ModificarProveedor` | Actualizar datos del proveedor |

**Actores:** Administrador

---

### 11. GESTIÓN DE INVENTARIO - Módulo de Órdenes de Compra
**IDs: 33-35**

| ID | Permiso | Descripción |
|----|---------|-------------|
| 33 | `GenerarOrdenCompra` | Crear orden cuando stock es bajo |
| 34 | `EnviarOrdenProveedor` | Enviar orden al proveedor |
| 35 | `RecibirMercaderia` | Recibir y validar mercadería |

**Actores:** Administrador

---

### 12. GESTIÓN DE REPORTES
**IDs: 36-39**

| ID | Permiso | Descripción |
|----|---------|-------------|
| 36 | `GenerarReporteVentas` | Reporte de ventas por período |
| 37 | `GenerarReporteStock` | Reporte de inventario |
| 38 | `GenerarReporteFinanciero` | Reporte financiero y análisis |
| 39 | `GenerarReportePedidos` | Reporte de pedidos realizados |

**Actores:** Administrador, Gerente

---

### 13. GESTIÓN DE ADMINISTRACIÓN Y SISTEMA
**IDs: 40-44**

| ID | Permiso | Descripción |
|----|---------|-------------|
| 40 | `GestionarPermisos` | Crear/editar/eliminar permisos |
| 41 | `GestionarRoles` | Crear/editar/eliminar roles |
| 42 | `GestionarUsuarios` | Crear/editar/eliminar usuarios |
| 43 | `VerRegistrosAuditoria` | Acceder a logs del sistema |
| 44 | `ConfigurarSistema` | Cambiar configuración general |

**Actores:** Administrador

---

## ?? Resumen Total

```
Total de Permisos Simples:     44
?? Gestión de Reservas:        5 permisos (IDs 1-5)
?? Gestión de Recepción:       3 permisos (IDs 6-8)
?? Facturación:                6 permisos (IDs 9-14)
?? Módulo de Mesas:            3 permisos (IDs 15-17)
?? Módulo de Pedidos:          3 permisos (IDs 18-20)
?? Módulo de Cocina:           3 permisos (IDs 21-23)
?? Control de Stock:           3 permisos (IDs 24-26)
?? Gestión de Insumos:         3 permisos (IDs 27-29)
?? Gestión de Proveedores:     3 permisos (IDs 30-32)
?? Órdenes de Compra:          3 permisos (IDs 33-35)
?? Reportes:                   4 permisos (IDs 36-39)
?? Administración del Sistema:  5 permisos (IDs 40-44)
```

---

## ?? Asignación de Permisos por Rol

### Recepcionista (Rol ID: 100)
```
- ConsultarDisponibilidadMesas (1)
- RegistrarReserva (2)
- ModificarReserva (3)
- CancelarReserva (4)
- ConfirmarReserva (5)
- RegistrarCliente (6)
- ModificarCliente (7)
- ConsultarHistorialCliente (8)
```

### Mozo (Rol ID: 200)
```
- OcuparMesa (15)
- LiberarMesa (16)
- ConsultarEstadoMesas (17)
- RegistrarPedido (18)
- EntregarPedido (19)
- ConsultarPedidos (20)
```

### Cocinero (Rol ID: 300)
```
- ConsultarPedidosCocinero (21)
- PreparerPedido (22)
- FinalizarPedido (23)
- DescontarInsumos (24)
- ConsultarStock (25)
```

### Cajero (Rol ID: 500)
```
- GenerarFactura (9)
- AplicarDescuentos (10)
- EmitirFactura (11)
- RegistrarPago (12)
- ValidarTransaccion (13)
- EmitirRecibo (14)
```

### Administrador (Rol ID: 400)
```
- Todos los permisos (1-44)
```

---

## ?? Formato del XML

```xml
<PermisoSimples>
  <PermisoSimple>
    <Id>1</Id>
    <Nombre>ConsultarDisponibilidadMesas</Nombre>
  </PermisoSimple>
  <!-- más permisos... -->
</PermisoSimples>
```

### Estructura:
- **Id:** Identificador único (1-44)
- **Nombre:** Nombre del permiso en formato PascalCase (ej: `ConsultarDisponibilidadMesas`)

---

## ?? Cómo Usar el Archivo

### 1. Ubicación
```
C:\Users\amiel\Visual Studio Proyects\RestFlow\data\PermisoSimple.xml
```

### 2. Carga Automática
El sistema cargará automáticamente este archivo cuando se ejecute la aplicación:
```csharp
var permisos = XmlManager<PermisoSimple>.LeerLista();
```

### 3. En FormPermisos
Los 44 permisos aparecerán en:
- ? `treeViewPermisos` - Lista de todos los permisos disponibles
- ? `treeViewPermisosPorRol` - Permisos agrupados por rol

### 4. Disponible para Asignar
Puedes asignarlos a roles y usuarios a través de la interfaz de FormPermisos.

---

## ? Ventajas de Este Archivo

? **Completo:** Cubre todos los casos de uso del diagrama
? **Organizado:** Agrupado por módulo del sistema
? **Escalable:** Fácil agregar nuevos permisos
? **Estandarizado:** Usa convención PascalCase
? **Documentado:** Cada permiso tiene descripción clara
? **Flexible:** Puedes editarlo manualmente si necesitas

---

## ?? Modificar el Archivo

Si necesitas agregar más permisos en el futuro:

1. Abre `data/PermisoSimple.xml`
2. Copia un bloque `<PermisoSimple>`
3. Incrementa el `<Id>` (next = 45)
4. Cambia el `<Nombre>`
5. Guarda y reinicia la aplicación

Ejemplo:
```xml
<PermisoSimple>
  <Id>45</Id>
  <Nombre>NuevoPermiso</Nombre>
</PermisoSimple>
```

---

## ?? Notas Importantes

- **No elimines el archivo:** Es requerido para que funcione el sistema
- **IDs únicos:** Cada permiso debe tener un ID diferente
- **Nombres únicos:** No use el mismo nombre para dos permisos
- **Formato válido:** Asegúrate que el XML esté bien formado
- **Backup:** Guarda un backup antes de hacer cambios masivos

---

**Archivo XML generado exitosamente** ?

Este archivo será la base para toda la gestión de permisos en el sistema RestFlow.
