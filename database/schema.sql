-- =============================================================================
-- Intranet Corporativa Intranet - MÃ³dulo Legado: QuizBuilder (SQL Server DDL & Seed)
-- =============================================================================

CREATE TABLE Branches (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Code NVARCHAR(20) NOT NULL UNIQUE,
    Name NVARCHAR(100) NOT NULL,
    IsActive BIT NOT NULL DEFAULT 1
);

CREATE TABLE Users (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    FullName NVARCHAR(150) NOT NULL,
    Email NVARCHAR(150) NOT NULL UNIQUE,
    Role NVARCHAR(50) NOT NULL, -- 'AdminCorporativo', 'GerenteSucursal', 'Colaborador'
    BranchId INT NOT NULL,
    CONSTRAINT FK_Users_Branches FOREIGN KEY (BranchId) REFERENCES Branches(Id)
);

CREATE TABLE Quizzes (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Title NVARCHAR(200) NOT NULL,
    Description NVARCHAR(500) NULL,
    QuizType NVARCHAR(30) NOT NULL DEFAULT 'Survey', -- 'Survey' | 'Exam'
    IsActive BIT NOT NULL DEFAULT 1,
    CreatedAt DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME()
);

CREATE TABLE Questions (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    QuizId INT NOT NULL,
    Prompt NVARCHAR(500) NOT NULL,
    SortOrder INT NOT NULL DEFAULT 1,
    CONSTRAINT FK_Questions_Quizzes FOREIGN KEY (QuizId) REFERENCES Quizzes(Id)
);

CREATE TABLE Options (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    QuestionId INT NOT NULL,
    OptionText NVARCHAR(300) NOT NULL,
    IsCorrect BIT NOT NULL DEFAULT 0,
    CONSTRAINT FK_Options_Questions FOREIGN KEY (QuestionId) REFERENCES Questions(Id)
);

CREATE TABLE QuizSubmissions (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    QuizId INT NOT NULL,
    UserId INT NOT NULL,
    SubmittedAt DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
    CONSTRAINT FK_QuizSubmissions_Quizzes FOREIGN KEY (QuizId) REFERENCES Quizzes(Id),
    CONSTRAINT FK_QuizSubmissions_Users FOREIGN KEY (UserId) REFERENCES Users(Id)
);

CREATE TABLE QuizAnswers (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    SubmissionId INT NOT NULL,
    QuestionId INT NOT NULL,
    SelectedOptionId INT NOT NULL,
    CONSTRAINT FK_QuizAnswers_Submissions FOREIGN KEY (SubmissionId) REFERENCES QuizSubmissions(Id),
    CONSTRAINT FK_QuizAnswers_Questions FOREIGN KEY (QuestionId) REFERENCES Questions(Id),
    CONSTRAINT FK_QuizAnswers_Options FOREIGN KEY (SelectedOptionId) REFERENCES Options(Id)
);

-- =============================================================================
-- Datos Semilla (Seed)
-- =============================================================================
SET IDENTITY_INSERT Branches ON;
INSERT INTO Branches (Id, Code, Name, IsActive) VALUES
(1, 'SUC-NTE', 'Sucursal Norte', 1),
(2, 'SUC-SUR', 'Sucursal Sur', 1),
(3, 'SUC-CTR', 'Sucursal Centro', 1);
SET IDENTITY_INSERT Branches OFF;

SET IDENTITY_INSERT Users ON;
INSERT INTO Users (Id, FullName, Email, Role, BranchId) VALUES
(1, 'Laura MÃ©ndez (Corp)', 'laura.mendez@Intranet Corporativa.mx', 'AdminCorporativo', 1),
(2, 'Carlos Ortega (Gerente Norte)', 'carlos.ortega@Intranet Corporativa.mx', 'GerenteSucursal', 1),
(3, 'Diana Salazar (Gerente Sur)', 'diana.salazar@Intranet Corporativa.mx', 'GerenteSucursal', 2),
(4, 'SofÃ­a RamÃ­rez (Colab Norte)', 'sofia.ramirez@Intranet Corporativa.mx', 'Colaborador', 1),
(5, 'Miguel Ãngel Torres (Colab Sur)', 'miguel.torres@Intranet Corporativa.mx', 'Colaborador', 2),
(6, 'Elena Castro (Colab Norte)', 'elena.castro@Intranet Corporativa.mx', 'Colaborador', 1);
SET IDENTITY_INSERT Users OFF;

