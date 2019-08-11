IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbo].[uspGetPrintForms]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspGetPrintForms]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbo].[uspAddCrudPrintForms]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspAddCrudPrintForms]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbo].[uspUpdCrudPrintForms]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspUpdCrudPrintForms]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbo].[uspDelCrudPrintForms]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspDelCrudPrintForms]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbo].[uspActCrudPrintForms]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspActCrudPrintForms]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbo].[uspGetCrudPrintForms]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspGetCrudPrintForms]
GO

Create Procedure [dbo].[uspGetPrintForms]
(
	@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select a.PrintFormID,a.Name,PaperSize=isnull(b.Name,''),
			PaperType=isnull(c.Name,''),a.Orientation,
			a.BothSides,a.PagesPerSheet
			From [dbo].[PrintForms] a
			Left Outer Join [dbo].[PaperSizes] b On a.PaperSizeID=b.PaperSizeID
			Left Outer Join [dbo].[PaperTypes] c On a.PaperTypeID=c.PaperTypeID
			Where a.Active=1
	End Try
	Begin Catch
		Set @Flag=-1
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO

Create Procedure [dbo].[uspAddCrudPrintForms]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@UserLog varchar(20),
		@RetVal Varchar(100) output
)
As
Begin
	Set Nocount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @Flag=1
		Begin Transaction
			Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)					
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Insert Into [dbo].[PrintForms]
				(Name,Active,PaperSizeID,PaperTypeID,Orientation,
					BothSides,PagesPerSheet,CreUser)
				Select Name,Active,PaperSizeID,PaperTypeID,Orientation,
					BothSides,PagesPerSheet,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (Name varchar(20),Active bit,PaperSizeID tinyint,
						PaperTypeID tinyint,Orientation char(10),
						BothSides varchar(20),PagesPerSheet tinyint)
			Set @RetVal=Convert(varchar(100),(Select Scope_Identity()))
			Exec sp_xml_removedocument @iDoc
		Commit Transaction
	End Try
	Begin Catch
		Set @Flag=-1
		If @idoc is not null Exec sp_xml_removedocument @idoc
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

Create Procedure [dbo].[uspUpdCrudPrintForms]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@UserLog varchar(20)
)
As
Begin
	Set Nocount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @Flag=1
		Begin Transaction
			Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Update [dbo].[PrintForms]
				Set Name=x.Name,Active=x.Active,PaperSizeID=x.PaperSizeID,
					PaperTypeID=x.PaperTypeID,Orientation=x.Orientation,
					BothSides=x.BothSides,PagesPerSheet=x.PagesPerSheet,
					UpdUser=@UserLog,UpdDate=GETDATE()
				From [dbo].[PrintForms] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (PrintFormID int,Name varchar(20),Active bit,
						PaperSizeID tinyint,PaperTypeID tinyint,
						Orientation char(10),BothSides varchar(20),
						PagesPerSheet tinyint) x
				Where a.PrintFormID=x.PrintFormID	
			Set @Flag=@@Rowcount
			Exec sp_xml_removedocument @iDoc
		Commit Transaction
	End Try
	Begin Catch
		Set @Flag=-1
		If @idoc is not null Exec sp_xml_removedocument @idoc
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

Create Procedure [dbo].[uspDelCrudPrintForms] 
	(
		@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@UserLog varchar(20)
	)
As
Begin
	Set Nocount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
		Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
		Delete From [dbo].[PrintForms]
			Where PrintFormID In (Select PrintFormID From 
				OpenXml (@iDoc,@XmlPath,2) 
				With (PrintFormID int))
		Set @Flag=@@Rowcount
		Exec sp_xml_removedocument @iDoc
	End Try
	Begin Catch
		Set @Flag=-1
		If @idoc is not null Exec sp_xml_removedocument @idoc
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO


Create Procedure [dbo].[uspActCrudPrintForms] 
	(
		@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@Active bit,@Enabled bit,@UserLog varchar(20)
	)
As
Begin
	Set Nocount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
		Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
		Update [dbo].[PrintForms] 
			Set Active=case when @Active is null then Active else @Active end,
				Enabled=case when @Enabled is null then Enabled else @Enabled end,
			UpdUser=@UserLog,UpdDate=getdate() 
			From [dbo].[PrintForms]
			Where PrintFormID In (Select PrintFormID From 
				OpenXml (@iDoc,@XmlPath,2) 
				With (PrintFormID int))
		Set @Flag=@@Rowcount
		Exec sp_xml_removedocument @iDoc
	End Try
	Begin Catch
		Set @Flag=-1
		If @idoc is not null Exec sp_xml_removedocument @idoc
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

Create Procedure [dbo].[uspGetCrudPrintForms] 
	(
		@Condition varchar(200),@UserLog varchar(20)
	)
As
Begin
	Set Nocount On
	Declare @Flag int
	Begin Try
		Declare @Source varchar(100),@Columns varchar(500),@Sql varchar(1000)
		Set @Source='[dbo].[PrintForms]'
		Set @Columns='PrintFormID,name,active,enabled,papersizeid,papertypeid,bothsides,
			orientation,pagespersheet,upduser,upddate,creuser,credate' 
		Set @Sql='Select '+@Columns+' From '+@Source+' Where '+@Condition
		Exec(@Sql)
		Set @Flag=@@Rowcount
	End Try
	Begin Catch
		Set @Flag=-1
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO