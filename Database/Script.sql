-- Script SQL para EcoChallenge
-- Base de datos: EcoChallengeDB
-- Tablas: Users, Missions, UserMissions, Rewards

-- Crear base de datos
CREATE DATABASE EcoChallengeDB;
GO

USE EcoChallengeDB;
GO

-- Tabla Users (Usuarios)
-- PK: UserId
-- En 3FN: No hay dependencias transitivas
CREATE TABLE Users (
    UserId INT IDENTITY(1,1) PRIMARY KEY,
    Username NVARCHAR(50) NOT NULL UNIQUE,
    Email NVARCHAR(100) NOT NULL UNIQUE,
    PasswordHash NVARCHAR(255) NOT NULL,
    TotalPoints INT DEFAULT 0,
    CreatedDate DATETIME DEFAULT GETDATE()
);

-- Tabla Missions (Misiones)
-- PK: MissionId
-- En 3FN: No hay dependencias transitivas
CREATE TABLE Missions (
    MissionId INT IDENTITY(1,1) PRIMARY KEY,
    Title NVARCHAR(100) NOT NULL,
    Description NVARCHAR(500) NOT NULL,
    RewardPoints INT NOT NULL,
    MissionType NVARCHAR(20) NOT NULL CHECK (MissionType IN ('Daily', 'Weekly')),
    IsActive BIT DEFAULT 1
);

-- Tabla UserMissions (Relación Usuario-Misión)
-- PK: UserMissionId
-- FK: UserId -> Users, MissionId -> Missions
-- En 3FN: Las FK referencian PKs, no hay dependencias transitivas
CREATE TABLE UserMissions (
    UserMissionId INT IDENTITY(1,1) PRIMARY KEY,
    UserId INT NOT NULL,
    MissionId INT NOT NULL,
    AssignedDate DATETIME DEFAULT GETDATE(),
    CompletedDate DATETIME NULL,
    Status NVARCHAR(20) DEFAULT 'Pending' CHECK (Status IN ('Pending', 'Completed', 'Expired')),
    FOREIGN KEY (UserId) REFERENCES Users(UserId),
    FOREIGN KEY (MissionId) REFERENCES Missions(MissionId)
);

-- Tabla Rewards (Recompensas)
-- PK: RewardId
-- FK: UserId -> Users
-- En 3FN: No hay dependencias transitivas
CREATE TABLE Rewards (
    RewardId INT IDENTITY(1,1) PRIMARY KEY,
    UserId INT NOT NULL,
    RewardType NVARCHAR(50) NOT NULL,
    Description NVARCHAR(200) NOT NULL,
    PointsRequired INT NOT NULL,
    IsRedeemed BIT DEFAULT 0,
    RedeemedDate DATETIME NULL,
    FOREIGN KEY (UserId) REFERENCES Users(UserId)
);

-- Datos semilla (Seed Data)

-- Insertar usuarios
INSERT INTO Users (Username, Email, PasswordHash, TotalPoints) VALUES
('EcoWarrior', 'eco@example.com', 'hashedpassword1', 150),
('GreenHero', 'green@example.com', 'hashedpassword2', 200),
('PlanetSaver', 'planet@example.com', 'hashedpassword3', 75);

-- Insertar misiones
INSERT INTO Missions (Title, Description, RewardPoints, MissionType, IsActive) VALUES
('Recicla una botella', 'Recicla al menos una botella de plástico hoy.', 10, 'Daily', 1),
('Usa transporte público', 'Utiliza transporte público en lugar de coche particular.', 15, 'Daily', 1),
('Apaga las luces', 'Apaga las luces innecesarias en tu hogar.', 5, 'Daily', 1),
('Planta un árbol', 'Planta un árbol en tu comunidad o jardín.', 50, 'Weekly', 1),
('Reduce el consumo de agua', 'Toma duchas más cortas y repara fugas.', 20, 'Weekly', 1);

-- Insertar misiones de usuario (ejemplos)
INSERT INTO UserMissions (UserId, MissionId, Status) VALUES
(1, 1, 'Completed'),
(1, 2, 'Pending'),
(2, 3, 'Completed'),
(2, 4, 'Pending'),
(3, 1, 'Completed'),
(3, 5, 'Pending');

-- Insertar recompensas
INSERT INTO Rewards (UserId, RewardType, Description, PointsRequired, IsRedeemed) VALUES
(1, 'Descuento tienda', 'Descuento del 10% en tienda ecológica', 100, 0),
(2, 'Certificado', 'Certificado de compromiso ambiental', 150, 1),
(3, 'Producto gratis', 'Producto ecológico gratis', 200, 0);

GO