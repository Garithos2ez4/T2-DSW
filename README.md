# Evaluación T2 - Desarrollo de Servicios Web I (CIBERTEC)

- **Solución:** `DSWI_T2_CruzLuigui.slnx`
- **Proyectos:** `DSWI_T2_CruzLuigui` (Pregunta 01) y `DSWI_T2_HuamanGuillenLuis` (Pregunta 02)
- **Tecnologías:** .NET 10, ASP.NET Core MVC, ASP.NET Core Web API, Entity Framework Core 10 (Database-First con Scaffold), SQL Server

---

## Estructura del Proyecto

- `Database/BD_DSWI_T2.sql`: Script de creación de la base de datos `BD_DSWI_T2` (`Students`, `Courses`, `StudentCourses`) y datos iniciales.
- `DSWI_T2_CruzLuigui/Models/`: Entidades generadas mediante `Scaffold` (`Student`, `Course`, `StudentCourse`).
- `DSWI_T2_CruzLuigui/Data/AppDbContext.cs`: Contexto de EF Core generado con `Scaffold`.
- `DSWI_T2_CruzLuigui/Services/`: Interfaz `IStudentService` y servicio `StudentService` registrados por Inyección de Dependencias en `Program.cs`.
- `DSWI_T2_CruzLuigui/Controllers/StudentsController.cs` + `Views/Students/`: Registro y listado de estudiantes con asignación de cursos mediante transacción explícita.
- `DSWI_T2_HuamanGuillenLuis/`: Proyecto Web API para la Pregunta 02 (`CoursesController`, `CourseService`, `CourseRepository` y pruebas en `DSWI_T2_HuamanGuillenLuis.http`).

---

## Cómo Ejecutar en Visual Studio 2026

1. Abrir `DSWI_T2_CruzLuigui.slnx` en Visual Studio 2026.
2. Verificar en SQL Server Management Studio (SSMS) que exista la base de datos `BD_DSWI_T2` ejecutando `Database/BD_DSWI_T2.sql`.
3. Verificar la cadena de conexión en `appsettings.json` de ambos proyectos (configurada para `.\SQLEXPRESS`):
   ```json
   "ConnectionStrings": {
     "DefaultConnection": "Server=.\\SQLEXPRESS;Database=BD_DSWI_T2;Trusted_Connection=True;TrustServerCertificate=True;"
   }
   ```
4. Para la **Pregunta 01**, ejecutar `DSWI_T2_CruzLuigui` y navegar a `/Students`. Para la **Pregunta 02**, ejecutar `DSWI_T2_HuamanGuillenLuis` y probar los endpoints desde `DSWI_T2_HuamanGuillenLuis.http` o Postman.

---

## Comando Scaffold Utilizado

```powershell
Scaffold-DbContext "Server=.\SQLEXPRESS;Database=BD_DSWI_T2;Trusted_Connection=True;TrustServerCertificate=True;" Microsoft.EntityFrameworkCore.SqlServer -OutputDir Models -ContextDir Data -Context AppDbContext -Force
```

---

## Pregunta 01: Implementación de Transacción (Atomicidad)

En `Services/StudentService.cs`, el método `RegisterStudentWithCoursesAsync` utiliza una transacción explícita de EF Core (`await using var transaction = await _context.Database.BeginTransactionAsync();`):

1. Inserta el nuevo `Student` y ejecuta `SaveChangesAsync()` para obtener el `Id` generado dentro de la transacción.
2. Valida que los cursos seleccionados existan e inserta los registros en `StudentCourses` con `AddRange` + `SaveChangesAsync()`.
3. Si ambas operaciones tienen éxito, confirma con `await transaction.CommitAsync()`.
4. Si ocurre cualquier excepción (por ejemplo, violación de restricción `FK` o `UNIQUE`), ejecuta `await transaction.RollbackAsync()`, garantizando que no quede un estudiante guardado sin sus cursos.

---

## Pregunta 02: Web API de Cursos

En `DSWI_T2_HuamanGuillenLuis/Controller/CoursesController.cs` se exponen los endpoints `GET`, `GET/{id}`, `POST` y `PUT/{id}` bajo la ruta `api/Courses`, usando `CourseService` y `CourseRepository` con Entity Framework Core.
