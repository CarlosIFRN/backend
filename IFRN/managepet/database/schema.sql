-- PetShop Manager - script de criação do banco de dados
-- Gerado a partir das migrations do EF Core (PetShop.Infrastructure/Data/Migrations).
-- Pode ser executado diretamente via sqlcmd/SSMS em uma instância limpa de SQL Server.

IF DB_ID(N'PetShopManager') IS NULL
BEGIN
    CREATE DATABASE PetShopManager;
END;
GO

USE PetShopManager;
GO

CREATE TABLE Tutores (
    Id INT IDENTITY PRIMARY KEY,
    Nome NVARCHAR(150) NOT NULL,
    Telefone NVARCHAR(20) NULL
);
GO

CREATE TABLE Enderecos (
    Id INT IDENTITY PRIMARY KEY,
    TutorId INT NOT NULL UNIQUE REFERENCES Tutores(Id) ON DELETE CASCADE,
    CEP CHAR(8) NOT NULL,
    Logradouro NVARCHAR(150) NOT NULL,
    Numero NVARCHAR(10) NOT NULL,
    Bairro NVARCHAR(100) NOT NULL,
    Cidade NVARCHAR(100) NOT NULL,
    UF CHAR(2) NOT NULL
);
GO

CREATE TABLE Animais (
    Id INT IDENTITY PRIMARY KEY,
    Nome NVARCHAR(100) NOT NULL,
    Idade INT NULL,
    Peso DECIMAL(5,2) NOT NULL,
    DataNascimento DATE NOT NULL,
    Foto NVARCHAR(255) NULL,
    Especie NVARCHAR(50) NOT NULL,
    TutorId INT NOT NULL REFERENCES Tutores(Id) ON DELETE CASCADE
);
CREATE INDEX IX_Animais_TutorId ON Animais(TutorId);
GO

CREATE TABLE Usuarios (
    Id INT IDENTITY PRIMARY KEY,
    NomeUsuario NVARCHAR(50) NOT NULL UNIQUE,
    Email NVARCHAR(150) NOT NULL UNIQUE,
    SenhaHash NVARCHAR(255) NOT NULL,
    Role NVARCHAR(20) NOT NULL DEFAULT 'admin'
);
GO

-- Usuários seed para apresentação/testes (ver seção 6 do SPEC.md).
-- Hashes gerados com BCrypt (fator de custo 11) a partir das senhas em texto puro abaixo:
--   admin        | Admin@123
--   carlosmateus | 12345
--   guilherme    | senha
--   luizfelipe   | senhasegura
--   igor         | Jesus123
INSERT INTO Usuarios (NomeUsuario, Email, SenhaHash, Role) VALUES
('admin', 'admin@petshop.com', '$2a$11$Xi2rX3guzwd.V00WhOGZ/enwxK7heeW29A9ReiNmn5idQM8EJUx2G', 'admin'),
('carlosmateus', 'carlosmateus@gmail.com', '$2a$11$/cZQI32AkjixWOwmZ544XuSWZbXGPvOTZtp7X9999MpyZytATXDWC', 'admin'),
('guilherme', 'guilherme@escolar.com', '$2a$11$/fFaNoeLDjSycVpC6ACbP.DIfwDGNV2XxXd5mAP7D/vgqhx6Rscg2', 'admin'),
('luizfelipe', 'luizfelipe@escolar.com', '$2a$11$3Ab2SYpq4dS6veJ0XgcGoOH.EGSK3ZakaiDubSfCkDKL/U122e0vu', 'admin'),
('igor', 'igor@escolar.com.br', '$2a$11$yi2cJpV/1LuC18v/T4l3N.zsL.GQUnjo.2ABmc/CJnofC7bCty0Oa', 'admin');
GO
