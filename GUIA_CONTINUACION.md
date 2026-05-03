# ?? Guía de Continuación - RestFlow

## ?? Situación Actual

La **arquitectura base con sistema de permisos** está completa y funcional. Ahora se puede comenzar con la implementación de los módulos de negocio.

---

## ?? Próximos Módulos a Implementar

### Fase 1: Gestión de Reservas (Prioritario)

#### Objetivo
Permitir al recepcionista gestionar las reservas de clientes de forma centralizada.

#### Entidades Necesarias (Crear en BE/)
```csharp
// BE/ReservaBE.cs - YA EXISTE
public class ReservaBE : IIdentificable
{
    public int Id { get; set; }
    public int ClienteId { get; set; }
    public int MesaId { get; set; }
    public DateTime FechaReserva { get; set; }
    public DateTime HoraReserva { get; set; }
    public int CantidadPersonas { get; set; }
    public string Estado { get; set; } // "Confirmada", "Cancelada", "Completada"
    public string Notas { get; set; }
}

// BE/ClienteBE.cs - YA EXISTE
public class ClienteBE : PersonaBE
{
    public string Email { get; set; }
    public List<ReservaBE> Historial { get; set; }
    public string MesaFavorita { get; set; }
    public List<string> PlatosPreferidos { get; set; }
}

// BE/MesaBE.cs - YA EXISTE
public class MesaBE : IIdentificable
{
    public int Id { get; set; }
    public int Numero { get; set; }
    public int Capacidad { get; set; }
    public string Estado { get; set; } // "Disponible", "Reservada", "Ocupada"
    public string Ubicacion { get; set; }
}
```

#### Capas a Crear

**1. Mapper (Mapper/ReservaMPP.cs)**
```csharp
public class ReservaMPP
{
    private readonly XmlRepository<ReservaBE> _repo = new();

    public List<ReservaBE> ObtenerTodas() => _repo.GetAll();
    public ReservaBE ObtenerPorId(int id) => _repo.GetById(id);
    public void Crear(ReservaBE reserva) => _repo.Add(reserva);
    public void Actualizar(ReservaBE reserva) => _repo.Update(reserva);
    public void Eliminar(int id) => _repo.Delete(id);

    // Métodos adicionales
    public List<ReservaBE> ObtenerPorCliente(int clienteId) 
        => _repo.GetAll().Where(r => r.ClienteId == clienteId).ToList();

    public List<ReservaBE> ObtenerPorMesa(int mesaId, DateTime fecha)
        => _repo.GetAll().Where(r => r.MesaId == mesaId && r.FechaReserva.Date == fecha.Date).ToList();

    public bool HayConflicto(int mesaId, DateTime fecha, DateTime hora)
        => ObtenerPorMesa(mesaId, fecha).Any(r => 
            r.HoraReserva <= hora && r.HoraReserva.AddHours(2) > hora);
}
```

**2. Controlador (CTRL_UI/CtrlReservas.cs)**
```csharp
public class CtrlReservas
{
    private readonly ReservaMPP _reservaMapper = new();
    private readonly ClienteMPP _clienteMapper = new();
    private readonly MesaMPP _mesaMapper = new();

    public List<MesaBE> ObtenerMesasDisponibles(DateTime fecha, DateTime hora, int personas)
    {
        var todas = _mesaMapper.ObtenerTodas();

        return todas.Where(m => 
            m.Capacidad >= personas &&
            m.Estado == "Disponible" &&
            !_reservaMapper.HayConflicto(m.Id, fecha, hora)
        ).ToList();
    }

    public void CrearReserva(int clienteId, int mesaId, DateTime fecha, DateTime hora, int personas)
    {
        // Validaciones
        if (!_reservaMapper.ObtenerMesasDisponibles(fecha, hora, personas)
            .Any(m => m.Id == mesaId))
            throw new Exception("La mesa no está disponible en esa fecha/hora");

        var reserva = new ReservaBE
        {
            ClienteId = clienteId,
            MesaId = mesaId,
            FechaReserva = fecha,
            HoraReserva = hora,
            CantidadPersonas = personas,
            Estado = "Confirmada"
        };

        _reservaMapper.Crear(reserva);

        // Actualizar estado de mesa
        var mesa = _mesaMapper.ObtenerPorId(mesaId);
        mesa.Estado = "Reservada";
        _mesaMapper.Actualizar(mesa);
    }

    public void CancelarReserva(int reservaId)
    {
        var reserva = _reservaMapper.ObtenerPorId(reservaId);
        if (reserva == null) throw new Exception("Reserva no encontrada");

        reserva.Estado = "Cancelada";
        _reservaMapper.Actualizar(reserva);

        // Liberar mesa
        var mesa = _mesaMapper.ObtenerPorId(reserva.MesaId);
        mesa.Estado = "Disponible";
        _mesaMapper.Actualizar(mesa);
    }
}
```

