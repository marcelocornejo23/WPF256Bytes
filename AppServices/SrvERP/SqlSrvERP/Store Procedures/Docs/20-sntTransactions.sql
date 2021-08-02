Use [256SRV]
GO

Create or Alter View [erp].[vFacturas]
As
Select a.DocTyp,DocTypID=b.DocID,Doc='FV',a.DocID
From [256SRV].[erp].[Facturas] a
Left Outer Join [256DRO].[sal].[DispatchNotes] b On a.DocPto=b.DocPto
	and a.DocNum=b.DocNum
GO

Create or Alter View [snt].[vAnmatTransc]
As
	Select DocTyp=case when c.DocID is not null then c.DocTyp 
		when a.Doc='DV' then 'ID' else a.Doc end,
		DocTypID=case when c.DocID is not null then c.DocTypID 
		else b.DocID end,a.*
	From [MTSBOSCH].[TRACE].[ANMATTRANSC] a
	Left Outer Join [256SRV].[erp].[vDocDocID] b On a.Doc=b.Doc 
		and a.DocID=b.ERPDocID
	Left Outer Join [256SRV].[erp].[vFacturas] c On a.Doc=b.Doc
		and a.DocID=c.DocID and a.Doc='FV'
	Where b.DocID is not null
GO

Create Or Alter Procedure [snt].[uspUpdFromSntTransactions]
(
	@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Set @Flag=1
		Begin Transaction
			Insert Into [256DRO].[snt].[TransacInf]
				(Doc,DocID,SerialID,CreDate,CreUser,TransNum,
					gtin,numero_serial,f_evento,h_evento,
					gln_origen,cuit_origen,gln_destino,cuit_destino,
					n_remito,n_factura,vencimiento,lote,id_evento,
					ErrMsg,State,UpdUser,UpdDate)
				Select a.DocTyp,a.DocTypID,
					a.ItemID,a.UpdDate,a.UpdUser,a.TransNo,
					a.gtin,a.numero_serial,a.f_evento,a.h_evento,
					a.gln_origen,a.cuit_origen,a.gln_destino,a.cuit_destino,
					a.n_remito,a.n_factura,a.vencimiento,a.lote,a.id_evento,
					a.ErrMsg,a.State,
					UpdUser=case when a.state='' then '' else a.UpdUser end,
					UpdDate=case when a.state='' then null else a.UpdDate end
				From [256SRV].[snt].[vAnmatTransc] a
				Left Outer Join (Select a.Doc,a.DocID,a.ItemID,a.TransNo,a.ErrMsg,a.UpdDate,row_number()
					over (partition by a.Doc,a.DocID,a.ItemID,a.TransNo,a.ErrMsg 
					Order By a.Doc,a.DocID,a.ItemID,a.TransNo,a.ErrMsg,a.UpdDate) as rn
					From [256SRV].[snt].[vAnmatTransc] a) as w 
						On a.Doc=w.Doc and a.DocID=w.DocID and a.ItemID=w.ItemID 
							and a.TransNo=w.TransNo and a.ErrMsg=w.ErrMsg
							and a.UpdDate=w.UpdDate
				Left Outer Join [256SRV].[snt].[NoGrabarTransacs] y On a.Doc=y.Doc
					and a.DocID=y.DocID and a.ItemID=y.ItemID
					and a.TransNo=y.TransNo and a.ErrMsg=y.ErrMsg
					and a.UpdUser=y.UpdUser
				Left Outer Join [256DRO].[snt].[TransacInf] z On a.DocTyp=z.Doc
					and a.DocTypID=z.DocID and a.ItemID=z.SerialID
					and a.UpdDate=z.CreDate
				Where a.TRANSNO NOT IN (144090814,1636215467,2491357102)
					and case when a.ErrMsg='' and w.rn>1 then 0 else 1 end=1
					and y.transno is null
					and z.SerialID is null
					and case when a.DocTyp='IC' and a.DocTypID=23439 
						and rtrim(a.UpdUser)='ROBERTO.CALERI' then 1 else 0 end=0

			Insert Into [256DRO].[snt].[TransacAnn]
				(Doc,DocID,SerialID,CreDate,CreUser,TransNum,AnnTransNum,ErrMsg)
				Select a.DocTyp,a.DocTypID,
					a.ItemID,a.AnnDate,a.AnnUser,a.TransNo,a.AnnTransNo,a.AnnMsg
				From [256SRV].[snt].[vAnmatTransc] a
				Left Outer Join [256DRO].[snt].[TransacAnn] z On a.DocTyp=z.Doc
					and a.DocTypID=z.DocID and a.ItemID=z.SerialID 
					and a.TransNo=z.TransNum
				Where a.AnnTransNo>0 and z.SerialID is null
				Group By a.DocTyp,a.DocTypID,a.ItemID,
					a.AnnDate,a.AnnUser,a.TransNo,a.AnnTransNo,a.AnnMsg
		Commit Transaction
	End Try
	Begin Catch
		Set @Flag=-1
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO
