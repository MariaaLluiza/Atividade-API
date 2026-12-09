-- Banco de dados adaptado do db.sql enviado, para MySQL.
CREATE DATABASE IF NOT EXISTS Chapter
  CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;
USE Chapter;

CREATE TABLE IF NOT EXISTS Livros (
    Id INT NOT NULL AUTO_INCREMENT,
    Titulo VARCHAR(150) NOT NULL,
    QuantidadePaginas INT NULL,
    Disponivel TINYINT(1) NOT NULL DEFAULT 1,
    PRIMARY KEY (Id)
);

CREATE TABLE IF NOT EXISTS Usuarios (
    Id INT NOT NULL AUTO_INCREMENT,
    Email VARCHAR(255) NOT NULL,
    Senha VARCHAR(120) NOT NULL,
    PRIMARY KEY (Id),
    UNIQUE KEY UK_Usuarios_Email (Email)
);

-- Dados de exemplo equivalentes ao arquivo original.
INSERT INTO Livros (Titulo, QuantidadePaginas, Disponivel)
SELECT 'Titulo A', 120, 1
WHERE NOT EXISTS (SELECT 1 FROM Livros WHERE Titulo = 'Titulo A');

INSERT INTO Livros (Titulo, QuantidadePaginas, Disponivel)
SELECT 'Titulo B', 220, 0
WHERE NOT EXISTS (SELECT 1 FROM Livros WHERE Titulo = 'Titulo B');

-- Usuário de demonstração. A API converte a senha para hash BCrypt
-- automaticamente no primeiro login bem-sucedido.
INSERT INTO Usuarios (Email, Senha)
SELECT 'email@sp.br', '1234'
WHERE NOT EXISTS (SELECT 1 FROM Usuarios WHERE Email = 'email@sp.br');
