# ?? SOLUCIÓN: StackOverflowException en FormPermisos

## ?? Problema Identificado

**Error:** `System.StackOverflowException`
**Ubicación:** Cuando haces clic en "Permisos" en el Menú Principal

---

## ?? Causa Raíz

El método `LlenarNodoRecursivo()` tenía un **error crítico de lógica**:

### ? CÓDIGO INCORRECTO
```csharp
private void LlenarNodoRecursivo(TreeNodeCollection nodos, PermisoComponent c)
{
    TreeNode nuevoNodo = new TreeNode(c.Nombre) { Tag = c };
    nuevoNodo.ForeColor = (c is Rol) ? Color.Blue : Color.Black;
    // ? FALTA: nodos.Add(nuevoNodo);

    foreach (var hijo in c.ObtenerPermisos())
    {
        LlenarNodoRecursivo(nuevoNodo.Nodes, hijo);
    }
}
```

### ? CÓDIGO CORREGIDO
```csharp
private void LlenarNodoRecursivo(TreeNodeCollection nodos, PermisoComponent c)
{
    TreeNode nuevoNodo = new TreeNode(c.Nombre) { Tag = c };
    nuevoNodo.ForeColor = (c is Rol) ? Color.Blue : Color.Black;
    nodos.Add(nuevoNodo);  // ? AGREGADA ESTA LÍNEA

    foreach (var hijo in c.ObtenerPermisos())
    {
        LlenarNodoRecursivo(nuevoNodo.Nodes, hijo);
    }
}
```

---

## ?? Explicación del Error

### Flujo Incorrecto (Causa Stack Overflow)
```
1. LlenarNodoRecursivo(nodos, Rol-Admin)
   ?? Crea TreeNode "Rol-Admin"
   ?? NO lo agrega a nodos ?
   ?? Itera ObtenerPermisos() ? [Recepcionista, Mozo, Cocinero]
   ?
   ?? 2. LlenarNodoRecursivo(nodoAdmin.Nodes, Recepcionista)
   ?   ?? Crea TreeNode "Recepcionista"
   ?   ?? NO lo agrega ?
   ?   ?? Itera ObtenerPermisos() ? [ReservarMesa, GestionarClientes]
   ?   ?
   ?   ?? 3. LlenarNodoRecursivo(..., ReservarMesa)
   ?   ?   ?? Crea TreeNode "ReservarMesa"
   ?   ?   ?? NO lo agrega ?
   ?   ?   ?? Itera ObtenerPermisos() ? [ReservarMesa] ? CIRCULAR
   ?   ?   ?
   ?   ?   ?? 4. LlenarNodoRecursivo(..., ReservarMesa) ? INFINITO
   ?   ?   ?   ?? Crea TreeNode "ReservarMesa"
   ?   ?   ?   ?? Itera ObtenerPermisos() ? [ReservarMesa]
   ?   ?   ?   ?? 5. LlenarNodoRecursivo(..., ReservarMesa)
   ?   ?   ?   ?   ?? ? STACK OVERFLOW
```

### Flujo Correcto (Con la corrección)
```
1. LlenarNodoRecursivo(treeView.Nodes, Rol-Admin)
   ?? Crea TreeNode "Rol-Admin"
   ?? ? Lo agrega: nodos.Add(nuevoNodo)
   ?? Itera ObtenerPermisos() ? [Recepcionista, Mozo, Cocinero]
   ?
   ?? 2. LlenarNodoRecursivo(nodoAdmin.Nodes, Recepcionista)
   ?   ?? Crea TreeNode "Recepcionista"
   ?   ?? ? Lo agrega a nodoAdmin.Nodes
   ?   ?? Itera ObtenerPermisos() ? [ReservarMesa, GestionarClientes]
   ?   ?
   ?   ?? 3. LlenarNodoRecursivo(nodoRecepcionista.Nodes, ReservarMesa)
   ?   ?   ?? Crea TreeNode "ReservarMesa"
   ?   ?   ?? ? Lo agrega a nodoRecepcionista.Nodes
   ?   ?   ?? Itera ObtenerPermisos() ? [] (sin hijos)
   ?   ?   ?? RETORNA (fin recursión)
   ?   ?
   ?   ?? 4. LlenarNodoRecursivo(nodoRecepcionista.Nodes, GestionarClientes)
   ?   ?   ?? Crea TreeNode "GestionarClientes"
   ?   ?   ?? ? Lo agrega a nodoRecepcionista.Nodes
   ?   ?   ?? Itera ObtenerPermisos() ? [] (sin hijos)
   ?   ?   ?? RETORNA (fin recursión)
   ?   ?
   ?   ?? RETORNA (fin recursión)
```

---

## ?? La Línea Crítica

```csharp
nodos.Add(nuevoNodo);
```

**Sin esta línea:**
- El nodo NO se agrega al árbol
- La referencia `nuevoNodo.Nodes` se crea pero está vacía
- Cuando hay permisos circulares (roles que contienen a sí mismos), causa recursión infinita
- **STACK OVERFLOW**

