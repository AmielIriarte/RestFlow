# Guía de Revisión - Sistema de Permisos

## ?? Puntos Críticos para Revisar

### 1. **Gestión de la Ruta de Almacenamiento XML**

**Estado Actual:**
```csharp
// XmlRepository.cs - línea 24
var dataFolder = Path.Combine(rutaBase, "data");
```

**Posible Problema:** La ruta es relativa a `AppDomain.CurrentDomain.BaseDirectory` (carpeta `bin`), lo que puede causar:
- ? Datos perdidos si se limpia `bin/` durante compilación
- ? Permisos insuficientes en algunos entornos

**Solución Recomendada:**
```csharp
// Usar carpeta de aplicación (fuera de bin)
var appDataPath = Path.Combine(
    Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
    "RestFlow", "data"
);
```

**Impacto:** ?? Media - Considerar para versión estable

---

### 2. **Sincronización de Datos en TreeViews**

**Estado Actual:** Los TreeViews se cargan desde listas en memoria, pero los cambios en los permisos no se reflejan automáticamente.

**Posible Problema:**
```csharp
// Cuando se agrega permiso a rol, se llama CargarDatos()
// pero esto recarga TODAS las listas del XML
_ctrlPermisos.AgregarPermisoARol(idRol, permiso);
CargarDatos(); // Se recarga TODO
```

**Riesgo:** Lentitud con muchos datos, posible pérdida de estado de selección en TreeView

**Solución Recomendada:**
```csharp
// Actualizar solo el TreeView necesario en lugar de recargar TODO
_ctrlPermisos.AgregarPermisoARol(idRol, permiso);
CargarTreeViewPermisosPorRol(); // Solo este TreeView
```

**Impacto:** ?? Baja - Mejora de rendimiento

---

### 3. **Validación de Permiso "GestionarPermisos"**

**Estado Actual:**
```csharp
// FormPermisos.cs - ValidarAccesoAdmin()
if (!_usuarioAdmin.TienePermiso("GestionarPermisos"))
{
    this.Close();
}
```

**Posible Problema:**
- ? Se cierra el formulario después de `InitializeComponent()`, causando inicialización innecesaria
- ? El usuario no obtiene mensaje claro si accede sin permisos

**Solución Recomendada:**
```csharp
public FormPermisos(UsuarioBE usuarioAdmin)
{
    _usuarioAdmin = usuarioAdmin ?? throw new ArgumentNullException(nameof(usuarioAdmin));

    // Validar ANTES de inicializar componentes
    if (!_usuarioAdmin.TienePermiso("GestionarPermisos"))
    {
        Utils.MsgError("Acceso Denegado", "Solo administradores pueden acceder.");
        throw new UnauthorizedAccessException("El usuario no tiene permisos para gestionar permisos.");
    }

    InitializeComponent();
    CargarDatos();
    AsociarEventos();
}
```

**Impacto:** ?? Alta - Seguridad y experiencia de usuario

---

### 4. **Manejo de IDs en Roles y Permisos Anidados**

**Estado Actual:**
```csharp
// XmlRepository.cs - Add()
objeto.Id = lista.Any() ? lista.Max(x => x.Id) + 1 : 1;
```

**Posible Problema:** 
- ? Cuando un `Rol` contiene otros `Roles` anidados, los IDs pueden no ser únnicos
- ? Los permisos dentro de roles tendrán ID = 0 inicialmente

**Riesgo:** Conflictos al actualizar/eliminar permisos anidados

**Solución Recomendada:**
Implementar serialización especial para permisos anidados con validación:

```csharp
public void ActualizarRolConPermisos(Rol rol, List<PermisoComponent> permisosNuevos)
{
    // Asignar IDs a permisos si no los tienen
    foreach (var p in permisosNuevos)
    {
        if (p.Id == 0)
            p.Id = GenerarIdUnico();
    }

    rol.Permisos = permisosNuevos;
    _repoRoles.Update(rol);
}
```

**Impacto:** ?? Alta - Integridad de datos

---

### 5. **Carga Inicial de Datos de Prueba**

**Estado Actual:**
```csharp
// UsuarioMPP.cs - AsegurarDatosIniciales()
if (_repo.GetAll().Count > 0)
{
    return;
}
```

**Posible Problema:**
- ? Los datos de prueba solo se crean si el archivo XML está vacío
- ? Si se borra un archivo por error, se regeneran datos pero se pierden cambios previos
- ? En producción, no debería crearse usuarios de prueba

**Solución Recomendada:**
```csharp
private void AsegurarDatosIniciales()
{
    // Verificar si estamos en modo desarrollo
    if (!Environment.GetEnvironmentVariable("ENVIRONMENT", EnvironmentVariableTarget.User)
        ?.Equals("Development", StringComparison.OrdinalIgnoreCase) ?? false)
    {
        return; // No crear datos en producción
    }

    if (_repo.GetAll().Count > 0)
    {
        return;
    }

    _repo.SaveAll(CrearUsuariosPrueba());
}
```

**Impacto:** ?? Media - Configuración y seguridad

---

### 6. **Persistencia de Cambios en Formulario Cerrado**

**Estado Actual:**
```csharp
// FormPermisos.cs - btnSalir_Click()
private void btnSalir_Click(object sender, EventArgs e)
{
    this.Close();
}
```

**Posible Problema:**
- ? No hay confirmación si se tienen cambios sin guardar
- ? Todos los cambios se guardan inmediatamente, sin opción de "Cancelar"

