IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[acc].[uspUpdCrudPercepcionesIBCust]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [acc].[uspUpdCrudPercepcionesIBCust]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[acc].[uspGetCrudPercepcionesIBCust]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [acc].[uspGetCrudPercepcionesIBCust]
GO

Create Procedure [acc].[uspGetCrudPercepcionesIBCust] 
	(
		@EntityID int,@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select a.TaxID,TaxName=a.Name,
			CustomerID=isnull(b.CustomerID,0),Tasa=isnull(b.Tasa,0)
			From [acc].[Taxes] a
			Left Outer Join [acc].[PercepcionesIBCust] b On a.TaxID=b.TaxID
				and b.CustomerID=@EntityID
			Where a.TaxGroupID=1 and a.TaxTypeID=3 and a.Active=1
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

Create Procedure [acc].[uspUpdCrudPercepcionesIBCust]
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
			Delete From [acc].[PercepcionesIBCust]
				Where CustomerID=@EntityID and TaxID Not In
					(Select TaxID
						From OpenXml (@iDoc,@XmlPath,2) 
						With (TaxID int)) 
			Update [acc].[PercepcionesIBCust]
				Set Tasa=x.Tasa,UpdUser=@UserLog,UpdDate=getdate()
				From [acc].[PercepcionesIBCust] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (TaxID int,Tasa smallmoney) x
				Where a.CustomerID=@EntityID and a.TaxID=x.TaxID
			Insert Into [acc].[PercepcionesIBCust]
				(CustomerID,TaxID,Tasa,UpdUser)
				Select @EntityID,x.TaxID,x.Tasa,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (TaxID int,Tasa smallmoney) x
					Left Outer Join [acc].[PercepcionesIBCust] y On 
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
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO
