IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'stoLotBOS' AND TABLE_SCHEMA = 'dbf')
    DROP TABLE  [dbf].[stoLotBOS]
GO
Create Table [dbf].[stoLotBOS](
ART                              Integer, 
LAB                              Integer, 
NOM                              Char(2), 
CAN                              Integer, 
RES                              Integer, 
VTO                              Char(7), 
LOT                              Char(21), 
DEP                              Char(1), 
COD                              Integer)
GO

IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'stoMstBOS' AND TABLE_SCHEMA = 'dbf')
    DROP TABLE  [dbf].[stoMstBOS]
GO
Create Table [dbf].[stoMstBOS](
ART                              Integer, 
TIP                              Char(1), 
FEC                              DateTime, 
CAN                              Integer, 
OFE                              Integer, 
COS                              Numeric(15,3), 
CPR                              Numeric(15,3), 
COD                              Integer, 
COM                              Char(2), 
NRO                              Integer, 
MAR                              Char(1), 
VTO                              Char(7), 
LOT                              Char(21), 
SUC                              Integer, 
CAT                              Integer, 
VER                              Char(1))
GO
