IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'venAsvBOS' AND TABLE_SCHEMA = 'dbf')
    DROP TABLE  [dbf].[venAsvBOS]
GO
Create Table [dbf].[venAsvBOS](
COD                              Char(2), 
IMP                              Numeric(14,2), 
CDE                              Char(2), 
SDE                              Integer, 
NDE                              Integer, 
FDE                              DateTime, 
CCR                              Char(2), 
SCR                              Integer, 
NCR                              Integer, 
FCR                              DateTime, 
RBO                              Integer, 
FRC                              DateTime, 
FRD                              DateTime)
GO

IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'venCtvBOS' AND TABLE_SCHEMA = 'dbf')
    DROP TABLE  [dbf].[venCtvBOS]
GO
Create Table [dbf].[venCtvBOS](
COD                              Integer, 
COM                              Char(2), 
SUC                              Integer, 
NRO                              Integer, 
FEC                              DateTime, 
IMP                              Numeric(14,2), 
PAG                              Numeric(14,2), 
PAN                              Numeric(14,2), 
PGO                              Char(1), 
SUB                              Integer, 
ASI                              Integer, 
MAL                              Char(1), 
OPE                              Integer, 
FOP                              DateTime, 
HOR                              Char(5))
GO

IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'venVenBOS' AND TABLE_SCHEMA = 'dbf')
    DROP TABLE  [dbf].[venVenBOS]
GO
Create Table [dbf].[venVenBOS](
COD                              Integer, 
NOM                              Char(30), 
DOM                              Char(20), 
LOC                              Char(16), 
CPO                              Integer, 
PRO                              Char(10), 
TEL                              Char(15), 
DEU                              Integer, 
OB1                              Char(30), 
OB2                              Char(30), 
OB3                              Char(30), 
OB4                              Char(30), 
OB5                              Char(30), 
OB6                              Char(30), 
OB7                              Char(30))
GO