SET IDENTITY_INSERT Quizzes ON;
INSERT INTO Quizzes (Id, Title, Description, QuizType, IsActive) VALUES
(1, 'Encuesta de Clima Operativo Q4', 'Encuesta interna de satisfacciÃ³n en sucursales.', 'Survey', 1),
(2, 'EvaluaciÃ³n: Protocolo de Prendas Delicadas', 'Cuestionario tÃ©cnico base para capacitaciÃ³n en tintorerÃ­a.', 'Exam', 1);
SET IDENTITY_INSERT Quizzes OFF;

SET IDENTITY_INSERT Questions ON;
INSERT INTO Questions (Id, QuizId, Prompt, SortOrder) VALUES
(1, 1, 'Â¿CÃ³mo calificas el abasto de insumos esta semana?', 1),
(2, 1, 'Â¿Los equipos de planchado operan sin incidencias?', 2),
(3, 2, 'Â¿QuÃ© acciÃ³n se realiza primero al recibir una prenda de seda con mancha de vino?', 1),
(4, 2, 'Â¿CuÃ¡l es la temperatura mÃ¡xima recomendada para secado de lana fina?', 2),
(5, 2, 'Â¿CuÃ¡ndo debe registrarse una incidencia en el ticket de recepciÃ³n?', 3);
SET IDENTITY_INSERT Questions OFF;

SET IDENTITY_INSERT Options ON;
INSERT INTO Options (Id, QuestionId, OptionText, IsCorrect) VALUES
-- Quiz 1 (Survey)
(1, 1, 'Excelente', 1),
(2, 1, 'Regular', 1),
(3, 1, 'Deficiente', 1),
(4, 2, 'SÃ­, al 100%', 1),
(5, 2, 'Presentan fallas menores', 1),
-- Quiz 2 (Exam)
(6, 3, 'Aplicar cloro diluido directamente', 0),
(7, 3, 'Inspeccionar etiqueta, documentar daÃ±o y aplicar desmanchador neutro en prueba oculta', 1),
(8, 3, 'Lavar con agua caliente a 60 grados', 0),
(9, 4, 'Secado en plano a temperatura ambiente o ciclo en frÃ­o', 1),
(10, 4, 'Secado industrial a alta temperatura', 0),
(11, 4, 'Planchado con vapor directo sin paÃ±o', 0),
(12, 5, 'Al entregar la prenda al cliente', 0),
(13, 5, 'Antes de aceptar la prenda, frente al cliente y con evidencia fotogrÃ¡fica', 1),
(14, 5, 'Solo si el cliente reclama despuÃ©s', 0);
SET IDENTITY_INSERT Options OFF;

-- EnvÃ­o histÃ³rico de ejemplo para demostrar trazabilidad
SET IDENTITY_INSERT QuizSubmissions ON;
INSERT INTO QuizSubmissions (Id, QuizId, UserId, SubmittedAt) VALUES
(1, 2, 4, '2026-11-15T15:30:00'),
(2, 2, 5, '2026-11-16T10:15:00');
SET IDENTITY_INSERT QuizSubmissions OFF;

SET IDENTITY_INSERT QuizAnswers ON;
INSERT INTO QuizAnswers (Id, SubmissionId, QuestionId, SelectedOptionId) VALUES
-- SofÃ­a (Norte) contestÃ³ 3/3 bien (100%)
(1, 1, 3, 7),
(2, 1, 4, 9),
(3, 1, 5, 13),
-- Miguel (Sur) contestÃ³ 1/3 bien (33.33%)
(4, 2, 3, 6),
(5, 2, 4, 9),
(6, 2, 5, 12);
SET IDENTITY_INSERT QuizAnswers OFF;

