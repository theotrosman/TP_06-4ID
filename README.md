TP06 – ToDo List (ASP.NET Core MVC)

Aplicación web MVC para gestionar tareas con cuentas de usuario, sesiones y base de datos. Permite crear, editar, finalizar, eliminar (borrado lógico), restaurar y compartir tareas con N usuarios. Incluye listas de tareas (opcionales) y auditoría (fechas de creación, modificación y eliminación).

✨ Features

Auth: Registro, inicio y cierre de sesión.

Sesiones: El usuario se mantiene autenticado entre vistas (Session).

Tareas:

Listado de tareas activas del usuario.

Crear / Editar / Marcar como finalizada.

Eliminar con borrado lógico y restaurar desde papelera.

Compartir con múltiples usuarios (solo el creador puede compartir/eliminar).

Listas de tareas (opcional): agrupar y compartir listas completas.

Auditoría: CreatedAt, UpdatedAt, DeletedAt.

Arquitectura: Controladores separados (p. ej., AuthController, TareasController, ListasController), modelo limpio y vistas Razor.


<img width="1918" height="731" alt="image" src="https://github.com/user-attachments/assets/53885f03-b66b-43a7-ab22-3a54e8ff0ecd" />
