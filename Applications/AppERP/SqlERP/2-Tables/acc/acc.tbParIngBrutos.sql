IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_accParIngBrutos_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[accParIngBrutos]'))
	DROP INDEX [IX_accParIngBrutos_ID_PERIOD_COLUMNS] ON [his].[accParIngBrutos]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'ParIngBrutos' AND TABLE_SCHEMA = 'acc')
	BEGIN
		ALTER TABLE [acc].[ParIngBrutos] SET (SYSTEM_VERSIONING = OFF) 
		DROP TABLE  [acc].[ParIngBrutos]
	END
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'accParIngBrutos' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[accParIngBrutos]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'ParIngBrutos' AND TABLE_SCHEMA = 'acc')
    DROP TABLE  [acc].[ParIngBrutos]
GO

CREATE TABLE [acc].[ParIngBrutos](
	[ProvinceID] [tinyint] NOT NULL,
	[AccVtaID] [acc].[AccountID] NOT NULL,
	[TaxPerID] [acc].[TaxID] NOT NULL,
	[TaxRetID] [acc].[TaxID] NOT NULL,
	[AgentPer] [bit] NOT NULL DEFAULT(0),
	[AgentRet] [bit] NOT NULL DEFAULT(0),
	[ExentPer] [bit] NOT NULL DEFAULT(0),
	[ExentRet] [bit] NOT NULL DEFAULT(0),
	[Tasa1Per] [money] NOT NULL DEFAULT(0),
	[IMin1Per] [money] NOT NULL DEFAULT(0),
	[Tasa2Per] [money] NOT NULL DEFAULT(0),
	[IMin2Per] [money] NOT NULL DEFAULT(0),
	[Tasa1Ret] [money] NOT NULL DEFAULT(0),
	[IMin1Ret] [money] NOT NULL DEFAULT(0),
	[Tasa2Ret] [money] NOT NULL DEFAULT(0),
	[IMin2Ret] [money] NOT NULL DEFAULT(0),
	[Adelanto] [bit] NOT NULL DEFAULT(0),
	[TasaAdel] [money] NOT NULL DEFAULT(0),
	[CoefAdel] [money] NOT NULL DEFAULT(0),
	[FrePerAct] [char](1) NOT NULL DEFAULT('M'),
	[FrePerPas] [char](1) NOT NULL DEFAULT('M'),
	[FreRetAct] [char](1) NOT NULL DEFAULT('M'),
	[FreRetPas] [char](1) NOT NULL DEFAULT('M'),
	[AppPerAct] [varchar](20) NOT NULL DEFAULT(''),
	[AppPerPas] [varchar](20) NOT NULL DEFAULT(''),
	[AppRetAct] [varchar](20) NOT NULL DEFAULT(''),
	[AppRetPas] [varchar](20) NOT NULL DEFAULT(''),
	[UpdUser] [dbo].[CreUser],
	[UpdDate] [dbo].[CreDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_acc.ParIngBrutos] PRIMARY KEY CLUSTERED 
([ProvinceID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_acc.ParIngBrutos] UNIQUE NONCLUSTERED 
([rowguid] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO
ALTER TABLE [acc].[ParIngBrutos] ADD  CONSTRAINT [DF_ParIngBrutos_rowguid]  DEFAULT (newid()) FOR [rowguid]
GO

ALTER TABLE [acc].[ParIngBrutos]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [acc].[ParIngBrutos]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.accParIngBrutos))   
GO

CREATE NONCLUSTERED INDEX IX_accParIngBrutos_ID_PERIOD_COLUMNS   
   ON his.accParIngBrutos (ValidFrom, ValidTo, ProvinceID);   
GO
