IF DB_ID(N'DSWI_T2_HURTADO_LUIS') IS NULL CREATE DATABASE DSWI_T2_HURTADO_LUIS;
GO
USE DSWI_T2_HURTADO_LUIS;
GO
SET XACT_ABORT ON;
BEGIN TRANSACTION;
IF OBJECT_ID(N'dbo.Students', N'U') IS NULL
    CREATE TABLE dbo.Students (
        Id int IDENTITY(1,1) PRIMARY KEY,
        Name nvarchar(100) NOT NULL,
        DateOfBirth date NOT NULL,
        Email nvarchar(100) NOT NULL UNIQUE
    );
IF OBJECT_ID(N'dbo.Courses', N'U') IS NULL
    CREATE TABLE dbo.Courses (
        Id int IDENTITY(1,1) PRIMARY KEY,
        Name nvarchar(100) NOT NULL,
        Credit int NOT NULL,
        Description nvarchar(255) NULL
    );
IF OBJECT_ID(N'dbo.StudentCourses', N'U') IS NULL
    CREATE TABLE dbo.StudentCourses (
        Id int IDENTITY(1,1) PRIMARY KEY,
        StudentId int NOT NULL REFERENCES dbo.Students(Id) ON DELETE CASCADE,
        CourseId int NOT NULL REFERENCES dbo.Courses(Id) ON DELETE CASCADE
    );
INSERT INTO dbo.Courses (Name, Credit, Description)
SELECT s.Name, s.Credit, s.Description FROM (VALUES
(N'Matemáticas',5,N'Curso básico de matemáticas'),
(N'Programación',4,N'Introducción a la programación en C#'),
(N'Historia',3,N'Historia mundial moderna')
) s(Name,Credit,Description)
WHERE NOT EXISTS (SELECT 1 FROM dbo.Courses c WHERE c.Name=s.Name);
COMMIT;
