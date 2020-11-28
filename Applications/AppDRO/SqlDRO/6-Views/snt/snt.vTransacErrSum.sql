Create Or Alter View [snt].[vTransacErrSum]
As
Select a.State,b.UpdDate as DocDate,a.Doc,Series=COUNT(a.SerialID),ErrorID=isnull(x.ErrorID,0),Description=isnull(x.Name,'')
	From [snt].[TransacInf] a
	Left Outer Join [pur].[Receivings] b On a.DocID=b.DocID
	Left Outer Join [snt].[ErrorTypes] x On CONVERT(int,case when substring(a.ErrMsg,1,6)='-20001' then '9998' when substring(a.ErrMsg,1,4)='- Er' then '9999' else substring(a.ErrMsg,1,4) end)=x.ErrorID
	Where a.Doc='IC' and a.ErrMsg<>'' and a.State<>'R'
	Group By a.State,b.UpdDate,a.Doc,x.ErrorID,x.Name
Union
Select a.State,b.UpdDate as DocDate,a.Doc,Series=COUNT(a.SerialID),ErrorID=isnull(x.ErrorID,0),Description=isnull(x.Name,'')
	From [snt].[TransacInf] a
	Left Outer Join [pur].[Devolutions] b On a.DocID=b.DocID
	Left Outer Join [snt].[ErrorTypes] x On CONVERT(int,case when substring(a.ErrMsg,1,6)='-20001' then '9998' when substring(a.ErrMsg,1,4)='- Er' then '9999' else substring(a.ErrMsg,1,4) end)=x.ErrorID
	Where a.Doc='DC' and a.ErrMsg<>'' and a.State<>'R'
	Group By a.State,b.UpdDate,a.Doc,x.ErrorID,x.Name 
Union
Select a.State,b.UpdDate as DocDate,a.Doc,Series=COUNT(a.SerialID),ErrorID=isnull(x.ErrorID,0),Description=isnull(x.Name,'')
	From [snt].[TransacInf] a
	Left Outer Join [sal].[DispatchNotes] b On a.DocID=b.DocID
	Left Outer Join [snt].[ErrorTypes] x On CONVERT(int,case when substring(a.ErrMsg,1,6)='-20001' then '9998' when substring(a.ErrMsg,1,4)='- Er' then '9999' else substring(a.ErrMsg,1,4) end)=x.ErrorID
	Where a.Doc='RV' and a.ErrMsg<>'' and a.State<>'R'
	Group By a.State,b.UpdDate,a.Doc,x.ErrorID,x.Name   
Union
Select a.State,b.UpdDate as DocDate,a.Doc,Series=COUNT(a.SerialID),ErrorID=isnull(x.ErrorID,0),Description=isnull(x.Name,'')
	From [snt].[TransacInf] a
	Left Outer Join [sal].[Invoices] b On a.DocID=b.DocID
	Left Outer Join [snt].[ErrorTypes] x On CONVERT(int,case when substring(a.ErrMsg,1,6)='-20001' then '9998' when substring(a.ErrMsg,1,4)='- Er' then '9999' else substring(a.ErrMsg,1,4) end)=x.ErrorID
	Where a.Doc='FV' and a.ErrMsg<>'' and a.State<>'R'
	Group By a.State,b.UpdDate,a.Doc,x.ErrorID,x.Name 		
Union
Select a.State,b.UpdDate as DocDate,a.Doc,Series=COUNT(a.SerialID),ErrorID=isnull(x.ErrorID,0),Description=isnull(x.Name,'')
	From [snt].[TransacInf] a
	Left Outer Join [sal].[Devolutions] b On a.DocID=b.DocID
	Left Outer Join [snt].[ErrorTypes] x On CONVERT(int,case when substring(a.ErrMsg,1,6)='-20001' then '9998' when substring(a.ErrMsg,1,4)='- Er' then '9999' else substring(a.ErrMsg,1,4) end)=x.ErrorID
	Where a.Doc='ID' and a.ErrMsg<>'' and a.State<>'R'
	Group By a.State,b.UpdDate,a.Doc,x.ErrorID,x.Name 
Union		
Select a.State,b.UpdDate as DocDate,a.Doc,Series=COUNT(a.SerialID),ErrorID=isnull(x.ErrorID,0),Description=isnull(x.Name,'')
	From [snt].[TransacInf] a
	Left Outer Join [sto].[Destructions] b On a.DocID=b.DocID
	Left Outer Join [snt].[ErrorTypes] x On CONVERT(int,case when substring(a.ErrMsg,1,6)='-20001' then '9998' when substring(a.ErrMsg,1,4)='- Er' then '9999' else substring(a.ErrMsg,1,4) end)=x.ErrorID
	Where a.Doc='DE' and a.ErrMsg<>'' and a.State<>'R'
	Group By a.State,b.UpdDate,a.Doc,x.ErrorID,x.Name
Union		
Select a.State,b.UpdDate as DocDate,a.Doc,Series=COUNT(a.SerialID),ErrorID=isnull(x.ErrorID,0),Description=isnull(x.Name,'')
	From [snt].[TransacInf] a
	Left Outer Join [sto].[Losses] b On a.DocID=b.DocID
	Left Outer Join [snt].[ErrorTypes] x On CONVERT(int,case when substring(a.ErrMsg,1,6)='-20001' then '9998' when substring(a.ErrMsg,1,4)='- Er' then '9999' else substring(a.ErrMsg,1,4) end)=x.ErrorID
	Where a.Doc='PE' and a.ErrMsg<>'' and a.State<>'R'
	Group By a.State,b.UpdDate,a.Doc,x.ErrorID,x.Name
GO

