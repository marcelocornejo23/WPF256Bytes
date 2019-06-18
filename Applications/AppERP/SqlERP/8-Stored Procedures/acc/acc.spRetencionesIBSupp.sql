IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[acc].[uspUpdCrudRetencionesIBSupp]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [acc].[uspUpdCrudRetencionesIBSupp]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[acc].[uspGetCrudRetencionesIBSupp]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [acc].[uspGetCrudRetencionesIBSupp]
GO

Create Procedure [acc].[uspGetCrudRetencionesIBSupp] 
	(
		@EntityID int,@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select a.TaxID,TaxName=a.Name,SupplierID=isnull(b.SupplierID,0),
			Tasa=isnull(b.Tasa,0),Coeficiente=isnull(b.Coeficiente,0),
			IMin1Ret=isnull(c.IMin1Ret,0),IMin2Ret=isnull(c.IMin2Ret,0)
			From [acc].[Taxes] a
			Left Outer Join [acc].[RetencionesIBSupp] b On a.TaxID=b.TaxID
				and b.SupplierID=@EntityID
			Left Outer Join [acc].[ParIngBrutos] c On a.TaxID=c.TaxRetID
			Where a.TaxGroupID=4 and a.TaxTypeID=10 and a.Active=1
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

Create Procedure [acc].[uspUpdCrudRetencionesIBSupp]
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
			Delete From [acc].[RetencionesIBSupp]
				Where SupplierID=@EntityID and TaxID Not In
					(Select TaxID
						From OpenXml (@iDoc,@XmlPath,2) 
						With (TaxID int)) 
			Update [acc].[RetencionesIBSupp]
				Set Tasa=x.Tasa,Coeficiente=x.Coeficiente,
					UpdUser=@UserLog,UpdDate=getdate()
				From [acc].[RetencionesIBSupp] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (TaxID int,Tasa smallmoney,Coeficiente smallmoney) x
				Where a.SupplierID=@EntityID and a.TaxID=x.TaxID
			Insert Into [acc].[RetencionesIBSupp]
				(SupplierID,TaxID,Tasa,Coeficiente,UpdUser)
				Select @EntityID,x.TaxID,x.Tasa,x.Coeficiente,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (TaxID int,Tasa smallmoney,Coeficiente smallmoney) x
					Left Outer Join [acc].[RetencionesIBSupp] y On 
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
