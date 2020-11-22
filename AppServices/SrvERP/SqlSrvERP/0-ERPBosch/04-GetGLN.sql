Create Or Alter View [pur].[vLogAgentIC]
AS
	Select a.DocID,LogAgentID=isnull(q.AgentID,case when a.LogAgentID=0 then 0 else 99999 end)
		From [ERPBosch].[Purchasing].[Receivings] a
		Left Outer Join [256SRV].[pur].[GLN] w On a.LogAgentID=w.ERPLogAgentID
		Left Outer Join [ERPBosch].[Purchasing].[Suppliers] b On 
			isnull(w.LogAgentID,a.LogAgentID)=b.SupplierID
		Left Outer Join (Select Distinct Doc,DocID,GLN=case when Doc in ('IC','DV') 
			then Gln_Origen else GLN_Destino end,UpdDate,row_number() over
			(partition by Doc,DocID Order By UpdDate) as rn
			From [MTSBosch].[Trace].[AnmatTransc] 
			Where State='' and ErrMsg='' and TransNo>0) as c 
			On c.Doc='IC' and a.DocID=c.DocID and c.rn=1
		Left Outer Join [256DRO].[snt].[Agents] x On case when c.gln is not null 
			then c.gln when b.gln<>'' then b.gln else 'XX' end=x.gln
		Left Outer Join (Select Cuit,AgentID,row_number() over 
			(partition by Cuit order by cuit,agentid) as rn From [256DRO].[snt].[Agents]) as y 
			On b.cuit=y.cuit and (b.gln='' or substring(b.gln,1,2)='11')
		Left Outer Join [256DRO].[snt].[Agents] q On q.agentid=
			case when x.agentid is not null then x.agentid else y.agentid end
		Where (y.rn is null or y.rn=1)
GO


Create Or Alter View [pur].[vLogAgentDC]
As
	Select a.DocID,LogAgentID=isnull(q.AgentID,case when a.LogAgentID=0 then 0 else 99999 end)
		From [ERPBosch].[Purchasing].[Devolutions] a
		Left Outer Join [256SRV].[pur].[GLN] w On a.LogAgentID=w.ERPLogAgentID
		Left Outer Join [ERPBosch].[Purchasing].[Suppliers] b On 
			isnull(w.LogAgentID,a.LogAgentID)=b.SupplierID
		Left Outer Join (Select Distinct Doc,DocID,GLN=case when Doc in ('IC','DV') 
			then Gln_Origen else GLN_Destino end,UpdDate,row_number() over
			(partition by Doc,DocID Order By UpdDate) as rn
			From [MTSBosch].[Trace].[AnmatTransc] 
			Where State='' and ErrMsg='' and TransNo>0) as c 
			On c.Doc='DC' and a.DocID=c.DocID and c.rn=1
		Left Outer Join [256DRO].[snt].[Agents] x On case when c.gln is not null 
			then c.gln when b.gln<>'' then b.gln else 'XX' end=x.gln
		Left Outer Join (Select Cuit,AgentID,row_number() over 
			(partition by Cuit order by cuit,agentid) as rn From [256DRO].[snt].[Agents]) as y 
			On b.cuit=y.cuit and (b.gln='' or substring(b.gln,1,2)='11')
		Left Outer Join [256DRO].[snt].[Agents] q On q.agentid=
			case when x.agentid is not null then x.agentid else y.agentid end
		Where (y.rn is null or y.rn=1)
GO

Create Or Alter View [sal].[vLogAgentRV]
As
	Select a.DocID,LogAgentID=isnull(q.AgentID,case when a.LogAgentID=0 then 0 else 99999 end)
		From [ERPBosch].[Sales].[Remits] a
		Left Outer Join [256SRV].[sal].[GLN] w On a.LogAgentID=w.ERPLogAgentID
		Left Outer Join [ERPBosch].[Sales].[Customers] b On 
			isnull(w.LogAgentID,a.LogAgentID)=b.CustomerID
		Left Outer Join (Select Distinct Doc,DocID,GLN=case when Doc in ('IC','DV') 
			then Gln_Origen else GLN_Destino end,UpdDate,row_number() over
			(partition by Doc,DocID Order By UpdDate) as rn
			From [MTSBosch].[Trace].[AnmatTransc] 
			Where State='' and ErrMsg='' and TransNo>0) as c 
			On c.Doc='RV' and a.DocID=c.DocID and c.rn=1
		Left Outer Join [256DRO].[snt].[Agents] x On case when c.gln is not null 
			then c.gln when b.gln<>'' then b.gln else 'XX' end=x.gln
		Left Outer Join (Select Cuit,AgentID,row_number() over 
			(partition by Cuit order by cuit,agentid) as rn From [256DRO].[snt].[Agents]) as y 
			On b.cuit=y.cuit and (b.gln='' or substring(b.gln,1,2)='11')
		Left Outer Join [256DRO].[snt].[Agents] q On q.agentid=
			case when x.agentid is not null then x.agentid else y.agentid end
		Where (y.rn is null or y.rn=1)
