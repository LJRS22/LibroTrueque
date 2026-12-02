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
    │   └── Seguridad.cs            Hash SHA-256 de la contraseña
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

- **Iniciar sesión**: al entrar se guarda `Session["UsuarioId"]`. Cada página privada revisa en `Page_Load` que exista; si no, manda a `Login.aspx`.
- **Consultas con parámetros**: todas las consultas usan `@Parametros` con `SqlParameter`; nunca se concatena texto del usuario en el SQL.
- **Cada padre ve solo lo suyo**: las consultas de libros y necesitados filtran por el `UsuarioId` de la sesión. La contraseña se guarda como hash.
- **Validaciones**: `RequiredFieldValidator`, `RegularExpressionValidator` (correo, teléfono, contraseña de 6+ caracteres) y `CompareValidator` (confirmar contraseña). Se validan en el navegador y otra vez en el servidor con `Page.IsValid`. Además no se permite registrar un correo repetido.
- **Aceptar un intercambio**: dos `UPDATE`: la propuesta pasa a `Aceptado` (solo si los dos libros siguen disponibles) y los dos libros pasan a `Disponible = 0` (intercambiado).
- **Teléfono**: en *Mis intercambios* el teléfono del otro padre solo se muestra cuando la propuesta está `Aceptado`.
- **Celular**: etiqueta `viewport`, menú que se acomoda solo (`flex-wrap`) y columnas que se apilan con `@media (max-width: 700px)`.
