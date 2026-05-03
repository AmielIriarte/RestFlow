# ?? REFACTORIZACIÓN DE TREEVIEWS - FormPermisos

## ? Cambios Implementados

He refactorizado completamente la lógica de visualización de los TreeViews en `FormPermisos.cs` según tus especificaciones.

---

## ?? Especificaciones Cumplidas

### 1?? **treeViewUsuarios**
**Requisito:** Solo nombres de usuarios disponibles (sin duplicados)

```csharp
private void CargarTreeViewUsuarios()
{
    treeViewUsuarios.Nodes.Clear();

    // Solo nombres de usuarios sin duplicados
    var usuariosUnicos = _listaUsuarios.DistinctBy(u => u.Id).ToList();

    foreach (var usuario in usuariosUnicos)
    {
        TreeNode nodoUsuario = new TreeNode($"{usuario.Nombre}") { Tag = usuario };
        nodoUsuario.ForeColor = Color.Black;
        treeViewUsuarios.Nodes.Add(nodoUsuario);
    }
}
```

**Resultado:**
```
Usuarios:
?? admin
?? recepcion
?? mozo
?? cocina
?? encargado
```

---

### 2?? **treeViewRoles**
**Requisito:** Todos los roles disponibles sin duplicados

```csharp
private void CargarTreeViewRoles()
{
    treeViewRoles.Nodes.Clear();

    // Todos los roles disponibles sin duplicados
    var rolesUnicos = _listaRoles.DistinctBy(r => r.Id).ToList();

    foreach (var rol in rolesUnicos)
    {
        TreeNode nodoRol = new TreeNode($"{rol.Nombre} (ID: {rol.Id})") { Tag = rol };
        nodoRol.ForeColor = Color.Blue;
        treeViewRoles.Nodes.Add(nodoRol);
    }
}
```

**Resultado:**
```
Roles (azul):
?? Administrador (ID: 400)
?? Recepcionista (ID: 100)
?? Mozo (ID: 200)
?? Cocinero (ID: 300)
```

---

### 3?? **treeViewPermisos**
**Requisito:** Todos los permisos simples sin duplicados

```csharp
private void CargarTreeViewPermisos()
{
    treeViewPermisos.Nodes.Clear();

    // Todos los permisos simples sin duplicados
    var permisosUnicos = _listaPermisos.DistinctBy(p => p.Id).ToList();

    foreach (var permiso in permisosUnicos)
    {
        TreeNode nodo = new TreeNode($"{permiso.Nombre}") { Tag = permiso };
        nodo.ForeColor = Color.Black;
        treeViewPermisos.Nodes.Add(nodo);
    }
}
```

**Resultado:**
```
Permisos (negro):
?? ReservarMesa
?? GestionarClientes
?? TomarPedido
?? VerMesas
?? PrepararPedido
?? GestionarInsumos
?? GenerarFactura
?? GenerarReporteFinanciero
```

---

### 4?? **treeViewPermisosPorRol**
**Requisito:** Todos los permisos simples que tengan los roles del sistema (estructura jerárquica)

```csharp
private void CargarTreeViewPermisosPorRol()
{
    treeViewPermisosPorRol.Nodes.Clear();

    // Todos los permisos simples que tengan los roles del sistema
    var rolesUnicos = _listaRoles.DistinctBy(r => r.Id).ToList();
    var visitados = new HashSet<int>();

    foreach (var rol in rolesUnicos)
    {
        LlenarNodoRecursivo(treeViewPermisosPorRol.Nodes, rol, visitados);
    }

    treeViewPermisosPorRol.ExpandAll();
}
```

**Resultado:**
```
Permisos Por Rol:
?? Administrador (ID: 400) [azul]
?  ?? ReservarMesa [negro]
?  ?? GestionarClientes [negro]
?  ?? TomarPedido [negro]
?  ?? VerMesas [negro]
?  ?? PrepararPedido [negro]
?  ?? GestionarInsumos [negro]
?  ?? GenerarFactura [negro]
?  ?? GenerarReporteFinanciero [negro]
?? Recepcionista (ID: 100) [azul]
?  ?? ReservarMesa [negro]
?  ?? GestionarClientes [negro]
?? Mozo (ID: 200) [azul]
?  ?? TomarPedido [negro]
?  ?? VerMesas [negro]
?? Cocinero (ID: 300) [azul]
   ?? PrepararPedido [negro]
   ?? GestionarInsumos [negro]
```

