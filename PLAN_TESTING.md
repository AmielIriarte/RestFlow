# Plan de Testing - Sistema de Permisos

## ?? Casos de Prueba

### 1. Autenticación y Acceso

#### TC-001: Login Exitoso como Admin
**Pasos:**
1. Ejecutar aplicación
2. Ingresar usuario: `admin`
3. Ingresar clave: `admin`
4. Hacer clic en "Ingresar"

**Resultado Esperado:**
- ? Se abre FormMenuPrincipal
- ? Menú "Permisos" está visible
- ? Mensaje de bienvenida muestra "Administrador"

**Resultado Actual:** _Pendiente de prueba_

---

#### TC-002: Login sin Acceso a Permisos
**Pasos:**
1. Ejecutar aplicación
2. Ingresar usuario: `recepcion`
3. Ingresar clave: `recepcion`
4. Hacer clic en "Ingresar"

**Resultado Esperado:**
- ? Se abre FormMenuPrincipal
- ? Menú "Permisos" está **oculto**
- ? Mensaje muestra solo "Recepcionista"

**Resultado Actual:** _Pendiente de prueba_

---

#### TC-003: Acceso a FormPermisos sin Permisos
**Pasos:**
1. Loguearse como `recepcion`
2. Intentar acceder a FormPermisos por inyección de URL (si aplica)
3. O presionar botón Permisos (no debería existir)

**Resultado Esperado:**
- ? No se puede acceder al formulario
- ? Se muestra error "Acceso Denegado"
- ? FormPermisos se cierra

**Resultado Actual:** _Pendiente de prueba_

---

### 2. Gestión de Roles

#### TC-004: Crear Rol Nuevo
**Pasos:**
1. Loguearse como admin
2. Abrir FormPermisos
3. En GroupBox "Rol":
   - Dejar ID vacío (auto-asignado)
   - Ingresar nombre: "Gerente"
   - Hacer clic "Agregar"

**Resultado Esperado:**
- ? Mensaje: "Rol creado correctamente"
- ? TreeView "Roles" muestra "Gerente (ID: xxx)"
- ? Campos se limpian
- ? En archivo `data/Rol.xml` aparece nuevo rol

**Resultado Actual:** _Pendiente de prueba_

---

#### TC-005: Actualizar Nombre de Rol
**Pasos:**
1. En TreeView "Roles", hacer clic en "Gerente"
2. El ID debe aparecer en TextBox "Id Rol"
3. Cambiar nombre a "Gerente_Principal"
4. Hacer clic "Modificar"

**Resultado Esperado:**
- ? Mensaje: "Rol actualizado correctamente"
- ? TreeView muestra nuevo nombre
- ? Archivo XML actualizado

**Resultado Actual:** _Pendiente de prueba_

---

#### TC-006: Eliminar Rol
**Pasos:**
1. En TextBox "Id Rol", ingresar ID del rol a eliminar
2. Hacer clic "Eliminar"
3. Confirmar eliminación

**Resultado Esperado:**
- ? Mensaje de confirmación aparece
- ? Mensaje: "Rol eliminado correctamente"
- ? Rol desaparece de TreeView "Roles"
- ? Archivo XML actualizado

**Resultado Actual:** _Pendiente de prueba_

---

### 3. Gestión de Permisos

#### TC-007: Crear Permiso Nuevo
**Pasos:**
1. En GroupBox "Permiso":
   - Dejar ID vacío
   - Ingresar nombre: "CrearReporte"
   - Hacer clic "Agregar"

**Resultado Esperado:**
- ? Mensaje: "Permiso creado correctamente"
- ? TreeView "Permisos" muestra "CrearReporte (ID: xxx)"
- ? En `data/PermisoSimple.xml` aparece nuevo permiso

**Resultado Actual:** _Pendiente de prueba_

---

#### TC-008: Crear Permiso Duplicado
**Pasos:**
1. Intentar crear otro permiso con nombre "CrearReporte"

**Resultado Esperado:**
- ? Se debe mostrar error (si está implementada validación)
- ? O se crea pero genera confusión

**Nota:** Este escenario **no está validado** actualmente. Considerar agregar validación.

**Resultado Actual:** _Pendiente de prueba_

---

#### TC-009: Eliminar Permiso
**Pasos:**
1. En TextBox "Id Permiso", ingresar ID del permiso
2. Hacer clic "Eliminar"
3. Confirmar

**Resultado Esperado:**
- ? Permiso eliminado
- ? Desaparece de TreeView "Permisos"
- ? Se actualiza `data/PermisoSimple.xml`

**Resultado Actual:** _Pendiente de prueba_

---

### 4. Asignación de Permisos a Roles

