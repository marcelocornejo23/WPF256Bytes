Create Or Alter Procedure [sal].[uspGetInvControl]
(
	@InvTypeID int,@CustomerID int,@ProductID int,
	@DateIni char(8),@DateEnd char(8),
	@UserLog varchar(20)
)
As
--EXEC [sal].[uspGetInvControl] 1,0,0,'20240821','20240831','MC'
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select a.DocID,a.DocDate,a.Doc,a.DocLet,a.DocPto,a.DocNum,a.CustomerID,CustomerName=c.Name,
			c.PListID,ProdCliID=b.ProductID,ProdCliName=b.ProdDesc,
			UnitsCli=case when e.ProductID is not null then case when isnull(e.UnitsCli,1)=0 then 1 else isnull(e.UnitsCli,1) end else d.Units end,
			InvDisc1=b.Disc1,InvDisc2=b.Disc2,InvPrice=b.UnitPrice,
			ProductID=isnull(d.ProductID,0),ProductName=isnull(d.Name,''),
			Detail=isnull(d.Detail,''),Units=isnull(d.Units,1),d.UPrice,d.BaseCost,d.UpdReplCosN,d.UCostCli,
			LisDisc1=isnull(f.Disc1,0),LisDisc2=isnull(f.Disc2,0),
			UpdReplCost=isnull(d.UpdReplCost,0),UpdReplCosN=isnull(d.UpdReplCosN,0),UpdBaseCost=isnull(d.UpdBaseCost,0),
			d.CostCtrlDate,CostCtrlDays=case when d.ReplCostUpdDays>0 then d.ReplCostUpdDays
				when d.HTypeID=1 and g.DaysUpdCostTroq>0 then g.DaysUpdCostTroq
				when d.HTypeID<>1 and g.DaysUpdCostHosp>0 then g.DaysUpdCostHosp
				when d.HTypeID=1 then p.DaysUpdCostTroq
				when d.HTypeID<>1 then p.DaysUpdCostHosp end
			From [sal].[Invoices] a
			Left Outer Join [sal].[InvDesProds] b On a.DocID=b.DocID
			Left Outer Join [sal].[vCustomersBase] c On a.CustomerID=c.CustomerID
			Left Outer Join [pro].[ProductsErpHos] e On b.ProductID=e.ProdCliID
			Left Outer Join [pro].[Products] d On d.ProductID=case when b.ProductID<70000 then b.ProductID else isnull(e.ProductID,0) end
			Left Outer Join [sal].[PricesListProducts] f On c.PListID=f.PListID and f.ProductID=d.ProductID
			Left Outer Join [alf].[Laboratories] g On d.LaboratoryID=g.LaboratoryID
			Left Outer Join [dbo].[Parameters] p On p.ParameterID=1
			Where a.DocDate>=@DateIni and a.DocDate<dateadd(dd,1,@DateEnd)
				and a.Doc='FC' and substring(b.proddesc,1,1)<>'-' and c.PListID>0 
				and (a.InvTypeID=@InvTypeID or @InvTypeID=0)
				and (a.CustomerID=@CustomerID or @CustomerID=0)
				and (d.ProductID=@ProductID or @ProductID=0)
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


Create Or Alter Procedure [sal].[uspUpdInvControl]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@XmlPathProducts varchar(100),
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

			Exec sp_xml_removedocument @iDoc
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
