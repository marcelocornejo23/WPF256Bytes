Create or Alter Function [erp].[ufnGetCarrierID](@CarrierID int)
Returns Int
As
Begin
	Declare @RetVal int=case 
		when @CarrierID=02 then 999	-- despacho a cargo del cliente		/ retiro en drogueria
		when @CarrierID=58 then 999	-- despacho a cargo del proveedor	/ retiro en drogueria
		when @CarrierID=03 then 998	-- transporte sin asignar			/ transporte sin asignar
		when @CarrierID=05 then 64	-- colectivo cata					/ colectivo cata
		else @CarrierID end 
	Return @RetVal 
End
GO

Create Or Alter Function [erp].[ufnGetEventTypeID](@EventID int)
Returns Int
As
Begin
	Declare @RetVal int=(Select b.EventTypeID
		From [256DRO].[snt].[Events] a
		Left Outer Join [256DRO].[snt].[EventTypes] b On a.EventTypeID=b.EventTypeID
		Where a.EventID=@EventID)
	Return case when @RetVal is null then 0 else @RetVal end
End
GO

Create Or Alter Function [erp].[ufnGetProductID](@ERPProductID int)
Returns Int
As
Begin
	--Declare @RetVal int=(Select ProductID From [erp].[Products]
	--	Where ERPProductID=@ERPProductID)
	Declare @RetVal int=(Select Top 1 ProductID From [256DRO].[pro].[Products]
		Where ProdFoxID=@ERPProductID Order By Active Desc)
	If @RetVal is null
		Set @RetVal=(Select ProductID From [256SRV].[pro].[FoxProducts]
		Where FoxProductID=@ERPProductID)
	If @RetVal is null Set @RetVal=@ERPProductID
	Return @RetVal 
End
GO

Create or Alter Function [erp].[ufnGetSupplierID](@ERPSupplierID int)
Returns Int
As
Begin
	Declare @RetVal int=case when @ERPSupplierID=10040 then 470
		when @ERPSupplierID=484 then 11102
		else @ERPSupplierID end
	Return @RetVal 
End
GO


Create Or Alter Function [erp].[ufnGetWarehID](@SDepID int)
Returns Int
As
Begin
	Declare @RetVal int=case 
		when @SDepID=01 then (Select WarehID From [256DRO].[sto].[WareHouses] Where ColName='WStoCon') -- serializacion			/ serializacion
		when @SDepID=02 then (Select WarehID From [256DRO].[sto].[WareHouses] Where ColName='WStoRep')-- reposicion				/ reposicion
		when @SDepID=03 then (Select WarehID From [256DRO].[sto].[WareHouses] Where ColName='WStoMan')-- distribucion				/ distribucion
		when @SDepID=04 then (Select WarehID From [256DRO].[sto].[WareHouses] Where ColName='WStoAut')-- automatico				/ automatico
		when @SDepID=05 then (Select WarehID From [256DRO].[sto].[WareHouses] Where ColName='WRetDec')-- devolucion de compras	/ dev.compras
		when @SDepID=06 then (Select WarehID From [256DRO].[sto].[WareHouses] Where ColName='WRetDev')-- devolucion de ventas		/ dev.ventas
		when @SDepID=07 then (Select WarehID From [256DRO].[sto].[WareHouses] Where ColName='WRetIng')-- ingresos retenidos		/ ingresos retenidos
		when @SDepID=09 then (Select WarehID From [256DRO].[sto].[WareHouses] Where ColName='WRetDes')-- destruccion				/ destruccion
		when @SDepID=10 then (Select WarehID From [256DRO].[sto].[WareHouses] Where ColName='WRetFal')-- faltantes				/ faltantes	
		when @SDepID=11 then (Select WarehID From [256DRO].[sto].[WareHouses] Where ColName='WStoRev')-- segregados				/ revision
		when @SDepID=12 then (Select WarehID From [256DRO].[sto].[WareHouses] Where ColName='WStoRev')-- revision					/ revision
		when @SDepID=13 then (Select WarehID From [256DRO].[sto].[WareHouses] Where ColName='WStoMan')-- alto valor				/ distribucion
		when @SDepID=14 then (Select WarehID From [256DRO].[sto].[WareHouses] Where ColName='WStoMan')-- psicofarmacos			/ distribucion
		when @SDepID=15 then (Select WarehID From [256DRO].[sto].[WareHouses] Where ColName='WStoSnt')-- snt pendintes aprobacion	/ snt ingresos
		when @SDepID=16 then (Select WarehID From [256DRO].[sto].[WareHouses] Where ColName='WRetSnt')-- snt rechazos				/ snt rechazados
		end 
	Return @RetVal 
