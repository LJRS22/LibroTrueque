/* =====================================================================
   LibroTrueque - Script de la base de datos
   Crea la base de datos, las tablas y algunos datos de prueba.
   Ejecutar completo en SQL Server Management Studio (F5).
   ===================================================================== */

USE master;
GO

-- Si la base ya existe se borra para empezar limpio
IF DB_ID('LibroTrueque') IS NOT NULL
BEGIN
    ALTER DATABASE LibroTrueque SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE LibroTrueque;
END
GO

CREATE DATABASE LibroTrueque;
GO

USE LibroTrueque;
GO

/* ---------------------------------------------------------------------
   Tabla Usuarios: los padres que se registran.
   La contraseña se guarda como hash SHA-256 (64 caracteres hexadecimales),
   nunca en texto plano.
   --------------------------------------------------------------------- */
CREATE TABLE Usuarios
(
    Id          INT IDENTITY(1,1) PRIMARY KEY,
    Nombre      NVARCHAR(100) NOT NULL,
    Correo      NVARCHAR(150) NOT NULL UNIQUE,
    Telefono    NVARCHAR(20)  NOT NULL,
    Contrasena  CHAR(64)      NOT NULL
);
GO

/* ---------------------------------------------------------------------
   Tabla Libros: los libros que cada padre tiene disponibles.
   Disponible = 1 -> se puede intercambiar
   Disponible = 0 -> ya fue intercambiado
   --------------------------------------------------------------------- */
CREATE TABLE Libros
(
    Id            INT IDENTITY(1,1) PRIMARY KEY,
    UsuarioId     INT           NOT NULL REFERENCES Usuarios(Id),
    Titulo        NVARCHAR(150) NOT NULL,
    Materia       NVARCHAR(60)  NOT NULL,
    Grado         NVARCHAR(30)  NOT NULL,
    Editorial     NVARCHAR(80)  NOT NULL,
    EstadoFisico  NVARCHAR(10)  NOT NULL
        CHECK (EstadoFisico IN ('Nuevo', 'Bueno', 'Usado')),
    Disponible    BIT           NOT NULL DEFAULT 1
);
GO

/* ---------------------------------------------------------------------
   Tabla LibrosNecesitados: los libros que cada padre está buscando.
   --------------------------------------------------------------------- */
CREATE TABLE LibrosNecesitados
(
    Id         INT IDENTITY(1,1) PRIMARY KEY,
    UsuarioId  INT           NOT NULL REFERENCES Usuarios(Id),
    Titulo     NVARCHAR(150) NOT NULL,
    Materia    NVARCHAR(60)  NOT NULL,
    Grado      NVARCHAR(30)  NOT NULL
);
GO

/* ---------------------------------------------------------------------
   Tabla Intercambios: propuestas "te doy mi libro por el tuyo".
   LibroSolicitadoId -> el libro del otro padre que quiero
   LibroOfrecidoId   -> mi libro que doy a cambio
   SolicitanteId     -> el padre que hizo la propuesta
   --------------------------------------------------------------------- */
CREATE TABLE Intercambios
(
    Id                 INT IDENTITY(1,1) PRIMARY KEY,
    LibroSolicitadoId  INT          NOT NULL REFERENCES Libros(Id),
    LibroOfrecidoId    INT          NOT NULL REFERENCES Libros(Id),
    SolicitanteId      INT          NOT NULL REFERENCES Usuarios(Id),
    Estado             NVARCHAR(10) NOT NULL DEFAULT 'Pendiente'
        CHECK (Estado IN ('Pendiente', 'Aceptado', 'Rechazado')),
    Fecha              DATETIME     NOT NULL DEFAULT GETDATE()
);
GO

/* =====================================================================
   DATOS DE PRUEBA
   Todos los usuarios de prueba tienen la contraseña: 123456
   ===================================================================== */
DECLARE @clave CHAR(64) = CONVERT(CHAR(64), HASHBYTES('SHA2_256', CAST('123456' AS VARCHAR(50))), 2);