GO

Create Or Alter View [sal].[vLogAgentDV]
As
	Select a.DocID,LogAgentID=isnull(q.AgentID,case when a.LogAgentID=0 then 0 else 99999 end)
		From [ERPBosch].[Sales].[Devolutions] a
		Left Outer Join [256SRV].[sal].[GLN] w On a.LogAgentID=w.ERPLogAgentID
		Left Outer Join [ERPBosch].[Sales].[Customers] b On 
			isnull(w.LogAgentID,a.LogAgentID)=b.CustomerID
		Left Outer Join (Select Distinct Doc,DocID,GLN=case when Doc in ('IC','DV') 
			then Gln_Origen else GLN_Destino end,UpdDate,row_number() over
			(partition by Doc,DocID Order By UpdDate) as rn
			From [MTSBosch].[Trace].[AnmatTransc] 
			Where State='' and ErrMsg='' and TransNo>0) as c 
			On c.Doc='DV' and a.DocID=c.DocID and c.rn=1
		Left Outer Join [256DRO].[snt].[Agents] x On case when c.gln is not null 
			then c.gln when b.gln<>'' then b.gln else 'XX' end=x.gln
		Left Outer Join (Select Cuit,AgentID,row_number() over 
			(partition by Cuit order by cuit,agentid) as rn From [256DRO].[snt].[Agents]) as y 
			On b.cuit=y.cuit and (b.gln='' or substring(b.gln,1,2)='11')
		Left Outer Join [256DRO].[snt].[Agents] q On q.agentid=
			case when x.agentid is not null then x.agentid else y.agentid end
		Where (y.rn is null or y.rn=1)
GO

Create Or Alter View [sal].[vLogAgentFV]
As
	Select a.DocID,LogAgentID=isnull(q.AgentID,case when a.LogAgentID=0 then 0 else 99999 end)
		From [ERPBosch].[Sales].[Invoices] a
		Left Outer Join [256SRV].[sal].[GLN] w On a.LogAgentID=w.ERPLogAgentID
		Left Outer Join [ERPBosch].[Sales].[Customers] b On 
			isnull(w.LogAgentID,a.LogAgentID)=b.CustomerID
		Left Outer Join (Select Distinct Doc,DocID,GLN=case when Doc in ('IC','DV') 
			then Gln_Origen else GLN_Destino end,UpdDate,row_number() over
			(partition by Doc,DocID Order By UpdDate) as rn
			From [MTSBosch].[Trace].[AnmatTransc] 
			Where State='' and ErrMsg='' and TransNo>0) as c 
			On c.Doc='FV' and a.DocID=c.DocID and c.rn=1
		Left Outer Join [256DRO].[snt].[Agents] x On case when c.gln is not null 
			then c.gln when b.gln<>'' then b.gln else 'XX' end=x.gln
		Left Outer Join (Select Cuit,AgentID,row_number() over 
			(partition by Cuit order by cuit,agentid) as rn From [256DRO].[snt].[Agents]) as y 
			On b.cuit=y.cuit and (b.gln='' or substring(b.gln,1,2)='11')
		Left Outer Join [256DRO].[snt].[Agents] q On q.agentid=
			case when x.agentid is not null then x.agentid else y.agentid end
		Where a.DocType<3 and (y.rn is null or y.rn=1)
GO

Create Or Alter View [sal].[vLogAgentPV]
As
	Select a.DocID,LogAgentID=isnull(q.AgentID,case when a.LogAgentID=0 then 0 else 99999 end)
		From [ERPBosch].[Sales].[Orders] a
		Left Outer Join [256SRV].[sal].[GLN] w On a.LogAgentID=w.ERPLogAgentID
		Left Outer Join [ERPBosch].[Sales].[Customers] b On 
			isnull(w.LogAgentID,a.LogAgentID)=b.CustomerID
		Left Outer Join [256DRO].[snt].[Agents] x On case when b.gln<>'' 
			then b.gln else 'XX' end=x.gln
		Left Outer Join (Select Cuit,AgentID,row_number() over 
			(partition by Cuit order by cuit,agentid) as rn From [256DRO].[snt].[Agents]) as y 
			On b.cuit=y.cuit and (b.gln='' or substring(b.gln,1,2)='11')
		Left Outer Join [256DRO].[snt].[Agents] q On q.agentid=
			case when x.agentid is not null then x.agentid else y.agentid end
		Where (y.rn is null or y.rn=1)
GO