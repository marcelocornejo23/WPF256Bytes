IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'comComBOS' AND TABLE_SCHEMA = 'dbf')
    DROP TABLE  [dbf].[comComBOS]
GO
Create Table [dbf].[comComBOS](
COD                              Integer, 
COM                              Char(2), 
NRO                              Integer, 
FEC                              DateTime, 
ART                              Integer, 
PRE                              Numeric(15,3), 
DE1                              Numeric(6,2), 
DE2                              Numeric(6,2), 
CAN                              Integer, 
COX                              Char(2), 
NRX                              Integer, 
LOT                              Char(21), 
VTO                              Char(7), 
MST                              Integer, 
SUC                              Integer)
GO

IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'comDecBOS' AND TABLE_SCHEMA = 'dbf')
    DROP TABLE  [dbf].[comDecBOS]
GO
Create Table [dbf].[comDecBOS](
COD                              Integer, 
NRO                              Integer, 
FEC                              DateTime, 
ART                              Integer, 
PRE                              Numeric(14,3), 
DE1                              Numeric(6,2), 
DE2                              Numeric(6,2), 
CAN                              Integer, 
TRA                              Integer, 
GUI                              Char(10), 
RET                              Char(1), 
VTO                              Char(7), 
LOT                              Char(21), 
OPE                              Integer, 
FOP                              DateTime, 
HOR                              Char(5), 
MST                              Integer)
GO

IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'comFacBOS' AND TABLE_SCHEMA = 'dbf')
    DROP TABLE  [dbf].[comFacBOS]
GO
Create Table [dbf].[comFacBOS](
COD                              Integer, 
COM                              Char(2), 
NRO                              Integer, 
FEC                              DateTime, 
ART                              Integer, 
PRE                              Numeric(15,3), 
DE1                              Numeric(6,2), 
DE2                              Numeric(6,2), 
CAN                              Integer, 
COS                              Numeric(15,3), 
FI1                              Numeric(6,2), 
FI2                              Numeric(6,2), 
REM                              Integer, 
VTO                              Char(7), 
LOT                              Char(21), 
MST                              Integer, 
SUC                              Integer, 
ORV                              Integer, 
FRV                              DateTime, 
HRV                              Char(5), 
OPV                              Integer, 
FPV                              DateTime, 
HPV                              Char(5))
GO

IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'comPecBOS' AND TABLE_SCHEMA = 'dbf')
    DROP TABLE  [dbf].[comPecBOS]
GO
Create Table [dbf].[comPecBOS](
COD                              Integer, 
NRO                              Integer, 
FEC                              DateTime, 
ART                              Integer, 
PRE                              Numeric(15,3), 
DE1                              Numeric(6,2), 
DE2                              Numeric(6,2), 
CAN                              Integer, 
RET                              Char(1), 
OPE                              Integer, 
FOP                              DateTime, 
HOR                              Char(5), 
VTO                              Char(7), 
LOT                              Char(21), 
MST                              Integer, 
URG                              Integer)
GO

IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'comRecBOS' AND TABLE_SCHEMA = 'dbf')
    DROP TABLE  [dbf].[comRecBOS]
GO
Create Table [dbf].[comRecBOS](
COD                              Integer, 
NRO                              Integer, 
FEC                              DateTime, 
ART                              Integer, 
PRE                              Numeric(15,3), 
DE1                              Numeric(6,2), 
DE2                              Numeric(6,2), 
CAN                              Integer, 
RET                              Char(1), 
VTO                              Char(7), 
LOT                              Char(21), 
OPE                              Integer, 
FOP                              DateTime, 
HOR                              Char(5), 
MST                              Integer, 
OPV                              Integer, 
FPV                              DateTime, 
HPV                              Char(5))
GO


