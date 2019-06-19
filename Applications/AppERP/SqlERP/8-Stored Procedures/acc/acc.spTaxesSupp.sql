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
		Select a.TaxID,TaxName=a.Name,Active=1,a.ShortName,a.TaxTypeID,
			a.AccountID,AccountName=isnull(b.Name,''),
			Coeficiente=isnull(case when c.Coeficiente is not null then c.Coeficiente else e.Coeficiente end,0),
			Tasa=isnull(case when c.Tasa is not null then c.Tasa else e.Tasa end,0),
			AmountGrav=isnull(c.AmountGrav,0),Amount=isnull(c.AmountTax,0)
			From [acc].[Taxes] a
			Left Outer Join [acc].[Accounts] b On a.AccountID=b.AccountID
			Left Outer Join [acc].[TaxBook] c On c.DocID=@DocID and a.TaxID=c.TaxID
			Left Outer Join [pur].[Suppliers] d On d.SupplierID=@EntityID
			Left Outer Join [acc].[RetencionesIBSupp] e On a.TaxID=e.TaxID
				and e.SupplierID=@EntityID
			Where a.TaxGroupID=4 and ((a.Active=1 and 
				case when a.TaxTypeID=10 and d.IngBTypeID In (0,6) then 0 else 1 end=1)
			or c.DocID is not null)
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

