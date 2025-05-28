Create or Alter View [pro].[vProductsLabel]
As
	Select a.ProductID,a.Name,a.Detail,a.Troquel,a.BarCode,
		a.Active,a.SntInf,a.Serialized,a.Labelled,a.UnitItem,a.Units,
		a.UnitPack,a.CTempID,a.CTempNote,
		a.HTypeID,a.CTypeID,a.STypeID,a.ProdFraID,
		GTIN=case when gtin='' and a.barcode<>'' 
			then '0'+a.BarCode else a.GTIN end,
		LaboratoryName=isnull(b.Name,''),
		DrugName=isnull(c.Name,''),
		CTempName=isnull(d.Name,'')
		From [pro].[Products] a
		Left Outer Join [alf].[Laboratories] b On a.LaboratoryID=b.LaboratoryID
		Left Outer Join [alf].[Drugs] c On a.DrugID=c.DrugID
		Left Outer Join [pro].[ConservationTemps] d On a.CTempID=d.CTempID
	Union
	--OTROS GTIN QUE TUVO EL PRODUCTO
	Select a.ProductID,a.Name,a.Detail,z.Troquel,z.BarCode,
		z.Active,a.SntInf,a.Serialized,a.Labelled,a.UnitItem,a.Units,
		a.UnitPack,a.CTempID,a.CTempNote,
		a.HTypeID,a.CTypeID,a.STypeID,a.ProdFraID,z.GTIN,
		LaboratoryName=isnull(b.Name,''),
		DrugName=isnull(c.Name,''),
		CTempName=isnull(d.Name,'')
		From [pro].[Batchs] z
		Left Outer Join [pro].[Products] y On z.Gtin=y.Gtin
		Left Outer Join [pro].[Products] a On z.ProductID=a.ProductID
		Left Outer Join [alf].[Laboratories] b On a.LaboratoryID=b.LaboratoryID
		Left Outer Join [alf].[Drugs] c On a.DrugID=c.DrugID
		Left Outer Join [pro].[ConservationTemps] d On a.CTempID=d.CTempID
		Where z.Active=1 and z.Gtin<>'' and y.ProductID is null
GO


Create Or Alter Procedure [pro].[uspGetProductByLabel]
(
	@Search varchar(100),@UserLog varchar(20)
)
As
Begin
	Begin Try
		Declare @ProductID int
		Set @Search=UPPER(rtrim(@Search))
		If Len(@Search)<12
			Begin
				If IsNumeric(@Search)=1
					Select Top 1 * From [pro].[vProductsLabel]
						Where productid=convert(int,@Search)
				Else
					Select Top 1 * From [pro].[vProductsLabel]
						Where name like rtrim(@Search)+'%'
			End			
		If LEN(@Search)=13 or LEN(@Search)= 12 -- ensure tiene codigo de barra de 12 caracteres
			Select Top 1 * From [pro].[vProductsLabel]
				Where BarCode=@Search
		If LEN(@Search)=14
			Select Top 1 * From [pro].[vProductsLabel]
				Where GTIN=@Search	
		If Len(@Search)>16
			Select Top 1 * From [pro].[vProductsLabel]
				Where GTIN=substring(@Search,3,14)
	End Try
	Begin Catch
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
GO


Create or Alter  Procedure [pro].[uspGetProductsSer]
(
	@SearchText varchar(100),@SearchByID bit,
	@SearchSource tinyint,@StockID int,
	@UserLog varchar(20)
)
As
--exec [pro].[uspGetProductsSer] '671',0,1,1,'marcelo'
--exec [pro].[uspGetProductsSer] '7793742009594',0,1,1,'marcelo'
--exec [pro].[uspGetProductsSer] '07790375000578',0,1,1,'marcelo'
--exec [pro].[uspGetProductsSer] 'L',0,1,1,'marcelo'
--exec [pro].[uspGetProductsSer] '644068',0,1,1,'marcelo'

--Exec [pro].[uspGetProductsSer] '01077953830004352109227282',0,2,1,'marcelo'
--Exec [pro].[uspGetProductsSer] '0107790375000097171807101116071110BPUK21BPUK001634',0,2,1,'marcelo'
--Exec [pro].[uspGetProductsSer] '0664172648',0,2,1,'marcelo'
--Exec [pro].[uspGetProductsSer] '100051045',1,2,1,'marcelo'

--exec [pro].[uspGetProductsSer] '671',0,0,1,'marcelo'
--exec [pro].[uspGetProductsSer] '7793742009594',0,0,1,'marcelo'
--exec [pro].[uspGetProductsSer] 'L',0,0,1,'marcelo'
--exec [pro].[uspGetProductsSer] '644068',0,0,1,'marcelo'