End
GO

Create Or Alter Function [pur].[ufnGetLogAgent]
(
	@Doc char(2)
)
Returns Table
As
Return
(
	Select a.DocID,LogAgentID=isnull(q.AgentID,case when a.LogAgentID=0 then 0 else 99999 end)
		From [ERPBosch].[Purchasing].[Receivings] a
		Left Outer Join [256SRV].[pur].[GLN] w On a.LogAgentID=w.ERPLogAgentID
		Left Outer Join [ERPBosch].[Purchasing].[Suppliers] b On 
			isnull(w.LogAgentID,a.LogAgentID)=b.SupplierID
		Left Outer Join (Select Distinct Doc,DocID,GLN=case when Doc in ('IC','DV') 
			then Gln_Origen else GLN_Destino end From [MTSBosch].[Trace].[AnmatTransc] 
			Where State='' and ErrMsg='' and TransNo>0) c On c.Doc=@Doc and a.DocID=c.DocID
		Left Outer Join [256DRO].[snt].[Agents] x On case when c.gln is not null 
			then c.gln when b.gln<>'' then b.gln else 'XX' end=x.gln
		Left Outer Join (Select Cuit,AgentID,row_number() over 
			(partition by Cuit order by cuit,agentid) as rn From [256DRO].[snt].[Agents]) as y 
			On b.cuit=y.cuit and (b.gln='' or substring(b.gln,1,2)='11')
		Left Outer Join [256DRO].[snt].[Agents] q On q.agentid=
			case when x.agentid is not null then x.agentid else y.agentid end
		Where (y.rn is null or y.rn=1)
)
GO

Create Or Alter Function [sal].[ufnGetLogAgent]
(
	@Doc char(2)
)
Returns Table
As
Return
(
	Select a.DocID,LogAgentID=isnull(q.AgentID,case when a.LogAgentID=0 then 0 else 99999 end)
		From [ERPBosch].[Sales].[Remits] a
		Left Outer Join [256SRV].[sal].[GLN] w On a.LogAgentID=w.ERPLogAgentID
		Left Outer Join [ERPBosch].[Sales].[Customers] b On 
			isnull(w.LogAgentID,a.LogAgentID)=b.CustomerID
		Left Outer Join (Select Distinct Doc,DocID,GLN=case when Doc in ('IC','DV') 
			then Gln_Origen else GLN_Destino end From [MTSBosch].[Trace].[AnmatTransc] 
			Where State='' and ErrMsg='' and TransNo>0) c On c.Doc=@Doc and a.DocID=c.DocID
		Left Outer Join [256DRO].[snt].[Agents] x On case when c.gln is not null 
			then c.gln else b.gln end=x.gln
		Left Outer Join (Select Cuit,AgentID,row_number() over 
			(partition by Cuit order by cuit,agentid) as rn From [256DRO].[snt].[Agents]) as y 
			On b.cuit=y.cuit and (b.gln='' or substring(b.gln,1,2)='11')
		Left Outer Join [256DRO].[snt].[Agents] q On q.agentid=
			case when x.agentid is not null then x.agentid else y.agentid end
		Where (y.rn is null or y.rn=1)
)
GO

Create Or Alter Function [erp].[ufnGetCauseID](@DocCauseID int)
Returns Int
As
Begin
	Declare @RetVal int=(Select StdCauseID From [256SRV].[erp].[StdCauses]
		Where DocCauseID=@DocCauseID)
	If @RetVal is null Set @RetVal=0
	Return @RetVal 
End
GO