**Solución Recomendada:**
```csharp
private bool _cambiosSinGuardar = false;

private void BtnAgregarRol_Click(object sender, EventArgs e)
{
    try
    {
        // ... validaciones ...
        _ctrlPermisos.CrearRol(textBoxNombreRol.Text);
        _cambiosSinGuardar = false; // Ya guardado
        // ... resto del código ...
    }
    catch (Exception ex)
    {
        _cambiosSinGuardar = true; // Marcar para verificar
    }
}

private void btnSalir_Click(object sender, EventArgs e)
{
    if (_cambiosSinGuardar)
    {
        var result = MessageBox.Show(
            "¿Deseas descartar los cambios?",
            "Confirmar", MessageBoxButtons.YesNo
        );
        if (result != DialogResult.Yes) return;
    }
    this.Close();
}
```

**Impacto:** ?? Media - Experiencia de usuario

---

### 7. **Control de Concurrencia**

**Estado Actual:** No hay control de acceso concurrente a archivos XML

**Posible Problema:**
- ? Si dos usuarios editan permisos simultáneamente, uno sobreescribe al otro
- ? Pérdida de datos sin registros de auditoría

**Solución Recomendada:**
```csharp
// Implementar lectura/escritura con locks
private static readonly object _xmlLock = new object();

public void SaveAll(List<T> lista)
{
    lock (_xmlLock)
    {
        // ... código existente ...
    }
}
```

**Impacto:** ?? Alta - Para producción con múltiples usuarios

---

### 8. **Logs y Auditoría**

**Estado Actual:** No hay registro de quién cambió qué permisos

**Ausencia Crítica:**
- ? Sin logs, imposible auditar cambios de permisos
- ? Sin historial, no se puede revertir cambios
- ? Incumple requisitos de seguridad

**Solución Recomendada:**
```csharp
public class RegistroAuditoria
{
    public int Id { get; set; }
    public int UsuarioAdminId { get; set; }
    public DateTime Fecha { get; set; }
    public string Accion { get; set; } // "CrearRol", "AsignarPermiso", etc.
    public string Detalles { get; set; }
}

// En CtrlPermisos
public void CrearRol(string nombre, int usuarioAdminId)
{
    var rol = new Rol(nombre);
    _repoRoles.Add(rol);

    RegistrarAuditoria(usuarioAdminId, "CrearRol", $"ID: {rol.Id}, Nombre: {nombre}");
}
```

**Impacto:** ?? Alta - Requisito del sistema

---

### 9. **Validación de Nombres Duplicados**

**Estado Actual:** Se permite crear roles/permisos con nombres duplicados

**Posible Problema:**
```csharp
_ctrlPermisos.CrearPermiso("AdministrarUsuarios"); // OK
_ctrlPermisos.CrearPermiso("AdministrarUsuarios"); // No hay validación
```

**Solución Recomendada:**
```csharp
public void CrearPermiso(string nombre)
{
    if (string.IsNullOrWhiteSpace(nombre))
        throw new ArgumentException("El nombre no puede estar vacío");

    // Validar duplicados
    if (_repoPermisos.GetAll().Any(p => p.Nombre.Equals(nombre, StringComparison.OrdinalIgnoreCase)))
        throw new InvalidOperationException($"Ya existe un permiso llamado '{nombre}'");

    var permiso = new PermisoSimple(nombre);
    _repoPermisos.Add(permiso);
}
```

**Impacto:** ?? Media - Integridad de datos

---

### 10. **Migración a Base de Datos**

**Estado Actual:** Sistema basado en XML (archivo plano)

**Limitaciones:**
- ? No es escalable para millones de registros
- ? No hay backup automático
- ? Sin control de transacciones
- ? Sin índices para búsquedas rápidas

**Plan Futuro:**
Crear interfaz `IRepository<T>` para abstracción:
```csharp
public interface IRepository<T> where T : IIdentificable
{
    List<T> GetAll();
    T GetById(int id);
    void Add(T objeto);
    void Update(T objeto);
    void Delete(int id);
}

// Implementaciones
public class XmlRepository<T> : IRepository<T> { }
public class SqlRepository<T> : IRepository<T> { }
```

**Impacto:** ?? Media - Para versión estable

---

## ?? Checklist de Revisión

- [ ] Probar acceso a FormPermisos sin permisos de admin
- [ ] Probar creación de roles y permisos
- [ ] Probar asignación de permisos a usuarios
- [ ] Verificar TreeViews se actualizan correctamente
- [ ] Probar persistencia (cerrar y reabrir aplicación)
- [ ] Revisar archivos XML generados en carpeta `data/`
- [ ] Probar eliminación de roles con permisos asignados
- [ ] Verificar que usuarios sin "GestionarPermisos" no ven el menú
- [ ] Probar con varios usuarios simultáneamente (si aplica)
- [ ] Revisar mensajes de error

---

## ?? Prioridades de Corrección

### ?? Crítica (Implementar Antes de Producción)
1. Validación de acceso mejorada (Punto #3)
2. Control de integridad de IDs anidados (Punto #4)
3. Auditoría de cambios (Punto #8)
4. Control de concurrencia (Punto #7)

### ?? Media (Implementar en Siguiente Sprint)
5. Optimización de carga de TreeViews (Punto #2)
6. Validación de nombres duplicados (Punto #9)
7. Gestión de datos de prueba (Punto #5)

### ?? Baja (Considerar para Futuro)
8. Gestión de cambios sin guardar (Punto #6)
9. Migración a base de datos (Punto #10)
10. Ruta de almacenamiento mejorada (Punto #1)

---

**Fecha de Revisión:** Enero 2025
**Estado:** ? Análisis completado
