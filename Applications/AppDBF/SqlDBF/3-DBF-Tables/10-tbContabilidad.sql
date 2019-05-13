IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'conAsiBOS' AND TABLE_SCHEMA = 'dbf')
    DROP TABLE  [dbf].[conAsiBOS]
GO
Create Table [dbf].[conAsiBOS](
NRO                              Integer, 
FEC                              DateTime, 
SUB                              Integer, 
CON                              Char(30), 
[NOT]                              Text)
GO

IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'conPrgBOS' AND TABLE_SCHEMA = 'dbf')
    DROP TABLE  [dbf].[conPrgBOS]
GO
Create Table [dbf].[conPrgBOS](
TRIC01                           Numeric(6,2), 
TNIC01                           Numeric(6,2), 
MINC01                           Numeric(10,2), 
TRIC02                           Numeric(6,2), 
TNIC02                           Numeric(6,2), 
MINC02                           Numeric(10,2), 
MINC31                           Numeric(10,2), 
MINC32                           Numeric(10,2), 
MINC33                           Numeric(10,2), 
MINC34                           Numeric(10,2), 
MINC35                           Numeric(10,2), 
MINC36                           Numeric(10,2), 
MINC37                           Numeric(10,2), 
MONF31                           Numeric(10,2), 
MONF32                           Numeric(10,2), 
MONF33                           Numeric(10,2), 
MONF34                           Numeric(10,2), 
MONF35                           Numeric(10,2), 
MONF36                           Numeric(10,2), 
MONF37                           Numeric(10,2), 
TRIC31                           Numeric(6,2), 
TRIC32                           Numeric(6,2), 
TRIC33                           Numeric(6,2), 
TRIC34                           Numeric(6,2), 
TRIC35                           Numeric(6,2), 
TRIC36                           Numeric(10,2), 
TRIC37                           Numeric(10,2), 
TNIC03                           Numeric(6,2), 
MINC03                           Numeric(10,2), 
PRORET                           Integer, 
IMPMIR                           Numeric(10,2))
GO

IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'conCasBOS' AND TABLE_SCHEMA = 'dbf')
    DROP TABLE  [dbf].[conCasBOS]
GO
Create Table [dbf].[conCasBOS](
NRO                              Integer, 
FEC                              DateTime, 
SUB                              Integer, 
COD                              Integer, 
IMP                              Numeric(14,2), 
CLA                              Char(1))
GO

IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'conCflBOS' AND TABLE_SCHEMA = 'dbf')
    DROP TABLE  [dbf].[conCflBOS]
GO
Create Table [dbf].[conCflBOS](
COD                              Integer, 
NOM                              Char(30))
GO


IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'conEsrBOS' AND TABLE_SCHEMA = 'dbf')
    DROP TABLE  [dbf].[conEsrBOS]
GO
Create Table [dbf].[conEsrBOS](
COD                              Integer, 
NOM                              Char(30))
GO

IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'conPcoBOS' AND TABLE_SCHEMA = 'dbf')
    DROP TABLE  [dbf].[conPcoBOS]
GO
Create Table [dbf].[conPcoBOS](
IVACRE                           Integer, 
IVADIF                           Integer, 
IVABDU                           Integer, 
IVAPER                           Integer, 
IVADEB                           Integer, 
IVARNI                           Integer, 
CHEDEU                           Integer, 
RGAACR                           Integer, 
RIBACR                           Integer, 
RIVACR                           Integer, 
RGADEU                           Integer, 
RIBDEU                           Integer, 
RIVDEU                           Integer, 
MOVEFE                           Integer, 
AJUCEN                           Integer, 
RECAUD                           Integer, 
DESOBX                           Integer)
GO

IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'conPlaBOS' AND TABLE_SCHEMA = 'dbf')
    DROP TABLE  [dbf].[conPlaBOS]
GO
Create Table [dbf].[conPlaBOS](
COD                              Integer, 
NOM                              Char(30), 
RAS                              Char(1), 
GRU                              Integer, 
PAT                              Integer, 
XXX                              Integer)
GO

IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'conRetBOS' AND TABLE_SCHEMA = 'dbf')
    DROP TABLE  [dbf].[conRetBOS]
GO
Create Table [dbf].[conRetBOS](
NRO                              Integer, 
NOP                              Integer, 
FEC                              DateTime, 
COD                              Integer, 
TAS                              Numeric(6,2), 
MIN                              Numeric(10,2), 
PME                              Numeric(10,2), 
PAC                              Numeric(10,2), 
RAP                              Numeric(10,2), 
RET                              Numeric(10,2))
GO