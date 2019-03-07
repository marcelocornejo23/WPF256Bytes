IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[acc].[uspUpdCrudTaxesSupp]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [acc].[uspUpdCrudTaxesSupp]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[acc].[uspGetCrudTaxesSupp]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [acc].[uspGetCrudTaxesSupp]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[acc].[uspGetDocsTaxesSupp]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [acc].[uspGetDocsTaxesSupp]
GO

Create Procedure [acc].[uspGetDocsTaxesSupp] 
	(
		@EntityID int,@DocID int, @UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select a.TaxID,TaxName=b.Name,a.Active,b.ShortName,
			b.AccountID,AccountName=isnull(c.Name,''),
			Coeficiente=isnull(d.Coeficiente,0),Tasa=isnull(d.Tasa,0),
			AmountGrav=isnull(d.AmountGrav,0),Amount=isnull(d.AmountTax,0)
			From [acc].[TaxesSupp] a
			Left Outer Join [acc].[Taxes] b On a.TaxID=b.TaxID
			Left Outer Join [acc].[Accounts] c On b.AccountID=c.AccountID
			Left Outer Join [acc].[TaxBook] d On d.DocID=@DocID and a.TaxID=d.TaxID
			Where a.SupplierID=@EntityID
		Union
		Select a.TaxID,TaxName=b.Name,Active=1,b.ShortName,
			b.AccountID,AccountName=isnull(c.Name,''),
			Coeficiente=a.Coeficiente,Tasa=a.Tasa,
			AmountGrav=a.AmountGrav,Amount=a.AmountTax
			From [acc].[TaxBook] a
			Left Outer Join [acc].[Taxes] b On a.TaxID=b.TaxID
			Left Outer Join [acc].[Accounts] c On b.AccountID=c.AccountID
			Where a.DocID=@DocID and a.TaxID Not In
				(Select TaxID From [acc].[TaxesSupp] Where SupplierID=@EntityID)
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

Create Procedure [acc].[uspGetCrudTaxesSupp] 
	(
		@EntityID int,@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select a.SupplierID,a.TaxID,TaxName=b.Name,a.Active,b.TaxTypeID,b.TaxGroupID,b.ShortName
			From [acc].[TaxesSupp] a
			Left Outer Join [acc].[Taxes] b On a.TaxID=b.TaxID
			Where a.SupplierID=@EntityID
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

Create Procedure [acc].[uspUpdCrudTaxesSupp]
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
			Delete From [acc].[TaxesSupp]
				Where SupplierID=@EntityID and TaxID Not In
					(Select TaxID
						From OpenXml (@iDoc,@XmlPath,2) 
						With (TaxID int)) 
			Update [acc].[TaxesSupp]
				Set Active=x.Active,UpdUser=@UserLog,UpdDate=getdate()
				From [acc].[TaxesSupp] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (TaxID int,Active bit) x
				Where a.SupplierID=@EntityID and a.TaxID=x.TaxID
			Insert Into [acc].[TaxesSupp]
				(SupplierID,TaxID,Active,UpdUser)
				Select @EntityID,x.TaxID,x.Active,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (TaxID int,Active bit) x
					Left Outer Join [acc].[TaxesSupp] y On 
						@EntityID=y.SupplierID and x.TaxID=y.TaxID
					Where y.SupplierID Is Null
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

