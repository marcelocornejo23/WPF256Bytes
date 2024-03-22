Create Or Alter Procedure [pur].[uspGetLabPricesProd]
(
	@LaboratoryID int,@SearchText varchar(100),
	@UserLog varchar(20)
)
As
--exec [pro].[uspGetProducts] 0,'671','mc'
--exec [pro].[uspGetProducts] 0,'7793742009594','mc'
--exec [pro].[uspGetProducts] 0,'07790375000578','mc'
--exec [pro].[uspGetProducts] 0,'L','mc'
--exec [pro].[uspGetProducts] 0,'644068','mc'
--exec [pro].[uspGetProducts] 202,'','mc'
Begin
	Begin Try
		If IsNumeric(@SearchText)=0
			Select a.ProductID,a.Name,a.Detail,
				a.LaboratoryID,LaboratoryName=isnull(b.name,''),
				a.DrugID,DrugName=isnull(c.name,''),a.Active,
				a.BarCode,a.Troquel,a.Gtin,
				a.CTempID,CTempName=isnull(d.name,''),a.CTempNote,
				a.SNTInf,a.Serialized,a.Labelled,a.HTypeID,a.ExpMinMonth,a.Discontinued
				From [pro].[Products] a
				Left Outer Join [alf].[Laboratories] b On a.LaboratoryID=b.LaboratoryID
				Left Outer Join [alf].[Drugs] c On a.DrugID=c.DrugID
				Left Outer Join [pro].[ConservationTemps] d On a.CTempID=d.CTempID
				Where (@SearchText='' 
					OR Substring(a.Name,1,len(@SearchText))=@SearchText)
					and (@LaboratoryID=0 or a.LaboratoryID=@LaboratoryID)
		Else
			Begin
				If Len(@SearchText)<6
					Select a.ProductID,a.Name,a.Detail,
						a.LaboratoryID,LaboratoryName=isnull(b.name,''),
						a.DrugID,DrugName=isnull(c.name,''),a.Active,
						a.BarCode,a.Troquel,a.Gtin,
						a.CTempID,CTempName=isnull(d.name,''),a.CTempNote,
						a.SNTInf,a.Serialized,a.Labelled,a.HTypeID,a.ExpMinMonth,a.Discontinued
						From [pro].[Products] a
						Left Outer Join [alf].[Laboratories] b On a.LaboratoryID=b.LaboratoryID
						Left Outer Join [alf].[Drugs] c On a.DrugID=c.DrugID
						Left Outer Join [pro].[ConservationTemps] d On a.CTempID=d.CTempID
						Where Convert(int,@SearchText)=a.ProductID
							and (@LaboratoryID=0 or a.LaboratoryID=@LaboratoryID)
				Else
					Select a.ProductID,a.Name,a.Detail,
						a.LaboratoryID,LaboratoryName=isnull(b.name,''),
						a.DrugID,DrugName=isnull(c.name,''),a.Active,
						a.BarCode,a.Troquel,a.Gtin,
						a.CTempID,CTempName=isnull(d.name,''),a.CTempNote,
						a.SNTInf,a.Serialized,a.Labelled,a.HTypeID,a.ExpMinMonth,a.Discontinued
						From [pro].[Products] a
						Left Outer Join [alf].[Laboratories] b On a.LaboratoryID=b.LaboratoryID
						Left Outer Join [alf].[Drugs] c On a.DrugID=c.DrugID
						Left Outer Join [pro].[ConservationTemps] d On a.CTempID=d.CTempID
						Where ((Len(@SearchText)<9 and Substring(a.Troquel,1,len(@SearchText))=@SearchText)
							or (Len(@SearchText)=13 and a.BarCode=@SearchText)
							or (Len(@SearchText)=14 and a.Gtin=@SearchText))
							and (@LaboratoryID=0 or a.LaboratoryID=@LaboratoryID)
			End
	End Try
	Begin Catch
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
GO

