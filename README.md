# Evaluación T2 - Desarrollo de Servicios Web I (CIBERTEC)

- **Proyecto:** `DSWI_T2_CruzLuigui`
- **Alumno:** Luigui Cruz
- **Alcance:** Pregunta 01 (Registro transaccional de estudiantes y asignación de cursos)
- **Tecnologías:** .NET 10, ASP.NET Core MVC, Entity Framework Core 10 (Database-First con Scaffold), SQL Server

---

## Estructura del Proyecto

- `Database/BD_DSWI_T2.sql`: Script de creación de la base de datos `BD_DSWI_T2` (`Students`, `Courses`, `StudentCourses`) y datos iniciales.
- `DSWI_T2_CruzLuigui/Models/`: Entidades generadas mediante `Scaffold` (`Student`, `Course`, `StudentCourse`).
- `DSWI_T2_CruzLuigui/Data/AppDbContext.cs`: Contexto de EF Core generado con `Scaffold`.
- `DSWI_T2_CruzLuigui/Services/`: Interfaz `IStudentService` y servicio `StudentService` registrados por Inyección de Dependencias en `Program.cs`.
- `DSWI_T2_CruzLuigui/Controllers/StudentsController.cs` + `Views/Students/`: Registro y listado de estudiantes con asignación de cursos mediante transacción explícita.

---

## Cómo Ejecutar en Visual Studio 2026

1. Abrir `DSWI_T2_CruzLuigui.sln` en Visual Studio 2026.
2. Verificar en SQL Server Management Studio (SSMS) que exista la base de datos `BD_DSWI_T2` ejecutando `Database/BD_DSWI_T2.sql`.
3. Verificar la cadena de conexión en `DSWI_T2_CruzLuigui/appsettings.json` (configurada para `.\SQLEXPRESS`):
   ```json
   "ConnectionStrings": {
     "DefaultConnection": "Server=.\\SQLEXPRESS;Database=BD_DSWI_T2;Trusted_Connection=True;TrustServerCertificate=True;"
   }
   ```
4. Presionar **F5** (o **Ctrl + F5**) y navegar a `/Students`.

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
