IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'proAspBOS' AND TABLE_SCHEMA = 'dbf')
    DROP TABLE  [dbf].[proAspBOS]
GO
Create Table [dbf].[proAspBOS](
COD                              Char(4), 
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
FRD                              DateTime, 
FRC                              DateTime)
GO

IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'proCtpBOS' AND TABLE_SCHEMA = 'dbf')
    DROP TABLE  [dbf].[proCtpBOS]
GO
Create Table [dbf].[proCtpBOS](
COD                              Integer, 
COM                              Char(2), 
SUC                              Integer, 
NRO                              Integer, 
FEC                              DateTime, 
FVE                              DateTime, 
FER                              DateTime, 
IMP                              Numeric(14,2), 
GR1                              Numeric(14,2), 
IV1                              Numeric(14,2), 
GR2                              Numeric(14,2), 
IV2                              Numeric(14,2), 
PER                              Numeric(14,2), 
PIB                              Numeric(14,2), 
IIT                              Numeric(14,2), 
PAG                              Numeric(14,2), 
PAN                              Numeric(14,2), 
PGO                              Char(1), 
CIV                              Integer, 
MES                              Integer, 
YVA                              Integer, 
SUB                              Integer, 
ASI                              Integer, 
FRG                              DateTime, 
TIP                              Char(1), 
IVF                              Numeric(14,2), 
OPE                              Integer, 
FOP                              DateTime, 
HOR                              Char(5), 
IMV                              Numeric(14,2), 
PCC                              Numeric(6,2))
GO

--IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
--	WHERE TABLE_NAME = 'proPagBOS' AND TABLE_SCHEMA = 'dbf')
--    DROP TABLE  [dbf].[proPagBOS]
--GO
--Create Table [dbf].[proPagBOS](
--NRO                              Integer, 
--COM                              Char(2), 
--CON                              Char(30), 
--FEC                              DateTime)
--GO

IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'proProBOS' AND TABLE_SCHEMA = 'dbf')
    DROP TABLE  [dbf].[proProBOS]
GO
Create Table [dbf].[proProBOS](
COD                              Integer, 
NOM                              Char(30), 
DOM                              Char(30), 
LOC                              Char(16), 
CPO                              Integer, 
TEL                              Char(30), 
CUI                              Char(13), 
IVA                              Integer, 
VTO                              Integer, 
DE1                              Numeric(6,2), 
DE2                              Numeric(6,2), 
FI1                              Numeric(6,2), 
FI2                              Numeric(6,2), 
OB1                              Char(30), 
DEU                              Integer, 
ACR                              Integer, 
FCO                              DateTime, 
CIV                              Integer, 
RUB                              Integer, 
TFA                              Integer, 
RET                              Integer, 
IGA                              Integer, 
CIT                              Integer, 
NPR                              Integer, 
PRV                              Char(2))
GO

IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'proRupBOS' AND TABLE_SCHEMA = 'dbf')
    DROP TABLE  [dbf].[proRupBOS]
GO
Create Table [dbf].[proRupBOS](
COD                              Integer, 
NOM                              Char(30))
GO