INSERT INTO Usuarios (Nombre, Correo, Telefono, Contrasena) VALUES
(N'María Pérez',     'maria@correo.com',  '809-555-1001', @clave),
(N'Juan Rodríguez',  'juan@correo.com',   '829-555-2002', @clave),
(N'Ana Martínez',    'ana@correo.com',    '849-555-3003', @clave),
(N'Pedro Gómez',     'pedro@correo.com',  '809-555-4004', @clave);

INSERT INTO Libros (UsuarioId, Titulo, Materia, Grado, Editorial, EstadoFisico, Disponible) VALUES
-- Libros de María (Id 1)
(1, N'Matemática 3',              N'Matemática',          '3ro Primaria',  'Santillana', 'Bueno', 1),
(1, N'Lengua Española 3',         N'Lengua Española',     '3ro Primaria',  'SM',         'Usado', 1),
(1, 'Ciencias Naturales 5',      'Ciencias Naturales',  '5to Primaria',  'Norma',      'Nuevo', 1),
-- Libros de Juan (Id 2)
(2, N'Matemática 4',              N'Matemática',          '4to Primaria',  'Santillana', 'Nuevo', 1),
(2, 'Ciencias Sociales 4',       'Ciencias Sociales',   '4to Primaria',  'SM',         'Bueno', 1),
(2, N'Inglés Básico 1',           N'Inglés',              '1ro Secundaria','Oxford',     'Bueno', 1),
-- Libros de Ana (Id 3)
(3, N'Lengua Española 4',         N'Lengua Española',     '4to Primaria',  'SM',         'Bueno', 1),
(3, N'Matemática 1',              N'Matemática',          '1ro Secundaria','Santillana', 'Usado', 0),
-- Libros de Pedro (Id 4)
(4, 'Ciencias Naturales 4',      'Ciencias Naturales',  '4to Primaria',  'Norma',      'Bueno', 1),
(4, N'Formación Integral 3',      N'Formación Integral',  '3ro Primaria',  'Susaeta',    'Nuevo', 0);

INSERT INTO LibrosNecesitados (UsuarioId, Titulo, Materia, Grado) VALUES
(1, N'Matemática 4',          N'Matemática',        '4to Primaria'),
(1, N'Lengua Española 4',     N'Lengua Española',   '4to Primaria'),
(2, 'Ciencias Naturales 5',  'Ciencias Naturales','5to Primaria'),
(3, N'Matemática 3',          N'Matemática',        '3ro Primaria'),
(4, N'Inglés Básico 1',       N'Inglés',            '1ro Secundaria');

-- Una propuesta pendiente: María ofrece "Matemática 3" (1) por "Matemática 4" de Juan (4)
INSERT INTO Intercambios (LibroSolicitadoId, LibroOfrecidoId, SolicitanteId, Estado) VALUES
(4, 1, 1, 'Pendiente');

-- Una propuesta pendiente: Juan ofrece "Ciencias Sociales 4" (5) por "Ciencias Naturales 5" de María (3)
INSERT INTO Intercambios (LibroSolicitadoId, LibroOfrecidoId, SolicitanteId, Estado) VALUES
(3, 5, 2, 'Pendiente');

-- Una propuesta rechazada: Pedro ofreció "Ciencias Naturales 4" (9) por "Inglés Básico 1" de Juan (6)
INSERT INTO Intercambios (LibroSolicitadoId, LibroOfrecidoId, SolicitanteId, Estado) VALUES
(6, 9, 4, 'Rechazado');

-- Una propuesta aceptada: Ana dio "Matemática 1" (8) por "Formación Integral 3" de Pedro (10).
-- Por eso esos dos libros tienen Disponible = 0 (intercambiados).
INSERT INTO Intercambios (LibroSolicitadoId, LibroOfrecidoId, SolicitanteId, Estado) VALUES
(10, 8, 3, 'Aceptado');
GO

-- Verificación rápida
SELECT * FROM Usuarios;
SELECT * FROM Libros;
SELECT * FROM LibrosNecesitados;
SELECT * FROM Intercambios;
GO