**3. Formulario (UI/FormReservas.cs)**
```csharp
public partial class FormReservas : Form
{
    private readonly CtrlReservas _ctrl = new();

    // Componentes necesarios:
    // - DatePickerFecha
    // - TimePickerHora
    // - NumericUpDownPersonas
    // - DataGridViewMesasDisponibles
    // - DataGridViewReservasCliente
    // - Botones: Buscar, Crear, Cancelar

    private void BtnBuscar_Click(object sender, EventArgs e)
    {
        var fecha = datePickerFecha.Value;
        var hora = timePickerHora.Value.TimeOfDay;
        var personas = (int)numericUpDownPersonas.Value;

        var mesasDisponibles = _ctrl.ObtenerMesasDisponibles(fecha, hora, personas);
        MostrarEnDataGrid(mesasDisponibles);
    }

    private void BtnCrearReserva_Click(object sender, EventArgs e)
    {
        try
        {
            int clienteId = int.Parse(textBoxClienteId.Text);
            int mesaId = (int)dataGridViewMesas.SelectedRows[0].Cells[0].Value;

            _ctrl.CrearReserva(
                clienteId,
                mesaId,
                datePickerFecha.Value,
                timePickerHora.Value,
                (int)numericUpDownPersonas.Value
            );

            Utils.MsgInfo("Éxito", "Reserva creada correctamente");
        }
        catch (Exception ex)
        {
            Utils.MsgError("Error", ex.Message);
        }
    }
}
```

---

### Fase 2: Módulo Operativo (Después de Reservas)

#### Objetivo
Gestionar el estado de mesas, pedidos y preparación en cocina.

#### Componentes Principales
```csharp
// CTRL_UI/CtrlMesas.cs
public class CtrlMesas
{
    public void OcuparMesa(int mesaId);
    public void LiberarMesa(int mesaId);
    public List<MesaBE> ObtenerMesasOcupadas();
    public List<MesaBE> ObtenerMesasDisponibles();
}

// CTRL_UI/CtrlPedidos.cs
public class CtrlPedidos
{
    public void RegistrarPedido(int mesaId, List<ItemMenuBE> items);
    public void MarcarComoEnPreparacion(int pedidoId);
    public void MarcarComoFinalizado(int pedidoId);
    public void EntregarPedido(int pedidoId);
}

// CTRL_UI/CtrlCocina.cs
public class CtrlCocina
{
    public List<PedidoBE> ObtenerPedidosPendientes();
    public List<PedidoBE> ObtenerPedidosEnPreparacion();
    public void StartearPreparacion(int pedidoId);
    public void FinalizarPreparacion(int pedidoId);
}
```

---

### Fase 3: Módulo de Facturación

#### Objetivo
Gestionar facturas, pagos y descuentos.

#### Componentes Principales
```csharp
// CTRL_UI/CtrlFacturacion.cs
public class CtrlFacturacion
{
    public FacturaBE GenerarFactura(int mesaId);
    public void AplicarDescuento(FacturaBE factura, decimal porcentaje);
    public void RegistrarPago(FacturaBE factura, string metodoPago, decimal monto);
    public bool ValidarTransaccion(PagoBE pago);
    public void EmitirRecibo(FacturaBE factura);
}
```

---

### Fase 4: Módulo de Inventario

#### Objetivo
Gestionar stock de insumos, alertas y órdenes de compra.

#### Componentes Principales
```csharp
// CTRL_UI/CtrlInventario.cs
public class CtrlInventario
{
    public void RegistrarInsumo(string nombre, decimal precioUnitario, int stock, int stockMinimo);
    public void IngresarInsumo(int insumoId, int cantidad);
    public void DescontarInsumos(int pedidoId); // Se ejecuta cuando se finaliza pedido
    public List<InsumoBE> ObtenerInsumosBajoStock();
    public void GenerarOrdenCompra(int proveedorId, List<InsumoBE> insumos);
}
```

---

## ?? Estructura Recomendada de Carpetas

