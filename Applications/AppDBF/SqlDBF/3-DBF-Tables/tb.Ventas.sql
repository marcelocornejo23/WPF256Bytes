IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'vtaAliBOS' AND TABLE_SCHEMA = 'dbf')
    DROP TABLE  [dbf].[vtaAliBOS]
GO
Create Table [dbf].[vtaAliBOS](
COD                              Integer, 
NRO                              Char(8), 
REN                              Integer, 
ART                              Integer, 
ALT                              Char(1), 
CAN                              Integer, 
PUB                              Numeric(14,3), 
UTI                              Numeric(14,2), 
DE1                              Numeric(14,2), 
DE2                              Numeric(14,2), 
FEC                              DateTime, 
LIC                              Char(1), 
GAN                              Char(1))
GO

IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'vtaCreBOS' AND TABLE_SCHEMA = 'dbf')
    DROP TABLE  [dbf].[vtaCreBOS]
GO
Create Table [dbf].[vtaCreBOS](
COD                              Integer, 
FEC                              DateTime, 
NRO                              Integer, 
PEN                              Numeric(15,2), 
CRE                              Numeric(12,0), 
IMP                              Numeric(15,2), 
CLA                              Char(5), 
OPE                              Integer)
GO

IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'vtaDevBOS' AND TABLE_SCHEMA = 'dbf')
    DROP TABLE  [dbf].[vtaDevBOS]
GO
Create Table [dbf].[vtaDevBOS](
COD                              Integer, 
NRO                              Integer, 
FEC                              DateTime, 
ART                              Integer, 
PRE                              Numeric(14,3), 
CPR                              Numeric(14,3), 
DE1                              Numeric(6,2), 
DE2                              Numeric(6,2), 
CAN                              Integer, 
PCO                              Numeric(6,2), 
RET                              Char(1), 
OBS                              Char(1), 
VTO                              Char(7), 
LOT                              Char(21), 
OPE                              Integer, 
FOP                              DateTime, 
HOR                              Char(5), 
MST                              Integer, 
UNL                              Integer, 
DE3                              Integer, 
DES                              Char(12))
GO

IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'vtaFavBOS' AND TABLE_SCHEMA = 'dbf')
    DROP TABLE  [dbf].[vtaFavBOS]
GO
Create Table [dbf].[vtaFavBOS](
COD                              Integer, 
COM                              Char(2), 
NRO                              Integer, 
FEC                              DateTime, 
ART                              Integer, 
PRE                              Numeric(15,3), 
DE1                              Numeric(6,2), 
DE2                              Numeric(6,2), 
CAN                              Integer, 
CPR                              Numeric(15,3), 
PCO                              Numeric(6,2), 
OBS                              Char(1), 
REM                              Integer, 
DV2                              Integer, 
DV3                              Integer, 
DFI                              Char(1), 
VTO                              Char(7), 
LOT                              Char(21), 
MD4                              Numeric(15,3), 
MST                              Integer, 
UNL                              Integer, 
DE3                              Integer, 
SUC                              Integer, 
CAT                              Integer, 
ORV                              Integer, 
FRV                              DateTime, 
HRV                              Char(5), 
OPV                              Integer, 
FPV                              DateTime, 
HPV                              Char(5), 
XXX                              Char(1))
GO

IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'vtaLicBOS' AND TABLE_SCHEMA = 'dbf')
    DROP TABLE  [dbf].[vtaLicBOS]
GO
Create Table [dbf].[vtaLicBOS](
COD                              Integer, 
NRO                              Char(8), 
FEC                              DateTime, 
FEL                              DateTime, 
HOL                              Char(5), 
VAL                              Integer, 
PLA                              Integer, 
CON                              Integer, 
NPE                              Integer, 
FAC                              Char(1), 
RES                              Char(1), 
EXP                              Char(20), 
VTL                              Integer, 
CPA                              Char(26), 
GAR                              Numeric(14,2), 
OB1                              Char(68), 
OB2                              Char(68), 
OB3                              Char(68), 
OB4                              Char(68), 
OB5                              Char(68), 
OB6                              Char(68), 
OB7                              Char(68), 
NPS                              Integer)
GO

IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'vtaNotBOS' AND TABLE_SCHEMA = 'dbf')
    DROP TABLE  [dbf].[vtaNotBOS]
GO
Create Table [dbf].[vtaNotBOS](
COD                              Integer, 
NRO                              Integer, 
DES                              Char(62), 
GRA                              Char(1), 
IMP                              Numeric(14,2), 
SUC                              Integer, 
CAT                              Integer)
GO

IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'vtaNveBOS' AND TABLE_SCHEMA = 'dbf')
    DROP TABLE  [dbf].[vtaNveBOS]
GO
Create Table [dbf].[vtaNveBOS](
DOC                              Char(1), 
SUC                              Integer, 
NRO                              Integer, 
COD                              Integer, 
COM                              Char(2), 
TRA                              Integer)
GO

IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'vtaPevBOS' AND TABLE_SCHEMA = 'dbf')
    DROP TABLE  [dbf].[vtaPevBOS]
GO
Create Table [dbf].[vtaPevBOS](
COD                              Integer, 
NRO                              Integer, 
FEC                              DateTime, 
ART                              Integer, 
CAN                              Integer, 
RES                              Integer, 
RET                              Char(1), 
DES                              Char(13), 
ORD                              Char(20), 
TMO                              Char(2), 
CUM                              Char(1), 
STO                              Char(1), 
VTO                              Char(7), 
LOT                              Char(21), 
OPE                              Integer, 
FOP                              DateTime, 
HOR                              Char(5), 
MST                              Integer, 
UNL                              Integer, 
DEP                              Char(1), 
ACC                              Char(1))
GO

IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'vtaPreBOS' AND TABLE_SCHEMA = 'dbf')
    DROP TABLE  [dbf].[vtaPreBOS]
GO
Create Table [dbf].[vtaPreBOS](
COD                              Integer, 
NRO                              Integer, 
FEC                              DateTime, 
ART                              Integer, 
PRE                              Numeric(15,3), 
CPR                              Numeric(15,3), 
DE1                              Numeric(6,2), 
DE2                              Numeric(6,2), 
CAN                              Integer, 
PCO                              Numeric(6,2), 
LLE                              Integer, 
PAG                              Integer, 
OFE                              Integer, 
OBS                              Char(1), 
NPV                              Integer, 
OPE                              Integer, 
FOP                              DateTime, 
HOR                              Char(5), 
UNL                              Integer, 
DES                              Char(12), 
DE3                              Numeric(6,2), 
RET                              Char(1), 
NPS                              Integer)
GO


IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'vtaRevBOS' AND TABLE_SCHEMA = 'dbf')
    DROP TABLE  [dbf].[vtaRevBOS]
GO
Create Table [dbf].[vtaRevBOS](
COD                              Integer, 
NRO                              Integer, 
FEC                              DateTime, 
ART                              Integer, 
CAN                              Integer, 
RET                              Char(1), 
DES                              Char(13), 
TMO                              Char(2), 
CUM                              Char(1), 
ORD                              Char(20), 
PRE                              Numeric(15,3), 
DE1                              Numeric(6,2), 
DE2                              Numeric(6,2), 
PCO                              Numeric(6,2), 
CPR                              Numeric(15,3), 
OBS                              Char(1), 
VTO                              Char(7), 
LOT                              Char(21), 
OPE                              Integer, 
FOP                              DateTime, 
HOR                              Char(5), 
MST                              Integer, 
UNL                              Integer, 
DE3                              Integer, 
OPV                              Integer, 
FPV                              DateTime, 
HPV                              Char(5), 
XXX                              Char(1), 
SUC                              Integer)
GO

IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'vtaVtaBOS' AND TABLE_SCHEMA = 'dbf')
    DROP TABLE  [dbf].[vtaVtaBOS]
GO
Create Table [dbf].[vtaVtaBOS](
COD                              Integer, 
COM                              Char(2), 
NRO                              Integer, 
FEC                              DateTime, 
ART                              Integer, 
PRE                              Numeric(15,3), 
DE1                              Numeric(6,2), 
DE2                              Numeric(6,2), 
OBS                              Char(1), 
CAN                              Integer, 
CPR                              Numeric(15,3), 
PCO                              Numeric(6,2), 
COX                              Char(2), 
NRX                              Integer, 
DES                              Char(13), 
TMO                              Char(2), 
ORD                              Char(5), 
CUM                              Char(1), 
LOT                              Char(21), 
VTO                              Char(7), 
MST                              Integer, 
UNL                              Integer, 
SUC                              Integer, 
CAT                              Integer, 
XXX                              Char(1))
GO


IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'vtaMatBOS' AND TABLE_SCHEMA = 'dbf')
    DROP TABLE  [dbf].[vtaMatBOS]
GO
Create Table [dbf].[vtaMatBOS](
COD                              Integer, 
ART                              Integer, 
NOM                              Char(2), 
DE1                              Numeric(6,2), 
DE2                              Numeric(6,2), 
AUM                              Numeric(10,4))
GO