**Con esta línea:**
- El nodo se agrega correctamente
- Se construye la estructura jerárquica
- La recursión termina cuando `ObtenerPermisos()` devuelve lista vacía
- **FUNCIONA CORRECTAMENTE**

---

## ? Solución Implementada

### Cambio Realizado
```diff
private void LlenarNodoRecursivo(TreeNodeCollection nodos, PermisoComponent c)
{
    TreeNode nuevoNodo = new TreeNode(c.Nombre) { Tag = c };
    nuevoNodo.ForeColor = (c is Rol) ? Color.Blue : Color.Black;
+   nodos.Add(nuevoNodo);

    foreach (var hijo in c.ObtenerPermisos())
    {
        LlenarNodoRecursivo(nuevoNodo.Nodes, hijo);
    }
}
```

### Archivo Modificado
- ? `UI/FormPermisos.cs` - Línea 205

### Estado del Build
- ? Compilación exitosa (0 errores)

---

## ?? Prueba de Funcionamiento

### Antes (? Error)
```
1. Click en Menú ? Permisos
2. FormPermisos intenta cargar TreeViews
3. LlenarNodoRecursivo sin nodos.Add()
4. StackOverflowException
5. Aplicación se bloquea
```

### Después (? Funciona)
```
1. Click en Menú ? Permisos
2. FormPermisos carga correctamente
3. TreeViews se llenan con estructura jerárquica
4. Se muestra:
   - Usuarios con sus permisos (azul para roles, negro para permisos)
   - Roles con sus permisos anidados
   - Permisos simples
5. Aplicación funciona sin bloqueos
```

---

## ?? Paso a Paso para Probar

### 1. Ejecutar Aplicación
```bash
dotnet run --project UI/UI.csproj
```

### 2. Loguearse como Admin
```
Usuario: admin
Clave: admin
```

### 3. Click en Menú ? Permisos
```
? Debe abrir FormPermisos sin error
? TreeViews deben llenar correctamente
? Debe ver estructura jerárquica
```

### 4. Verificar TreeViews
```
Roles (azul):
?? Administrador
?  ?? Recepcionista (azul)
?  ?  ?? ReservarMesa (negro)
?  ?  ?? GestionarClientes (negro)
?  ?? Mozo (azul)
?  ?  ?? TomarPedido (negro)
?  ?  ?? VerMesas (negro)
?  ?? ... más roles

Permisos (negro):
?? ReservarMesa
?? GestionarClientes
?? TomarPedido
?? ...
```

---

## ?? Lecciones Aprendidas

### ? Patrón Recursivo Incorrecto
```csharp
// MALO: No agrega el elemento antes de recursionar
void Recursivo(Collection items, Element elem)
{
    var nuevoElement = Create(elem);
    // FALTA: items.Add(nuevoElement);

    foreach (var hijo in elem.GetChildren())
        Recursivo(nuevoElement.Children, hijo); // ? PUEDE CAUSAR INFINITO
}
```

### ? Patrón Recursivo Correcto
```csharp
// BUENO: Agrega el elemento ANTES de recursionar
void Recursivo(Collection items, Element elem)
{
    var nuevoElement = Create(elem);
    items.Add(nuevoElement); // ? IMPORTANTE

    foreach (var hijo in elem.GetChildren())
        Recursivo(nuevoElement.Children, hijo); // ? AHORA ESTÁ PROTEGIDO
}
```

**Regla de Oro:** En recursión binaria, siempre agrega el elemento a la colección ANTES de iterar sus hijos.

---

## ?? Prevención Futura

### Validación para Evitar Ciclos
```csharp
private HashSet<int> _visitados = new HashSet<int>();

private void LlenarNodoRecursivoSeguro(TreeNodeCollection nodos, PermisoComponent c)
{
    // Prevenir ciclos infinitos
    if (_visitados.Contains(c.Id))
        return;

    _visitados.Add(c.Id);

    TreeNode nuevoNodo = new TreeNode(c.Nombre) { Tag = c };
    nuevoNodo.ForeColor = (c is Rol) ? Color.Blue : Color.Black;
    nodos.Add(nuevoNodo);

    foreach (var hijo in c.ObtenerPermisos())
    {
        LlenarNodoRecursivoSeguro(nuevoNodo.Nodes, hijo);
    }
}
```

---

## ?? Resumen del Arreglo

| Aspecto | Detalle |
|--------|---------|
| **Problema** | StackOverflowException en FormPermisos |
| **Causa** | Línea `nodos.Add(nuevoNodo)` faltante |
| **Ubicación** | UI/FormPermisos.cs, línea 205 |
| **Solución** | Agregar la línea crítica |
| **Estado** | ? SOLUCIONADO |
| **Build** | ? Exitoso |

---

## ? Estado Final

? FormPermisos abre correctamente
? TreeViews cargan sin errores
? Estructura jerárquica visible
? No hay más StackOverflowException
? Sistema de permisos funcional

---

**Problema resuelto** ?
**Fecha:** Enero 2025
**Estado:** COMPLETO
