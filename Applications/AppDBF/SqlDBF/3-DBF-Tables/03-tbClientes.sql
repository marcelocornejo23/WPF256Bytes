IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'cliAscBOS' AND TABLE_SCHEMA = 'dbf')
    DROP TABLE  [dbf].[cliAscBOS]
GO
Create Table [dbf].[cliAscBOS](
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
FRC                              DateTime, 
FRD                              DateTime)
GO

IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'cliCliBOS' AND TABLE_SCHEMA = 'dbf')
    DROP TABLE  [dbf].[cliCliBOS]
GO
Create Table [dbf].[cliCliBOS](
COD                              Integer, 
NOM                              Char(30), 
DOM                              Char(30), 
LOC                              Char(16), 
CPO                              Integer, 
TEL                              Char(30), 
CUI                              Char(13), 
IVA                              Integer, 
VTO                              Integer, 
VTH                              Integer, 
DV2                              Numeric(6,2), 
DE1                              Numeric(6,2), 
DE2                              Numeric(6,2), 
DE3                              Numeric(6,2), 
RUB                              Integer, 
VEN                              Integer, 
PCO                              Numeric(6,2), 
DEU                              Integer, 
CRE                              Numeric(14,0), 
ZON                              Integer, 
OB1                              Char(30), 
DV3                              Numeric(6,2), 
ANE                              Char(1), 
DE4                              Numeric(6,2), 
DFC                              Char(1), 
LIS                              Integer, 
NPR                              Integer, 
LAN                              Integer, 
PRV                              Char(2), 
PCH                              Numeric(6,2), 
NDR                              Char(30), 
IAP                              Char(9), 
OFE                              Char(1), 
LCR                              Char(1), 
LHO                              Integer, 
DN1                              Numeric(6,2), 
DN2                              Numeric(6,2), 
LNM                              Integer, 
PCC                              Numeric(6,2), 
PCZ                              Numeric(6,2), 
CRV                              Numeric(14,2), 
CXP                              Char(1), 
LPO                              Integer)
GO

--IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
--	WHERE TABLE_NAME = 'cliCobBOS' AND TABLE_SCHEMA = 'dbf')
--    DROP TABLE  [dbf].[cliCobBOS]
--GO
--Create Table [dbf].[cliCobBOS](
--NRO                              Integer, 
--COM                              Char(2))
--GO

IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'cliCtcBOS' AND TABLE_SCHEMA = 'dbf')
    DROP TABLE  [dbf].[cliCtcBOS]
GO
Create Table [dbf].[cliCtcBOS](
COD                              Integer, 
COM                              Char(2), 
SUC                              Integer, 
NRO                              Integer, 
TRA                              Integer, 
CAT                              Integer, 
MOT                              Char(1), 
FEC                              DateTime, 
FVE                              DateTime, 
IMP                              Numeric(14,2), 
GRA                              Numeric(14,2), 
IV1                              Numeric(14,2), 
COS                              Numeric(14,2), 
PAG                              Numeric(14,2), 
PAN                              Numeric(14,2), 
PGO                              Char(1), 
VEN                              Integer, 
PCO                              Numeric(6,2), 
IMV                              Numeric(10,2), 
SUB                              Integer, 
ASI                              Integer, 
TIP                              Char(1), 
PIB                              Numeric(14,2), 
GAS                              Numeric(14,2), 
DES                              Char(13), 
PFI                              Numeric(6,2), 
DFI                              Char(1), 
VT2                              Integer, 
DV2                              Numeric(6,2), 
OPE                              Integer, 
FOP                              DateTime, 
HOR                              Char(5), 
PCH                              Numeric(6,2), 
PCC                              Numeric(6,2), 
IMC                              Numeric(14,2), 
PCZ                              Numeric(6,2), 
PRN                              Integer, 
TMP                              Integer, 
PCN                              Char(20))
GO

IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'cliRubBOS' AND TABLE_SCHEMA = 'dbf')
    DROP TABLE  [dbf].[cliRubBOS]
GO
Create Table [dbf].[cliRubBOS](
COD                              Integer, 
NOM                              Char(30), 
DTO                              Numeric(6,2), 
FAC                              Char(1))
GO

IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'cliZonBOS' AND TABLE_SCHEMA = 'dbf')
    DROP TABLE  [dbf].[cliZonBOS]
GO
Create Table [dbf].[cliZonBOS](
COD                              Integer, 
NOM                              Char(30))
GO