Create Or Alter Procedure [pur].[uspGetDocsLabPricesListProducts]
(
	@DocID int,@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select a.DocID,a.Item,a.ProductID,Units=isnull(b.Units,0),
			ProductName=isnull(b.Name,''),Detail=isnull(b.detail,''),
			a.LabProdID,a.AlfaBetaID,a.LabCode,a.DisCode,a.BarCode,
			a.Troquel,a.Gtin,a.Certificate,a.LabProduct,a.LabDetail,
			a.PriceDroSI,a.PriceDroCI,a.PricePubSI,a.PricePubCI,
			a.PricePurSI,a.PricePurCI,a.PriceUniSI,a.PriceUniCI,
			a.PriceUnlSI,a.PriceUnlCI,a.UnitPack,
			a.Iva,a.ImpInt,a.Note,a.DatAdic,a.DatVar1,a.DatVar2,
			a.Discontinued,a.TempLack,a.IvaExento,
			a.PPriceLis,a.PDisc1,a.PDisc2,a.PDisc3,a.PDisc4,
			a.PQtyIng,a.PQtyPay,a.PPriceFix,
			a.LPriceLis,a.LDisc1,a.LDisc2,a.LDisc3,a.LDisc4,
			a.LQtyIng,a.LQtyPay,a.LPriceFix,a.UpdPrice
			From [pur].[LabPricesListProducts] a
			Left Outer Join [pro].[Products] b On a.ProductID=b.ProductID
			Where a.DocID=@DocID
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

Create Or Alter Procedure [pur].[uspUpdDocsLabPricesListProducts]
(
	@XmlPath varchar(100),@XmlCollection nvarchar(max),
	@DocID int,@UserLog varchar(20)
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
			Update [pur].[LabPricesListLabProds] Set ProductID=0
				From [pur].[LabPricesListLabProds] y,
				(Select AlfaBetaID,LabCode,DisCode,BarCode,
					Troquel,Gtin,LabProduct,LabDetail,DataAdic
				From OpenXml (@iDoc,@XmlPath,2) 
					With (ItemID int,ProductID int,AlfaBetaID int,
						LabCode varchar(20),DisCode varchar(20),
						BarCode varchar(13),Troquel varchar(8),
						Gtin varchar(14),
						LabProduct varchar(100),LabDetail varchar(100),
						DatAdic varchar(100))
					Where ProductID=0) z
				Where y.DocID=@DocID and y.AlfaBetaID=z.AlfaBetaID
					and y.LabCode=z.LabCode and y.DisCode=z.DisCode
					and y.BarCode=z.BarCode and y.Troquel=z.Troquel
					and y.Gtin=z.Gtin and y.LabProduct=z.LabProduct
					and y.LabDetail=z.LabDetail	
					and y.DatAdic=z.DatAdic
			Delete From [pur].[LabPricesListProducts]
				Where DocID=@DocID
			Insert Into [pur].[LabPricesListProducts]
				(DocID,Item,ProductID,LabProdID,AlfaBetaID,LabCode,DisCode,
					BarCode,Troquel,Gtin,Certificate,LabProduct,
					LabDetail,UnitPack,Iva,ImpInt,
					PriceDroSI,PriceDroCI,PricePubSI,PricePubCI,
					PricePurSI,PricePurCI,PriceUniSI,PriceUniCI,
					PriceUnlSI,PriceUnlCI,
					Note,DatAdic,DatVar1,DatVar2,
					Discontinued,TempLack,IvaExento,
					PPriceLis,PDisc1,PDisc2,PDisc3,PDisc4,
					PQtyIng,PQtyPay,PPriceFix,
					LPriceLis,LDisc1,LDisc2,LDisc3,LDisc4,
					LQtyIng,LQtyPay,LPriceFix,UpdPrice)
				Select @DocID,x.Item,x.ProductID,x.LabProdID,x.AlfaBetaID,
					isnull(x.LabCode,''),isnull(x.DisCode,''),
					isnull(x.BarCode,''),isnull(x.Troquel,''),
					isnull(x.Gtin,''),isnull(x.Certificate,''),
					isnull(x.LabProduct,''),isnull(x.LabDetail,''),x.UnitPack,
					x.Iva,x.ImpInt,
					x.PriceDroSI,x.PriceDroCI,x.PricePubSI,x.PricePubCI,
					x.PricePurSI,x.PricePurCI,x.PriceUniSI,x.PriceUniCI,
					x.PriceUnlSI,x.PriceUnlCI,
					isnull(x.Note,''),isnull(x.DatAdic,''),
					isnull(x.DatVar1,''),isnull(x.DatVar2,''),
					x.Discontinued,x.TempLack,x.IvaExento,
					x.PPriceLis,x.PDisc1,x.PDisc2,x.PDisc3,x.PDisc4,
					x.PQtyIng,x.PQtyPay,x.PPriceFix,
					x.LPriceLis,x.LDisc1,x.LDisc2,x.LDisc3,x.LDisc4,
					x.LQtyIng,x.LQtyPay,x.LPriceFix,x.UpdPrice
					From OpenXml (@iDoc,@XmlPath,2) 
					With (Item int,ProductID int,LabProdID int,AlfaBetaID int,
						LabCode varchar(20),DisCode varchar(20),
						BarCode varchar(13),Troquel varchar(8),
						Gtin varchar(14),Certificate varchar(8),
						LabProduct varchar(100),LabDetail varchar(100),
						PriceDroSI money,PriceDroCI money,
						PricePubSI money,PricePubCI money,
						PricePurSI money,PricePurCI money,
						PriceUniSI money,PriceUniCI money,
						PriceUnlSI money,PriceUnlCI money,
						UnitPack int,Iva Money,ImpInt money,
						Note varchar(250),DatAdic varchar(100),
						DatVar1 varchar(100),DatVar2 varchar(100),
						Discontinued bit,TempLack bit,IvaExento bit,
						PPriceLis money,PDisc1 decimal(10,7),
						PDisc2 decimal(10,7),PDisc3 decimal(10,7),
						PDisc4 decimal(10,7),PQtyIng int,PQtyPay int,
						PPriceFix money,
						LPriceLis money,LDisc1 decimal(10,7),
						LDisc2 decimal(10,7),LDisc3 decimal(10,7),
						LDisc4 decimal(10,7),LQtyIng int,LQtyPay int,
						LPriceFix money,UpdPrice bit) x
			Update [pro].[Products]
				Set Active=1,Enabled=1
				From [pro].[Products] y,
				(Select ProductID=x.ProductID 
					From OpenXml (@iDoc,@XmlPath,2) 
					With (ProductID int) x
					Left Outer Join [pro].[Products] a On x.ProductID=a.ProductID
					Left Outer Join [pro].[Products] b On a.BarCode=b.BarCode and a.ProductID<>b.ProductID and b.Active=1
					Left Outer Join [pro].[Products] c On a.Gtin=b.Gtin and a.ProductID<>c.ProductID and c.Active=1
					Left Outer Join [pro].[Products] d On a.Troquel=c.Troquel and a.ProductID<>d.ProductID and d.Active=1
					Where x.ProductID>0
						and (a.Active=0 or a.Enabled=0) 
						and a.Discontinued=0
						and b.ProductID is null
						and c.ProductID is null
						and d.ProductID is null) z
				Where y.ProductID=z.ProductID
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

Create Or Alter Procedure [pur].[uspGetDocsLabPricesListProds]
(
	@LaboratoryID int,@PListID int
)
As
Select a.ProductID,ProductName=a.Name,a.Detail,a.AlfaBetaID,a.Troquel,
	a.BarCode,a.Gtin,a.Certificate,a.Units,
	LabProduct=a.Name,LabDetail=a.Detail,
	UnitPack=0,ImpInt=0,Iva=0,
	PricePubCI=0,PricePubSI=0,PriceDroCI=0,PriceDroSI=0,
	PricePurCI=0,PricePurSI=0,PriceUniSI=0,PriceUniCI=0,
	PriceUnlSI=0,PriceUnlCI=0,
	LabProdID=a.ProductID,Discontinued=0,TempLack=0,IvaExento=0,
	PPriceLis=isnull(b.PriceLis,0),
	PDisc1=isnull(b.Disc1,0),PDisc2=isnull(b.Disc2,0),
	PDisc3=isnull(b.Disc3,0),PDisc4=isnull(b.Disc4,0),
	PQtyIng=isnull(b.QtyIng,0),PQtyPay=isnull(b.QtyPay,0),
	PPriceFix=isnull(b.PriceFix,0),
	LPriceLis=0,LDisc1=0,LDisc2=0,LDisc3=0,LDisc4=0,
	LQtyIng=0,LQtyPay=0,PPriceFix=0,UpdPrice=0
	From [pro].[Products] a
	Left Outer Join [pur].[PricesListProducts] b On a.ProductID=b.ProductID and b.PListID=@PListID
	Where a.LaboratoryID=@LaboratoryID 
		--and a.Active=1
GO

Create Or Alter Procedure [pur].[uspGetDocsLabPricesListPFile]
(
	@PListID int,@XmlPath varchar(50),@XmlCollection nvarchar(max)
)
As
Begin
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try	
		Set @XmlDoc=substring(@XmlCollection,2,len(@XmlCollection)-1)
		Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
		--ASOCIA AUTOMATICAMENTE POR MEDIO DEL CODIGO DE ALFABETA, CODIGO DE BARRAS O GTIN
		Select a.Item,b.ProductID,ProductName=b.Name,b.Detail,b.Troquel,
			b.AlfaBetaID,b.BarCode,b.Gtin,b.Certificate,b.Active,b.Units,
			PriceLis=isnull(e.PriceLis,0),PriceFix=isnull(e.PriceFix,0),
			Disc1=isnull(e.Disc1,0),Disc2=isnull(e.Disc2,0),
			Disc3=isnull(e.Disc3,0),Disc4=isnull(e.Disc4,0),
			QtyIng=isnull(e.QtyIng,0),QtyPay=isnull(e.QtyPay,0)
			From OpenXml (@iDoc,@XmlPath,2) 
				With (Item int,LaboratoryID int,LabCode varchar(20),DisCode varchar(20),
					AlfaBetaID int,BarCode varchar(13),Troquel varchar(8),
					Gtin varchar(14),Certificate varchar(8),
					LabProduct varchar(100),LabDetail varchar(100),DatAdic varchar(100)) a
			Left Outer Join [pro].[Products] b On 		
				case when a.AlfaBetaID<>0 and a.AlfaBetaID=b.AlfaBetaID then 1 else 0 end=1	Or
				case when b.BarCode<>'' and isnull(a.BarCode,'')=b.BarCode then 1 else 0 end=1 Or
				case when b.Gtin<>'' and isnull(a.Gtin,'')=b.Gtin then 1 else 0 end=1
			Left Outer Join [pur].[vPricesListProducts] e On b.ProductID=e.ProductID and e.PListID=@PListID
			Where b.ProductID is not null	
		Union	--COINCIDE TOTALMENTE CON LOS DATOS GRABADOS EN LISTAS ANTERIORES
		Select a.Item,d.ProductID,ProductName=d.Name,d.Detail,d.Troquel,
			d.AlfaBetaID,d.BarCode,d.Gtin,d.Certificate,d.Active,d.Units,
			PriceLis=isnull(e.PriceLis,0),PriceFix=isnull(e.PriceFix,0),
			Disc1=isnull(e.Disc1,0),Disc2=isnull(e.Disc2,0),
			Disc3=isnull(e.Disc3,0),Disc4=isnull(e.Disc4,0),
			QtyIng=isnull(e.QtyIng,0),QtyPay=isnull(e.QtyPay,0)
			From OpenXml (@iDoc,@XmlPath,2) 
				With (Item int,LaboratoryID int,LabCode varchar(20),DisCode varchar(20),
					AlfaBetaID int,BarCode varchar(13),Troquel varchar(8),
					Gtin varchar(14),Certificate varchar(8),
					LabProduct varchar(100),LabDetail varchar(100),DatAdic varchar(100)) a
			Left Outer Join [pro].[Products] b On 		
				case when a.AlfaBetaID<>0 and a.AlfaBetaID=b.AlfaBetaID then 1 else 0 end=1	Or
				case when b.BarCode<>'' and isnull(a.BarCode,'')=b.BarCode then 1 else 0 end=1 Or
				case when b.Gtin<>'' and isnull(a.Gtin,'')=b.Gtin then 1 else 0 end=1
			Left Outer Join [pur].[LabPricesListLabProds] c On c.LaboratoryID=a.LaboratoryID and
				((case when c.LabCode<>'' and isnull(a.LabCode,'')=c.LabCode then 1 else 0 end=1 Or
					case when c.DisCode<>'' and isnull(a.DisCode,'')=c.DisCode then 1 else 0 end=1 Or
					case when c.BarCode<>'' and isnull(a.BarCode,'')=c.BarCode then 1 else 0 end=1 Or
					case when c.Gtin<>'' and isnull(a.Gtin,'')=c.Gtin then 1 else 0 end=1) OR
				(a.AlfaBetaID=c.AlfaBetaID 
					and isnull(a.LabCode,'')=c.LabCode 
					and isnull(a.DisCode,'')=c.DisCode 
					and isnull(a.BarCode,'')=c.BarCode 
					and isnull(a.Troquel,'')=c.Troquel 
					and isnull(a.Gtin,'')=c.Gtin 
					and ISNULL(a.LabProduct,'')=c.LabProduct 
					and isnull(a.LabDetail,'')=c.LabDetail
					and isnull(a.DatAdic,'')=c.DatAdic))
			Left Outer Join [pro].[Products] d On c.ProductID=d.ProductID
			Left Outer Join [pur].[vPricesListProducts] e On d.ProductID=e.ProductID and e.PListID=@PListID
			Where b.ProductID is null and d.ProductID is not null
		Union	--COINCIDE LA DESCRIPCION DEL PRODUCTO, PERO SON DIFERENTES OTROS CAMPOS
		Select a.Item,d.ProductID,ProductName=d.Name,d.Detail,d.Troquel,
			d.AlfaBetaID,d.BarCode,d.Gtin,d.Certificate,d.Active,d.Units,
			PriceLis=isnull(e.PriceLis,0),PriceFix=isnull(e.PriceFix,0),
			Disc1=isnull(e.Disc1,0),Disc2=isnull(e.Disc2,0),
			Disc3=isnull(e.Disc3,0),Disc4=isnull(e.Disc4,0),
			QtyIng=isnull(e.QtyIng,0),QtyPay=isnull(e.QtyPay,0)
			From OpenXml (@iDoc,@XmlPath,2) 
				With (Item int,LaboratoryID int,LabCode varchar(20),DisCode varchar(20),
					AlfaBetaID int,BarCode varchar(13),Troquel varchar(8),
					Gtin varchar(14),Certificate varchar(8),
					LabProduct varchar(100),LabDetail varchar(100),DatAdic varchar(100)) a
			Left Outer Join [pro].[Products] b On 		
				case when a.AlfaBetaID<>0 and a.AlfaBetaID=b.AlfaBetaID then 1 else 0 end=1	Or
				case when b.BarCode<>'' and isnull(a.BarCode,'')=b.BarCode then 1 else 0 end=1 Or
				case when b.Gtin<>'' and isnull(a.Gtin,'')=b.Gtin then 1 else 0 end=1
			Left Outer Join [pur].[LabPricesListLabProds] c On c.LaboratoryID=a.LaboratoryID 
				and replace(rtrim(isnull(a.LabProduct,''))+rtrim(isnull(a.LabDetail,''))+rtrim(isnull(a.DatAdic,'')),' ','')=
					replace(rtrim(c.LabProduct)+rtrim(c.LabDetail)+rtrim(c.DatAdic),' ','')
				and isnull(a.DatAdic,'')<>'' -----------------
				and (isnull(a.LabCode,'')<>c.LabCode 
					or isnull(a.DisCode,'')<>c.DisCode 
					or isnull(a.BarCode,'')<>c.BarCode 
					or isnull(a.Troquel,'')<>c.Troquel 
					or isnull(a.Gtin,'')<>c.Gtin)
			Left Outer Join [pro].[Products] d On c.ProductID=d.ProductID
			Left Outer Join [pur].[vPricesListProducts] e On d.ProductID=e.ProductID and e.PListID=@PListID
			Where b.ProductID is null and d.ProductID is not null
		Exec sp_xml_removedocument @iDoc		
	End Try
	Begin Catch
		If @idoc is not null Exec sp_xml_removedocument @idoc
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch			
End
GO


Create or Alter Function [pur].[ufnGetDocsLabPricesListPNote]
(
	@LaboratoryID int,@LListID int
)
Returns Table
As
Return
(
	Select z.LaboratoryID,z.LListID,
		z.AlfaBetaID,z.LabCode,z.DisCode,z.BarCode,z.Troquel,z.Gtin,z.LabProduct,z.LabDetail,z.Note
	From (Select b.LaboratoryID,b.LListID,
		a.AlfaBetaID,a.LabCode,a.DisCode,a.BarCode,a.Troquel,a.Gtin,a.LabProduct,a.LabDetail,a.Note,
		row_number() over (partition by a.AlfaBetaID,a.LabCode,a.DisCode,a.BarCode,a.Troquel,a.Gtin,a.LabProduct,a.LabDetail
			order by a.AlfaBetaID,a.LabCode,a.DisCode,a.BarCode,a.Troquel,a.Gtin,a.LabProduct,a.LabDetail,b.CreDate Desc) as r
	From [pur].[LabPricesListProducts] a
	Left Outer Join [pur].[LabPricesList] b On a.DocID=b.DocID
	Group By b.LaboratoryID,b.LListID,b.CreDate,
		a.AlfaBetaID,a.LabCode,a.DisCode,a.BarCode,a.Troquel,a.Gtin,a.LabProduct,a.LabDetail,a.Note
	) z
	Where z.LaboratoryID=@LaboratoryID 
		and z.Note<>''
		--and z.LListID=@LListID
		and z.r=1
)
GO

Create Or Alter Procedure [pur].[uspGetDocsLabPricesListPNote]
(
	@LaboratoryID int,@LListID int,
	@UserLog varchar(20)
)
As
Begin
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try	
		Select a.AlfaBetaID,a.LabCode,a.DisCode,a.BarCode,a.Troquel,
			a.Gtin,a.LabProduct,a.LabDetail,a.Note
			From [pur].[ufnGetDocsLabPricesListPNote](@LaboratoryID,@LListID) a
	End Try
	Begin Catch
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch			
End
GO

Create Or Alter Procedure [pur].[uspGetLabPricesList]
As
Begin
	Select a.*
		From [pur].[vLabPricesList] a
End	
GO

Create Or Alter Procedure [pur].[uspGetDocsLabPricesListColsDefs]
(
	@DocID int,@UserLog varchar(20)
)
As
--Exec [pur].[uspGetDocsLabPricesListColsDefs] 310,'mc'
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select a.ColID,a.Name,a.Descrip,a.ColWid,
			ColNro=isnull(b.ColNro,0),ColOrd=isnull(b.ColOrd,0),
			LabName=isnull(b.LabName,''),Note=isnull(b.Note,'')
			From [pur].[LabPriceListCols] a
			Left Outer Join [pur].[LabPricesListColsDefs] b On a.ColID=b.ColID
			and b.DocID=@DocID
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

Create Or Alter Procedure [pur].[uspUpdDocsLabPricesListColsDefs]
(
	@XmlPath varchar(100),@XmlCollection nvarchar(max),
	@DocID int,@UserLog varchar(20)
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
			Delete From [pur].[LabPricesListColsDefs]
				Where DocID=@DocID
			Insert Into [pur].[LabPricesListColsDefs]
				(DocID,ColID,ColNro,ColOrd,LabName,Note)
				Select @DocID,ColID,ColNro,ColOrd,
					isnull(LabName,''),isnull(Note,'')
					From OpenXml (@iDoc,@XmlPath,2) 
					With (ColID int,ColNro int,ColOrd int,
						LabName varchar(50),Note varchar(250))
					Where ColNro>0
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


Create Or Alter Procedure [pur].[uspAddDocsLabPricesList]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@XmlPathDetail varchar(100),@XmlPathColDef varchar(100),
		@UserLog varchar(20),@RetVal Varchar(100) output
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
			Declare @DocID int
			Insert Into [pur].[LabPricesList]
				(LaboratoryID,PTypeID,LListID,PListID,DocDate,ListNum,
					Disc1,Disc2,Disc3,Disc4,Formula,Note,CreUser)
				Select LaboratoryID,PTypeID,LListID,PListID,DocDate,ListNum,
					Disc1,Disc2,Disc3,Disc4,Formula,Note,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (LaboratoryID int,PTypeID int,LListID int,
						PListID int,DocDate date,ListNum varchar(20),
						Disc1 smallmoney,Disc2 smallmoney,
						Disc3 smallmoney,Disc4 smallmoney,
						Formula varchar(250),Note varchar(250))		
			Set @DocID=(Select Scope_Identity())								
			Set @RetVal=Convert(char(12),@DocID)
			Exec sp_xml_removedocument @iDoc
			Exec [pur].[uspUpdDocsLabPricesListProducts] @XmlPathDetail,@XmlEntity,@DocID,@UserLog
			Exec [pur].[uspUpdDocsLabPricesListColsDefs] @XmlPathColDef,@XmlEntity,@DocID,@UserLog
		Commit Transaction
	End Try
	Begin Catch
		Set @Flag=-1
		Begin Try
			Exec sp_xml_removedocument @idoc
		End Try	Begin Catch	End Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=1
		Declare @ErrorProcedure nvarchar(126)=OBJECT_NAME(@@PROCID)
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog,@ErrorProcedure
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

Create Or Alter Procedure [pur].[uspUpdDocsLabPricesList]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@XmlPathDetail varchar(100),@XmlPathColDef varchar(100),
		@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int,@DocID int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @Flag=1
		Begin Transaction
			Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Set @DocID=(Select DocID From OpenXml (@iDoc,@XmlPath,2) 
					With (DocID int))
			Update [pur].[LabPricesList]
				Set LaboratoryID=x.LaboratoryID,PTypeID=x.PTypeID,
					LListID=x.LListID,PListID=x.PListID,DocDate=x.DocDate,
					Disc1=x.Disc1,Disc2=x.Disc2,Disc3=x.Disc3,Disc4=x.Disc4,
					Formula=x.Formula,Note=x.Note,
					StdID=x.StdID,UpdUser=@UserLog,UpdDate=GETDATE()
				From [pur].[LabPricesList] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (DocID int,LaboratoryID int,PTypeID int,LListID int,
						PListID int,DocDate date,ListNum varchar(20),
						Disc1 smallmoney,Disc2 smallmoney,
						Disc3 smallmoney,Disc4 smallmoney,
						StdID char(1),Formula varchar(250),Note varchar(250))  x
				Where a.DocID=x.DocID	
			Set @Flag=@@Rowcount
			Exec sp_xml_removedocument @iDoc
			Exec [pur].[uspUpdDocsLabPricesListProducts] @XmlPathDetail,@XmlEntity,@DocID,@UserLog
			Exec [pur].[uspUpdDocsLabPricesListColsDefs] @XmlPathColDef,@XmlEntity,@DocID,@UserLog
		Commit Transaction
	End Try
	Begin Catch
		Set @Flag=-1
		Begin Try
			Exec sp_xml_removedocument @idoc
		End Try	Begin Catch	End Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=1
		Declare @ErrorProcedure nvarchar(126)=OBJECT_NAME(@@PROCID)
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog,@ErrorProcedure
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

Create Or Alter Procedure [pur].[uspDelDocsLabPricesList] 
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
		Delete From [pur].[LabPricesList]
			Where DocID In (Select DocID From 
				OpenXml (@iDoc,@XmlPath,2) 
				With (DocID int))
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

Create Or Alter Procedure [pur].[uspGetDocsLabPricesList] 
(
	@Condition varchar(200),@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Declare @Source varchar(100),@Sql varchar(1000)
		Set @Source='[pur].[vLabPricesList]'
		Set @Sql='Select * From '+@Source+' Where '+@Condition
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

Create Or Alter Procedure [pur].[uspActDocsLabPricesList] 
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
	@StdID char(1),@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
		Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
		Update [pur].[LabPricesList] 
			Set StdID=@StdID,UpdUser=@UserLog,UpdDate=getdate() 
			From [pur].[LabPricesList]
			Where DocID In (Select DocID From 
				OpenXml (@iDoc,@XmlPath,2) 
				With (DocID int))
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

Create Or Alter Procedure [pur].[uspGetLaboratoriesList]
(
	@SearchText varchar(100),@SearchByID bit,
	@UserLog varchar(20)
)
As
--exec [pur].[uspGetLaboratoriesList] 'LIS',1,'MC'
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		If @SearchText='LIS'
			Select LaboratoryID,Name,Active
				From [alf].[Laboratories]
				Where Active=1
					and LaboratoryID In (Select LaboratoryID From [pur].[LabPriceList] Group By LaboratoryID)
		Else
			Begin
				Set @SearchByID=IsNumeric(@SearchText)
				If @SearchByID=0
					Select LaboratoryID,Name,Active
						From [alf].[Laboratories]
						Where Substring(Name,1,len(@SearchText))=@SearchText
							and Enabled=1
				Else
					Select LaboratoryID,Name,Active
						From [alf].[Laboratories]
						Where LaboratoryID=Convert(int,@SearchText)
			End
	End Try
	Begin Catch
		Set @Flag=-1
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO






