# Reservas de salas (Caso 2, SC-701)

Aplicación MVC en .NET 10 con 4 proyectos: Abstracciones, Datos, Flujo y Web.
Los datos viven en memoria, no hay base de datos. Al detener la aplicación se reinician.

## Cómo ejecutarla

1. Abra `Reservas.slnx` en Visual Studio, o use la terminal en la carpeta de la solución.
2. Configure las claves de los usuarios de demostración con User Secrets (no las escriba en archivos del proyecto):

```
cd Reservas.Web
dotnet user-secrets init
dotnet user-secrets set "Semilla:ClaveAdmin" "Admin2026!"
dotnet user-secrets set "Semilla:ClaveEstudiante" "Estudiante2026!"
```

3. Ejecute `Reservas.Web` y abra http://localhost:5280

## Usuarios de demostración

| Correo | Rol | Clave |
|---|---|---|
| admin@reservas.local | Admin | Admin2026! |
| ana@reservas.local | Estudiante | Estudiante2026! |
| luis@reservas.local | Estudiante | Estudiante2026! |

## Qué hace el sistema

Cada usuario inicia sesión, ve las salas, reserva una sala en un horario, consulta y cancela sus reservas.
El administrador puede ver todas las reservas.
Una sala no puede tener dos reservas confirmadas que se traslapen.
