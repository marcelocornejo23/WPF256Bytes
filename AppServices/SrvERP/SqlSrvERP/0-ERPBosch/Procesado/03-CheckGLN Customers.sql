Update [256DRO].[sal].[Customers] 
	Set Cuit=''
	From [256DRO].[sal].[Customers]
	Where Cuit='11111111111'
Update [256DRO].[sal].[Customers] 
	Set GLN=''
	From [256DRO].[sal].[Customers]
	Where substring(GLN,1,3)='111' OR
		(GLN<>'' and len(rtrim(GLN))<13)
Update [256DRO].[sal].[Customers]
	Set GLN=z.GLN
	From [256DRO].[sal].[Customers] y,
	(Select a.CustomerID,
		CUIT=case when substring(a.Cuit,1,7)='NOPOSEE' then '' else a.Cuit end,
		GLN=case when substring(a.GLN,1,3)='111' then '' else a.GLN end
		From [ERPBosch].[Sales].[Customers] a
		Left Outer Join (Select ID From 
			(Select CustomerID as ID From [ERPBosch].[Sales].[Remits] Group By CustomerID
			Union
			Select LogAgentID as ID  From [ERPBosch].[Sales].[Remits] Group By LogAgentID
			Union
			Select CustomerID as ID  From [ERPBosch].[Sales].[Invoices] Group By CustomerID
			Union
			Select LogAgentID as ID  From [ERPBosch].[Sales].[Invoices] Group By LogAgentID) y
			Group By ID) b on a.customerid=b.id 
		Where b.ID is not null) z
	Where y.CustomerID=z.CustomerID and y.Cuit=z.Cuit
		and y.GLN='' and z.GLN<>''
GO

Insert Into [256DRO].[sal].[LogAgentCust]
	(CustomerID,LogAgentID,Active,UpdUser,UpdDate)
	Select a.CustomerID,a.LogAgentID,a.Active,a.UpdUser,a.UpdDate
		From [ERPBosch].[Sales].[Customers] a
		Left Outer Join [256DRO].[sal].[LogAgentCust] b On a.CustomerID=b.CustomerID
			and a.LogAgentID=b.LogAgentID
	Where a.LogAgentID>0 and b.LogAgentID is null
GO


-- 6 CLIENTES NO VINCULADOS POR GLN
Select a.CustomerID,a.Name,a.Cuit,a.GLN,b.Name,b.Cuit,b.GLN
From (
Select a.CustomerID,a.Name,
	CUIT=case when substring(a.Cuit,1,7)='NOPOSEE' then '' else a.Cuit end,
	GLN=case when substring(a.GLN,1,3)='111' then '' else a.GLN end,
	FromERP=case when b.ID is null then 0 else 1 end
From [ERPBosch].[Sales].[Customers] a
Left Outer Join (Select ID From 
	(Select CustomerID as ID From [ERPBosch].[Sales].[Remits] Group By CustomerID
	Union
	Select LogAgentID as ID  From [ERPBosch].[Sales].[Remits] Group By LogAgentID
	Union
	Select CustomerID as ID  From [ERPBosch].[Sales].[Invoices] Group By CustomerID
	Union
	Select LogAgentID as ID  From [ERPBosch].[Sales].[Invoices] Group By LogAgentID) y
	Group By ID) b on a.customerid=b.id) a
Left Outer Join [256DRO].[sal].[Customers] b On a.CustomerID=b.CustomerID
Where a.FromERP=1
	and (a.Cuit<>b.Cuit or a.GLN<>b.GLN)
GO
