IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbo].[uspUpdCrudLocationForms]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspUpdCrudLocationForms]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbo].[uspGetCrudLocationForms]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspGetCrudLocationForms]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbo].[uspRepLocations]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspRepLocations]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbo].[uspAddCrudLocations]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspAddCrudLocations]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbo].[uspUpdCrudLocations]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspUpdCrudLocations]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbo].[uspDelCrudLocations]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspDelCrudLocations]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbo].[uspActCrudLocations]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspActCrudLocations]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbo].[uspGetCrudLocations]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspGetCrudLocations]
GO

Create Procedure [dbo].[uspRepLocations]
(
	@Filter TinyInt,@UserLog varchar(20)
)
As
Begin
	Begin Try
	Select a.LocationID,a.Name
		From [dbo].[Locations] a
		Where a.Enabled=1 and (case when @Filter=0 and a.Active=1 then 1
			when @Filter=1 and a.Active=0 then 1
			when @Filter=2 then 1 else 0 end=1)
	End Try
	Begin Catch
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO

Create Procedure [dbo].[uspGetCrudLocationForms] 
(
		@EntityID int,@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select LocationID=@EntityID,a.PrintFormID,PrintFormName=a.Name,
			a.PaperSize,a.PaperType,a.Orientation,a.BothSides,a.PagesPerSheet,
			PrintTrayID=isnull(c.PrintTrayID,0),PrinterName=isnull(c.PrinterName,''),
			Location=isnull(c.Location,'')
			From [dbo].[vPrintForms] a
			Left Outer Join [dbo].[LocationForms] b On a.PrintFormID=b.PrintFormID
				and b.LocationID=@EntityID
			Left Outer Join [dbo].[vPrinterTrays] c On b.PrintTrayID=c.PrintTrayID
			Where a.Active=1 and a.Enabled=1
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

Create Procedure [dbo].[uspUpdCrudLocationForms] 
(
	@XmlPath varchar(100),@XmlCollection nvarchar(max),
	@EntityID int,@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @Flag=1
		Begin Transaction
			Set @XmlDoc=substring(@XmlCollection,2,len(@XmlCollection)-1)
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Delete From [dbo].[LocationForms]
				Where LocationID=@EntityID and PrintTrayID=0
			Update [dbo].[LocationForms]
				Set PrintTrayID=x.PrintTrayID
				From [dbo].[LocationForms] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (PrintFormID int,PrintTrayID int) x
				Where a.LocationID=@EntityID and a.PrintFormID=x.PrintFormID
			Insert Into [dbo].[LocationForms]
				(LocationID,PrintFormID,PrintTrayID)
				Select @EntityID,x.PrintFormID,x.PrintTrayID
					From OpenXml (@iDoc,@XmlPath,2) 
					With (PrintFormID int,PrintTrayID int) x
					Left Outer Join [dbo].[LocationForms] y On 
						@EntityID=y.LocationID and x.PrintFormID=y.PrintFormID
					Where y.LocationID Is Null
			Set @Flag=@@Rowcount
			Exec sp_xml_removedocument @iDoc
		Commit Transaction
	End Try
	Begin Catch
		Set @Flag=-1
		If @idoc is not null Exec sp_xml_removedocument @idoc
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

Create Procedure [dbo].[uspAddCrudLocations]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@XmlPathPrinterForms varchar(100),
		@UserLog varchar(20),@RetVal Varchar(100) output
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
			Insert Into [dbo].[Locations]
				(Name,Active,PrintServerID,CreUser)
				Select Name,Active,PrintServerID,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (Name varchar(20),Active bit,PrintServerID int)
			Declare @EntityID int=(Select Scope_Identity())
			Set @RetVal=Convert(varchar(100),@EntityID)
			Exec sp_xml_removedocument @iDoc
			Exec [dbo].[uspUpdCrudLocationForms] @XmlPathPrinterForms,@XmlEntity,@EntityID,@UserLog
		Commit Transaction
	End Try
	Begin Catch
		Set @Flag=-1
		Begin Try
			Exec sp_xml_removedocument @idoc
		End Try	Begin Catch	End Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=1
		Declare @ErrorProcedure nvarchar(126)=OBJECT_NAME(@@PROCID)
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog,@ErrorProcedure
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

Create Procedure [dbo].[uspUpdCrudLocations]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
	@XmlPathPrinterForms varchar(100),@UserLog varchar(20)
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
			Update [dbo].[Locations]
				Set Name=x.Name,Active=x.Active,PrintServerID=x.PrintServerID,
					UpdUser=@UserLog,UpdDate=GETDATE()
				From [dbo].[Locations] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (LocationID int,Name varchar(20),Active bit,
						PrintServerID int) x
				Where a.LocationID=x.LocationID	
			Set @Flag=@@Rowcount
			Declare @EntityID int=(Select LocationID 
				From OpenXml (@iDoc,@XmlPath,2) With (LocationID int))
			Exec sp_xml_removedocument @iDoc
			Exec [dbo].[uspUpdCrudLocationForms] @XmlPathPrinterForms,@XmlEntity,@EntityID,@UserLog
		Commit Transaction
	End Try
	Begin Catch
		Set @Flag=-1
		Begin Try
			Exec sp_xml_removedocument @idoc
		End Try	Begin Catch	End Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=1
		Declare @ErrorProcedure nvarchar(126)=OBJECT_NAME(@@PROCID)
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog,@ErrorProcedure
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

Create Procedure [dbo].[uspDelCrudLocations] 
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
		Delete From [dbo].[Locations]
			Where LocationID In (Select LocationID From 
				OpenXml (@iDoc,@XmlPath,2) 
				With (LocationID int))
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

Create Procedure [dbo].[uspActCrudLocations] 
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
		Update [dbo].[Locations] 
			Set Active=case when @Active is null then Active else @Active end,
				Enabled=case when @Enabled is null then Enabled else @Enabled end,
			UpdUser=@UserLog,UpdDate=getdate() 
			From [dbo].[Locations]
			Where LocationID In (Select LocationID From 
				OpenXml (@iDoc,@XmlPath,2) 
				With (LocationID int))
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

Create Procedure [dbo].[uspGetCrudLocations] 
	(
		@Condition varchar(200),@UserLog varchar(20)
	)
As
Begin
	Set Nocount On
	Declare @Flag int
	Begin Try
		Declare @Source varchar(100),@Columns varchar(500),@Sql varchar(1000)
		Set @Source='[dbo].[Locations]'
		Set @Columns='Locationid,name,active,enabled,printserverid,
			upduser,upddate,creuser,credate' 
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

