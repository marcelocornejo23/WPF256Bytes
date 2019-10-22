IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[acc].[uspGetPaymentMethodsCust]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [acc].[uspGetPaymentMethodsCust]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[acc].[uspGetPaymentMethodsSupp]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [acc].[uspGetPaymentMethodsSupp]
GO

Create Procedure [acc].[uspGetPaymentMethodsCust]
(
	@Filter int,@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select PayMethID=isnull(a.PayMethID,100),Name=isnull(a.Name,'SIN CLASIFICAR'),
			Items=count(z.CustomerID)
			From [sal].[vCustomersBase] z
			Left Outer Join [acc].[PaymentMethods] a On a.PayMethID=z.PayMethID
			Where case
					when @Filter=0 and z.Active=1 then 1
					when @Filter=1 and z.Active=0 then 1
					when @Filter=2 then 1 else 0 end=1
			Group By a.PayMethID,a.Name
			Having count(z.CustomerID)>0
	End Try
	Begin Catch
		Set @Flag=-1
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO

Create Procedure [acc].[uspGetPaymentMethodsSupp]
(
	@Filter int,@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select PayMethID=isnull(a.PayMethID,100),Name=isnull(a.Name,'SIN CLASIFICAR'),
			Items=count(z.SupplierID)
			From [pur].[vSuppliersBase] z
			Left Outer Join [acc].[PaymentMethods] a On a.PayMethID=z.PayMethID
			Where case
					when @Filter=0 and z.Active=1 then 1
					when @Filter=1 and z.Active=0 then 1
					when @Filter=2 then 1 else 0 end=1
			Group By a.PayMethID,a.Name
			Having count(z.SupplierID)>0
	End Try
	Begin Catch
		Set @Flag=-1
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO

IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[acc].[uspGetPaymentMethods]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [acc].[uspGetPaymentMethods]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[acc].[uspAddCrudPaymentMethods]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [acc].[uspAddCrudPaymentMethods]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[acc].[uspUpdCrudPaymentMethods]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [acc].[uspUpdCrudPaymentMethods]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[acc].[uspDelCrudPaymentMethods]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [acc].[uspDelCrudPaymentMethods]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[acc].[uspActCrudPaymentMethods]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [acc].[uspActCrudPaymentMethods]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[acc].[uspGetCrudPaymentMethods]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [acc].[uspGetCrudPaymentMethods]
GO


Create Procedure [acc].[uspGetPaymentMethods]
(
	@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select PayMethID,Name
			From [acc].[PaymentMethods]
	End Try
	Begin Catch
		Set @Flag=-1
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO

Create Procedure [acc].[uspAddCrudPaymentMethods]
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
			Insert Into [acc].[PaymentMethods]
				(Name,CreUser)
				Select Name,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (Name char(30))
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

Create Procedure [acc].[uspUpdCrudPaymentMethods]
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
			Update [acc].[PaymentMethods]
				Set Name=x.Name,
					UpdUser=@UserLog,UpdDate=GETDATE()
				From [acc].[PaymentMethods] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (PayMethID int,Name char(30)) x
				Where a.PayMethID=x.PayMethID	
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

Create Procedure [acc].[uspDelCrudPaymentMethods] 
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
		Delete From [acc].[PaymentMethods]
			Where PayMethID In (Select PayMethID From 
				OpenXml (@iDoc,@XmlPath,2) 
				With (PayMethID int))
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

Create Procedure [acc].[uspGetCrudPaymentMethods] 
	(
		@Condition varchar(200),@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Declare @Source varchar(100),@Columns varchar(900),@Sql varchar(1000)
		Set @Source='[acc].[PaymentMethods]'
		Set @Columns='PayMethID,name,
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