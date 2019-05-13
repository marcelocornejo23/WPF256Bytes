IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'finBanBOS' AND TABLE_SCHEMA = 'dbf')
    DROP TABLE  [dbf].[finBanBOS]
GO
Create Table [dbf].[finBanBOS](
COD                              Char(3), 
NOM                              Char(30))
GO

IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'finBapBOS' AND TABLE_SCHEMA = 'dbf')
    DROP TABLE  [dbf].[finBapBOS]
GO
Create Table [dbf].[finBapBOS](
COD                              Integer, 
NOM                              Char(30), 
DOM                              Char(20), 
LOC                              Char(16), 
CPO                              Integer, 
PRO                              Char(10), 
TEL                              Char(15), 
CUE                              Integer, 
SAL                              Char(1), 
NRI                              Integer, 
NRS                              Integer, 
ICH                              Char(1), 
AVI                              Char(1), 
PLZ                              Integer, 
CNR                              Char(1), 
CLB                              Integer, 
DAF                              Char(1), 
PRV                              Char(2))
GO


IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'finCheBOS' AND TABLE_SCHEMA = 'dbf')
    DROP TABLE  [dbf].[finCheBOS]
GO
Create Table [dbf].[finCheBOS](
BAN                              Char(7), 
VIE                              Integer, 
CHE                              Char(8), 
FEM                              DateTime, 
IMP                              Numeric(14,2), 
CLI                              Integer, 
NRE                              Integer, 
FRE                              DateTime, 
DES                              Char(1), 
BPV                              Integer, 
NDE                              Integer, 
FDE                              DateTime, 
OBS                              Char(20), 
PLZ                              Integer)
GO

IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'finChrBOS' AND TABLE_SCHEMA = 'dbf')
    DROP TABLE  [dbf].[finChrBOS]
GO
Create Table [dbf].[finChrBOS](
COD                              Integer, 
NRO                              Integer, 
BAN                              Char(7), 
CHE                              Char(8), 
FEM                              DateTime, 
IMP                              Numeric(14,2))
GO

IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'finDepBOS' AND TABLE_SCHEMA = 'dbf')
    DROP TABLE  [dbf].[finDepBOS]
GO
Create Table [dbf].[finDepBOS](
BAN                              Integer, 
NRO                              Integer, 
ASI                              Integer, 
SUB                              Integer, 
FEC                              DateTime, 
IMP                              Numeric(14,2), 
TRA                              Integer, 
OPE                              Integer, 
FOP                              DateTime, 
HOR                              Char(5))
GO

IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'finGasBOS' AND TABLE_SCHEMA = 'dbf')
    DROP TABLE  [dbf].[finGasBOS]
GO
Create Table [dbf].[finGasBOS](
NRO                              Integer, 
ASI                              Integer, 
SUB                              Integer, 
FEC                              DateTime, 
DE1                              Char(20), 
DE2                              Char(20), 
DE3                              Char(20), 
IMP                              Numeric(14,2), 
OPE                              Integer, 
FOP                              DateTime, 
HOR                              Char(5))
GO


IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'finIngBOS' AND TABLE_SCHEMA = 'dbf')
    DROP TABLE  [dbf].[finIngBOS]
GO
Create Table [dbf].[finIngBOS](
NRO                              Integer, 
ASI                              Integer, 
SUB                              Integer, 
FEC                              DateTime, 
DE1                              Char(20), 
DE2                              Char(20), 
DE3                              Char(20), 
IMP                              Numeric(14,2), 
OPE                              Integer, 
FOP                              DateTime, 
HOR                              Char(5))
GO

IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'finLibBOS' AND TABLE_SCHEMA = 'dbf')
    DROP TABLE  [dbf].[finLibBOS]
GO
Create Table [dbf].[finLibBOS](
BAN                              Integer, 
FEC                              DateTime, 
COM                              Char(2), 
NRO                              Integer, 
FCH                              DateTime, 
CHE                              Char(8), 
IMP                              Numeric(10,2), 
FAC                              DateTime, 
DES                              Char(30), 
CON                              Char(1))
GO

IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'finLieBOS' AND TABLE_SCHEMA = 'dbf')
    DROP TABLE  [dbf].[finLieBOS]
GO
Create Table [dbf].[finLieBOS](
FEC                              DateTime, 
COM                              Char(2), 
NRO                              Integer, 
IMP                              Numeric(14,2), 
DES                              Char(30))
GO


