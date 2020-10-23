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
				Select Doc=case when a.Doc='DV' then 'ID' else a.Doc end,x.DocID,
					a.ItemID,a.UpdDate,a.UpdUser,a.TransNo,
					a.gtin,a.numero_serial,a.f_evento,a.h_evento,
					a.gln_origen,a.cuit_origen,a.gln_destino,a.cuit_destino,
					a.n_remito,a.n_factura,a.vencimiento,a.lote,a.id_evento,
					a.ErrMsg,a.State,
					UpdUser=case when a.state='' then '' else a.UpdUser end,
					UpdDate=case when a.state='' then null else a.UpdDate end
				From [MTSBOSCH].[TRACE].[ANMATTRANSC] a
				Left Outer Join (Select a.Doc,a.DocID,a.ItemID,a.TransNo,a.ErrMsg,a.UpdDate,row_number()
					over (partition by a.Doc,a.DocID,a.ItemID,a.TransNo,a.ErrMsg 
					Order By a.Doc,a.DocID,a.ItemID,a.TransNo,a.ErrMsg,a.UpdDate) as rn
					From [MTSBOSCH].[TRACE].[ANMATTRANSC] a) as w 
						On a.Doc=w.Doc and a.DocID=w.DocID and a.ItemID=w.ItemID 
							and a.TransNo=w.TransNo and a.ErrMsg=w.ErrMsg
							and a.UpdDate=w.UpdDate
				Left Outer Join [256SRV].[erp].[vDocDocID] x On a.Doc=x.Doc 
					and a.DocID=x.ERPDocID
				Left Outer Join [256SRV].[snt].[NoGrabarTransacs] y On 
					case when a.Doc='DV' then 'ID' else a.Doc end=y.Doc
					and a.DocID=y.DocID and a.ItemID=y.ItemID
					and a.TransNo=y.TransNo and a.ErrMsg=y.ErrMsg
					and a.UpdUser=y.UpdUser
				Left Outer Join [256DRO].[snt].[TransacInf] z On 
					case when a.Doc='DV' then 'ID' else a.Doc end=z.Doc
					and a.DocID=z.DocID and a.ItemID=z.SerialID
					and a.UpdDate=z.CreDate
				Where a.TRANSNO NOT IN (144090814,1636215467)
					and case when a.ErrMsg='' and w.rn>1 then 0 else 1 end=1
					and x.DocID is not null
					and y.transno is null
					and z.SerialID is null

			Insert Into [256DRO].[snt].[TransacAnn]
				(Doc,DocID,SerialID,CreDate,CreUser,TransNum,AnnTransNum,ErrMsg)
				Select Doc=case when a.Doc='DV' then 'ID' else a.Doc end,x.DocID,
					a.ItemID,a.AnnDate,a.AnnUser,a.TransNo,a.AnnTransNo,a.AnnMsg
				From [MTSBOSCH].[TRACE].[ANMATTRANSC] a
				Left Outer Join [256SRV].[erp].[vDocDocID] x On a.Doc=x.Doc 
					and a.DocID=x.ERPDocID
				Left Outer Join [256DRO].[snt].[TransacAnn] z On 
					case when a.Doc='DV' then 'ID' else a.Doc end=z.Doc
					and a.DocID=z.DocID and a.ItemID=z.SerialID and a.TransNo=z.TransNum
				Where a.AnnTransNo>0
					and x.DocID is not null
					and z.SerialID is null
				Group By a.Doc,x.DocID,a.ItemID,a.AnnDate,a.AnnUser,a.TransNo,a.AnnTransNo,a.AnnMsg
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
