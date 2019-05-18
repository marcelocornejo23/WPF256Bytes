IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'prdAlpBOS' AND TABLE_SCHEMA = 'dbf')
    DROP TABLE  [dbf].[prdAlpBOS]
GO
Create Table [dbf].[prdAlpBOS](
LIS                              Integer, 
ART                              Integer, 
DE1                              Numeric(6,2), 
DE2                              Numeric(6,2), 
DBA                              Numeric(6,2))
GO

--IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
--	WHERE TABLE_NAME = 'prdAmfBOS' AND TABLE_SCHEMA = 'dbf')
--    DROP TABLE  [dbf].[prdAmfBOS]
--GO
--Create Table [dbf].[prdAmfBOS](
--NRO                              Integer, 
--FEC                              DateTime, 
--SUB                              Integer, 
--CON                              Char(30), 
--[NOT]                              Text)
--GO

IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'prdAneBOS' AND TABLE_SCHEMA = 'dbf')
    DROP TABLE  [dbf].[prdAneBOS]
GO
Create Table [dbf].[prdAneBOS](
ART                              Integer, 
DE1                              Numeric(6,2), 
DE2                              Numeric(6,2), 
AUM                              Numeric(6,2), 
LIS                              Integer)
GO


IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'prdCprBOS' AND TABLE_SCHEMA = 'dbf')
    DROP TABLE  [dbf].[prdCprBOS]
GO
Create Table [dbf].[prdCprBOS](
COD                              Integer, 
ART                              Integer, 
FEC                              DateTime, 
COS                              Numeric(10,3), 
COA                              Numeric(10,3), 
NRO                              Integer)
GO

IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'prdGruBOS' AND TABLE_SCHEMA = 'dbf')
    DROP TABLE  [dbf].[prdGruBOS]
GO
Create Table [dbf].[prdGruBOS](
COD                              Integer, 
NOM                              Char(30))
GO

IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'prdLanBOS' AND TABLE_SCHEMA = 'dbf')
    DROP TABLE  [dbf].[prdLanBOS]
GO
Create Table [dbf].[prdLanBOS](
COD                              Integer, 
NOM                              Char(30), 
NLA                              Char(20), 
NMO                              Char(32))
GO

IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'prdLhhBOS' AND TABLE_SCHEMA = 'dbf')
    DROP TABLE  [dbf].[prdLhhBOS]
GO
Create Table [dbf].[prdLhhBOS](
COD                              Integer, 
NOM                              Char(30), 
LAB                              Integer, 
NLA                              Char(20), 
MON                              Integer, 
NMO                              Char(32))
GO

IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'prdLhoBOS' AND TABLE_SCHEMA = 'dbf')
    DROP TABLE  [dbf].[prdLhoBOS]
GO
Create Table [dbf].[prdLhoBOS](
COD                              Integer, 
ART                              Integer, 
DE1                              Numeric(6,2), 
DE2                              Numeric(6,2))
GO

IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'prdLisBOS' AND TABLE_SCHEMA = 'dbf')
    DROP TABLE  [dbf].[prdLisBOS]
GO
Create Table [dbf].[prdLisBOS](
COD                              Integer, 
NOM                              Char(30), 
LAB                              Integer, 
NLA                              Char(20), 
MON                              Integer, 
NMO                              Char(32))
GO

IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'prdLpgBOS' AND TABLE_SCHEMA = 'dbf')
    DROP TABLE  [dbf].[prdLpgBOS]
GO
Create Table [dbf].[prdLpgBOS](
COD                              Integer, 
NOM                              Char(30), 
DE1                              Numeric(6,2), 
DE2                              Numeric(6,2), 
DE3                              Numeric(6,2), 
DE4                              Numeric(6,2))
GO

IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'prdLpoBOS' AND TABLE_SCHEMA = 'dbf')
    DROP TABLE  [dbf].[prdLpoBOS]
GO
Create Table [dbf].[prdLpoBOS](
COD                              Integer, 
ART                              Integer, 
DE1                              Numeric(6,2), 
DE2                              Numeric(6,2))
GO

IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'prdPpcBOS' AND TABLE_SCHEMA = 'dbf')
    DROP TABLE  [dbf].[prdPpcBOS]
GO
Create Table [dbf].[prdPpcBOS](
ART                              Integer, 
LAB                              Integer, 
CAN                              Integer, 
PEC                              Integer, 
NOM                              Char(2))
GO


IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'prdStoBOS' AND TABLE_SCHEMA = 'dbf')
    DROP TABLE  [dbf].[prdStoBOS]
GO
Create Table [dbf].[prdStoBOS](
COD                              Integer, 
NOM                              Char(30), 
IVA                              Integer, 
PRE                              Numeric(15,3), 
FEC                              DateTime, 
PAN                              Numeric(15,3), 
FAN                              DateTime, 
COS                              Numeric(15,4), 
COA                              Numeric(15,4), 
CPR                              Numeric(15,4), 
DE1                              Numeric(6,2), 
DE2                              Numeric(6,2), 
FI1                              Numeric(6,2), 
FI2                              Numeric(6,2), 
STO                              Integer, 
COM                              Integer, 
VEN                              Integer, 
REV                              Integer, 
DEV                              Integer, 
RES                              Integer, 
REC                              Integer, 
DEC                              Integer, 
FAL                              Integer, 
DEP                              Integer, 
PRO                              Integer, 
FPE                              DateTime, 
CPE                              Integer, 
VPE                              Integer, 
TIP                              Integer, 
LAB                              Integer, 
MON                              Integer, 
ACF                              Integer, 
TRO                              Integer, 
CER                              Integer, 
PSC                              Char(1), 
EST                              Integer, 
VLI                              Integer, 
VTO                              Integer, 
BAJ                              Integer, 
FST                              DateTime, 
COC                              Numeric(15,4), 
UTI                              Numeric(12,2), 
GRU                              Integer, 
LIS                              Char(1), 
PCO                              Char(1), 
CVL                              Numeric(15,3), 
UTR                              Numeric(12,2), 
BAR                              Char(13), 
UNT                              Integer, 
HEL                              Char(1), 
TAM                              Char(1), 
DES                              Char(30), 
PRS                              Char(11), 
DL1                              Numeric(6,2), 
DL2                              Numeric(6,2), 
UTL                              Numeric(6,2), 
FLI                              DateTime, 
UNI                              Integer, 
LYV                              Char(1), 
DAT                              Char(45), 
OFE                              Integer, 
LOF                              Char(1), 
LHO                              Char(1), 
DHO                              Numeric(6,2), 
DPP                              Integer, 
XCA                              Char(1), 
INV                              Integer, 
LPO                              Char(1))
GO

IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'prdTipBOS' AND TABLE_SCHEMA = 'dbf')
    DROP TABLE  [dbf].[prdTipBOS]
GO
Create Table [dbf].[prdTipBOS](
COD                              Integer, 
NOM                              Char(30))
GO