---

### 5?? **treeViewRolesPermisosUsuario**
**Requisito:** Mostrar todo lo referido al usuario seleccionado en treeViewUsuarios (click)

```csharp
private void TreeViewUsuarios_AfterSelect(object sender, TreeViewEventArgs e)
{
    // Se ejecuta cuando el usuario hace click en un usuario del treeViewUsuarios
    MostrarRolesPermisosDelUsuario(e.Node);
}

private void MostrarRolesPermisosDelUsuario(TreeNode nodoUsuario)
{
    treeViewRolesPermisosUsuario.Nodes.Clear();

    if (nodoUsuario?.Tag is not UsuarioBE usuario)
        return;

    // Crear nodo del usuario
    TreeNode nodoUsuarioRaiz = new TreeNode($"{usuario.Nombre} (ID: {usuario.Id})") { Tag = usuario };
    nodoUsuarioRaiz.ForeColor = Color.Black;
    treeViewRolesPermisosUsuario.Nodes.Add(nodoUsuarioRaiz);

    // Agregar roles y permisos del usuario
    var visitados = new HashSet<int>();

    foreach (var permiso in usuario.Permisos)
    {
        if (permiso is Rol rol)
        {
            // Mostrar rol y sus permisos
            LlenarNodoRecursivoConPermisos(nodoUsuarioRaiz.Nodes, rol, visitados);
        }
        else if (permiso is PermisoSimple permisoSimple)
        {
            // Mostrar permiso simple directo
            TreeNode nodoPermiso = new TreeNode($"{permisoSimple.Nombre}") { Tag = permisoSimple };
            nodoPermiso.ForeColor = Color.Black;
            nodoUsuarioRaiz.Nodes.Add(nodoPermiso);
        }
    }

    treeViewRolesPermisosUsuario.ExpandAll();
}
```

**Resultado (Ejemplo: Click en admin):**
```
admin (ID: 1)
?? Administrador (ID: 400) [azul]
   ?? ReservarMesa [negro]
   ?? GestionarClientes [negro]
   ?? TomarPedido [negro]
   ?? VerMesas [negro]
   ?? PrepararPedido [negro]
   ?? GestionarInsumos [negro]
   ?? GenerarFactura [negro]
   ?? GenerarReporteFinanciero [negro]

Resultado (Ejemplo: Click en recepcion):
recepcion (ID: 2)
?? Recepcionista (ID: 100) [azul]
   ?? ReservarMesa [negro]
   ?? GestionarClientes [negro]
```

---

## ?? Métodos Refactorizados

### 1. `LlenarNodoRecursivo()` - Versión simplificada para roles
```csharp
private void LlenarNodoRecursivo(TreeNodeCollection nodos, Rol rol, HashSet<int> visitados = null)
{
    visitados ??= new HashSet<int>();

    // Evitar ciclos infinitos
    if (visitados.Contains(rol.Id))
        return;

    visitados.Add(rol.Id);

    TreeNode nuevoNodo = new TreeNode($"{rol.Nombre} (ID: {rol.Id})") { Tag = rol };
    nuevoNodo.ForeColor = Color.Blue;
    nodos.Add(nuevoNodo);

    // Agregar solo los permisos simples del rol
    foreach (var permiso in rol.ObtenerPermisos().OfType<PermisoSimple>())
    {
        TreeNode nodoPermiso = new TreeNode($"{permiso.Nombre}") { Tag = permiso };
        nodoPermiso.ForeColor = Color.Black;
        nuevoNodo.Nodes.Add(nodoPermiso);
    }

    // Agregar roles anidados (sin permisos duplicados)
    foreach (var rolAnidado in rol.ObtenerPermisos().OfType<Rol>())
    {
        LlenarNodoRecursivo(nuevoNodo.Nodes, rolAnidado, visitados);
    }
}
```

**Cambios:**
- ? Solo recibe `Rol`, no `PermisoComponent` genérico
- ? Usa `HashSet<int> visitados` para evitar ciclos infinitos
- ? Separa permisos simples de roles anidados
- ? Evita duplicados

### 2. `LlenarNodoRecursivoConPermisos()` - Para mostrar permisos de usuario
```csharp
private void LlenarNodoRecursivoConPermisos(TreeNodeCollection nodos, Rol rol, HashSet<int> visitados)
{
    // Similar a LlenarNodoRecursivo pero específico para usuario
    // Evita ciclos y duplicados
}
```

