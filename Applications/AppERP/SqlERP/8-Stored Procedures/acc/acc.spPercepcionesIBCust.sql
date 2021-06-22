Create Or Alter Procedure [acc].[uspGetCrudPercepcionesIBCust] 
(
		@EntityID int,@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select a.TaxID,TaxName=a.Name,
			CustomerID=isnull(b.CustomerID,0),Tasa=isnull(b.Tasa,0),
			b.ExcIniDate,b.ExcEndDate,ExcPercent=isnull(b.ExcPercent,0)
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

Create Or Alter Procedure [acc].[uspUpdCrudPercepcionesIBCust]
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
				Set Tasa=x.Tasa,ExcIniDate=x.ExcIniDate,
					ExcEndDate=x.ExcEndDate,
					ExcPercent=x.ExcPercent,
					UpdUser=@UserLog,UpdDate=getdate()
				From [acc].[PercepcionesIBCust] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (TaxID int,Tasa smallmoney,ExcIniDate date,
						ExcEndDate date,ExcPercent smallmoney) x
				Where a.CustomerID=@EntityID and a.TaxID=x.TaxID
			Insert Into [acc].[PercepcionesIBCust]
				(CustomerID,TaxID,Tasa,ExcIniDate,
					ExcEndDate,ExcPercent,UpdUser)
				Select @EntityID,x.TaxID,x.Tasa,x.ExcIniDate,
					x.ExcEndDate,x.ExcPercent,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (TaxID int,Tasa smallmoney,ExcIniDate date,
					ExcEndDate date,ExcPercent smallmoney) x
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
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

Create or Alter Procedure [acc].[uspGetPercepcionesIBCust] 
(
	@XmlPath varchar(100),@XmlCollection nvarchar(max),
	@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Declare @iDoc int,@XmlDoc varchar(max)	
		Set @XmlDoc=substring(@XmlCollection,2,len(@XmlCollection)-1)
		Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
		Select b.CustomerID,b.TaxID,TaxName=isnull(c.Name,''),
			b.Tasa,b.ExcIniDate,b.ExcEndDate,ExcPercent=isnull(b.ExcPercent,0)
			From OpenXml (@iDoc,@XmlPath,2) With (KeyID int) a
			Left Outer Join [acc].[PercepcionesIBCust] b On a.KeyID=b.CustomerID
			Left Outer Join [acc].[Taxes] c On b.TaxID=c.TaxID
			Where b.TaxID is not null and b.Tasa>0 and c.Active=1
		Set @Flag=@@Rowcount
		Exec sp_xml_removedocument @iDoc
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


