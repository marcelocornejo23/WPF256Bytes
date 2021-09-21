IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[acc].[uspUpdCrudTaxesCust]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [acc].[uspUpdCrudTaxesCust]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[acc].[uspGetCrudTaxesCust]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [acc].[uspGetCrudTaxesCust]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[acc].[uspGetDocsTaxesCust]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [acc].[uspGetDocsTaxesCust]
GO

Create or Alter Procedure [acc].[uspGetDocsTaxesCust] 
	(
		@EntityID int,@DocID int, @UserLog varchar(20)
	)
As
--EXEC [acc].[uspGetDocsTaxesCust] 2572,112511,'MC'
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select a.TaxID,TaxName=b.Name,a.Active,b.ShortName,b.TaxTypeID,
			b.AccountID,AccountName=isnull(c.Name,''),
			Coeficiente=isnull(d.Coeficiente,0),Tasa=isnull(d.Tasa,0),
			AmountGrav=isnull(d.AmountGrav,0),Amount=isnull(d.AmountTax,0)
			From [acc].[TaxesCust] a
			Left Outer Join [acc].[Taxes] b On a.TaxID=b.TaxID
			Left Outer Join [acc].[Accounts] c On b.AccountID=c.AccountID
			Left Outer Join [acc].[TaxBook] d On d.DocID=@DocID and a.TaxID=d.TaxID
			Where a.CustomerID=@EntityID and b.Active=1
		Union
		Select a.TaxID,TaxName=b.Name,Active=1,b.ShortName,b.TaxTypeID,
			b.AccountID,AccountName=isnull(c.Name,''),
			Coeficiente=a.Coeficiente,Tasa=a.Tasa,
			AmountGrav=a.AmountGrav,Amount=a.AmountTax
			From [acc].[TaxBook] a
			Left Outer Join [acc].[Taxes] b On a.TaxID=b.TaxID
			Left Outer Join [acc].[Accounts] c On b.AccountID=c.AccountID
			Where a.DocID=@DocID and a.TaxID Not In
				(Select a.TaxID From [acc].[TaxesCust] a 
					Left Outer Join [acc].[Taxes] b On a.TaxID=b.TaxID
					Where a.CustomerID=@EntityID and b.Active=1)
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

Create Procedure [acc].[uspGetCrudTaxesCust] 
(
		@EntityID int,@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select a.CustomerID,a.TaxID,TaxName=b.Name,a.Active,b.TaxTypeID,b.TaxGroupID,b.ShortName
			From [acc].[TaxesCust] a
			Left Outer Join [acc].[Taxes] b On a.TaxID=b.TaxID
			Where a.CustomerID=@EntityID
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

Create Procedure [acc].[uspUpdCrudTaxesCust]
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
			Delete From [acc].[TaxesCust]
				Where CustomerID=@EntityID and TaxID Not In
					(Select TaxID
						From OpenXml (@iDoc,@XmlPath,2) 
						With (TaxID int)) 
			Update [acc].[TaxesCust]
				Set Active=x.Active,UpdUser=@UserLog,UpdDate=getdate()
				From [acc].[TaxesCust] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (TaxID int,Active bit) x
				Where a.CustomerID=@EntityID and a.TaxID=x.TaxID
			Insert Into [acc].[TaxesCust]
				(CustomerID,TaxID,Active,UpdUser)
				Select @EntityID,x.TaxID,x.Active,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (TaxID int,Active bit) x
					Left Outer Join [acc].[TaxesCust] y On 
						@EntityID=y.CustomerID and x.TaxID=y.TaxID
					Where y.CustomerID Is Null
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

