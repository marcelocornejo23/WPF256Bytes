Create View [snt].[NoGrabarTransacs]
As
Select a.doc,a.docid,a.itemid,a.TransNo,a.ErrMsg,a.UpdDate,a.upduser
	From [MTSBOSCH].[TRACE].[ANMATTRANSC] a
	Left Outer Join [MTSBOSCH].[TRACE].[ANMATTRANSC] b On a.Doc=b.Doc and 
		a.docid=b.docid and a.itemid=b.itemid and a.UpdDate=b.UpdDate and rtrim(b.UpdUser)<>'DAMIAN.PRAINO'
	Where a.doc='IC' and a.docid=17715 and a.ProductID=50454 and rtrim(a.UpdUser)='DAMIAN.PRAINO'
		and b.TransNo is not null
GO
