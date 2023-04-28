Create or Alter Function [snt].[ufnGetErrorID]
(
	@ErrMsg [varchar](8000)
)
Returns Int
As
Begin
	Declare @RetVal int
	Select @RetVal=ErrorID From [snt].[ErrorTypes]
		Where CONVERT(int,case 
		when substring(@ErrMsg,1,6)='-20001' then '9998' 
		when substring(@ErrMsg,1,4)='- Er' then '9999' 
		when substring(@ErrMsg,1,4)='REIN' then '9990' 
		when isnumeric(substring(@ErrMsg,1,4))=0 then '9989' 
		else substring(@ErrMsg,1,4) end)=ErrorID
	Return isnull(@RetVal,9989)
End
GO

Create Or Alter View [snt].[vTransacErrSum]
As
Select a.State,b.CreDate as DocDate,a.Doc,Series=COUNT(a.SerialID),
	x.ErrorID,Description=x.Name
	From [snt].[TransacInf] a
	Left Outer Join [pur].[Receivings] b On a.DocID=b.DocID
	Left Outer Join [snt].[ErrorTypes] x On [snt].[ufnGetErrorID](a.ErrMsg)=x.ErrorID
	Where a.Doc='IC' and a.ErrMsg<>'' and a.State In ('','F','G')
	Group By a.State,b.CreDate,a.Doc,x.ErrorID,x.Name
Union
Select a.State,b.CreDate as DocDate,a.Doc,Series=COUNT(a.SerialID),
	x.ErrorID,Description=x.Name
	From [snt].[TransacInf] a
	Left Outer Join [pur].[Devolutions] b On a.DocID=b.DocID
	Left Outer Join [snt].[ErrorTypes] x On [snt].[ufnGetErrorID](a.ErrMsg)=x.ErrorID
	Where a.Doc='DC' and a.ErrMsg<>'' and a.State In ('','F','G')
	Group By a.State,b.CreDate,a.Doc,x.ErrorID,x.Name 
Union
Select a.State,b.CreDate as DocDate,a.Doc,Series=COUNT(a.SerialID),
	x.ErrorID,Description=x.Name
	From [snt].[TransacInf] a
	Left Outer Join [sal].[DispatchNotes] b On a.DocID=b.DocID
	Left Outer Join [snt].[ErrorTypes] x On [snt].[ufnGetErrorID](a.ErrMsg)=x.ErrorID
	Where a.Doc='RV' and a.ErrMsg<>'' and a.State In ('','F','G')
	Group By a.State,b.CreDate,a.Doc,x.ErrorID,x.Name   
Union
Select a.State,b.CreDate as DocDate,a.Doc,Series=COUNT(a.SerialID),
	x.ErrorID,Description=x.Name
	From [snt].[TransacInf] a
	Left Outer Join [sal].[Invoices] b On a.DocID=b.DocID
	Left Outer Join [snt].[ErrorTypes] x On [snt].[ufnGetErrorID](a.ErrMsg)=x.ErrorID
	Where a.Doc='FV' and a.ErrMsg<>'' and a.State In ('','F','G')
	Group By a.State,b.CreDate,a.Doc,x.ErrorID,x.Name 		
Union
Select a.State,b.CreDate as DocDate,a.Doc,Series=COUNT(a.SerialID),
	x.ErrorID,Description=x.Name
	From [snt].[TransacInf] a
	Left Outer Join [sal].[DevReceivings] b On a.DocID=b.DocID
	Left Outer Join [snt].[ErrorTypes] x On [snt].[ufnGetErrorID](a.ErrMsg)=x.ErrorID
	Where a.Doc='ID' and a.ErrMsg<>'' and a.State In ('','F','G')
	Group By a.State,b.CreDate,a.Doc,x.ErrorID,x.Name 
Union		
Select a.State,b.CreDate as DocDate,a.Doc,Series=COUNT(a.SerialID),
	x.ErrorID,Description=x.Name
	From [snt].[TransacInf] a
	Left Outer Join [sto].[Destructions] b On a.DocID=b.DocID
	Left Outer Join [snt].[ErrorTypes] x On [snt].[ufnGetErrorID](a.ErrMsg)=x.ErrorID
	Where a.Doc='DE' and a.ErrMsg<>'' and a.State In ('','F','G')
	Group By a.State,b.CreDate,a.Doc,x.ErrorID,x.Name
