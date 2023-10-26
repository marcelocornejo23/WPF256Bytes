Create or Alter Procedure [dro].[uspUpdProdCostos]
(
	@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Begin Transaction
			Update [256DRO].[pro].[Products] 
				Set AverageCost=z.COSTOPRO,LastCost=z.COSTOULT,ReplCost=z.COSTOREP,
					PAdjPrec=z.PORCUTIL,UPrice=z.PRECIO,
					LastCostDate=z.FECHACOSTO,
					Discount1=z.DTOUNO,Discount2=z.DTODOS,
					UpdUPrice=Z.UPDUPRICE
				From [256DRO].[pro].[Products] y,
				(Select ID=a.ProductID,PRODUCTO=b.Name,PRESENTACION=b.Detail,
					TIPO=case when b.HTypeID=1 then 'E' when b.HTypeID=2 then 'H' else '' end,
					ALFABETA=b.AlfaBetaID,UNIDADES=b.Units,
					PUBLICO=b.PPrice,
					FECHA=case when b.PPrice=0 then '' else convert(char(10),b.ppricedate) end,
					COSTOPRO=ROUND(convert(money,case when c.CPR=0 and c.COS>0 then c.COS else c.CPR end*b.Units/a.UnitsCli),2),
					COSTOULT=ROUND(convert(money,c.COS*b.Units/a.UnitsCli),2),
					COSTOREP=ROUND(convert(money,c.COC*b.Units/a.UnitsCli),2),
					PORCUTIL=case when c.UTI=150 then c.uti else 0 end,
					PRECIO=case when b.AlfaBetaID<>0 and c.UTI<>150 then b.UPrice else convert(money,c.PRE*b.Units/a.UnitsCli) end,
					UPDUPRICE=case when b.AlfaBetaID<>0 and c.UTI<>150 then 1 else 0 end,
					FECHACOSTO=case when e.FEC is null then '20010101' else e.FEC end,
					DTOUNO=case when b.UpdUPrice=0 or b.PAdjPrec=150 then 0 else isnull(e.DE1,0) end,
					DTODOS=case when b.UpdUPrice=0 or b.PAdjPrec=150  OR isnull(e.DE1,0)=0 then 0 else isnull(e.DE2,0) end,
					UPDREPLCOST=case when b.UpdUPrice=0 or b.PAdjPrec=150 or b.AlfaBetaID=0 OR isnull(e.DE1,0)=0 then 0 else 1 end
				From [256DRO].[pro].[ProductsErpHos] a
				Left Outer Join [256DRO].[pro].[Products] b On a.ProductID=b.ProductID
				Left Outer Join [256DBF].[dbf].[prdStoBOS] c On a.ProdCliID=c.COD
				Left Outer Join [256DBF].[dbf].[vUltimaCompra] e On a.ProdCliID=e.ART
				Where case when c.COD in (95829,82213) then 1
					when c.COD in (99929,99728,80831) and substring(c.NOM,1,2)='X.' then 1 
					else 0 end=0) z
			Where y.ProductID=z.ID
				and (y.AverageCost<>z.COSTOPRO or y.LastCost<>z.COSTOULT or 
					y.ReplCost<>z.COSTOREP or y.PAdjPrec<>z.PORCUTIL or y.UPrice<>z.PRECIO or
					y.LastCostDate<>z.FECHACOSTO or y.Discount1<>z.DTOUNO or y.Discount2<>z.DTODOS)

			Update [256DRO].[pro].[Products] 
				Set AverageCost=z.COSTOPRO,LastCost=z.COSTOULT,ReplCost=z.COSTOREP,
					PAdjPrec=z.PORCUTIL,UPrice=z.PRECIO,
					LastCostDate=z.FECHACOSTO,
					Discount1=z.DTOUNO,Discount2=z.DTODOS,
					UpdUPrice=Z.UPDUPRICE
				From [256DRO].[pro].[Products] y,
				(Select ID=a.ProductID,PRODUCTO=a.Name,PRESENTACION=a.Detail,
						TIPO=case when a.HTypeID=1 then 'E' when a.HTypeID=2 then 'H' else '' end,
						ALFABETA=a.AlfaBetaID,UNIDADES=a.Units,
						PUBLICO=a.PPrice,
						FECHA=case when a.PPrice=0 then '' else convert(char(10),a.ppricedate) end,
						COSTOPRO=ROUND(case when b.CPR=0 and b.COS>0 then b.COS else b.CPR end,2),
						COSTOULT=ROUND(b.cos,2),
						COSTOREP=ROUND(b.coc,2),
						PORCUTIL=case when b.UTI=150 then b.uti else 0 end,
						PRECIO=case when a.AlfaBetaID<>0 and b.UTI<>150 then a.UPrice else convert(money,b.PRE*a.Units/b.Unt) end,
						UPDUPRICE=case when a.AlfaBetaID<>0 and b.UTI<>150 then 1 else 0 end,
						FECHACOSTO=case when e.FEC is null then '20010101' else e.FEC end,
						DTOUNO=case when a.UpdUPrice=0 or a.PAdjPrec=150 then 0 else isnull(e.DE1,0) end,
						DTODOS=case when a.UpdUPrice=0 or a.PAdjPrec=150  OR isnull(e.DE1,0)=0 then 0 else isnull(e.DE2,0) end,
						UPDREPLCOST=case when a.UpdUPrice=0 or a.PAdjPrec=150 or a.AlfaBetaID=0  OR isnull(e.DE1,0)=0 then 0 else 1 end
				From [256DRO].[pro].[Products] a
				Left Outer Join [256DBF].[dbf].[prdStoBOS] b On a.ProductID=b.COD
				Left Outer Join [256DBF].[dbf].[vUltimaCompra] e On a.ProductID=e.ART
				Where a.ProductID not in (Select ProductID From [256DRO].[pro].[ProductsErpHos])
					and a.Active=1 and  A.AlfaBetaID>0 and b.COS is not null) z
			Where y.ProductID=z.ID
				and (y.AverageCost<>z.COSTOPRO or y.LastCost<>z.COSTOULT or 
					y.ReplCost<>z.COSTOREP or y.PAdjPrec<>z.PORCUTIL or y.UPrice<>z.PRECIO or
					y.LastCostDate<>z.FECHACOSTO or y.Discount1<>z.DTOUNO or y.Discount2<>z.DTODOS)

			Update [256DRO].[pro].[Products]
				Set ReplCost=z.ReplCost,ReplCostDate=z.ReplCostDate
				From [256DRO].[pro].[Products] y,
				(Select ProductID,ReplCostDate=PPriceDate,
					ReplCost=UPrice-round(UPrice*Discount1/100,2)-round((UPrice-round(UPrice*Discount1/100,2))*Discount2/100,2)
					From [256DRO].[pro].[Products]
					Where UpdReplCost=1 and ReplCostDate=PPriceDate) z
				Where y.ProductID=z.ProductID

			--CORREGIR DISTORSION
			Update [256DRO].pro.Products
				Set UPrice=round(replcost+replcost*padjprec/100,2)
				Where ProductID In (Select ProductID from [256DRO].pro.products 
					where padjprec=150
						and UPrice<>round(replcost+replcost*padjprec/100,2)
						and round(uprice-round(replcost+replcost*padjprec/100,2),0)<>0)

		Commit Transaction
	End Try
	Begin Catch
		If @idoc is not null Exec sp_xml_removedocument @idoc
		IF @@trancount > 0 ROLLBACK TRANSACTION
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
GO

Create or Alter Procedure [dro].[uspUpdEstadisticas]
(
	@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Begin Transaction
			Insert Into [256DRO].[stt].[ProdClips]
				(ProductID,Name,LaboratoryID,DrugID,PTypeID)
				Select a.ProductID,a.ProdDesc,
					LaboratoryID=isnull(b.LaboratoryID,0),
					DrugID=isnull(b.DrugID,0),
					PTypeID=isnull(b.PTypeID,0)
				From [256DRO].sal.InvDesProds a
				Left Outer Join [256DRO].pro.Products b On a.ProductID=b.ProductID
				Left Outer Join (Select productid,proddesc,row_number()
					over (partition by productid Order by productid,proddesc) as rn
					From [256DRO].sal.InvDesProds group by productid,proddesc) as w 
					On a.productid=w.ProductID and a.ProdDesc=w.ProdDesc
				Left Outer Join [256DRO].stt.ProdClips z On a.ProductID=z.ProductID
					--and a.ProdDesc=z.Name
				Where w.rn=1 and z.ProductID is null 
				 --and b.ProductID is null
				 --and a.productid=57736
				Group By a.ProductID,a.ProdDesc,
					b.ProductID,b.LaboratoryID,b.DrugID,b.PTypeID
			Update [256DRO].[stt].[ProdClips]
				Set LaboratoryID=z.LaboratoryID,DrugID=z.DrugID
				From [256DRO].[stt].[ProdClips] y,
				(Select productid,laboratoryid,drugid
					From [256DRO].sal.InvDesProds
					Group By productid,laboratoryid,drugid) z
				Where y.ProductID=z.ProductID and
					(y.LaboratoryID=0 or y.DrugID=0)

		Commit Transaction
	End Try
	Begin Catch
		If @idoc is not null Exec sp_xml_removedocument @idoc
		IF @@trancount > 0 ROLLBACK TRANSACTION
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
GO