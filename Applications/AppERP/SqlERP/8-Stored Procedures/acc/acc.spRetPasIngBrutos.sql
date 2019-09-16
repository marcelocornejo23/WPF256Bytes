IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[acc].[uspGetRetPasIngBrutos]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [acc].[uspGetRetPasIngBrutos]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[acc].[uspUpdRetPasIngBrutos]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [acc].[uspUpdRetPasIngBrutos]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[acc].[uspRepRetIngBrutos]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [acc].[uspRepRetIngBrutos]
GO

Create Procedure [acc].[uspGetRetPasIngBrutos] 
	(
		@DocID int,@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select a.TaxID,a.DocPto,a.DocNum,a.DocID,a.Tasa,a.Coeficiente,
			a.Minimo,a.IngBTypeID,IngBTypeName=b.Name,
			RetProvinceID=h.ProvinceID,RetProvinceName=i.Name,
			a.AmountPay,a.AmountRet,
			d.DocDate,PayPto=d.DocPto,PayNum=d.DocNum,d.SupplierID,
			SupplierName=e.Name,e.AddressStreet,e.Cuit,e.IngBInsc,
			CityName=isnull(f.Name,''),ProvCode=isnull(f.ProvCode,''),
			IvaName=isnull(g.Name,''),Comprobante=isnull(j.Comprobante,'')
			From [acc].[RetPasIngBrutos] a
			Left Outer Join [acc].[IngBrutosTypes] b On a.IngBTypeID=b.IngBTypeID
			Left Outer Join [pur].[Payments] d On a.DocID=d.DocID
			Left Outer Join [pur].[Suppliers] e On d.SupplierID=e.SupplierID
			Left Outer Join [gen].[Cities] f On e.CityID=f.CityID
			Left Outer Join [acc].[Iva] g On e.IvaID=g.IvaID
			Left Outer Join [acc].[ParIngBrutos] h On a.TaxID=h.TaxRetID
			Left Outer Join [gen].[Provinces] i On h.ProvinceID=i.ProvinceID
			Left Outer Join [acc].[Taxes] j On a.TaxID=j.TaxID
			Where a.DocID=@DocID and a.StdID<>'A'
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

Create Procedure [acc].[uspUpdRetPasIngBrutos]
(
	@DocID int,@XmlPath varchar(100),
	@XmlCollection nvarchar(max),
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
			Set @XmlDoc=substring(@XmlCollection,2,len(@XmlCollection)-1)
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc

			Update [acc].[RetPasIngBrutos]
				Set StdID='A'
				From [acc].[RetPasIngBrutos] y,
				(Select a.DocID,a.DocPto,a.DocNum
					From [acc].[RetPasIngBrutos] a
					Left Outer Join OpenXml (@iDoc,@XmlPath,2) 
					With (DocPto int,DocNum int) b
					On a.DocPto=b.DocPto and a.DocNum=b.DocNum
					Where a.DocID=@DocID and b.DocNum is null) z
				Where y.DocID=z.DocID
					and y.DocPto=z.DocPto and y.DocNum=z.DocNum

			Update [acc].[RetPasIngBrutos]
				Set IngBTypeID=z.IngBTypeID,Tasa=z.Tasa,Coeficiente=z.Coeficiente,
					Minimo=z.Minimo,AmountPay=z.AmountPay,AmountRet=z.AmountRet,
					UpdUser=@UserLog,UpdDate=getdate()
				From [acc].[RetPasIngBrutos] y,
				OpenXml (@iDoc,@XmlPath,2) 
					With (DocPto int,DocNum int,IngBTypeID int,
						Tasa smallmoney,Coeficiente smallmoney,
						Minimo money,AmountPay money,AmountRet money) z
				Where y.DocPto=z.DocPto and y.DocNum=z.DocNum
					and z.DocNum>0

			Declare @DocTyp char(2)='RI',@DocLet char(1)='X',
				@DocPto int,@DocNum int
			Select Top 1 @DocPto=DocPto,@DocNum=DocNum
				From OpenXml (@iDoc,@XmlPath,2) 
				With (DocPto int,DocNum int)
				Where DocNum=0
			If @DocNum=0
				Begin
					Set @DocNum=(Select Top 1 DocNum From [gen].[DocNums] 
						Where DocTyp=@DocTyp and Active=1 and DocLet=@DocLet and DocPto=@DocPto)
					Update [gen].[DocNums] Set DocNum=DocNum+
						(Select count(DocPto) 
							From OpenXml (@iDoc,@XmlPath,2) 
							With (DocPto int,DocNum int) Where DocNum=0)
						From [gen].[DocNums] 
						Where DocTyp=@DocTyp and Active=1 
							and DocLet=@DocLet and DocPto=@DocPto
					Insert Into [acc].[RetPasIngBrutos]
						(DocID,DocPto,DocNum,IngBTypeID,Tasa,Coeficiente,
							Minimo,AmountPay,AmountRet,TaxID,UpdUser)
						Select @DocID,DocPto,@DocNum+Item-1,IngBTypeID,Tasa,Coeficiente,
							Minimo,AmountPay,AmountRet,TaxID,@UserLog
							From OpenXml (@iDoc,@XmlPath,2) 
								With (DocPto int,DocNum int,IngBTypeID int,TaxID int,
								Tasa smallmoney,Coeficiente smallmoney,Item int,
								Minimo money,AmountPay money,AmountRet money)
							Where DocNum=0
				End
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

Create Procedure [acc].[uspRepRetIngBrutos]
(
	@DateIni char(8),@DateEnd char(8),
	@ProvinceID int,@UserLog varchar(20)
)
As
Begin
	Begin Try
		Select Doc=c.DocTyp,c.DocLet,c.DocPto,c.DocNum,
			Cuit=isnull(d.Cuit,''),Concepto=isnull(f.Name,''),
			c.DocDate,b.AmountGrav,a.Tasa,a.AmountRet,
			a.AmountPay,a.Minimo,TaxName=isnull(e.Name,''),
			CerPto=a.DocPto,CerNum=a.DocNum
		From [acc].[RetPasIngBrutos] a
		Left Outer Join [acc].[TaxBook] b On a.DocID=b.DocID
			and b.TaxID=a.TaxID
		Left Outer Join [pur].[Payments] c On a.DocID=c.DocID
		Left Outer Join [pur].[Suppliers] d On c.SupplierID=d.SupplierID
		Left Outer Join [acc].[Taxes] e On a.TaxID=e.TaxID
		Left Outer Join [acc].[IngBrutosTypes] f On a.IngBTypeID=f.IngBTypeID
		Where c.DocDate>=@DateIni and c.DocDate<dateadd(dd,1,@DateEnd)
			and (@ProvinceID=0 or e.ProvinceID=@ProvinceID)
			and a.StdID<>'A'
	End Try
	Begin Catch
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO
