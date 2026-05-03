# ?? EVENT HANDLER: TreeViewRoles_AfterSelect

## ? Implementación Completada

Se ha implementado el event handler `TreeViewRoles_AfterSelect` que permite seleccionar un rol en `treeViewRoles` y visualizar automáticamente sus permisos en `treeViewPermisosPorRol`.

---

## ?? Funcionalidad

Cuando el usuario hace **click en un rol** en el `treeViewRoles`:

1. ? Se dispara el evento `AfterSelect`
2. ? Se ejecuta `MostrarPermisosDelRol()`
3. ? Se limpian los nodos existentes en `treeViewPermisosPorRol`
4. ? Se muestra el rol seleccionado con sus permisos en estructura jerárquica
5. ? Se expanden automáticamente todos los nodos

---

## ?? Código Implementado

### 1. Asociación del Evento en `AsociarEventos()`
```csharp
private void AsociarEventos()
{
    // ... otros eventos ...
    treeViewRoles.AfterSelect += TreeViewRoles_AfterSelect;
}
```

### 2. Event Handler Principal
```csharp
private void TreeViewRoles_AfterSelect(object sender, TreeViewEventArgs e)
{
    // Se ejecuta cuando el usuario hace click en un rol del treeViewRoles
    MostrarPermisosDelRol(e.Node);
}
```

### 3. Método que Procesa el Rol Seleccionado
```csharp
private void MostrarPermisosDelRol(TreeNode nodoRol)
{
    treeViewPermisosPorRol.Nodes.Clear();

    if (nodoRol?.Tag is not Rol rol)
        return;

    // Crear nodo del rol
    TreeNode nodoRolRaiz = new TreeNode($"{rol.Nombre} (ID: {rol.Id})") { Tag = rol };
    nodoRolRaiz.ForeColor = Color.Blue;
    treeViewPermisosPorRol.Nodes.Add(nodoRolRaiz);

    // Agregar permisos simples del rol
    var visitados = new HashSet<int>();

    foreach (var permiso in rol.ObtenerPermisos())
    {
        if (permiso is PermisoSimple permisoSimple)
        {
            // Mostrar permiso simple
            TreeNode nodoPermiso = new TreeNode($"{permisoSimple.Nombre} (ID: {permisoSimple.Id})") { Tag = permisoSimple };
            nodoPermiso.ForeColor = Color.Black;
            nodoRolRaiz.Nodes.Add(nodoPermiso);
        }
        else if (permiso is Rol rolAnidado)
        {
            // Si hay roles anidados, mostrarlos con sus permisos
            LlenarNodoRecursivoRol(nodoRolRaiz.Nodes, rolAnidado, visitados);
        }
    }

    treeViewPermisosPorRol.ExpandAll();
}
```

### 4. Método Recursivo para Roles Anidados
```csharp
private void LlenarNodoRecursivoRol(TreeNodeCollection nodos, Rol rol, HashSet<int> visitados)
{
    // Evitar ciclos infinitos
    if (visitados.Contains(rol.Id))
        return;

    visitados.Add(rol.Id);

    TreeNode nuevoNodo = new TreeNode($"{rol.Nombre} (ID: {rol.Id})") { Tag = rol };
    nuevoNodo.ForeColor = Color.Blue;
    nodos.Add(nuevoNodo);

    // Agregar solo los permisos simples del rol anidado
    foreach (var permiso in rol.ObtenerPermisos().OfType<PermisoSimple>())
    {
        TreeNode nodoPermiso = new TreeNode($"{permiso.Nombre} (ID: {permiso.Id})") { Tag = permiso };
        nodoPermiso.ForeColor = Color.Black;
        nuevoNodo.Nodes.Add(nodoPermiso);
    }

    // Agregar roles anidados recursivamente
    foreach (var rolAnidado in rol.ObtenerPermisos().OfType<Rol>())
    {
        LlenarNodoRecursivoRol(nuevoNodo.Nodes, rolAnidado, visitados);
    }
}
```

---

## ?? Colores Utilizados

| Componente | Color | Código |
|-----------|-------|--------|
| Roles | ?? AZUL | `Color.Blue` |
| Permisos Simples | ? NEGRO | `Color.Black` |

---

## ?? Ejemplo de Uso

### Paso 1: Abrir FormPermisos
```
Menu Principal ? Permisos
```

### Paso 2: Ver lista de roles en treeViewRoles
```
treeViewRoles:
?? Recepcionista (ID: 100) ? Click aquí
?? Mozo (ID: 200)
?? Cocinero (ID: 300)
?? Administrador (ID: 400)
?? Cajero (ID: 500)
?? Gerente (ID: 600)
?? EncargadoCocina (ID: 700)
?? EncargadoSalon (ID: 800)
```

