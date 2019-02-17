IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[acc].[uspGetIvaTasas]') AND type in (N'P', N'PC'))
	DROP Procedure [acc].[uspGetIvaTasas]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[acc].[uspAddCrudIvaTasas]') AND type in (N'P', N'PC'))
	DROP Procedure [acc].[uspAddCrudIvaTasas]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[acc].[uspUpdCrudIvaTasas]') AND type in (N'P', N'PC'))
	DROP Procedure [acc].[uspUpdCrudIvaTasas]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[acc].[uspDelCrudIvaTasas]') AND type in (N'P', N'PC'))
	DROP Procedure [acc].[uspDelCrudIvaTasas]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[acc].[uspActCrudIvaTasas]') AND type in (N'P', N'PC'))
	DROP Procedure [acc].[uspActCrudIvaTasas]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[acc].[uspGetCrudIvaTasas]') AND type in (N'P', N'PC'))
	DROP Procedure [acc].[uspGetCrudIvaTasas]
GO

Create Procedure [acc].[uspGetIvaTasas]
(
	@TaxGroupID int
)
As
Begin
	Select IvaTasaID,Name,Tasa,IvaTypeID,IvaTypeName
		From [acc].[vIvaTasas]
		Where (@TaxGroupID=0) Or
			(@TaxGroupID=1 and ActiveSal=1) Or 
			(@TaxGroupID=2 and ActivePur=1)
End	
GO

Create Procedure [acc].[uspAddCrudIvaTasas]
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
			Insert Into [acc].[IvaTasas]
				(Name,Tasa,ActiveSal,ActivePur,IvaTypeID,IvaBookGral,CreUser)
				Select Name,Tasa,ActiveSal,ActivePur,IvaTypeID,IvaBookGral,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (Name char(30),Tasa smallmoney,IvaBookGral bit,
						ActiveSal bit,ActivePur bit,IvaTypeID tinyint)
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

Create Procedure [acc].[uspUpdCrudIvaTasas]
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
			Update [acc].[IvaTasas]
				Set Name=x.Name,Tasa=x.Tasa,
					ActiveSal=x.ActiveSal,ActivePur=x.ActivePur,
					IvaTypeID=x.IvaTypeID,IvaBookGral=x.IvaBookGral,
					UpdUser=@UserLog,UpdDate=GETDATE()
				From [acc].[IvaTasas] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (IvaTasaID int,Name char(30),Tasa smallmoney,
					ActiveSal bit,ActivePur bit,IvaTypeID tinyint,
					IvaBookGral bit) x
				Where a.IvaTasaID=x.IvaTasaID	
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

Create Procedure [acc].[uspDelCrudIvaTasas] 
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
		Delete From [acc].[IvaTasas]
			Where IvaTasaID In (Select IvaTasaID From 
				OpenXml (@iDoc,@XmlPath,2) 
				With (IvaTasaID int))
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

Create Procedure [acc].[uspGetCrudIvaTasas] 
	(
		@Condition varchar(200),@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Set @Condition=replace(@Condition,',','.')
		Declare @Source varchar(100),@Columns varchar(900),@Sql varchar(1000)
		Set @Source='[acc].[vIvaTasas]'
		Set @Columns='IvaTasaID,name,tasa,activesal,activepur,ivabookgral,
			ivatypeid,ivatypename,upduser,upddate,creuser,credate' 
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