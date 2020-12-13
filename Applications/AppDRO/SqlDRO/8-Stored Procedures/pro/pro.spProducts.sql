IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pro].[uspGetProducts]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pro].[uspGetProducts]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pro].[uspAddCrudProducts]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pro].[uspAddCrudProducts]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pro].[uspUpdCrudProducts]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pro].[uspUpdCrudProducts]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pro].[uspDelCrudProducts]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pro].[uspDelCrudProducts]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pro].[uspActCrudProducts]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pro].[uspActCrudProducts]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pro].[uspGetCrudProducts]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pro].[uspGetCrudProducts]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pro].[uspUpdDocsProducts]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pro].[uspUpdDocsProducts]
GO

Create Or Alter Procedure [pro].[uspGetProducts]
	(
		@SearchText varchar(100),@SearchByID bit,
		@UserLog varchar(20)
	)
As
--exec [pro].[uspGetProducts] '671',0,'marcelo'
--exec [pro].[uspGetProducts] '7793742009594',0,'marcelo'
--exec [pro].[uspGetProducts] '07790375000578',0,'marcelo'
--exec [pro].[uspGetProducts] 'L',0,'marcelo'
--exec [pro].[uspGetProducts] '644068',0,'marcelo'
Begin
	Begin Try
		Set @SearchByID=IsNumeric(@SearchText)
		If @SearchByID=0
			Select a.ProductID,a.Name,a.Detail,
				a.LaboratoryID,LaboratoryName=isnull(b.name,''),
				a.DrugID,DrugName=isnull(c.name,''),a.Active,
				a.BarCode,a.Troquel,a.Gtin,
				a.SNTInf,a.Serialized,a.Labelled,a.HTypeID,a.ExpMinMonth
				From [pro].[Products] a
				Left Outer Join [alf].[Laboratories] b On a.LaboratoryID=b.LaboratoryID
				Left Outer Join [alf].[Drugs] c On a.DrugID=c.DrugID
				Where (@SearchText='' 
					OR Substring(a.Name,1,len(@SearchText))=@SearchText)
					and a.Enabled=1
		Else
			Begin
				If Len(@SearchText)<6
					Select a.ProductID,a.Name,a.Detail,
						a.LaboratoryID,LaboratoryName=isnull(b.name,''),
						a.DrugID,DrugName=isnull(c.name,''),a.Active,
						a.BarCode,a.Troquel,a.Gtin,
						a.SNTInf,a.Serialized,a.Labelled,a.HTypeID,a.ExpMinMonth
						From [pro].[Products] a
						Left Outer Join [alf].[Laboratories] b On a.LaboratoryID=b.LaboratoryID
						Left Outer Join [alf].[Drugs] c On a.DrugID=c.DrugID
						Where Convert(int,@SearchText)=a.ProductID
							and a.Enabled=1
				Else
					Select a.ProductID,a.Name,a.Detail,
						a.LaboratoryID,LaboratoryName=isnull(b.name,''),
						a.DrugID,DrugName=isnull(c.name,''),a.Active,
						a.BarCode,a.Troquel,a.Gtin,
						a.SNTInf,a.Serialized,a.Labelled,a.HTypeID,a.ExpMinMonth
						From [pro].[Products] a
						Left Outer Join [alf].[Laboratories] b On a.LaboratoryID=b.LaboratoryID
						Left Outer Join [alf].[Drugs] c On a.DrugID=c.DrugID
						Where ((Len(@SearchText)<9 and Substring(a.Troquel,1,len(@SearchText))=@SearchText)
							or (Len(@SearchText)=13 and a.BarCode=@SearchText)
							or (Len(@SearchText)=14 and a.Gtin=@SearchText))
							and a.Enabled=1
			End
	End Try
	Begin Catch
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
GO

