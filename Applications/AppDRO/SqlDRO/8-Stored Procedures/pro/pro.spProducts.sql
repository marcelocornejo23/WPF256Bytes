Create Or Alter Procedure [pro].[uspGetProducts]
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
			Select a.ProductID,a.Name,a.Detail,a.UnitName,
				a.LaboratoryID,LaboratoryName=isnull(b.name,''),
				a.DrugID,DrugName=isnull(c.name,''),a.Active,
				a.BarCode,a.Troquel,a.Gtin,a.Certificate,a.Power,
				a.CTempID,CTempName=isnull(d.name,''),a.CTempNote,
				a.SNTInf,a.Serialized,a.Labelled,
				a.HTypeID,a.CTypeID,a.ExpMinMonth
				From [pro].[Products] a
				Left Outer Join [alf].[Laboratories] b On a.LaboratoryID=b.LaboratoryID
				Left Outer Join [alf].[Drugs] c On a.DrugID=c.DrugID
				Left Outer Join [pro].[ConservationTemps] d On a.CTempID=d.CTempID
				Where (@SearchText='' 
					OR Substring(a.Name,1,len(@SearchText))=@SearchText)
					and a.Enabled=1
					and (@LaboratoryID=0 or a.LaboratoryID=@LaboratoryID)
		Else
			Begin
				If Len(@SearchText)<6
					Select a.ProductID,a.Name,a.Detail,a.UnitName,
						a.LaboratoryID,LaboratoryName=isnull(b.name,''),
						a.DrugID,DrugName=isnull(c.name,''),a.Active,
						a.BarCode,a.Troquel,a.Gtin,a.Certificate,a.Power,
						a.CTempID,CTempName=isnull(d.name,''),a.CTempNote,
						a.SNTInf,a.Serialized,a.Labelled,
						a.HTypeID,a.CTypeID,a.ExpMinMonth
						From [pro].[Products] a
						Left Outer Join [alf].[Laboratories] b On a.LaboratoryID=b.LaboratoryID
						Left Outer Join [alf].[Drugs] c On a.DrugID=c.DrugID
						Left Outer Join [pro].[ConservationTemps] d On a.CTempID=d.CTempID
						Where Convert(int,@SearchText)=a.ProductID
							and a.Enabled=1
							and (@LaboratoryID=0 or a.LaboratoryID=@LaboratoryID)
				Else
					Select a.ProductID,a.Name,a.Detail,a.UnitName,
						a.LaboratoryID,LaboratoryName=isnull(b.name,''),
						a.DrugID,DrugName=isnull(c.name,''),a.Active,
						a.BarCode,a.Troquel,a.Gtin,a.Certificate,a.Power,
						a.CTempID,CTempName=isnull(d.name,''),a.CTempNote,
						a.SNTInf,a.Serialized,a.Labelled,
						a.HTypeID,a.CTypeID,a.ExpMinMonth
						From [pro].[Products] a
						Left Outer Join [alf].[Laboratories] b On a.LaboratoryID=b.LaboratoryID
						Left Outer Join [alf].[Drugs] c On a.DrugID=c.DrugID
						Left Outer Join [pro].[ConservationTemps] d On a.CTempID=d.CTempID
						Where ((Len(@SearchText)<9 and Substring(a.Troquel,1,len(@SearchText))=@SearchText)
							or (Len(@SearchText)=13 and a.BarCode=@SearchText)
							or (Len(@SearchText)=14 and a.Gtin=@SearchText))
							and a.Enabled=1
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
				(Name,Detail,UnitName,Active,Troquel,BarCode,Gtin,
					Certificate,AlfaBetaID,LaboratoryID,DrugID,
					DosageID,AMethID,TClassID,MUnitID,CTypeID,
					STypeID,UTypeID,ZTypeID,Power,CTempID,
					CTempNote,Units,UnitPack,UnitItem,
					DisposicionID,SNTInf,IvaTasaID,PriceList,
					PPrice,PPriceDate,
					UPrice,UPriceDate,UPriceUser,UPriceUpdID,
					LPrice,LPriceDate,UpdLPrice,
					LastCost,LastCostDate,AverageCost,Discontinued,
					BaseCost,BaseCostDate,ReplCostDate,
					ReplCostUser,ReplCostUpdID,
					PAdjCost,PAdjPrec,PUtiCost,
					TempLack,Labelled,Serialized,Imported,PTypeID,
					SizeHeight,SizeLength,SizeWeight,SizeWidth,HTypeID,
					TasaIva,TasaImpInt,ExpMinMonth,
					StockCri,StockMin,PriceUnq,
					InPriceList,PDisc1,PDisc2,PDisc3,PDiscDate,
					AllowChg,AllowDev,QuoteReq,Marketed,InfNote,InfUser,InfDate,
					CostCtrlNote,CostCtrlUser,CostCtrlDate,
					UpdUPrice,UpdReplCost,UpdReplCosN,UpdBaseCost,ReplCostUpdDays,
					ProdCliID,UnitsCli,UCostCli,UNameCli,ProdClnID,ProdFraID,CreUser)
				Select x.Name,x.Detail,x.UnitName,x.Active,x.Troquel,x.BarCode,x.Gtin,
					x.Certificate,x.AlfaBetaID,x.LaboratoryID,x.DrugID,
					x.DosageID,x.AMethID,x.TClassID,x.MUnitID,x.CTypeID,
					x.STypeID,x.UTypeID,x.ZTypeID,x.Power,x.CTempID,
					x.CTempNote,x.Units,x.UnitPack,x.UnitItem,
					x.DisposicionID,x.SNTInf,x.IvaTasaID,x.PriceList,
					x.PPrice,x.PPriceDate,
					x.UPrice,x.UPriceDate,x.UPriceUser,x.UPriceUpdID,
					x.LPrice,x.LPriceDate,x.UpdLPrice,
					x.LastCost,x.LastCostDate,x.AverageCost,x.Discontinued,
					x.BaseCost,x.BaseCostDate,x.ReplCostDate,
					x.ReplCostUser,x.ReplCostUpdID,
					x.PAdjCost,x.PAdjPrec,x.PUtiCost,
					x.TempLack,x.Labelled,x.Serialized,x.Imported,x.PTypeID,
					x.SizeHeight,x.SizeLength,x.SizeWeight,x.SizeWidth,x.HTypeID,
					x.TasaIva,x.TasaImpInt,x.ExpMinMonth,
					x.StockCri,x.StockMin,x.PriceUnq,
					x.InPriceList,x.PDisc1,x.PDisc2,x.PDisc3,x.PDiscDate,
					x.AllowChg,x.AllowDev,x.QuoteReq,x.Marketed,x.InfNote,x.InfUser,x.InfDate,
					x.CostCtrlNote,x.CostCtrlUser,x.CostCtrlDate,
					x.UpdUPrice,x.UpdReplCost,x.UpdReplCosN,x.UpdBaseCost,
					ReplCostUpdDays=case 
						when x.HTypeID=1 and x.CostCtrlDays=l.DaysUpdCostTroq then 0
						when x.HTypeID<>1 and x.CostCtrlDays=l.DaysUpdCostHosp then 0
						when x.HTypeID=1 and x.CostCtrlDays=p.DaysUpdCostTroq then 0
						when x.HTypeID<>1 and x.CostCtrlDays=p.DaysUpdCostHosp then 0
						else x.CostCtrlDays end,
					x.ProdCliID,x.UnitsCli,x.UCostCli,x.UNameCli,x.ProdClnID,x.ProdFraID,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (Name varchar(50),Detail varchar(50),UnitName varchar(100),Active bit,
						Troquel char(7),BarCode char(13),Gtin char(14),
						Certificate char(7),AlfaBetaID int,LaboratoryID int,
						DrugID int,DosageID int,AMethID int,TClassID int,
						MUnitID int,CTypeID int,STypeID int,UTypeID int,
						ZTypeID int,Power char(16),CTempID int,PriceUnq bit,
						CTempNote varchar(50),Units int,UnitItem int,
						UnitPack int,DisposicionID int,SNTInf bit,IvaTasaID int,
						PriceList bit,PPrice money,PPriceDate date,
						UPrice money,UPriceDate date,UPriceUser varchar(20),UPriceUpdID int,
						LPrice money,LPriceDate date,UpdLPrice bit,
						HTypeID int,LastCost money,LastCostDate date,PTypeID int,
						BaseCost money,BaseCostDate date,ReplCostDate date,
						ReplCostUser varchar(20),ReplCostUpdID int,
						PAdjCost decimal(19,7),PAdjPrec decimal(19,7),PUtiCost smallmoney,
						AverageCost money,Discontinued bit,TempLack bit,
						Labelled bit,Serialized bit,Imported bit,ExpMinMonth int,
						ProdCliID int,UnitsCli int,UCostCli bit,UNameCli varchar(30),
						SizeHeight int,SizeLength int,SizeWeight int,SizeWidth int,
						TasaIva smallmoney,TasaImpInt smallmoney,ProdFraID int,
						InPriceList bit,PDisc1 decimal(19,7),ProdClnID int,
						PDisc2 decimal(19,7),PDisc3 smallmoney,PDiscDate date,
						StockCri int,StockMin int,UpdUPrice bit,
						UpdBaseCost bit,UpdReplCost bit,UpdReplCosN bit,ReplCostUpdDays int,
						AllowChg bit,AllowDev bit,QuoteReq bit,Marketed bit,InfNote varchar(250),
						CostCtrlDays int,InfUser varchar(20),InfDate datetime,
						CostCtrlNote varchar(250),CostCtrlUser varchar(20),CostCtrlDate datetime) x
					Left Outer Join [alf].[Laboratories] l On x.LaboratoryID=l.LaboratoryID
					Left Outer Join [dbo].[Parameters] p On p.ParameterID=1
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
				Set Name=x.Name,Detail=x.Detail,UnitName=x.UnitName,Active=x.Active,
					Troquel=x.Troquel,BarCode=x.BarCode,
					Gtin=x.Gtin,Certificate=x.Certificate,
					PTypeID=x.PTypeID,HTypeID=x.HTypeID,
					AlfaBetaID=x.AlfaBetaID,LaboratoryID=x.LaboratoryID,
					DrugID=x.DrugID,DosageID=x.DosageID,AMethID=x.AMethID,
					TClassID=x.TClassID,MUnitID=x.MUnitID,
					CTypeID=x.CTypeID,STypeID=x.STypeID,UTypeID=x.UTypeID,
					ZTypeID=X.ZTypeID,Power=x.Power,CTempID=x.CTempID,
					CTempNote=x.CTempNote,Units=x.Units,
					UnitPack=x.UnitPack,UnitItem=x.UnitItem,
					DisposicionID=x.DisposicionID,SNTInf=x.SNTInf,IvaTasaID=x.IvaTasaID,
					PriceList=x.PriceList,AverageCost=x.AverageCost,
					PPrice=x.PPrice,PPriceDate=x.PPriceDate,
					UPrice=x.UPrice,UPriceDate=x.UPriceDate,
					UPriceUser=x.UPriceUser,UPriceUpdID=x.UPriceUpdID,
					LPrice=x.LPrice,LPriceDate=x.LPriceDate,UpdLPrice=x.UpdLPrice,
					LastCost=x.LastCost,LastCostDate=x.LastCostDate,
					BaseCost=x.BaseCost,BaseCostDate=x.BaseCostDate,ReplCostDate=x.ReplCostDate,
					ReplCostUser=x.ReplCostUser,ReplCostUpdID=x.ReplCostUpdID,
					ReplCostUpdDays=case 
						when x.HTypeID=1 and x.CostCtrlDays=l.DaysUpdCostTroq then 0
						when x.HTypeID<>1 and x.CostCtrlDays=l.DaysUpdCostHosp then 0
						when x.HTypeID=1 and x.CostCtrlDays=p.DaysUpdCostTroq then 0
						when x.HTypeID<>1 and x.CostCtrlDays=p.DaysUpdCostHosp then 0
						else x.CostCtrlDays end,
					PAdjCost=x.PAdjCost,PAdjPrec=x.PAdjPrec,
					PUtiCost=x.PUtiCost,PriceUnq=x.PriceUnq,
					Discontinued=x.Discontinued,TempLack=x.TempLack,
					Labelled=x.Labelled,Serialized=x.Serialized,Imported=x.Imported,
					SizeHeight=x.SizeHeight,SizeLength=x.SizeLength,
					SizeWeight=x.SizeWeight,SizeWidth=x.SizeWidth,
					ExpMinMonth=x.ExpMinMonth,
					TasaIva=x.TasaIva,TasaImpInt=x.TasaImpInt,InPriceList=x.InPriceList,
					PDisc1=x.PDisc1,PDisc2=x.PDisc2,PDisc3=x.PDisc3,PDiscDate=x.PDiscDate,
					StockCri=x.StockCri,
					StockMin=x.StockMin,AllowChg=x.AllowChg,AllowDev=x.AllowDev,
					QuoteReq=x.QuoteReq,Marketed=x.Marketed,InfNote=x.InfNote,
					InfUser=x.InfUser,InfDate=x.InfDate,
					CostCtrlNote=x.CostCtrlNote,CostCtrlUser=x.CostCtrlUser,CostCtrlDate=x.CostCtrlDate,
					UpdUPrice=x.UpdUPrice,UpdBaseCost=x.UpdBaseCost,
					UpdReplCost=x.UpdReplCost,UpdReplCosN=x.UpdReplCosN,
					ProdCliID=case when x.ProdCliID=x.ProductID then 0 else x.ProdCliID end,
					UnitsCli=x.UnitsCli,UCostCli=x.UCostCli,UNameCli=x.UNameCli,
					ProdClnID=x.ProdClnID,ProdFraID=x.ProdFraID,UpdUser=@UserLog,UpdDate=GETDATE()
				From [pro].[Products] a,
				    OpenXml (@iDoc,@XmlPath,2) 
					With (ProductID int,Name varchar(50),Detail varchar(50),
						UnitName varchar(100),Active bit,
						Troquel char(7),BarCode char(13),Gtin char(14),PTypeID int,
						Certificate char(7),AlfaBetaID int,LaboratoryID int,
						DrugID int,DosageID int,AMethID int,TClassID int,
						MUnitID int,CTypeID int,STypeID int,UTypeID int,
						ZTypeID int,Power char(16),CTempID int,AverageCost money,
						CTempNote varchar(50),Units int,
						UnitItem int,UnitPack int,PriceUnq bit,
						DisposicionID int,SNTInf bit,IvaTasaID int,
						PriceList bit,PPrice money,PPriceDate date,
						UPrice money,UPriceDate date,UPriceUser varchar(20),UPriceUpdID int,
						LPrice money,LPriceDate date,UpdLPrice bit,
						ProdCliID int,UnitsCli int,UCostCli bit,UNameCli varchar(30),
						LastCost money,LastCostDate date,ExpMinMonth int,HTypeID int,
						BaseCost money,BaseCostDate date,ReplCostDate date,ReplCostUser varchar(20),ReplCostUpdID int,
						PAdjCost decimal(19,7),PAdjPrec decimal(19,7),PUtiCost smallmoney,
						Discontinued bit,TempLack bit,Labelled bit,Serialized bit,Imported bit,
						SizeHeight int,	SizeLength int,SizeWeight int,SizeWidth int,
						TasaIva smallmoney,TasaImpInt smallmoney,ProdFraID int,
						InPriceList bit,PDisc1 decimal(19,7),ProdClnID int,
						PDisc2 decimal(19,7),PDisc3 smallmoney,PDiscDate date,
						StockCri int,StockMin int,UpdUPrice bit,
						UpdBaseCost bit,UpdReplCost bit,UpdReplCosN bit,
						AllowChg bit,AllowDev bit,QuoteReq bit,Marketed bit,InfNote varchar(250),
						CostCtrlDays int,InfUser varchar(20),InfDate datetime,
						CostCtrlNote varchar(250),CostCtrlUser varchar(20),CostCtrlDate datetime) x
					Left Outer Join [alf].[Laboratories] l On x.LaboratoryID=l.LaboratoryID
					Left Outer Join [dbo].[Parameters] p On p.ParameterID=1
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

Create or Alter Procedure [pro].[uspGetProductsClip]
(
	@ProductID int,@UserLog varchar(20)
)
As
--EXEC [pro].[uspGetProductsClip] 80204,'MC'
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select a.ProductID,a.UCostCli,
			ProdCliID=isnull(b.ProdCliID,case when a.ProductID<70000 then a.ProductID else 0 end),
			ProductName=isnull(c.NOM,''),Units=isnull(c.UNI,0),
			UnitPrice=isnull(c.PRE,0),LastCost=isnull(c.COS,0),
			AverageCost=isnull(c.CPR,0),BaseCost=isnull(c.COC,0),
			LaboratoryName=isnull(d.NOM,''),DrugName=isnull(e.NOM,''),
			ItemNum=case when a.ProdCliID=isnull(b.ProdCliID,case when a.ProductID<70000 then a.ProductID else 0 end)
				then 0 else 1 end
		From [pro].[Products] a
		Left Outer Join [pro].[ProductsErpHos] b On a.ProductID=b.ProductID
		Left Outer Join (Select COD,NOM,UNI,PRE,COS,CPR,COC,LAB,MON,row_number() 
			Over (Partition by COD Order By COD,isnull(COC,0) Desc) as rn
			From [256DBF].[dbf].[prdStoBOS]) c On isnull(b.ProdCliID,case when a.ProductID<80000 then a.ProductID else 0 end)=c.COD and c.rn=1
		Left Outer Join [256DBF].[dbf].[alfLabBOS] d On c.LAB=d.COD
		Left Outer Join [256DBF].[dbf].[alfMonBOS] e On c.MON=e.COD
		Where a.ProductID=@ProductID
	End Try
	Begin Catch
		Set @Flag=-1
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO


