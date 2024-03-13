IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_purFacTypesEnt_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[purFacTypesEnt]'))
	DROP INDEX [IX_purFacTypesEnt_ID_PERIOD_COLUMNS] ON [his].[purFacTypesEnt]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'FacTypesEnt' AND TABLE_SCHEMA = 'pur')
	BEGIN
		ALTER TABLE [pur].[FacTypesEnt] SET (SYSTEM_VERSIONING = OFF) 
		DROP TABLE  [pur].[FacTypesEnt]
	END
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'purFacTypesEnt' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[purFacTypesEnt]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'FacTypesEnt' AND TABLE_SCHEMA = 'pur')
    DROP TABLE  [pur].[FacTypesEnt]
GO

CREATE TABLE [pur].[FacTypesEnt](
	[EntityID] [int] NOT NULL,
	[FacTypeID] [gen].[FacTypeID] NOT NULL,
	[FacItemID] [gen].[FacItemID] NOT NULL DEFAULT(0),
	[Description] [varchar](30) NOT NULL DEFAULT(''),
	[Active] [dbo].[Active],
	IsDefault [bit] NOT NULL DEFAULT(0),
	[OrdNum] [tinyint] NOT NULL DEFAULT(99),
	[FacComID] [int] NOT NULL DEFAULT(0),
	[FacAccID] [int] NOT NULL DEFAULT(0),
	[FacExtID] [int] NOT NULL default(0),
	[UpdUser] [dbo].[CreUser],
	[UpdDate] [dbo].[CreDate],
 CONSTRAINT [PK_pur.FacTypesEnt] PRIMARY KEY CLUSTERED 
	([EntityID] ASC, [FacTypeID] ASC, [FacItemID] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [pur].[FacTypesEnt]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [pur].[FacTypesEnt]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.purFacTypesEnt))   
GO

CREATE NONCLUSTERED INDEX IX_purFacTypesEnt_ID_PERIOD_COLUMNS   
   ON his.purFacTypesEnt (ValidFrom, ValidTo, EntityID, FacTypeID, FacItemID);   
GO

--CK-------BORRE ESTA RESTRICCION
IF  EXISTS (SELECT * FROM sys.check_constraints WHERE object_id = 
	OBJECT_ID(N'[pur].[CK_pur.FacTypesEnt]') 
	AND parent_object_id = OBJECT_ID(N'[pur].[FacTypesEnt]'))
	ALTER TABLE [pur].[FacTypesEnt] DROP CONSTRAINT [CK_pur.FacTypesEnt]
GO
Create Or Alter Function [pur].[ufnChkFacTypesEnt]
	(@EntityID int,@FacTypeID int,@FacItemID int,
		@FacAccID int,@FacComID int,@FacExtID int)
Returns varchar(35)
AS
Begin
	Declare @RetVal varchar(35)
	Set @RetVal=(Select Top 1 
		Right('00000'+Convert(varchar(5),EntityID),5)+
		Right('00000'+Convert(varchar(5),FacTypeID),5)+
		Right('00000'+Convert(varchar(5),FacAccID),5)+
		Right('00000'+Convert(varchar(5),FacComID),5)+
		Right('00000'+Convert(varchar(5),FacExtID),5)
		From [pur].[FacTypesEnt]
		Where EntityID=@EntityID and FacTypeID=@FacTypeID	
			and FacItemID<>@FacItemID
			and FacAccID=@FacAccID and @FacAccID>0
			and FacComID=@FacComID and @FacComID>0
			and FacExtID=@FacExtID)
	If @RetVal is null Set @RetVal='NOSEREPITE'
	Return (@RetVal)
End
GO
Alter Table [pur].[FacTypesEnt]
	With Check Add Constraint [CK_pur.FacTypesEnt]
	Check (Right('00000'+Convert(varchar(5),EntityID),5)+
		Right('00000'+Convert(varchar(5),FacTypeID),5)+
		Right('00000'+Convert(varchar(5),FacAccID),5)+
		Right('00000'+Convert(varchar(5),FacComID),5)+
		Right('00000'+Convert(varchar(5),FacExtID),5)<>[pur].[ufnChkFacTypesEnt]
			([EntityID],[FacTypeID],[FacItemID],
				[FacAccID],[FacComID],[FacExtID]))
GO
ALTER TABLE [pur].[FacTypesEnt] CHECK CONSTRAINT [CK_pur.FacTypesEnt]
GO

--Create Trigger [pur].[fiFacTypesEnt] On [pur].[FacTypesEnt] For Insert As
--Begin
--	Set Xact_Abort, NoCount On
--	Begin Try
--		Update [pur].[FacTypesEnt] 
--			Set FacItemID=z.FacItemID
--			From [pur].[FacTypesEnt] y,
--			(Select a.EntityID,a.FacTypeID,a.Description,
--				row_number() over (partition by a.EntityID,a.FacTypeID Order By a.Description,a.OrdNum) FacItemID
--				From Inserted i
--				Left Outer Join [pur].[FacTypesEnt] a On i.EntityID=a.EntityID and i.FacTypeID=a.FacTypeID
--				Group By a.EntityID,a.FacTypeID,a.Description,a.OrdNum) z
--			Where y.EntityID=z.EntityID
--				and y.FacTypeID=z.FacTypeID
--				and y.Description=z.Description
--				and y.FacItemID=0
--	End Try
--	Begin Catch
--		If @@Trancount>0 Rollback Transaction
--		Declare @ErrorID int,@RaisError bit=0
--		Exec [dbo].[uspErrorLog] @ErrorID Output
--		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError	
--	End Catch
--End
--GO
