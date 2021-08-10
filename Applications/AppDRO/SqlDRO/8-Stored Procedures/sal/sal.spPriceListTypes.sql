Create Or Alter Procedure [sal].[uspGetPriceListTypes]
(
	@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select PListTypeID,Name,Active
			From [sal].[PriceListTypes]
			Where Enabled=1
	End Try
	Begin Catch
		Set @Flag=-1
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO

Create Or Alter Procedure [sal].[uspAddCrudPriceListTypes]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@UserLog varchar(20),
		@RetVal Varchar(100) output
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @Flag=1
		Begin Transaction
			Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)					
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Insert Into [sal].[PriceListTypes]
				(Name,Active,GroupID,InvTypeID,
					ApplyPTope,Priority,DateIni,DateEnd,CreUser)
				Select Name,Active,GroupID,InvTypeID,
					ApplyPTope,Priority,DateIni,DateEnd,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (Name char(30),Active bit,GroupID int,ApplyPTope bit,
						InvTypeID int,Priority int,DateIni date,DateEnd date)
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

Create Or Alter Procedure [sal].[uspUpdCrudPriceListTypes]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @Flag=1
		Begin Transaction
			Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Update [sal].[PriceListTypes]
				Set Name=x.Name,Active=x.Active,GroupID=x.GroupID,
					InvTypeID=x.InvTypeID,Priority=x.Priority,
					ApplyPTope=x.ApplyPTope,
					DateIni=x.DateIni,DateEnd=x.DateEnd,
					UpdUser=@UserLog,UpdDate=GETDATE()
				From [sal].[PriceListTypes] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (PListTypeID int,Name char(30),
					Active bit,GroupID int,InvTypeID int,ApplyPTope bit,
					Priority int,DateIni date,DateEnd date) x
				Where a.PListTypeID=x.PListTypeID	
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

Create Or Alter Procedure [sal].[uspDelCrudPriceListTypes] 
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
	@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
		Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
		Delete From [sal].[PriceListTypes]
			Where PListTypeID In (Select PListTypeID From 
				OpenXml (@iDoc,@XmlPath,2) 
				With (PListTypeID int))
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

Create Or Alter Procedure [sal].[uspGetCrudPriceListTypes] 
(
	@Condition varchar(200),@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Declare @Source varchar(100),@Columns varchar(900),@Sql varchar(1000)
		Set @Source='[sal].[vPriceListTypes]'
		Set @Columns='PListTypeID,name,active,enabled,groupid,groupname,invtypeid,
			applyptope,priority,dateini,dateend,upduser,upddate,creuser,credate' 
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


Create Or Alter Procedure [sal].[uspActCrudPriceListTypes] 
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
	@Active bit,@Enabled bit,@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
		Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
		Update [sal].[PriceListTypes] 
			Set Active=case when @Active is null then Active else @Active end,
				Enabled=case when @Enabled is null then Enabled else @Enabled end,
			UpdUser=@UserLog,UpdDate=getdate() 
			From [sal].[PriceListTypes]
			Where PListTypeID In (Select PListTypeID From 
				OpenXml (@iDoc,@XmlPath,2) 
				With (PListTypeID int))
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
