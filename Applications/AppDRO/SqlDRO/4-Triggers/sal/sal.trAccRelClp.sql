Create Schema clp
GO
CREATE TABLE [clp].[AccRel](
	[DocID] [gen].[DocID] NOT NULL,
	[DocIDD] [gen].[DocID] NOT NULL,
	[DocD] [gen].[DocAccount] NOT NULL,
	[DocIDC] [gen].[DocID] NOT NULL,
	[DocC] [gen].[DocAccount] NOT NULL,
	[Amount] [gen].[Amount] NOT NULL,
	[UpdDate] [dbo].[CreDate],
	[RetVal] [int] NOT NULL DEFAULT(0),
 CONSTRAINT [PK_sal.AccRel] PRIMARY KEY CLUSTERED 
	([DocID] ASC, [DocIDD] ASC, [DocIDC] Asc, [UpdDate]	Asc)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[sal].[fuAccRelClp]'))
	Drop Trigger [sal].[fuAccRelClp]
IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[sal].[fdAccRelClp]'))
	Drop Trigger [sal].[fdAccRelClp]
GO

Create Trigger [sal].[fuAccRelClp] On [sal].[AccRel] For Update As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Insert Into [clp].[AccRel]
			(DocID,DocIDD,DocD,DocIDC,DocC,Amount)
			Select i.DocID,i.DocIDD,i.DocD,i.DocIDC,i.DocC,
				Amount=i.Amount-d.Amount
				From Inserted i	
				Left Outer Join Deleted d On i.DocID=d.DocID
					and i.DocIDD=d.DocIDD
					and i.DocIDC=d.DocIDC
				Left Outer Join [clp].[AccRel] z On i.DocID=z.DocID
					and i.DocIDD=z.DocIDD
					and i.DocIDC=z.DocIDC
				Where i.Amount<>d.Amount
					and d.RetVal=1
					and z.DocID is null
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError	
	End Catch
End
GO


Create Trigger [sal].[fdAccRelClp] On [sal].[AccRel] For Delete As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Insert Into [clp].[AccRel]
			(DocID,DocIDD,DocD,DocIDC,DocC,Amount)
			Select d.DocID,d.DocIDD,d.DocD,d.DocIDC,d.DocC,d.Amount*-1
				From Deleted d		
				Where d.RetVal=1
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError	
	End Catch
End
GO