Create Or Alter Procedure [pro].[uspAddCrudProducts]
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
			Insert Into [pro].[Products]
				(Name,Detail,Active,Troquel,BarCode,Gtin,
					Certificate,AlfaBetaID,LaboratoryID,DrugID,
					DosageID,AMethID,TClassID,MUnitID,CTypeID,
					STypeID,UTypeID,ZTypeID,Power,CTempID,
					CTempNote,Units,UnitFrac,UnitPack,UnitItem,DisposicionID,
					SNTInf,IvaTasaID,PriceList,PPrice,PPriceDate,
					UPrice,UPriceDate,LastCost,LastCostDate,
					AverageCost,EspecialCost,EspecialCostDate,Discontinued,
					TempLack,Labelled,Serialized,Imported,PTypeID,
					SizeHeight,SizeLength,SizeWeight,SizeWidth,HTypeID,
					PriceUnit,TasaIva,TasaImpInt,ExpMinMonth,CreUser)
				Select Name,Detail,Active,Troquel,BarCode,Gtin,
					Certificate,AlfaBetaID,LaboratoryID,DrugID,
					DosageID,AMethID,TClassID,MUnitID,CTypeID,
					STypeID,UTypeID,ZTypeID,Power,CTempID,
					CTempNote,Units,UnitFrac,UnitPack,UnitItem,DisposicionID,
					SNTInf,IvaTasaID,PriceList,PPrice,PPriceDate,
					UPrice,UPriceDate,LastCost,LastCostDate,
					AverageCost,EspecialCost,EspecialCostDate,Discontinued,
					TempLack,Labelled,Serialized,Imported,PTypeID,
					SizeHeight,SizeLength,SizeWeight,SizeWidth,HTypeID,
					PriceUnit,TasaIva,TasaImpInt,ExpMinMonth,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (Name varchar(50),Detail varchar(50),Active bit,
						Troquel char(7),BarCode char(13),Gtin char(14),
						Certificate char(7),AlfaBetaID int,LaboratoryID int,
						DrugID int,DosageID int,AMethID int,TClassID int,
						MUnitID int,CTypeID int,STypeID int,UTypeID int,
						ZTypeID int,Power char(16),CTempID int,
						CTempNote varchar(50),Units int,UnitFrac int,UnitItem int,
						UnitPack int,DisposicionID int,SNTInf bit,IvaTasaID int,
						PriceList bit,PPrice money,PPriceDate date,
						UPrice money,UPriceDate date,HTypeID int,
						LastCost money,LastCostDate date,PTypeID int,
						AverageCost money,EspecialCost money,EspecialCostDate date,
						Discontinued bit,TempLack bit,Labelled bit,Serialized bit,
						Imported bit,ExpMinMonth int,
						SizeHeight int,SizeLength int,SizeWeight int,SizeWidth int,
						PriceUnit bit,TasaIva smallmoney,TasaImpInt smallmoney)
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

Create Or Alter Procedure [pro].[uspUpdCrudProducts]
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
			Update [pro].[Products]
				Set Name=x.Name,Detail=x.Detail,Active=x.Active,
					Troquel=x.Troquel,BarCode=x.BarCode,
					Gtin=x.Gtin,Certificate=x.Certificate,
					PTypeID=x.PTypeID,HTypeID=x.HTypeID,
					AlfaBetaID=x.AlfaBetaID,LaboratoryID=x.LaboratoryID,
					DrugID=x.DrugID,DosageID=x.DosageID,AMethID=x.AMethID,
					TClassID=x.TClassID,MUnitID=x.MUnitID,
					CTypeID=x.CTypeID,STypeID=x.STypeID,UTypeID=x.UTypeID,
					ZTypeID=X.ZTypeID,Power=x.Power,CTempID=x.CTempID,
					CTempNote=x.CTempNote,Units=x.Units,
					UnitFrac=x.UnitFrac,UnitPack=x.UnitPack,UnitItem=x.UnitItem,
					DisposicionID=x.DisposicionID,SNTInf=x.SNTInf,IvaTasaID=x.IvaTasaID,
					PriceList=x.PriceList,AverageCost=x.AverageCost,
					PPrice=x.PPrice,PPriceDate=x.PPriceDate,
					UPrice=x.UPrice,UPriceDate=x.UPriceDate,
					LastCost=x.LastCost,LastCostDate=x.LastCostDate,
					EspecialCost=x.EspecialCost,EspecialCostDate=x.EspecialCostDate,
					Discontinued=x.Discontinued,TempLack=x.TempLack,
					Labelled=x.Labelled,Serialized=x.Serialized,Imported=x.Imported,
					SizeHeight=x.SizeHeight,SizeLength=x.SizeLength,
					SizeWeight=x.SizeWeight,SizeWidth=x.SizeWidth,
					PriceUnit=x.PriceUnit,ExpMinMonth=x.ExpMinMonth,
					TasaIva=x.TasaIva,TasaImpInt=x.TasaImpInt,
					UpdUser=@UserLog,UpdDate=GETDATE()
				From [pro].[Products] a,
				    OpenXml (@iDoc,@XmlPath,2) 
					With (ProductID int,Name varchar(50),Detail varchar(50),Active bit,
						Troquel char(7),BarCode char(13),Gtin char(14),PTypeID int,
						Certificate char(7),AlfaBetaID int,LaboratoryID int,
						DrugID int,DosageID int,AMethID int,TClassID int,
						MUnitID int,CTypeID int,STypeID int,UTypeID int,
						ZTypeID int,Power char(16),CTempID int,AverageCost money,
						CTempNote varchar(50),Units int,UnitFrac int,UnitItem int,
						UnitPack int,DisposicionID int,SNTInf bit,IvaTasaID int,
						PriceList bit,PPrice money,PPriceDate date,
						UPrice money,UPriceDate date,
						LastCost money,LastCostDate date,ExpMinMonth int,
						EspecialCost money,EspecialCostDate date,HTypeID int,
						Discontinued bit,TempLack bit,Labelled bit,Serialized bit,Imported bit,
						SizeHeight int,	SizeLength int,SizeWeight int,SizeWidth int,
						PriceUnit bit,TasaIva smallmoney,TasaImpInt smallmoney) x
				Where a.ProductID=x.ProductID	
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

