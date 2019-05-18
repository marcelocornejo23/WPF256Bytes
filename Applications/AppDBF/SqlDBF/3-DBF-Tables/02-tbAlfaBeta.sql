IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'alfAcfBOS' AND TABLE_SCHEMA = 'dbf')
    DROP TABLE  [dbf].[alfAcfBOS]
GO
Create Table [dbf].[alfAcfBOS](
COD                              Integer, 
NOM                              Char(32))
GO

--IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
--	WHERE TABLE_NAME = 'alfAlfBet' AND TABLE_SCHEMA = 'dbf')
--    DROP TABLE  [dbf].[alfAlfBet]
--GO
--Create Table [dbf].[alfAlfBet](
--COD                              Integer, 
--LAB                              Integer, 
--DES                              Char(20), 
--PRS                              Char(24), 
--FEC                              DateTime, 
--PRE                              Numeric(10,2))
--GO

IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'alfLabBOS' AND TABLE_SCHEMA = 'dbf')
    DROP TABLE  [dbf].[alfLabBOS]
GO
Create Table [dbf].[alfLabBOS](
COD                              Integer, 
NOM                              Char(30), 
PCO                              Char(1))
GO

IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'alfMonBOS' AND TABLE_SCHEMA = 'dbf')
    DROP TABLE  [dbf].[alfMonBOS]
GO
Create Table [dbf].[alfMonBOS](
COD                              Integer, 
NOM                              Char(32))
GO