Create Or Alter Procedure [pro].[uspGetCrudProducts] 
(
	@Condition varchar(500),@UserLog varchar(20)
)
As
--Exec [pro].[uspGetCrudProducts] 'Active=1','MC'
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Declare @Source varchar(100),@Columns varchar(1500),@Sql varchar(2000)
		Set @Source='[pro].[vProducts]'
		Set @Columns='productid,Name,Detail,UnitName,Active,Enabled,Troquel,BarCode,Gtin,
			Certificate,AlfaBetaID,LaboratoryID,DrugID,DosageID,AMethID,
			TClassID,MUnitID,CTypeID,STypeID,UTypeID,ZTypeID,Power,CTempID,
			CTempNote,Units,UnitItem,UnitPack,DisposicionID,SNTInf,IvaTasaID,
			PriceList,PPrice,PPriceDate,
			UPrice,UPriceDate,UPriceUser,UPriceUpdID,
			LPrice,LPriceDate,UpdLPrice,
			LastCost,LastCostDate,AverageCost,
			BaseCost,BaseCostDate,ReplCostDate,ReplCostUser,ReplCostUpdID,
			PAdjCost,PAdjPrec,PUtiCost,
			Discontinued,TempLack,Labelled,Serialized,PriceUnq,
			Imported,SizeHeight,SizeLength,SizeWeight,SizeWidth,PTypeID,
			laboratoryname,drugname,dosagename,dosagecomp,dosageunit,munitname,
			utypename,tclassname,amethname,
			codelab,codedis,tasaiva,tasaimpint,HTypeID,ExpMinMonth,StockCri,
			StockMin,AllowChg,AllowDev,QuoteReq,Maketed,InPriceList,
			PDisc1,PDisc2,PDisc3,PDiscDate,
			CostCtrlDays,InfNote,InfUser,InfDate,
			CostCtrlNote,CostCtrlUser,CostCtrlDate,
			ProdFraID,ProdFraName,
			ProdCliID,UCostCli,UnitsCli,UNameCli,ProdClnID,
			UpdUPrice,UpdBaseCost,UpdReplCost,UpdReplCosN,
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