#### TC-010: Asignar Permiso a Rol
**Pasos:**
1. En TreeView "Permisos Por Rol", seleccionar un rol
2. Seleccionar un permiso del TreeView "Permisos"
3. Hacer clic en botón "Asociar Permiso a Rol" (si existe)

**Nota:** Este botón **no está implementado** en la UI actual.

**Resultado Esperado:**
- ? Permiso aparece bajo el rol en TreeView
- ? Archivo `data/Rol.xml` actualizado con nuevo permiso

**Resultado Actual:** _Funcionalidad no implementada en UI_

---

#### TC-011: Eliminar Permiso de Rol
**Pasos:**
1. En TreeView "Permisos Por Rol", seleccionar un permiso bajo un rol
2. Hacer clic "Eliminar Permiso de Rol"

**Nota:** Este botón **no está implementado** en la UI actual.

**Resultado Esperado:**
- ? Permiso se elimina del rol
- ? Archivo actualizado

**Resultado Actual:** _Funcionalidad no implementada en UI_

---

### 5. Asignación de Roles a Usuarios

#### TC-012: Asignar Rol a Usuario
**Pasos:**
1. En TreeView "Roles/Permisos por Usuario", seleccionar usuario
2. Seleccionar rol del TreeView "Roles"
3. Hacer clic en botón "Asociar Rol a Usuario" (si existe)

**Nota:** Este botón **no está implementado** en la UI actual.

**Resultado Esperado:**
- ? Rol aparece bajo el usuario
- ? Usuario ahora tiene todos los permisos del rol
- ? Archivo `data/UsuarioBE.xml` actualizado

**Resultado Actual:** _Funcionalidad no implementada en UI_

---

#### TC-013: Quitar Rol de Usuario
**Pasos:**
1. En TreeView "Roles/Permisos por Usuario", seleccionar rol bajo usuario
2. Hacer clic "Quitar Rol a Usuario"

**Nota:** Este botón **no está implementado** en la UI actual.

**Resultado Esperado:**
- ? Rol se elimina del usuario
- ? Usuario pierde todos los permisos del rol
- ? Archivo actualizado

**Resultado Actual:** _Funcionalidad no implementada en UI_

---

### 6. Persistencia

#### TC-014: Persistencia de Datos
**Pasos:**
1. Crear un rol nuevo "TestRol"
2. Agregar un permiso "TestPermiso"
3. Cerrar aplicación
4. Reabrir aplicación
5. Loguearse como admin
6. Abrir FormPermisos

**Resultado Esperado:**
- ? "TestRol" sigue presente
- ? "TestPermiso" sigue presente
- ? Los datos se guardaron correctamente en XML

**Resultado Actual:** _Pendiente de prueba_

---

