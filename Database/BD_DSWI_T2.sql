
IF DB_ID('BD_DSWI_T2') IS NULL
BEGIN
    CREATE DATABASE BD_DSWI_T2;
END
GO

USE BD_DSWI_T2;
GO

-- Crear la tabla Students
IF OBJECT_ID('dbo.Students', 'U') IS NULL
BEGIN
    CREATE TABLE Students (
        Id INT IDENTITY(1,1) PRIMARY KEY, 
        Name NVARCHAR(100) NOT NULL,    
        DateOfBirth DATE NOT NULL,      
        Email NVARCHAR(100) NOT NULL UNIQUE 
    );
END
GO

-- Crear la tabla Courses
IF OBJECT_ID('dbo.Courses', 'U') IS NULL
BEGIN
    CREATE TABLE Courses (
        Id INT IDENTITY(1,1) PRIMARY KEY, 
        Name NVARCHAR(100) NOT NULL,     
        Credit INT NOT NULL,    
        Description NVARCHAR(255)        
    );
END
GO

IF OBJECT_ID('dbo.StudentCourses', 'U') IS NULL
BEGIN
    CREATE TABLE StudentCourses (
        Id INT IDENTITY(1,1) PRIMARY KEY, 
        StudentId INT NOT NULL,         
        CourseId INT NOT NULL,          
        FOREIGN KEY (StudentId) REFERENCES Students(Id) ON DELETE CASCADE,
        FOREIGN KEY (CourseId) REFERENCES Courses(Id) ON DELETE CASCADE
    );
END
GO

IF NOT EXISTS (SELECT 1 FROM Courses)
BEGIN
    INSERT INTO Courses (Name, Credit, Description) VALUES
    (N'Matemáticas', 5, N'Curso básico de matemáticas'),
    (N'Programación', 4, N'Introducción a la programación en C#'),
    (N'Historia', 3, N'Historia mundial moderna');
END
GO