Create Or Alter Procedure [pro].[uspGetCrudProducts]
(
    @Condition nvarchar(500),
    @UserLog varchar(20)
)
As
--Exec [pro].[uspGetCrudProducts] 'Active=1','MC'
Begin
    Set Xact_Abort, NoCount On;
    Declare @Flag int
    Begin Try
        Declare @Columns nvarchar(max);
        Declare @ValidationCode int;
        Exec [dbo].[uspGetColumnsAndValidateFilter]
            @SchemaName = 'pro',
            @ObjectName = 'vProducts',
            @Condition = @Condition,
            @IncludeColumns='',
            @ExcludeColumns='',
            @ColumnsList = @Columns Output,
            @ValidationCode = @ValidationCode Output;
        If @ValidationCode <> 0
        Begin Return; End

        Declare @Source sysname = '[pro].[vProducts]';
        Declare @Sql nvarchar(max) = N'
            Select ' + @Columns + '
            From ' + @Source + '
            Where ' + @Condition;
        Exec sp_executesql @Sql
        Set @Flag=@@Rowcount
    End Try
    Begin Catch
        Set @Flag=-1
        Declare @ErrorID int, @RaisError bit = 1;
        Exec [dbo].[uspErrorLog] @ErrorID Output, @UserLog;
        Exec [dbo].[uspErrorPrint] @ErrorID, @RaisError;
        Throw;
    End Catch
