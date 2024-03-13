IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_salFacTypesEnt_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[salFacTypesEnt]'))
	DROP INDEX [IX_salFacTypesEnt_ID_PERIOD_COLUMNS] ON [his].[salFacTypesEnt]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'FacTypesEnt' AND TABLE_SCHEMA = 'sal')
	BEGIN
		ALTER TABLE [sal].[FacTypesEnt] SET (SYSTEM_VERSIONING = OFF) 
		DROP TABLE  [sal].[FacTypesEnt]
	END
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'salFacTypesEnt' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[salFacTypesEnt]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'FacTypesEnt' AND TABLE_SCHEMA = 'sal')
    DROP TABLE  [sal].[FacTypesEnt]
GO

CREATE TABLE [sal].[FacTypesEnt](
	[EntityID] [int] NOT NULL,
	[FacTypeID] [gen].[FacTypeID] NOT NULL,
	[FacItemID] [gen].[FacItemID] NOT NULL DEFAULT(0),
	[Description] [varchar](30) NOT NULL DEFAULT(''),
	[Active] [dbo].[Active],
	[IsDefault] [bit] NOT NULL DEFAULT(0),
	[OrdNum] [tinyint] NOT NULL DEFAULT(99),
	[FacComID] [int] NOT NULL DEFAULT(0),
	[FacAccID] [int] NOT NULL DEFAULT(0),
	[FacDocID] [int] NOT NULL DEFAULT(0),
	[FacSalID] [int] NOT NULL DEFAULT(0),
	[FacExtID] [int] NOT NULL default(0),
	[UpdUser] [dbo].[CreUser],
	[UpdDate] [dbo].[CreDate],
 CONSTRAINT [PK_sal.FacTypesEnt] PRIMARY KEY CLUSTERED 
	([EntityID] ASC, [FacTypeID] ASC, [FacItemID] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [sal].[FacTypesEnt]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [sal].[FacTypesEnt]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.salFacTypesEnt))   
GO

CREATE NONCLUSTERED INDEX IX_salFacTypesEnt_ID_PERIOD_COLUMNS   
   ON his.salFacTypesEnt (ValidFrom, ValidTo, EntityID, FacTypeID, FacItemID);   
GO


--CK-------BORRE ESTA RESTRICCION
IF  EXISTS (SELECT * FROM sys.check_constraints WHERE object_id = 
	OBJECT_ID(N'[sal].[CK_sal.FacTypesEnt]') 
	AND parent_object_id = OBJECT_ID(N'[sal].[FacTypesEnt]'))
	ALTER TABLE [sal].[FacTypesEnt] DROP CONSTRAINT [CK_sal.FacTypesEnt]
GO
Create Or Alter Function [sal].[ufnChkFacTypesEnt]
	(@EntityID int,@FacTypeID int,@FacItemID int,
		@FacAccID int,@FacComID int,
		@FacDocID int,@FacSalID int,@FacExtID int)
Returns varchar(35)
AS
Begin
	Declare @RetVal varchar(35)
	Set @RetVal=(Select Top 1 
		Right('00000'+Convert(varchar(5),EntityID),5)+
		Right('00000'+Convert(varchar(5),FacTypeID),5)+
		Right('00000'+Convert(varchar(5),FacAccID),5)+
		Right('00000'+Convert(varchar(5),FacComID),5)+
		Right('00000'+Convert(varchar(5),FacDocID),5)+
		Right('00000'+Convert(varchar(5),FacSalID),5)+
		Right('00000'+Convert(varchar(5),FacExtID),5)
		From [sal].[FacTypesEnt]
		Where EntityID=@EntityID and FacTypeID=@FacTypeID	
			and FacItemID<>@FacItemID
			and FacAccID=@FacAccID and @FacAccID>0
			and FacComID=@FacComID and @FacComID>0
			and FacDocID=@FacDocID and @FacDocID>0
			and FacSalID=@FacSalID and @FacSalID>0
			and FacExtID=@FacExtID)
	If @RetVal is null Set @RetVal='NOSEREPITE'
	Return (@RetVal)
End
GO
Alter Table [sal].[FacTypesEnt]
	With Check Add Constraint [CK_sal.FacTypesEnt]
	Check (Right('00000'+Convert(varchar(5),EntityID),5)+
		Right('00000'+Convert(varchar(5),FacTypeID),5)+
		Right('00000'+Convert(varchar(5),FacAccID),5)+
		Right('00000'+Convert(varchar(5),FacComID),5)+
		Right('00000'+Convert(varchar(5),FacDocID),5)+
		Right('00000'+Convert(varchar(5),FacSalID),5)+
		Right('00000'+Convert(varchar(5),FacExtID),5)<>[sal].[ufnChkFacTypesEnt]
			([EntityID],[FacTypeID],[FacItemID],[FacAccID],[FacComID],
				[FacDocID],[FacSalID],[FacExtID]))
GO
ALTER TABLE [sal].[FacTypesEnt] CHECK CONSTRAINT [CK_sal.FacTypesEnt]
GO

--Create Trigger [sal].[fiFacTypesEnt] On [sal].[FacTypesEnt] For Insert As
--Begin
--	Set Xact_Abort, NoCount On
--	Begin Try
--		Update [sal].[FacTypesEnt] 
--			Set FacItemID=z.FacItemID
--			From [sal].[FacTypesEnt] y,
--			(Select a.EntityID,a.FacTypeID,a.Description,
--				row_number() over (partition by a.EntityID,a.FacTypeID Order By a.Description,a.OrdNum) FacItemID
--				From Inserted i
--				Left Outer Join [sal].[FacTypesEnt] a On i.EntityID=a.EntityID and i.FacTypeID=a.FacTypeID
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
