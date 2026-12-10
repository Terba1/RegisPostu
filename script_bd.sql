-- =========================================================================
-- Script de creación de base de datos para RegisPostu
-- Motor: Microsoft SQL Server
-- =========================================================================

IF NOT EXISTS (SELECT name FROM sys.databases WHERE name = N'REGIS_POSTU_DB')
BEGIN
    CREATE DATABASE [REGIS_POSTU_DB];
END
GO

USE [REGIS_POSTU_DB];
GO

-- =========================================================================
-- 1. Creación de Tablas
-- =========================================================================

CREATE TABLE [dbo].[COMPANY](
    [id_company]   INT IDENTITY(1,1) NOT NULL,
    [name_company] VARCHAR(255)      NOT NULL,
    CONSTRAINT [pk_id_company] PRIMARY KEY CLUSTERED ([id_company] ASC),
    CONSTRAINT [UQ_name_company] UNIQUE NONCLUSTERED ([name_company] ASC)
);
GO

CREATE TABLE [dbo].[ESTADO_POSTU](
    [id_postu] INT IDENTITY(1,1) NOT NULL,
    [estado]   VARCHAR(100)      NOT NULL,
    CONSTRAINT [pk_id_estado] PRIMARY KEY CLUSTERED ([id_postu] ASC)
);
GO

CREATE TABLE [dbo].[WEB_SITE](
    [id_website]   INT IDENTITY(1,1) NOT NULL,
    [name_website] VARCHAR(255)      NOT NULL,
    CONSTRAINT [pk_id_website] PRIMARY KEY CLUSTERED ([id_website] ASC),
    CONSTRAINT [UQ_web_site_name_web_site] UNIQUE NONCLUSTERED ([name_website] ASC)
);
GO

CREATE TABLE [dbo].[POSTULACION](
    [id_postu]        INT IDENTITY(1,1) NOT NULL,
    [cargo_postu]     VARCHAR(255)      NOT NULL,
    [date_postu]      DATETIME          NOT NULL CONSTRAINT [DF_POSTULACION_date_postu] DEFAULT (GETDATE()),
    [id_website]      INT               NOT NULL,
    [id_company]      INT               NOT NULL,
    [id_estado_postu] INT               NOT NULL,
    CONSTRAINT [pk_id_postu] PRIMARY KEY CLUSTERED ([id_postu] ASC),
    CONSTRAINT [fk_postu_company] FOREIGN KEY ([id_company]) REFERENCES [dbo].[COMPANY] ([id_company]),
    CONSTRAINT [fk_postu_estado]  FOREIGN KEY ([id_estado_postu]) REFERENCES [dbo].[ESTADO_POSTU] ([id_postu]),
    CONSTRAINT [fk_postu_website] FOREIGN KEY ([id_website]) REFERENCES [dbo].[WEB_SITE] ([id_website])
);
GO

-- =========================================================================
-- 2. Datos iniciales (Estados de postulación por defecto)
-- =========================================================================

INSERT INTO [dbo].[ESTADO_POSTU] ([estado])
VALUES
    ('Postulado'),
    ('CV Visto'),
    ('Llamado'),
    ('Agenda entrevista'),
    ('Seleccionado'),
    ('No considerado'),
    ('Proceso finalizado');
GO