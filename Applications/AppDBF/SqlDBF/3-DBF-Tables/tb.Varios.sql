--IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
--	WHERE TABLE_NAME = 'varAdcBOS' AND TABLE_SCHEMA = 'dbf')
--    DROP TABLE  [dbf].[varAdcBOS]
--GO
--Create Table [dbf].[varAdcBOS](
--COD                              Char(4), 
--IMP                              Numeric(8,2), 
--CDE                              Char(2), 
--SDE                              Integer, 
--NDE                              Integer, 
--FDE                              DateTime, 
--CCR                              Char(2), 
--SCR                              Integer, 
--NCR                              Integer, 
--FCR                              DateTime, 
--RBO                              Integer, 
--FRC                              DateTime, 
--FRD                              DateTime, 
--PERIOD                           Char(5))
--GO

--IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
--	WHERE TABLE_NAME = 'varCmfBOS' AND TABLE_SCHEMA = 'dbf')
--    DROP TABLE  [dbf].[varCmfBOS]
--GO
--Create Table [dbf].[varCmfBOS](
--NRO                              Integer, 
--FEC                              DateTime, 
--SUB                              Integer, 
--COD                              Integer, 
--IMP                              Numeric(10,2), 
--CLA                              Char(1))
--GO

--IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
--	WHERE TABLE_NAME = 'varCnrBOS' AND TABLE_SCHEMA = 'dbf')
--    DROP TABLE  [dbf].[varCnrBOS]
--GO
--Create Table [dbf].[varCnrBOS](
--COM                              Char(2), 
--NRO                              Integer)
--GO

--IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
--	WHERE TABLE_NAME = 'varConBOS' AND TABLE_SCHEMA = 'dbf')
--    DROP TABLE  [dbf].[varConBOS]
--GO
--Create Table [dbf].[varConBOS](
--DAT                              Char(160))
--GO

--IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
--	WHERE TABLE_NAME = 'varFivBOS' AND TABLE_SCHEMA = 'dbf')
--    DROP TABLE  [dbf].[varFivBOS]
--GO
--Create Table [dbf].[varFivBOS](
--NRI                              Integer, 
--FEC                              DateTime, 
--TIP                              Char(2), 
--SUC                              Integer, 
--NRO                              Integer, 
--GRA                              Numeric(10,2), 
--IVA                              Numeric(10,2))
--GO

IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'varMalBOS' AND TABLE_SCHEMA = 'dbf')
    DROP TABLE  [dbf].[varMalBOS]
GO
Create Table [dbf].[varMalBOS](
COD                              Integer, 
COM                              Char(2), 
NRO                              Integer, 
FEC                              DateTime, 
ART                              Integer, 
CAP                              Integer, 
CAF                              Integer, 
PRP                              Numeric(15,3), 
PRF                              Numeric(15,3))
GO