Create Or Alter Procedure [pro].[uspUpdDocsProducts]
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
			Update [pro].[Products]
				Set Name=x.Name,Detail=x.Detail,Active=x.Active,
					Troquel=x.Troquel,BarCode=x.BarCode,
					Gtin=x.Gtin,Certificate=x.Certificate,
					PTypeID=x.PTypeID,HTypeID=x.HTypeID,
					AlfaBetaID=x.AlfaBetaID,LaboratoryID=x.LaboratoryID,
					DrugID=x.DrugID,
					UpdUser=@UserLog,UpdDate=GETDATE()
				From [pro].[Products] a,
				    OpenXml (@iDoc,@XmlPath,2) 
					With (ProductID int,Name varchar(50),Detail varchar(50),Active bit,
						Troquel char(7),BarCode char(13),Gtin char(14),PTypeID int,
						Certificate char(7),AlfaBetaID int,LaboratoryID int,
						DrugID int,HTypeID int) x
				Where a.ProductID=x.ProductID	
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

Create Or Alter Procedure [pro].[uspDelCrudProducts] 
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
		Delete From [pro].[Products]
			Where ProductID In (Select ProductID From 
				OpenXml (@iDoc,@XmlPath,2) 
				With (ProductID int))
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

Create Or Alter Procedure [pro].[uspActCrudProducts] 
	(
		@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@Active bit,@Enabled bit,@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
		Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
		Update [pro].[Products] 
			Set Active=case when @Active is null then Active else @Active end,
				Enabled=case when @Enabled is null then Enabled else @Enabled end,
			UpdUser=@UserLog,UpdDate=getdate() 
			From [pro].[Products]
			Where ProductID In (Select ProductID From 
				OpenXml (@iDoc,@XmlPath,2) 
				With (ProductID int))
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

Create Or Alter Procedure [pro].[uspGetCrudProducts] 
	(
		@Condition varchar(200),@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Declare @Source varchar(100),@Columns varchar(1000),@Sql varchar(1000)
		Set @Source='[pro].[vProducts]'
		Set @Columns='productid,Name,Detail,Active,Enabled,Troquel,BarCode,Gtin,
			Certificate,AlfaBetaID,LaboratoryID,DrugID,DosageID,AMethID,
			TClassID,MUnitID,CTypeID,STypeID,UTypeID,ZTypeID,Power,CTempID,
			CTempNote,Units,UnitFrac,UnitPack,UnitItem,DisposicionID,SNTInf,IvaTasaID,
			PriceList,PPrice,PPriceDate,UPrice,UPriceDate,LastCost,LastCostDate,
			AverageCost,EspecialCost,EspecialCostDate,Discontinued,TempLack,Labelled,Serialized,
			Imported,SizeHeight,SizeLength,SizeWeight,SizeWidth,PTypeID,
			laboratoryname,drugname,dosagename,dosageunit,munitname,priceunit,
			codelab,codedis,tasaiva,tasaimpint,HTypeID,ExpMinMonth,
			alfuser,alfdate,upduser,upddate,creuser,credate' 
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

IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pro].[uspRepProducts]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pro].[uspRepProducts]
GO
Create Or Alter Procedure [pro].[uspRepProducts]
(
	@Filter int,
	@LaboratoryID int,@DrugID int,
	@PTypeID tinyint,@CTempID tinyint,
	@GroupID tinyint,
	@UserLog varchar(20)
)
As
Begin
	Begin Try
		Select a.ProductID,a.Name,a.Detail,a.BarCode,a.Troquel,a.Certificate,a.Gtin,
			a.AlfaBetaID,a.Serialized,a.Labelled,a.SNTInf,a.Active,a.HTypeID,
			a.LaboratoryID,LaboratoryName=isnull(b.Name,'SIN CLASIFICAR'),
			a.DrugID,DrugName=isnull(c.Name,'SIN CLASIFICAR'),
			a.PTypeID,PTypeName=isnull(d.Name,'SIN CLASIFICAR'),
			a.CTempID,CTempName=isnull(e.Name,'SIN CLASIFICAR')
			From [pro].[Products] a
			Left Outer Join [alf].[Laboratories] b On a.LaboratoryID=b.LaboratoryID
			Left Outer Join [alf].[Drugs] c On a.DrugID=c.DrugID
			Left Outer Join [pro].[ProductTypes] d On a.PTypeID=d.PTypeID
			Left Outer Join [pro].[ConservationTemps] e On a.CTempID=e.CTempID
			Where case when @Filter=0 and a.Active=1 then 1
				when @Filter=1 and a.Active=0 then 1
				when @Filter=2 then 1 else 0 end=1
				and (@LaboratoryID=0 or @LaboratoryID=a.LaboratoryID or (@LaboratoryID=10000 and b.Name Is Null))
				and (@DrugID=0 or @DrugID=a.DrugID or (@DrugID=10000 and c.Name Is Null))
				and (@PTypeID=0 or @PTypeID=a.PTypeID or (@PTypeID=100 and d.Name Is Null))
				and (@CTempID=0 or @CTempID=a.CTempID or (@CTempID=100 and e.Name Is Null))
				and (@GroupID=0 or a.ProductID In (Select ProductID From [pro].[ufnGetProductGroups](@GroupID)))
				and a.Enabled=1
	End Try
	Begin Catch
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO
