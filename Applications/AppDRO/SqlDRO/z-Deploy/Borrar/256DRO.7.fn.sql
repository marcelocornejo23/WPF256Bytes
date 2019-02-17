IF EXISTS (SELECT * FROM sysobjects WHERE id = 
	object_id(N'[log].[ufnGetShipDocs]') 
    AND xtype IN (N'FN', N'IF', N'TF'))
    DROP FUNCTION [log].[ufnGetShipDocs]
GO

Create Function [log].[ufnGetShipDocs]
(
		@ShipTypeID tinyint,@PackID int
)
Returns @Query Table (PackID int,Docs nvarchar(max))
As
Begin
	Declare @RetVal nvarchar(max)=''
	If @ShipTypeID=1
		Select @RetVal=COALESCE(@RetVal + ', ', '')+Doc
			From (
				Select Doc=c.DocLet+'-'+Right('00'+Convert(varchar(2),c.DocPto),2)+
					'-'+Right('00000000'+Convert(varchar(8),c.DocNum),8)
					From [log].[PackagesDetail] a
					Left Outer Join [sal].[WorkOrders] b On a.SendID=b.WorkID
					Left Outer Join [sal].[DispatchNotes] c On b.WorkID=c.WorkID
					Where a.PackID=@PackID and c.docid is not null
				Union
				Select Doc=c.DocLet+'-'+Right('00'+Convert(varchar(2),c.DocPto),2)+
					'-'+Right('00000000'+Convert(varchar(8),c.DocNum),8)
					From [log].[PackagesDetail] a
					Left Outer Join [sal].[WorkOrders] b On a.SendID=b.WorkID
					Left Outer Join [sal].[Invoices] c On b.WorkID=c.WorkID
					Where a.PackID=@PackID and c.docid is not null) x 
	If @ShipTypeID=2
		Select @RetVal=COALESCE(@RetVal + ', ', '')+
			b.DocLet+'-'+Right('00'+Convert(varchar(2),b.DocPto),2)+
			'-'+Right('00000000'+Convert(varchar(8),b.DocNum),8)
			From [log].[PackagesDetail] a
			Left Outer Join [pur].[Devolutions] b On a.SendID=b.DocID
			Where a.PackID=@PackID and b.DocID is not null
	If @ShipTypeID=3
		Select @RetVal=COALESCE(@RetVal + ', ', '')+
			b.DocLet+'-'+Right('00'+Convert(varchar(2),b.DocPto),2)+
			'-'+Right('00000000'+Convert(varchar(8),b.DocNum),8)
			From [log].[PackagesDetail] a
			Left Outer Join [sto].[Destructions] b On a.SendID=b.DocID
			Where a.PackID=@PackID and b.DocID is not null
	If @ShipTypeID=4
		Select @RetVal=COALESCE(@RetVal + ', ', '')+
			b.DocLet+'-'+Right('00'+Convert(varchar(2),b.DocPto),2)+
			'-'+Right('00000000'+Convert(varchar(8),b.DocNum),8)
			From [log].[PackagesDetail] a
			Left Outer Join [sal].[DevRejected] b On a.SendID=b.DocID
			Where a.PackID=@PackID and b.DocID is not null
	IF LEN(@RetVal)>0
		Begin
			Set @RetVal=substring(@RetVal,2,len(@RetVal)-1)
			Insert Into @Query (PackID,Docs) Values (@PackID,@RetVal)
		End
	Return
End
GO

--ALTER Function [log].[zufnGetShipDocs]
--	(@ShipTypeID tinyint,@PackID int)
--Returns nvarchar(max)
--As
--Begin
--	Declare @RetVal nvarchar(max)=''
--	If @ShipTypeID=1
--		Select @RetVal=COALESCE(@RetVal + ', ', '')+Doc
--			From (
--				Select Doc=c.DocLet+'-'+Right('00'+Convert(varchar(2),c.DocPto),2)+
--					'-'+Right('00000000'+Convert(varchar(8),c.DocNum),8)
--					From [log].[PackagesDetail] a
--					Left Outer Join [sal].[WorkOrders] b On a.SendID=b.WorkID
--					Left Outer Join [sal].[DispatchNotes] c On b.WorkID=c.WorkID
--					Where a.PackID=@PackID and c.docid is not null
--				Union
--				Select Doc=c.DocLet+'-'+Right('00'+Convert(varchar(2),c.DocPto),2)+
--					'-'+Right('00000000'+Convert(varchar(8),c.DocNum),8)
--					From [log].[PackagesDetail] a
--					Left Outer Join [sal].[WorkOrders] b On a.SendID=b.WorkID
--					Left Outer Join [sal].[Invoices] c On b.WorkID=c.WorkID
--					Where a.PackID=@PackID and c.docid is not null) x 
--	If @ShipTypeID=2
--		Select @RetVal=COALESCE(@RetVal + ', ', '')+
--			b.DocLet+'-'+Right('00'+Convert(varchar(2),b.DocPto),2)+
--			'-'+Right('00000000'+Convert(varchar(8),b.DocNum),8)
--			From [log].[PackagesDetail] a
--			Left Outer Join [pur].[Devolutions] b On a.SendID=b.DocID
--			Where a.PackID=@PackID and b.DocID is not null
--	If @ShipTypeID=3
--		Select @RetVal=COALESCE(@RetVal + ', ', '')+
--			b.DocLet+'-'+Right('00'+Convert(varchar(2),b.DocPto),2)+
--			'-'+Right('00000000'+Convert(varchar(8),b.DocNum),8)
--			From [log].[PackagesDetail] a
--			Left Outer Join [sto].[Destructions] b On a.SendID=b.DocID
--			Where a.PackID=@PackID and b.DocID is not null
--	If @ShipTypeID=4
--		Select @RetVal=COALESCE(@RetVal + ', ', '')+
--			b.DocLet+'-'+Right('00'+Convert(varchar(2),b.DocPto),2)+
--			'-'+Right('00000000'+Convert(varchar(8),b.DocNum),8)
--			From [log].[PackagesDetail] a
--			Left Outer Join [sal].[DevRejected] b On a.SendID=b.DocID
--			Where a.PackID=@PackID and b.DocID is not null
--	Return @RetVal
--End
--GO

IF EXISTS (SELECT * FROM sysobjects WHERE id = 
	object_id(N'[snt].[ufnGetSNTInf]') 
    AND xtype IN (N'FN', N'IF', N'TF'))
    DROP FUNCTION [snt].[ufnGetSNTInf]
GO

Create Function [snt].[ufnGetSNTInf]
	(
		@DateIni char(8),@DateEnd char(8),@Doc char(2)
	)
Returns Table
As
Return
(	
	Select DocID=e.DocNo,DocTyp=a.Doc,b.ProductID,b.BatchID,SerialID=a.ItemID,a.UpdDate,b.TraceCode,
		ProductName=c.name,c.Detail,d.Batch,
		VtoDate=case when b.VtoDate='' then d.ExpDate+'28' else b.VtoDate end,
		Gtin=case when SUBSTRING(b.TraceCode,1,2)='01' then SUBSTRING(b.TraceCode,3,14) else c.gtin end,
		SerialNum=case when substring(b.TraceCode,1,3)='414' then 
				substring(b.TraceCode,4,13)+SUBSTRING(b.TraceCode,19,7) else SUBSTRING(b.TraceCode,19,20) end
		From [WS02].[ERPBosch].[Products].[StockItems] a
		Left Outer Join [WS02].[ERPBosch].[Products].[ProdItems] b On a.ItemID=b.ItemID
		Left Outer Join [WS02].[ERPBosch].[Products].[Products] c On b.ProductID=c.ProductID
		Left Outer Join [WS02].[ERPBosch].[Products].[Batchs] d On b.BatchID=d.BatchID
		Left Outer Join [WS02].[ERPBosch].[Purchasing].[Receivings] e On a.DocID=e.DocID
		Where a.UpdDate>=@DateIni and a.UpdDate<DATEADD(dd,1,@DateEnd)
			and a.Doc=@Doc and b.Anmat=1
			--and a.InfAnmat=0 and b.Anmat=1
)
GO

IF EXISTS (SELECT * FROM sysobjects WHERE id = 
	object_id(N'[tmp].[ufnGetWareHID]') 
    AND xtype IN (N'FN', N'IF', N'TF'))
    DROP FUNCTION [tmp].[ufnGetWareHID]
GO
Create Function [tmp].[ufnGetWareHID](@SDepID int)
Returns Int
As
Begin
	Declare @RetVal int=case 
		when @SDepID=01 then 03	-- serializacion
		when @SDepID=02 then 05	-- reposicion
		when @SDepID=03 then 07	-- distribucion
		when @SDepID=04 then 08	-- automatico
		when @SDepID=05 then 11	-- devolucion de compras
		when @SDepID=06 then 09	-- devolucion de ventas
		when @SDepID=07 then 14	-- ingresos retenidos
		when @SDepID=09 then 12	-- destruccion
		when @SDepID=10 then 13	-- faltantes
		when @SDepID=11 then 06	-- segregados
		when @SDepID=12 then 06	-- revision
		when @SDepID=13 then 07	-- alto valor
		when @SDepID=14 then 07	-- psicofarmacos
		when @SDepID=15 then 04	-- snt pendintes aprobacion
		when @SDepID=16 then 16	-- snt rechazos
		end 
	Return @RetVal 
End
GO

--Select * From sto.WareHouses
--Select * From ws02.erpbosch.products.stockdep 

