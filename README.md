# DSWI T2 · Matrícula de estudiantes

Aplicación ASP.NET Core MVC y Web API para .NET 10, con Entity Framework Core y SQL Server. Luis Gustavo Hurtado Oliden, sección T5FO.

## Ejecutar en Visual Studio

1. Iniciar SQL Server Express. El proyecto usa la instancia local `.\SQLEXPRESS` con autenticación de Windows.
2. Ejecutar `Sql/Academica.sql` en SSMS para crear la base del examen, sus tres tablas y los cursos iniciales.
3. Abrir `DSWI_T2_HURTADO_LUIS.slnx` en Visual Studio, elegir el perfil **SQL Server** y pulsar **Ctrl+F5**.
4. Abrir `http://localhost:5184/` para matricular un estudiante o usar `Pruebas.http` para probar la API.

Los modelos de `Models` y el contexto de `Data` se extraen con Scaffold. Para reproducir la extracción sobre la base del examen, ejecutar `.\Sql\Scaffold.ps1` desde PowerShell. Este paso regenera los archivos del modelo. Para otra instancia, pasar `-Servidor` al script y ajustar `ConnectionStrings:Academica` en `appsettings.json`.

## Pregunta 1

El formulario permite elegir varios cursos. El servicio inicia una transacción, inserta el estudiante para obtener su ID y guarda las asociaciones en StudentCourses. Confirma una vez completadas ambas escrituras. Un fallo en la segunda escritura también revierte la primera.

## Pregunta 2

| Método | Ruta | Resultado esperado |
| --- | --- | --- |
| GET | /api/cursos | 200 con la lista |
| GET | /api/cursos/{id} | 200 con el curso o 404 |
| POST | /api/cursos | 201, curso con ID y ubicación |
| PUT | /api/cursos/{id} | 204 o 404 |

El cuerpo de POST y PUT contiene `name`, `credit` y `description`. El nombre es obligatorio, los créditos deben ser positivos y la descripción es opcional.