#### TC-015: Verificar Archivos XML Generados
**Pasos:**
1. Navegar a: `C:\Users\amiel\Visual Studio Proyects\RestFlow\data\`
2. Verificar archivos generados:
   - `UsuarioBE.xml`
   - `Rol.xml`
   - `PermisoSimple.xml`

**Resultado Esperado:**
- ? Existen carpeta `data/`
- ? Archivos XML bien formados
- ? Contienen estructura correcta

**Resultado Actual:** _Pendiente de prueba_

---

### 7. Validaciones

#### TC-016: Crear Rol sin Nombre
**Pasos:**
1. Dejar TextBox "Nombre Rol" vacío
2. Hacer clic "Agregar"

**Resultado Esperado:**
- ? Mensaje de error: "El nombre del rol no puede estar vacío"
- ? No se crea el rol

**Resultado Actual:** _Pendiente de prueba_

---

#### TC-017: Modificar Rol sin ID
**Pasos:**
1. Dejar TextBox "Id Rol" vacío
2. Ingresar nombre nuevo
3. Hacer clic "Modificar"

**Resultado Esperado:**
- ? Mensaje de error: "Debe seleccionar un rol válido"
- ? Rol no se modifica

**Resultado Actual:** _Pendiente de prueba_

---

#### TC-018: Limpiar Formulario
**Pasos:**
1. Rellenar varios campos
2. Hacer clic botón "Limpiar"

**Resultado Esperado:**
- ? Todos los TextBox quedan vacíos
- ? Todos los CheckBox desactivados
- ? TreeViews se mantienen igual

**Resultado Actual:** _Pendiente de prueba_

---

### 8. Permisos de Usuario

#### TC-019: Verificar Permisos de Admin
**Pasos:**
1. Loguearse como admin
2. Verificar que tiene todos estos permisos:
   - ReservarMesa
   - GenerarFactura
   - PrepararPedido
   - GenerarReporteFinanciero
   - GestionarPermisos

**Resultado Esperado:**
- ? En mensaje de bienvenida: "Roles activos: Administrador"
- ? Todos los menús visibles
- ? Acceso a FormPermisos

**Resultado Actual:** _Pendiente de prueba_

---

#### TC-020: Verificar Permisos de Recepcionista
**Pasos:**
1. Loguearse como recepcion
2. Verificar permisos:

**Resultado Esperado:**
- ? Rol: "Recepcionista"
- ? Permisos: ReservarMesa, GestionarClientes
- ? Menú Permisos: **Oculto**
- ? Menú Facturas: Oculto
- ? Menú Cocina: Oculto
- ? Menú Reportes: Oculto

**Resultado Actual:** _Pendiente de prueba_

---

### 9. Manejo de Errores

#### TC-021: Error al Cargar Datos Corruptos
**Pasos:**
1. Editar manualmente `data/Rol.xml` para que sea inválido (XML malformado)
2. Abrir FormPermisos

**Resultado Esperado:**
- ? Se muestra mensaje de error descriptivo
- ? Aplicación no se bloquea
- ? Permite intentar nuevamente

**Resultado Actual:** _Pendiente de prueba_

---

#### TC-022: Eliminar y Revertir
**Pasos:**
1. Crear rol "Testing"
2. Hacer backup de `data/Rol.xml`
3. Eliminar el rol
4. Restaurar backup
5. Reabrir FormPermisos

**Resultado Esperado:**
- ? Rol "Testing" reaparece
- ? No hay corrupción de datos
- ? Sistema es resiliente

**Resultado Actual:** _Pendiente de prueba_

---

## ?? Resultados Resumidos

| # | Caso de Prueba | Estado | Observaciones |
|----|---|---|---|
| TC-001 | Login Admin | ? Pendiente | |
| TC-002 | Login Recepcionista | ? Pendiente | |
| TC-003 | Acceso Denegado | ? Pendiente | |
| TC-004 | Crear Rol | ? Pendiente | |
| TC-005 | Actualizar Rol | ? Pendiente | |
| TC-006 | Eliminar Rol | ? Pendiente | |
| TC-007 | Crear Permiso | ? Pendiente | |
| TC-008 | Permiso Duplicado | ? Pendiente | No validado |
| TC-009 | Eliminar Permiso | ? Pendiente | |
| TC-010 | Asignar Permiso a Rol | ? No Implementado | Faltan botones en UI |
| TC-011 | Eliminar Permiso de Rol | ? No Implementado | Faltan botones en UI |
| TC-012 | Asignar Rol a Usuario | ? No Implementado | Faltan botones en UI |
| TC-013 | Quitar Rol de Usuario | ? No Implementado | Faltan botones en UI |
| TC-014 | Persistencia | ? Pendiente | |
| TC-015 | Archivos XML | ? Pendiente | |
| TC-016 | Validación Rol Vacío | ? Pendiente | |
| TC-017 | Validación ID Vacío | ? Pendiente | |
| TC-018 | Limpiar Formulario | ? Pendiente | |
| TC-019 | Permisos Admin | ? Pendiente | |
| TC-020 | Permisos Recepcionista | ? Pendiente | |
| TC-021 | Error Datos Corruptos | ? Pendiente | |
| TC-022 | Revertir Cambios | ? Pendiente | |

---

## ?? Funcionalidad No Implementada en UI

Los siguientes botones/funcionalidades existen en `CtrlPermisos` pero **no están conectados en FormPermisos.Designer.cs**:

- ? Botón "Asociar Permiso a Rol"
- ? Botón "Quitar Permiso de Rol"
- ? Botón "Asociar Rol a Usuario"
- ? Botón "Desasociar Rol de Usuario"
- ? Botón "Agregar Permiso a Usuario"
- ? Botón "Quitar Permiso a Usuario"

**Recomendación:** Implementar event handlers para estos botones si se desea funcionalidad completa.

---

## ?? Notas de Testing

1. **Ruta de archivos XML:** `C:\Users\amiel\Visual Studio Proyects\RestFlow\bin\Debug\net8.0-windows\data\`
2. **Usuarios de prueba preconfigurados:**
   - admin/admin ? Administrador
   - recepcion/recepcion ? Recepcionista
   - mozo/mozo ? Mozo
   - cocina/cocina ? Cocinero
   - encargado/encargado ? Recepcionista + Mozo

3. **Para resetear datos:** Eliminar archivos en carpeta `data/`
4. **Logs esperados:** Se pueden ver en excepciones de `CtrlPermisos` si hay errores

---

**Fecha:** Enero 2025
**Estado:** Plan de testing preparado, listo para ejecutar
