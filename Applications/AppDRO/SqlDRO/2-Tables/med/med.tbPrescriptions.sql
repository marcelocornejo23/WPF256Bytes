IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_medPrescriptions_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[medPrescriptions]'))
	DROP INDEX [IX_medPrescriptions_ID_PERIOD_COLUMNS] ON [his].[medPrescriptions]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'Prescriptions' AND TABLE_SCHEMA = 'med')
	BEGIN
		ALTER TABLE [med].[Prescriptions] SET (SYSTEM_VERSIONING = OFF) 
		DROP TABLE  [med].[Prescriptions]
	END
GO

IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'medPrescriptions' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[medPrescriptions]
GO

CREATE TABLE [med].[Prescriptions](
	[DocID] [gen].[DocID] IDENTITY(1,1) NOT NULL,
	[DocTyp] [gen].[DocTyp] NOT NULL default('PM'),
	[MedInsID] [med].[MedInsID] NOT NULL,
	[FacTypeID] [gen].[FacTypeID] NOT NULL,
	[PresNumb] [med].[PresNumb] NOT NULL,
	[PresDate] [date] NULL,
	[AuthCode] [med].[AuthCode] NOT NULL,
	[AuthDate] [date] NULL,
	[MemberID] [med].[MemberID] NOT NULL,
	[PhysicianID] [med].[PhysicianID] NOT NULL Default(0),
	[DiagnoseID] [med].[DiagnoseID] NOT NULL Default(0),
	[StdID] [gen].[StdID],
	[StdCauseID] [gen].[StdCauseID],
	[StdNote] [gen].[Note],
	[StdWFlowID] [gen].[StdWFlowID],
	[Note] [gen].[Note],
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[CreUser] [dbo].[CreUser],
	[CreDate] [dbo].[CreDate],
 CONSTRAINT [PK_sal.Prescriptions] PRIMARY KEY CLUSTERED 
	([DocID] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO


ALTER TABLE [med].[Prescriptions]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [med].[Prescriptions]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.medPrescriptions))   
GO

CREATE NONCLUSTERED INDEX IX_medPrescriptions_ID_PERIOD_COLUMNS   
   ON his.medPrescriptions (ValidFrom, ValidTo, DocID);   
GO