End
Return @Flag
GO

Create Or Alter Procedure [pro].[sppGetCrudProducts]
(
    @Condition nvarchar(500),
    @UserLog varchar(20),
    @PageNum int,
    @MaxRows int Output
)
As
--Exec [pro].[sppGetCrudProducts] 'Active=1','MC',1,0
Begin
    Set Xact_Abort, NoCount On;
    Begin Try
        If @MaxRows Is Null Or @MaxRows <= 0
            Set @MaxRows = 15000;
        Declare @Columns nvarchar(max);
        Declare @ValidationCode int;
        Exec [dbo].[uspGetColumnsAndValidateFilter]
            @SchemaName = 'pro',
            @ObjectName = 'vProducts',
            @Condition = @Condition,
            @IncludeColumns='',
            @ExcludeColumns='',
            @ColumnsList = @Columns Output,
            @ValidationCode = @ValidationCode Output;
        If @ValidationCode <> 0
        Begin
            Return;
        End

        Declare @Source sysname = '[pro].[vProducts]';
        Declare @TotalRecords nvarchar(50) = 'Count(*) Over() As TotalRecords,';
        Declare @OrderBy nvarchar(50) = 'Order By ProductID';
        Declare @Sql nvarchar(max) = N'
            Select ' + @TotalRecords + @Columns + '
            From ' + @Source + '
            Where ' + @Condition + '
            ' + @OrderBy + '
            Offset (@PageNum - 1) * @MaxRows Rows
            Fetch Next @MaxRows Rows Only;
        ';
        Exec sp_executesql
            @Sql,
            N'@PageNum int, @MaxRows int',
            @PageNum = @PageNum,
            @MaxRows = @MaxRows;
    End Try
    Begin Catch
        Declare @ErrorID int, @RaisError bit = 1;
        Exec [dbo].[uspErrorLog] @ErrorID Output, @UserLog;
        Exec [dbo].[uspErrorPrint] @ErrorID, @RaisError;
        Throw;
    End Catch
