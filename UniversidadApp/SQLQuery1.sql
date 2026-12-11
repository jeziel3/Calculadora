CREATE DATABASE Universidad;
GO

USE Universidad;

CREATE TABLE Estudiante (
Id INT PRIMARY KEY IDENTITY(1,1),
Nombre VARCHAR (50) NOT NULL,
Apellido VARCHAR (50) NOT NULL,
Correo VARCHAR (100) NOT NULL
);


INSERT INTO Estudiante (Nombre, Apellido, Correo)
VALUES
('Juan', 'Pérez', 'juan@gmail.com'),
('María', 'López', 'maria@gmail.com'),
('Carlos', 'Ramírez', 'carlos@gmail.com');

SELECT * FROM Estudiante;

