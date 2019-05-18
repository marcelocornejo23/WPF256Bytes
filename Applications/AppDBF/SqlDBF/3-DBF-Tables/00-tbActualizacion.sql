IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'Actualizacion' AND TABLE_SCHEMA = 'dbf')
    DROP TABLE  [dbf].[Actualizacion]
GO
Create Table [dbf].[Actualizacion](
	Tabla varchar(10) NOT NULL,
	Registros int NOT NULL,
	IniDate datetime NOT NULL,
	EndDate datetime NOT NULL
)
GO