# 📝 TP06 – ToDo List (ASP.NET Core MVC)

Aplicación web **ASP.NET Core MVC** para gestionar tareas con usuarios, sesiones y base de datos.  
Permite **crear, editar, finalizar, eliminar (borrado lógico), restaurar y compartir** tareas con múltiples usuarios.  
Incluye **listas de tareas** y **campos de auditoría** (fechas de creación, modificación y eliminación).

---

## ✨ Features principales

### 🔐 Autenticación
- Registro de usuario con validación de username único.
- Inicio y cierre de sesión.
- Sesiones persistentes usando **Session**.

### ✅ Gestión de tareas
- 📋 Listado de tareas activas del usuario.  
- ➕ Crear nuevas tareas.  
- ✏️ Editar tareas existentes.  
- ✔️ Marcar como finalizadas.  
- 🗑️ Eliminar con **borrado lógico** y restaurar desde papelera.  
- 🤝 Compartir con múltiples usuarios (solo el creador puede compartir/eliminar).  

### 📂 Listas (Opcional)
- Crear listas de tareas.
- Compartir listas completas con otros usuarios.

### 📊 Auditoría
- `CreatedAt` – Fecha de creación.  
- `UpdatedAt` – Última modificación.  
- `DeletedAt` – Fecha de eliminación.  

### 🧩 Arquitectura
- **Controladores separados** para mayor mantenibilidad:
  - `AuthController`  
  - `TareasController`  
  - `ListasController`  
- Modelos claros y vistas Razor limpias.

---

## 🏗️ Tecnologías usadas

- ⚡ **ASP.NET Core MVC**
- 🗄️ **Entity Framework Core** (ORM)
- 💾 **SQLite** (base de datos local por defecto)
- 🖥️ **Razor Views** para el front
- 🔑 **Session** para mantener usuarios logueados

---

## 🚀 Cómo ejecutar el proyecto

1. **Clonar el repositorio**
   ```bash
   git clone <url-del-repo>
   cd <carpeta-del-proyecto>



<img width="1918" height="731" alt="image" src="https://github.com/user-attachments/assets/53885f03-b66b-43a7-ab22-3a54e8ff0ecd" />