```
RestFlow/
??? BE/
?   ??? UsuarioBE.cs ?
?   ??? ClienteBE.cs ?
?   ??? ReservaBE.cs ?
?   ??? MesaBE.cs ?
?   ??? PedidoBE.cs ?
?   ??? FacturaBE.cs ?
?   ??? InsumoBE.cs ?
?   ??? ... otras entidades
??? Mapper/
?   ??? UsuarioMPP.cs ?
?   ??? ClienteMPP.cs
?   ??? ReservaMPP.cs
?   ??? MesaMPP.cs
?   ??? PedidoMPP.cs
?   ??? ... otros mappers
??? Services/
?   ??? XmlRepository.cs ?
?   ??? PermisosComposite.cs ?
?   ??? XmlManager.cs ?
??? CTRL_UI/
?   ??? CtrlLogin.cs ?
?   ??? CtrlMenuPrincipal.cs ?
?   ??? CtrlPermisos.cs ?
?   ??? CtrlReservas.cs (nueva)
?   ??? CtrlMesas.cs (nueva)
?   ??? CtrlPedidos.cs (nueva)
?   ??? CtrlCocina.cs (nueva)
?   ??? CtrlFacturacion.cs (nueva)
?   ??? CtrlInventario.cs (nueva)
??? UI/
?   ??? Program.cs ?
?   ??? FormLogin.cs ?
?   ??? FormMenuPrincipal.cs ?
?   ??? FormPermisos.cs ?
?   ??? FormReservas.cs (nueva)
?   ??? FormMesas.cs (nueva)
?   ??? FormPedidos.cs (nueva)
?   ??? FormCocina.cs (nueva)
?   ??? FormFacturacion.cs (nueva)
?   ??? FormInventario.cs (nueva)
?   ??? Utils.cs ?
??? data/
    ??? UsuarioBE.xml ?
    ??? Rol.xml ?
    ??? PermisoSimple.xml ?
    ??? ClienteBE.xml (nueva)
    ??? ReservaBE.xml (nueva)
    ??? MesaBE.xml (nueva)
    ??? ... otros archivos
```

---

## ?? Pasos para Continuar

### 1. Crear Mapper para Clientes
```bash
# Archivo: Mapper/ClienteMPP.cs
# Basarse en UsuarioMPP.cs como plantilla
```

### 2. Crear Mapper para Mesas
```bash
# Archivo: Mapper/MesaMPP.cs
# Implementar métodos CRUD básicos
```

### 3. Crear Mapper para Reservas
```bash
# Archivo: Mapper/ReservaMPP.cs
# Implementar consultas específicas (por cliente, por mesa, por fecha)
```

### 4. Crear Controlador de Reservas
```bash
# Archivo: CTRL_UI/CtrlReservas.cs
# Implementar lógica de negocio (validaciones, disponibilidad)
```

### 5. Crear Formulario de Reservas
```bash
# Archivo: UI/FormReservas.cs
# Interfaz visual con DataGrids y DatePickers
```

### 6. Agregar Menú en FormMenuPrincipal
```csharp
// En FormMenuPrincipal.cs
private readonly ToolStripMenuItem menuReservas = new ToolStripMenuItem("Reservas");

menuReservas.Click += (_, _) => new FormReservas().ShowDialog(this);

// Agregar en ConfigurarMenuSegunPermisos()
menuReservas.Visible = _usuarioLogueado.TienePermiso("ReservarMesa");
```

---

## ?? Testing para Cada Módulo

### Template para TC - Módulo
```
#### TC-XXX: [Descripción]
**Pasos:**
1. Navegar a [Formulario]
2. Realizar [Acción]
3. Validar [Resultado]

**Resultado Esperado:**
- ? [Comportamiento]

**Resultado Actual:** _Pendiente de prueba_
```

---

## ?? Métricas de Progreso

Usa esta tabla para trackear el progreso:

| Módulo | Entidades | Mappers | Controladores | Formularios | Estado |
|--------|-----------|---------|---------------|-------------|--------|
| Permisos | ? | ? | ? | ? | Completo |
| Reservas | ? | ? | ? | ? | En Progreso |
| Operativo | ? | ? | ? | ? | Pendiente |
| Facturación | ? | ? | ? | ? | Pendiente |
| Inventario | ? | ? | ? | ? | Pendiente |

---

## ?? Commits Recomendados

### Commit 1: Permisos Base
```
feat: Implement permission system with Composite pattern

- Add XmlRepository for CRUD operations
- Implement CtrlPermisos with 19 methods
- Refactor FormPermisos with full functionality
- Add security validation at multiple levels
```

### Commit 2: Reservas (Futuro)
```
feat: Implement reservations module

- Add ReservaMPP and CtrlReservas
- Create FormReservas with UI
- Implement availability checking
- Add table status management
```

---

## ?? Recursos Útiles

### Patrón Composite (Permisos)
? Implementado correctamente en:
- `Services/PermisosComposite.cs`
- `BE/UsuarioBE.cs`
- `UI/FormPermisos.cs`

### Patrón Repository (Datos)
? Implementado en:
- `Services/XmlRepository.cs` (Genérico)
- Usar como plantilla para específicos

### Validación en Capas
? Implementado en:
1. **UI:** Validación de entrada (campos no vacíos)
2. **CTRL:** Lógica de negocio y reglas
3. **Mapper:** Operaciones de persistencia

---

## ?? Consideraciones Importantes

1. **Migración a Base de Datos:** Cuando sea necesario, cambiar XmlRepository por SqlRepository sin tocar la lógica de negocio
2. **Auditoría:** Implementar logs de cambios en producción
3. **Validaciones:** Siempre validar en la capa de controlador
4. **Seguridad:** Verificar permisos antes de cada operación
5. **Testing:** Crear casos de prueba para cada módulo

---

**Documento preparado para continuar con la implementación de RestFlow**
**Última actualización:** Enero 2025