Union		
Select a.State,b.CreDate as DocDate,a.Doc,Series=COUNT(a.SerialID),
	x.ErrorID,Description=x.Name
	From [snt].[TransacInf] a
	Left Outer Join [sto].[Losses] b On a.DocID=b.DocID
	Left Outer Join [snt].[ErrorTypes] x On [snt].[ufnGetErrorID](a.ErrMsg)=x.ErrorID
	Where a.Doc='PE' and a.ErrMsg<>'' and a.State In ('','F','G')
	Group By a.State,b.CreDate,a.Doc,x.ErrorID,x.Name
GO

Create Or Alter View [snt].[vErrorTypes]
As
Select z.ErrorID,z.Name
From (
Select x.ErrorID,x.Name
	From [snt].[TransacInf] a
	Left Outer Join [pur].[Receivings] b On a.DocID=b.DocID
	Left Outer Join [snt].[ErrorTypes] x On [snt].[ufnGetErrorID](a.ErrMsg)=x.ErrorID
	Where a.Doc='IC' and a.ErrMsg<>'' and a.State In ('','F','G')
	Group By x.ErrorID,x.Name
Union
Select x.ErrorID,x.Name
	From [snt].[TransacInf] a
	Left Outer Join [pur].[Devolutions] b On a.DocID=b.DocID
	Left Outer Join [snt].[ErrorTypes] x On [snt].[ufnGetErrorID](a.ErrMsg)=x.ErrorID
	Where a.Doc='DC' and a.ErrMsg<>'' and a.State In ('','F','G')
	Group By x.ErrorID,x.Name 
Union
Select x.ErrorID,x.Name
	From [snt].[TransacInf] a
	Left Outer Join [sal].[DispatchNotes] b On a.DocID=b.DocID
	Left Outer Join [snt].[ErrorTypes] x On [snt].[ufnGetErrorID](a.ErrMsg)=x.ErrorID
	Where a.Doc='RV' and a.ErrMsg<>'' and a.State In ('','F','G')
	Group By x.ErrorID,x.Name   
Union
Select x.ErrorID,x.Name
	From [snt].[TransacInf] a
	Left Outer Join [sal].[Invoices] b On a.DocID=b.DocID
	Left Outer Join [snt].[ErrorTypes] x On [snt].[ufnGetErrorID](a.ErrMsg)=x.ErrorID
	Where a.Doc='FV' and a.ErrMsg<>'' and a.State In ('','F','G')
	Group By x.ErrorID,x.Name 		
Union
Select x.ErrorID,x.Name
	From [snt].[TransacInf] a
	Left Outer Join [sal].[Devolutions] b On a.DocID=b.DocID
	Left Outer Join [snt].[ErrorTypes] x On [snt].[ufnGetErrorID](a.ErrMsg)=x.ErrorID
	Where a.Doc='ID' and a.ErrMsg<>'' and a.State In ('','F','G')
	Group By x.ErrorID,x.Name 
Union		
Select x.ErrorID,x.Name
	From [snt].[TransacInf] a
	Left Outer Join [sto].[Destructions] b On a.DocID=b.DocID
	Left Outer Join [snt].[ErrorTypes] x On [snt].[ufnGetErrorID](a.ErrMsg)=x.ErrorID
	Where a.Doc='DE' and a.ErrMsg<>'' and a.State In ('','F','G')
	Group By x.ErrorID,x.Name
Union		
Select x.ErrorID,x.Name
	From [snt].[TransacInf] a
	Left Outer Join [sto].[Losses] b On a.DocID=b.DocID
	Left Outer Join [snt].[ErrorTypes] x On [snt].[ufnGetErrorID](a.ErrMsg)=x.ErrorID
	Where a.Doc='PE' and a.ErrMsg<>'' and a.State In ('','F','G')
	Group By x.ErrorID,x.Name
) z 
Group By z.ErrorID,z.Name
GO