End
GO


DECLARE @MaxRows INT;
EXEC [pro].[uspGetCrudProducts]
    @Condition = 'Active = 1',
    @UserLog = 'MC',
    @PageNum = 1,
    @MaxRows = @MaxRows OUTPUT;
GO
DECLARE @MaxRows INT;
EXEC [pro].[uspGetCrudProducts]
    @Condition = 'Active = 1',
    @UserLog = 'MC',
    @PageNum = 2,
    @MaxRows = @MaxRows OUTPUT;
GO

Create Or Alter Procedure [dbo].[uspGetColumnsAndValidateFilter]
(
    @SchemaName Sysname,
    @ObjectName Sysname,
    @Condition Nvarchar(500),
    @IncludeColumns Nvarchar(Max) = Null, -- columnas explícitas para incluir separadas por coma
    @ExcludeColumns Nvarchar(Max) = Null, -- columnas a excluir separadas por coma
    @ColumnsList Nvarchar(Max) Output,
    @ValidationCode Int Output -- 0=ok, 1=error validación
)
As
Begin
    Set Nocount On;
    Set @ValidationCode = 0;
    Set @ColumnsList = Null;

    -- 1. Obtener columnas reales del objeto
    Declare @ColumnsTable Table (ColumnId Int, ColumnName Sysname Primary Key);

    Insert Into @ColumnsTable(ColumnId, ColumnName)
    Select C.column_id, C.name
    From Sys.columns C
    Inner Join Sys.objects O On O.object_id = C.object_id
    Where O.name = @ObjectName
      And Schema_name(O.schema_id) = @SchemaName
      And O.type In ('V', 'U');

    If Not Exists (Select 1 From @ColumnsTable)
    Begin
        Raiserror('No se encontraron columnas para %s.%s.', 16, 1, @SchemaName, @ObjectName);
        Set @ValidationCode = 1;
        Return;
    End

    -- 2. Procesar exclusiones
    Declare @ExcludeTable Table (ColumnName Sysname Primary Key);
    If @ExcludeColumns Is Not Null And Ltrim(Rtrim(@ExcludeColumns)) <> ''
    Begin
        Insert Into @ExcludeTable(ColumnName)
        Select Ltrim(Rtrim(Value)) Collate Latin1_General_CI_AS
        From String_Split(@ExcludeColumns, ',')
        Where Ltrim(Rtrim(Value)) <> '';
    End

    -- 3. Procesar inclusiones
    Declare @IncludeTable Table (ColumnName Sysname Primary Key);
    If @IncludeColumns Is Not Null And Ltrim(Rtrim(@IncludeColumns)) <> ''
    Begin
        Insert Into @IncludeTable(ColumnName)
        Select Ltrim(Rtrim(Value)) Collate Latin1_General_CI_AS
        From String_Split(@IncludeColumns, ',')
        Where Ltrim(Rtrim(Value)) <> '';
    End

    Declare @HasIncludeColumns Bit = 0;
    If @IncludeColumns Is Not Null And Ltrim(Rtrim(@IncludeColumns)) <> ''
        Set @HasIncludeColumns = 1;

    -- 4. Generar columnas finales
    Declare @FinalColumns Table (ColumnId Int, ColumnName Sysname Primary Key);

    If @HasIncludeColumns = 1
    Begin
        Insert Into @FinalColumns(ColumnId, ColumnName)
        Select C.ColumnId, C.ColumnName
        From @ColumnsTable C
        Inner Join @IncludeTable I 
            On Ltrim(Rtrim(C.ColumnName)) Collate Latin1_General_CI_AS = I.ColumnName
        Where Not Exists (
            Select 1 From @ExcludeTable Ex
            Where Ltrim(Rtrim(Ex.ColumnName)) Collate Latin1_General_CI_AS =
                  Ltrim(Rtrim(C.ColumnName)) Collate Latin1_General_CI_AS
        );
    End
    Else
    Begin
        Insert Into @FinalColumns(ColumnId, ColumnName)
        Select ColumnId, ColumnName
        From @ColumnsTable C
        Where Not Exists (
            Select 1 From @ExcludeTable Ex
            Where Ltrim(Rtrim(Ex.ColumnName)) Collate Latin1_General_CI_AS =
                  Ltrim(Rtrim(C.ColumnName)) Collate Latin1_General_CI_AS
        );
    End

    If Not Exists (Select 1 From @FinalColumns)
    Begin
        Raiserror('No hay columnas válidas para el objeto %s.%s con los filtros dados.', 16, 1, @SchemaName, @ObjectName);
        Set @ValidationCode = 1;
        Return;
    End

    -- 5. Generar lista de columnas
    Select @ColumnsList = String_Agg(Quotename(ColumnName), ', ') Within Group (Order By ColumnId)
    From @FinalColumns;

    -- 6. Validar columnas en la condición
    Declare @AllowedColumns Table (ColumnName Sysname);
    Insert Into @AllowedColumns(ColumnName)
    Select ColumnName From @ColumnsTable;

    -- Lista de funciones SQL permitidas
    Declare @AllowedFunctions Table (FuncName Sysname);
    Insert Into @AllowedFunctions(FuncName)
    Values ('LOWER'), ('UPPER'), ('LTRIM'), ('RTRIM'), ('LEN'), ('TRIM'),
           ('CONVERT'), ('CAST'), ('ISNULL'), ('COALESCE');

    -- Eliminar literales entre comillas simples
    Declare @CondNoLiterals Nvarchar(Max) = @Condition;
    While Charindex('''', @CondNoLiterals) > 0
    Begin
        Declare @start Int = Charindex('''', @CondNoLiterals);
        Declare @end Int = Charindex('''', @CondNoLiterals, @start + 1);
        If @end = 0 Break;
        Set @CondNoLiterals = Stuff(@CondNoLiterals, @start, @end - @start + 1, ' ');
    End

    -- Normalizar separadores
    Set @CondNoLiterals = Replace(Replace(Replace(Replace(@CondNoLiterals, '=', ' '), '>', ' '), '<', ' '), ';', ' ');
    Set @CondNoLiterals = Replace(Replace(@CondNoLiterals, '(', ' '), ')', ' ');

    Declare @InvalidCols Nvarchar(Max);

    Select @InvalidCols = String_Agg(C, ', ')
    From (
        Select Distinct Upper(Ltrim(Rtrim(Value))) As C
        From String_Split(@CondNoLiterals, ' ')
        Where Ltrim(Rtrim(Value)) <> ''
          And Upper(Value) Not In (
                Select Upper(ColumnName) From @AllowedColumns
                Union Select 'AND' Union Select 'OR' Union Select 'LIKE'
                Union Select 'NOT' Union Select '>=' Union Select '<=' Union Select '!='
                Union Select 'IS' Union Select 'NULL' Union Select 'IN' Union Select 'BETWEEN'
                Union Select FuncName From @AllowedFunctions
            )
          And Try_Cast(Value As Decimal(38,10)) Is Null
    ) As BadCols;

    If @InvalidCols Is Not Null And Ltrim(Rtrim(@InvalidCols)) <> ''
    Begin
        Set @ValidationCode = 1;
        Raiserror('Condición inválida. Tokens no permitidos o columnas desconocidas: %s', 16, 1, @InvalidCols);
        Return;
    End
End
GO

Declare @ColumnsList nvarchar(max),@ValidationCode int
Exec [dbo].[uspGetColumnsAndValidateFilter] 'pro','vProducts','Active=1','productid,name','troquel',@ColumnsList output,@ValidationCode output
Select @ColumnsList,@ValidationCode
GO

Declare @ColumnsList nvarchar(max),@ValidationCode int
Exec [dbo].[uspGetColumnsAndValidateFilter] 'pro','vProducts','Active=1','productid,name,troquel,vivaperon','troquel',@ColumnsList output,@ValidationCode output
Select @ColumnsList,@ValidationCode
GO

Declare @ColumnsList nvarchar(max),@ValidationCode int
Exec [dbo].[uspGetColumnsAndValidateFilter] 'pro','vProducts','Active=1','','troquel',@ColumnsList output,@ValidationCode output
Select @ColumnsList,@ValidationCode
GO

Declare @ColumnsList nvarchar(max),@ValidationCode int
Exec [dbo].[uspGetColumnsAndValidateFilter] 'pro','vProducts','PPriceDate>=''20250804'' and PPriceDate<''20250812'' and PPrice>=0 and PPrice<=30000.25 and Units>=20 and Units<=30','','',@ColumnsList output,@ValidationCode output
Select @ColumnsList,@ValidationCode
GO

Declare @ColumnsList nvarchar(max),@ValidationCode int
Exec [dbo].[uspGetColumnsAndValidateFilter] 'pro','vProducts','lower(name) like ''relida%''','','',@ColumnsList output,@ValidationCode output
Select @ColumnsList,@ValidationCode
GO
