--IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
--	WHERE TABLE_NAME = 'genAuxBOS' AND TABLE_SCHEMA = 'dbf')
--    DROP TABLE  [dbf].[genAuxBOS]
--GO
--Create Table [dbf].[genAuxBOS](
--PROFAA                           Integer, 
--PROFAB                           Integer, 
--PROREV                           Integer, 
--PROPEV                           Integer, 
--PRODEV                           Integer, 
--PROPRE                           Integer, 
--IMPFAA                           Integer, 
--IMPFAB                           Integer, 
--IMPREM                           Integer, 
--IMPPRS                           Integer, 
--NROSUC                           Integer, 
--HOJLIV                           Integer, 
--IMPGAS                           Numeric(6,2), 
--PROFAV                           Integer, 
--PROPEC                           Integer, 
--PRODEC                           Integer, 
--PROFAC                           Integer, 
--HOJLIC                           Integer, 
--MESIVA                           Integer, 
--ANIIVA                           Integer, 
--ULTCLI                           Integer, 
--ULTRUB                           Integer, 
--ULTZON                           Integer, 
--ULTPRV                           Integer, 
--ULTVEN                           Integer, 
--ULTREC                           Integer, 
--COPREC                           Integer, 
--NRORES                           Integer, 
--UTIVEN                           Numeric(6,2), 
--ULTPRO                           Integer, 
--ULTRUP                           Integer, 
--ULTOPA                           Integer, 
--COPPAG                           Integer, 
--PROASI                           Integer, 
--PROSUB                           Integer, 
--ULTDEP                           Integer, 
--COPDEP                           Integer, 
--ULTBAP                           Integer, 
--SALEFE                           Numeric(10,2), 
--IMPCHQ                           Integer, 
--LARPBA                           Integer, 
--TASIVA                           Numeric(6,2), 
--TASACR                           Numeric(6,2), 
--TASDIF                           Numeric(6,2), 
--TASPER                           Numeric(6,2), 
--DISDGI                           Char(1), 
--PRIREC                           Integer, 
--PRIOPA                           Integer, 
--PRIDEP                           Integer, 
--PRIFAA                           Integer, 
--PRIFAB                           Integer, 
--TIEMPO                           Integer, 
--FORCON                           Char(1), 
--LARHOJ                           Integer, 
--COTDOL                           Numeric(8,2), 
--XXXXXX                           Char(1), 
--TASRIV                           Numeric(6,2), 
--MINRIV                           Numeric(8,2), 
--PRORIV                           Integer, 
--TA1PIB                           Numeric(6,2), 
--TA2PIB                           Numeric(6,2), 
--MINPIB                           Numeric(8,2), 
--PROSTO                           Integer, 
--PROLAB                           Integer, 
--PROMON                           Integer, 
--PROACF                           Integer, 
--PROTIP                           Integer, 
--FECSTO                           DateTime, 
--TASDIA                           Numeric(6,2), 
--LISHOS                           Integer, 
--FECHOS                           DateTime, 
--PROGRU                           Integer, 
--LISANE                           Integer, 
--FECANE                           DateTime, 
--FECCTA                           DateTime, 
--PRIBOX                           DateTime, 
--PROLPG                           Integer, 
--IMPETI                           Integer, 
--ETICAN                           Integer, 
--ETIDER                           Integer, 
--ETIINF                           Integer, 
--ETIIZQ                           Integer, 
--ETIREN                           Integer, 
--ETIANC                           Integer, 
--IMPFCR                           Integer, 
--PROFCR                           Integer, 
--PROCLA                           Integer, 
--FECOFE                           DateTime, 
--CODIAP                           Char(8), 
--PROOSO                           Integer, 
--SUCFAA                           Integer, 
--SUCFAB                           Integer, 
--SUCREM                           Integer)
--GO

IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'genClaBOS' AND TABLE_SCHEMA = 'dbf')
    DROP TABLE  [dbf].[genClaBOS]
GO
Create Table [dbf].[genClaBOS](
COD                              Integer, 
NOM                              Char(30), 
CLA                              Char(5))
GO

IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'genPrvBOS' AND TABLE_SCHEMA = 'dbf')
    DROP TABLE  [dbf].[genPrvBOS]
GO
Create Table [dbf].[genPrvBOS](
COD                              Char(2), 
NOM                              Char(30), 
VE1                              Integer, 
VE2                              Integer, 
PB1                              Integer, 
PB2                              Integer, 
REG                              Integer, 
VIE                              Integer)
GO