--Exec [pro].[uspGetProductsSer] '01077953830004352109227282',0,0,1,'marcelo'
--Exec [pro].[uspGetProductsSer] '0107790375000097171807101116071110BPUK21BPUK001634',0,0,1,'marcelo'

Begin
	Begin Try
		If @SearchSource=0
			Begin
				Set @SearchSource=1
				If Len(@SearchText)>13
					Begin
						--substring(@SearchText,1,2)='02'
						If substring(@SearchText,1,3)='415'
							Set @SearchSource=3
						Else
							Set @SearchSource=2
					End
			End
		If @SearchSource=1	-- Products
			Begin
				Set @SearchByID=IsNumeric(@SearchText)
				If @SearchByID=0
					Select PackID=0,LabelPack='',a.Active,
						StockID=@StockID,StockName=isnull(c.Name,''),
						WarehID=0,WarehName='',
						a.ProductID,ProductName=a.Name,a.Detail,
						BatchID=0,Batch='',VtoDate='',
						a.BarCode,a.Troquel,a.Gtin,
						a.SNTInf,a.Serialized,a.Labelled,SerialPackID=0,
						SerialID=0,TraceCode='',LabelCode='',SerieLength=0,
						a.Units,UnitItem=0,QtyDisp=isnull(b.Units,0)
						From [pro].[Products] a
						Left Outer Join [sto].[ProductStock] b On a.ProductID=b.ProductID
							and b.StockID=@StockID
						Left Outer Join [sto].[Stocks] c On c.StockID=@StockID
						Where (Substring(a.Name,1,len(@SearchText))=@SearchText)
							and (b.ProductID Is Not Null or @StockID=0)
				Else
					Begin
						If Len(@SearchText)<6	
							Select PackID=0,LabelPack='',a.Active,
								StockID=@StockID,StockName=isnull(c.Name,''),
								WarehID=0,WarehName='',
								a.ProductID,ProductName=a.Name,a.Detail,
								BatchID=0,Batch='',VtoDate='',
								a.BarCode,a.Troquel,a.Gtin,
								a.SNTInf,a.Serialized,a.Labelled,SerialPackID=0,
								SerialID=0,TraceCode='',LabelCode='',SerieLength=0,
								a.Units,UnitItem=0,QtyDisp=isnull(b.Units,0)
								From [pro].[Products] a
								Left Outer Join [sto].[ProductStock] b On a.ProductID=b.ProductID
									and b.StockID=@StockID
								Left Outer Join [sto].[Stocks] c On c.StockID=@StockID
								Where Convert(int,@SearchText)=a.ProductID
									and (b.ProductID Is Not Null or @StockID=0)
						Else
							Select PackID=0,LabelPack='',a.Active,
								StockID=@StockID,StockName=isnull(c.Name,''),
								WarehID=0,WarehName='',
								a.ProductID,ProductName=a.Name,a.Detail,
								BatchID=0,Batch='',VtoDate='',
								a.BarCode,a.Troquel,a.Gtin,
								a.SNTInf,a.Serialized,a.Labelled,SerialPackID=0,
								SerialID=0,TraceCode='',LabelCode='',SerieLength=0,
								a.Units,UnitItem=0,QtyDisp=isnull(b.Units,0)
								From [pro].[Products] a
								Left Outer Join [sto].[ProductStock] b On a.ProductID=b.ProductID
									and b.StockID=@StockID
								Left Outer Join [sto].[Stocks] c On c.StockID=@StockID
								Where ((Len(@SearchText)<9 and Substring(a.Troquel,1,len(@SearchText))=@SearchText)
									or (Len(@SearchText)=13 and a.BarCode=@SearchText)
									or (Len(@SearchText)=14 and a.Gtin=@SearchText))
									and (b.ProductID Is Not Null or @StockID=0)
						End
			End
		If @SearchSource=2	-- ProdSerials
			Begin
				If @SearchByID=1
					Select PackID=0,LabelPack='',a.Active,
						a.StockID,StockName=IsNull(d.Name,''),
						a.WarehID,WarehName=IsNull(e.Name,''),
						a.ProductID,ProductName=IsNull(b.Name,''),Detail=IsNull(b.Detail,''),
						a.BatchID,Batch=IsNull(c.Batch,''),VtoDate=IsNull(c.VtoDate,''),
						BarCode=IsNull(c.BarCode,''),Troquel=IsNull(c.Troquel,''),
						Gtin=IsNull(c.Gtin,''),a.SNTInf,Serialized=1,a.Labelled,
						SerialPackID=a.PackID,
						a.SerialID,a.TraceCode,a.LabelCode,a.SerieLength,
						b.Units,a.UnitItem,QtyDisp=a.UnitItem
						From [pro].[ProdSerials] a
						Left Outer Join [pro].[Products] b On a.ProductID=b.ProductID
						Left Outer Join [pro].[Batchs] c On a.BatchID=c.BatchID
						Left Outer Join [sto].[Stocks] d On a.StockID=d.StockID
						Left Outer Join [sto].[Warehouses] e On a.WarehID=e.WarehID
						Where SerialID=Convert(int,@SearchText)
				Else
					Select PackID=0,LabelPack='',a.Active,
						a.StockID,StockName=IsNull(d.Name,''),
						a.WarehID,WarehName=IsNull(e.Name,''),
						a.ProductID,ProductName=IsNull(b.Name,''),Detail=IsNull(b.Detail,''),
						a.BatchID,Batch=IsNull(c.Batch,''),VtoDate=IsNull(c.VtoDate,''),
						BarCode=IsNull(c.BarCode,''),Troquel=IsNull(c.Troquel,''),
						Gtin=IsNull(c.Gtin,''),a.SNTInf,Serialized=1,a.Labelled,
						SerialPackID=a.PackID,
						a.SerialID,a.TraceCode,a.LabelCode,a.SerieLength,
						b.Units,a.UnitItem,QtyDisp=a.UnitItem
						From [pro].[ProdSerials] a
						Left Outer Join [pro].[Products] b On a.ProductID=b.ProductID
						Left Outer Join [pro].[Batchs] c On a.BatchID=c.BatchID
						Left Outer Join [sto].[Stocks] d On a.StockID=d.StockID
						Left Outer Join [sto].[Warehouses] e On a.WarehID=e.WarehID
						Where (len(@SearchText)<21 and rtrim(substring(TraceCode,19,len(TraceCode)-18))=@SearchText)
							or (len(@SearchText)<39 and TraceCode=@SearchText)
							or (len(@SearchText)>20 and LabelCode=@SearchText)
			End
		If @SearchSource=3	-- ProdPacks
			Begin
				If @SearchByID=1
					Select a.PackID,LabelPack=a.LabelCode,a.Active,
						a.StockID,StockName=IsNull(d.Name,''),
						a.WarehID,WarehName=IsNull(e.Name,''),
						a.ProductID,ProductName=IsNull(b.Name,''),Detail=IsNull(b.Detail,''),
						a.BatchID,Batch=IsNull(c.Batch,''),VtoDate=IsNull(c.VtoDate,''),
						BarCode=IsNull(c.BarCode,''),Troquel=IsNull(c.Troquel,''),
						Gtin=IsNull(c.Gtin,''),SNTInf=0,Serialized=0,Labelled=0,
						SerialPackID=0,
						SerialID=0,TraceCode='',LabelCode='',SerieLength=0,
						b.Units,UnitItem=a.UnitPack,QtyDisp=a.UnitPack
						From [pro].[ProdPacks] a
						Left Outer Join [pro].[Products] b On a.ProductID=b.ProductID
						Left Outer Join [pro].[Batchs] c On a.BatchID=c.BatchID
						Left Outer Join [sto].[Stocks] d On a.StockID=d.StockID
						Left Outer Join [sto].[Warehouses] e On a.WarehID=e.WarehID
						Where PackID=Convert(int,@SearchText)
				Else
					Select a.PackID,LabelPack=a.LabelCode,a.Active,
						a.StockID,StockName=IsNull(d.Name,''),
						a.WarehID,WarehName=IsNull(e.Name,''),
						a.ProductID,ProductName=IsNull(b.Name,''),Detail=IsNull(b.Detail,''),
						a.BatchID,Batch=IsNull(c.Batch,''),VtoDate=IsNull(c.VtoDate,''),
						BarCode=IsNull(c.BarCode,''),Troquel=IsNull(c.Troquel,''),
						Gtin=IsNull(c.Gtin,''),SNTInf=0,Serialized=0,Labelled=0,
						SerialPackID=0,
						SerialID=0,TraceCode='',LabelCode='',SerieLength=0,
						b.Units,UnitItem=a.UnitPack,QtyDisp=a.UnitPack
						From [pro].[ProdPacks] a
						Left Outer Join [pro].[Products] b On a.ProductID=b.ProductID
						Left Outer Join [pro].[Batchs] c On a.BatchID=c.BatchID
						Left Outer Join [sto].[Stocks] d On a.StockID=d.StockID
						Left Outer Join [sto].[Warehouses] e On a.WarehID=e.WarehID
						Where (len(@SearchText)<21 and rtrim(substring(LabelCode,19,len(LabelCode)-18))=@SearchText)
							or (len(@SearchText)>20 and LabelCode=@SearchText)
			End
	End Try
	Begin Catch
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
GO