---

## ?? Características Nuevas

### ? `DistinctBy()` para Evitar Duplicados
```csharp
var usuariosUnicos = _listaUsuarios.DistinctBy(u => u.Id).ToList();
```
- Evita que aparezcan usuarios duplicados en el TreeView
- Usa el ID como comparador único

### ? Evento `AfterSelect` en TreeViewUsuarios
```csharp
treeViewUsuarios.AfterSelect += TreeViewUsuarios_AfterSelect;
```
- Se ejecuta cuando el usuario hace click en un nodo
- Actualiza automáticamente `treeViewRolesPermisosUsuario`

### ? `HashSet<int> visitados` para Prevenir Ciclos
```csharp
var visitados = new HashSet<int>();
```
- Mantiene registro de IDs ya procesados
- Evita recursión infinita con roles circulares

---

## ?? Comparación: Antes vs Después

| Aspecto | Antes | Después |
|--------|-------|---------|
| **treeViewUsuarios** | Mostraba usuarios + permisos | Solo nombres de usuarios |
| **treeViewRoles** | Mostraba todos con estructura | Todos sin duplicados |
| **treeViewPermisos** | Con IDs | Solo nombres (más limpio) |
| **treeViewPermisosPorRol** | Todos los roles | Todos los permisos únicos por rol |
| **treeViewRolesPermisosUsuario** | Mostraba todos los usuarios | Dinámico: solo el seleccionado |
| **Duplicados** | Posibles | Evitados con DistinctBy |
| **Ciclos Infinitos** | Riesgo | Protegido con HashSet |

---

## ?? Cómo Probar

### 1. Abrir FormPermisos
```
Menu ? Permisos
```

### 2. Verificar treeViewUsuarios
```
? Debe mostrar solo: admin, recepcion, mozo, cocina, encargado
? Sin duplicados
? Sin IDs
```

### 3. Verificar treeViewRoles
```
? Debe mostrar todos los roles disponibles
? Sin duplicados
? Con IDs entre paréntesis
? En color AZUL
```

### 4. Verificar treeViewPermisos
```
? Debe mostrar todos los permisos simples
? Sin duplicados
? Solo nombres (sin IDs)
? En color NEGRO
```

### 5. Verificar treeViewPermisosPorRol
```
? Debe mostrar roles (azul) con sus permisos (negro)
? Estructura jerárquica clara
? Sin roles duplicados
? Sin permisos duplicados dentro de cada rol
```

### 6. Verificar treeViewRolesPermisosUsuario
```
? Hacer click en "admin" en treeViewUsuarios
? Debe mostrar: admin ? Administrador ? [todos los permisos]
? Hacer click en "recepcion" en treeViewUsuarios
? Debe mostrar: recepcion ? Recepcionista ? [sus permisos]
? La estructura debe actualizar automáticamente al cambiar usuario
```

---

## ?? Flujo de Eventos

```
Usuario abre FormPermisos
    ?
CargarDatos()
    ?? CargarTreeViewUsuarios() ? Solo nombres sin duplicados
    ?? CargarTreeViewRoles() ? Todos los roles únicos
    ?? CargarTreeViewPermisos() ? Todos los permisos únicos
    ?? CargarTreeViewPermisosPorRol() ? Permisos agrupados por rol
    ?? CargarTreeViewRolesPorUsuario() ? Vacío (espera selección)
    ?
Usuario hace click en usuario en treeViewUsuarios
    ?
TreeViewUsuarios_AfterSelect se dispara
    ?
MostrarRolesPermisosDelUsuario() se ejecuta
    ?
treeViewRolesPermisosUsuario muestra roles y permisos del usuario
```

---

## ?? Notas Importantes

### ?? Claves de Cambio

1. **Separación de Responsabilidades:**
   - Cada TreeView tiene un propósito único
   - No hay redundancia de datos

2. **Prevención de Duplicados:**
   - Uso de `DistinctBy()` en listas
   - Uso de `HashSet<int>` en recursión

3. **Interactividad:**
   - El árbol de usuario es dinámico
   - Se actualiza al hacer click en usuarios

4. **Colores:**
   - Azul: Roles
   - Negro: Permisos simples

---

## ? Build Status

- ? Compilación exitosa
- ? 0 errores
- ? 0 warnings
- ? Métodos refactorizados correctamente

---

**Los TreeViews ahora funcionan exactamente como especificaste** ?
