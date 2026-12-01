# 📚 LibroTrueque

Página web para que los padres intercambien libros escolares.
Proyecto final de **ISW-311 Tecnologías de Internet I**.

Cada padre se registra, sube los libros que tiene disponibles e indica los que necesita.
En el catálogo busca a otro padre que tenga el libro que quiere y le propone un intercambio
("te doy este libro mío por el tuyo"). El otro padre acepta o rechaza; si acepta, los dos ven
el teléfono del otro y ambos libros pasan a **intercambiado**.

## Tecnología

- ASP.NET Web Forms con C# (.NET Framework 4.8), proyecto de Visual Studio
- SQL Server con ADO.NET (`SqlConnection`, `SqlCommand`, `SqlParameter`)
- Cadena de conexión en `Web.config`
- HTML y CSS propio, adaptable al celular (sin librerías externas)

## Cómo ejecutarlo

1. **Crear la base de datos**: abrir `BaseDatos/LibroTrueque.sql` en SQL Server Management Studio y ejecutarlo (F5).
   Crea la base `LibroTrueque`, las tablas y los datos de prueba.
2. **Revisar la cadena de conexión** en `LibroTrueque/Web.config`. Por defecto usa LocalDB, que viene con Visual Studio:
   ```xml
   Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=LibroTrueque;Integrated Security=True
   ```
   Si usas la instancia completa de SQL Server, cambia `Data Source` por `.` o `localhost`.
3. Abrir `LibroTrueque.sln` en Visual Studio y presionar **F5** (se abre con IIS Express en `http://localhost:51234/`).

## Usuarios de prueba

Todos tienen la contraseña **123456**.

| Nombre          | Correo             | Teléfono     |
|-----------------|--------------------|--------------|
| María Pérez     | maria@correo.com   | 809-555-1001 |
| Juan Rodríguez  | juan@correo.com    | 829-555-2002 |
| Ana Martínez    | ana@correo.com     | 849-555-3003 |
| Pedro Gómez     | pedro@correo.com   | 809-555-4004 |

Ya hay propuestas de ejemplo: María y Juan tienen propuestas **pendientes** entre ellos,
una **rechazada** (Pedro → Juan) y una **aceptada** (Ana ↔ Pedro).

## Estructura del proyecto

```
LibroTrueque/
├── BaseDatos/LibroTrueque.sql      Script de la base de datos con datos de prueba
├── LibroTrueque.sln                Solución de Visual Studio
└── LibroTrueque/
    ├── Web.config                  Cadena de conexión y configuración
    ├── Site.Master                 Encabezado y menú comunes a todas las páginas
    ├── Default.aspx                Página de inicio
    ├── Registro.aspx               Registro de padres
    ├── Login.aspx / Salir.aspx     Iniciar y cerrar sesión
    ├── MisLibros.aspx              Mis libros disponibles (agregar, ver, editar, eliminar)
    ├── Necesito.aspx               Libros que necesito (agregar, ver, eliminar)
    ├── Catalogo.aspx               Catálogo con búsqueda por título y grado
    ├── Proponer.aspx               Proponer un intercambio
    ├── Intercambios.aspx           Propuestas recibidas y enviadas (aceptar / rechazar)
    ├── Clases/
    │   ├── Conexion.cs             Métodos de ADO.NET (Consultar, Ejecutar, ValorUnico)
    │   ├── Seguridad.cs            Hash SHA-256 de la contraseña
    │   ├── PaginaSegura.cs         Página base que exige sesión iniciada
    │   └── Listas.cs               Listas de grados y estados físicos
    └── Content/estilos.css         Diseño (incluye las reglas para celular)
```

## Base de datos

| Tabla             | Campos                                                                         |
|-------------------|--------------------------------------------------------------------------------|
| Usuarios          | Id, Nombre, Correo (único), Telefono, Contrasena (hash SHA-256)                |
| Libros            | Id, UsuarioId, Titulo, Materia, Grado, Editorial, EstadoFisico, Disponible     |
| LibrosNecesitados | Id, UsuarioId, Titulo, Materia, Grado                                          |
| Intercambios      | Id, LibroSolicitadoId, LibroOfrecidoId, SolicitanteId, Estado, Fecha           |

- `EstadoFisico`: Nuevo, Bueno o Usado.
- `Disponible`: 1 = disponible, 0 = intercambiado.
- `Estado` del intercambio: Pendiente, Aceptado o Rechazado.

## Cómo se cumple cada requisito

- **Consultas con parámetros**: todas las consultas usan `@Parametros` con `SqlParameter`; nunca se concatena texto del usuario en el SQL.
- **Seguridad**: cada consulta de libros, necesitados e intercambios filtra por el `UsuarioId` de la sesión, así un padre no puede editar ni borrar datos de otro. La contraseña se guarda como hash.
- **Validaciones**: `RequiredFieldValidator`, `RegularExpressionValidator` (correo, teléfono, contraseña de 6+ caracteres) y `CompareValidator` (confirmar contraseña). Se validan en el navegador y otra vez en el servidor con `Page.IsValid`. También se valida el correo repetido y que los libros sigan disponibles.
- **Aceptar un intercambio**: se hace en una **transacción**: los dos libros pasan a `Disponible = 0`, la propuesta queda `Aceptado` y las otras propuestas pendientes con esos libros se rechazan solas. Si algo falla se hace `Rollback`.
- **Teléfono**: la consulta solo trae el teléfono del otro padre cuando la propuesta está `Aceptado`.
- **Celular**: etiqueta `viewport`, menú hamburguesa hecho solo con CSS (checkbox) y columnas que se apilan con `@media (max-width: 640px)`.