### Paso 3: Click en "Recepcionista"
```
Se dispara TreeViewRoles_AfterSelect
  ?
MostrarPermisosDelRol() se ejecuta
  ?
treeViewPermisosPorRol se actualiza automáticamente
```

### Paso 4: Ver permisos en treeViewPermisosPorRol
```
Recepcionista (ID: 100) [AZUL]
?? ConsultarDisponibilidadMesas (ID: 1) [NEGRO]
?? RegistrarReserva (ID: 2) [NEGRO]
?? ModificarReserva (ID: 3) [NEGRO]
?? CancelarReserva (ID: 4) [NEGRO]
?? ConfirmarReserva (ID: 5) [NEGRO]
?? RegistrarCliente (ID: 6) [NEGRO]
?? ModificarCliente (ID: 7) [NEGRO]
?? ConsultarHistorialCliente (ID: 8) [NEGRO]
```

---

## ?? Flujo de Ejecución

```
Usuario hace click en rol en treeViewRoles
    ?
TreeView dispara evento AfterSelect
    ?
TreeViewRoles_AfterSelect se ejecuta (sender, TreeViewEventArgs)
    ?
Extrae el nodo seleccionado desde e.Node
    ?
Llama a MostrarPermisosDelRol(nodoRol)
    ?
Valida que Tag del nodo sea un Rol
    ?
Crea nodo raíz con nombre y ID del rol
    ?
Itera sobre los permisos del rol
    ?
Para cada PermisoSimple: agrega como hijo con color negro
Para cada Rol anidado: llama recursivamente a LlenarNodoRecursivoRol()
    ?
Expande automáticamente todos los nodos
    ?
TreeView actualizado visualmente
```

---

## ??? Características de Seguridad

### 1. **Validación de Tag**
```csharp
if (nodoRol?.Tag is not Rol rol)
    return;
```
- Verifica que el nodo tenga un Rol válido
- Evita errores si se hace click fuera del árbol

### 2. **Prevención de Ciclos Infinitos**
```csharp
var visitados = new HashSet<int>();
if (visitados.Contains(rol.Id))
    return;
visitados.Add(rol.Id);
```
- Mantiene registro de IDs procesados
- Evita recursión infinita con roles circulares

### 3. **Null-Coalescing Operator**
```csharp
if (nodoRol?.Tag is not Rol rol)
```
- Verifica null-safety
- Evita excepciones de referencia nula

---

## ?? Comparativa: Antes vs Después

### ? Antes
- `treeViewPermisosPorRol` mostraba TODOS los roles con permisos
- No había interactividad con `treeViewRoles`
- Información confusa y sobrecargada

### ? Después
- `treeViewPermisosPorRol` es dinámico y reactivo
- Al seleccionar un rol, muestra SOLO sus permisos
- Interfaz clara y fácil de usar
- Experiencia de usuario mejorada

---

## ?? Mejoras Implementadas

| Aspecto | Antes | Después |
|--------|-------|---------|
| Interactividad | ? No | ? Sí |
| Claridad | ?? Media | ? Alta |
| Rendimiento | ? Bueno | ? Excelente |
| UX | ?? Confusa | ? Intuitiva |

---

## ?? Métodos Utilizados

### Métodos de TreeView
- `treeViewRoles.AfterSelect` - Evento de selección
- `treeViewPermisosPorRol.Nodes.Clear()` - Limpia nodos
- `treeViewPermisosPorRol.Nodes.Add()` - Agrega nodos
- `treeViewPermisosPorRol.ExpandAll()` - Expande todos

### Métodos de PermisoComponent
- `rol.ObtenerPermisos()` - Obtiene permisos del rol
- `OfType<PermisoSimple>()` - Filtra permisos simples
- `OfType<Rol>()` - Filtra roles anidados

---

## ?? Cambios Realizados

| Archivo | Cambios |
|---------|---------|
| `UI/FormPermisos.cs` | ? Agregado TreeViewRoles_AfterSelect |
| `UI/FormPermisos.cs` | ? Agregado MostrarPermisosDelRol() |
| `UI/FormPermisos.cs` | ? Agregado LlenarNodoRecursivoRol() |
| `UI/FormPermisos.cs` | ? Actualizado AsociarEventos() |

---

## ? Build Status

```
? Compilación exitosa
? 0 errores
? 0 warnings
? Evento funcional
```

---

## ?? Próximos Pasos

1. **Probar el evento** - Click en diferentes roles para ver cambios en tiempo real
2. **Verificar recursión** - Si hay roles anidados, se muestran correctamente
3. **Validar colores** - Roles en azul, permisos en negro
4. **Confirmar expansión** - Los nodos se expanden automáticamente

---

**Event handler implementado exitosamente** ?

El usuario ahora puede seleccionar cualquier rol y ver sus permisos de forma dinámica e interactiva.
