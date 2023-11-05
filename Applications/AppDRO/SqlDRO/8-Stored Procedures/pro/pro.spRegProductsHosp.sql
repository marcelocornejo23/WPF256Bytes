Create Or Alter Procedure [pro].[uspGetProductsHos]
(
	@LaboratoryID int,@DrugID int,
	@SearchText varchar(100),@UserLog varchar(20)
)
As
--EXEC [pro].[uspGetProductsHos] 0,0,'90255','MC'
--EXEC [pro].[uspGetProductsHos] 907,1892,'zzz','MC'
--EXEC [pro].[uspGetProductsHos] 328,1088,'OLA','MC'
--EXEC [pro].[uspGetProductsHos] 234,9522,'SA','MC'	--90316 lo tiene que excluir
--EXEC [pro].[uspGetProductsHos] 032,1251,'DO','MC'	--90344 lo tiene que incluir
--EXEC [pro].[uspGetProductsHos] 0,0,'METRA','MC'
--LOS PRODUCTOS CON CODIGO >90000 CON PRODFOXID>0 LOS TUVE QUE AGREGAR PARA PASAR DATOS DEL FOX
--SUS PRESENTACIONES ESTAN MAL, NO LOS DEBO USAR MAS, LOS PASE PORQUE TENIAN STOCK EN EL FOX
--TIENEN QUE ESTAR DESACTIVADOS Y DESHABILITADOS
--EN ESTA BUSQUEDA HAGO QUE NO LOS TRAIGA 
--and (case when a.ProductID<90000 then 1 else case when a.ProdFoxID>0 then 0 else 1 end end=1)

--Select productid,name,detail,units,ProdCliID,UnitsCli,ProdFoxID,UnitsFox,LaboratoryID,drugid,credate,creuser,enabled,active 
--From pro.Products 
--Where productid>90000 and ProdFoxID=0
--GO
--Select productid,name,detail,units,ProdCliID,UnitsCli,ProdFoxID,UnitsFox,LaboratoryID,drugid,credate,creuser,enabled,active 
--From pro.Products 
--Where productid>90000 and ProdFoxID>0
--order by CreDate
--GO
--Update pro.Products Set Enabled=0,Active=0
--Where productid>90000 and ProdFoxID>0
--GO

Begin
	Begin Try
		Declare @LabID int=99999
		Select Top 1 @LabID=LaboratoryID From [alf].[Laboratories] Where upper(rtrim(Name))=
			(Select upper(rtrim(NOM)) From [256DBF].[dbf].[alfLABBOS] Where COD=@LaboratoryID)
		If @LabID<>99999 Set @LaboratoryID=@LabID
		If IsNumeric(@SearchText)=0
			Select a.ProductID,a.Name,a.Detail,
				a.LaboratoryID,LaboratoryName=isnull(b.name,''),
				a.DrugID,DrugName=isnull(c.name,''),a.Active,
				a.BarCode,a.Troquel,a.Gtin,
				a.CTempID,CTempName=isnull(d.name,''),a.CTempNote,
				a.SNTInf,a.Serialized,a.Labelled,a.Units,a.HTypeID,
				QtyDisp=isnull(s.QtyDisp,0),IngDate=t.UpdDate,
				IngID=isnull(t.DocID,0),
				Remito=isnull(t.Remito,''),
				Factura=isnull(t.Factura,''),
				a.Discontinued,a.AlfDate,a.CreDate,a.CreUser
				From [pro].[Products] a
				Left Outer Join [alf].[Laboratories] b On a.LaboratoryID=b.LaboratoryID
				Left Outer Join [alf].[Drugs] c On a.DrugID=c.DrugID
				Left Outer Join [pro].[ConservationTemps] d On a.CTempID=d.CTempID
				Left Outer Join [sto].[ProductStock] s On a.ProductID=s.ProductID and s.StockID=1
				Left Outer Join (Select a.ProductID,a.UpdDate,a.DocID,
					Remito=case when b.RemNum=0 then '' else Right('00'+Convert(varchar(2),b.RemPto),2)+Right('00000000'+Convert(varchar(8),b.RemNum),8) end,
					Factura=case when b.InvNum=0 then '' else Right('00'+Convert(varchar(2),b.InvPto),2)+Right('00000000'+Convert(varchar(8),b.InvNum),8) end,
					row_number() over (partition by a.ProductID Order By a.ProductID,a.UpdDate Desc) as rn
					From [sto].[Transactions] a
					Left Outer Join [pur].[Receivings] b On a.DocID=b.DocID
					Where a.Doc='IC') t On a.ProductID=t.ProductID and t.rn=1
				Where ((@SearchText='' 
							or Substring(a.Name,1,len(@SearchText))=@SearchText)
							or a.DrugID=@DrugID)
					and (@LaboratoryID=0 or a.LaboratoryID=@LaboratoryID)
					and (case when a.ProductID<90000 then 1 else case when a.ProdFoxID>0 then 0 else 1 end end=1)
		Else
			Begin
				If Len(@SearchText)<6
					Select a.ProductID,a.Name,a.Detail,
						a.LaboratoryID,LaboratoryName=isnull(b.name,''),
						a.DrugID,DrugName=isnull(c.name,''),a.Active,
						a.BarCode,a.Troquel,a.Gtin,
						a.CTempID,CTempName=isnull(d.name,''),a.CTempNote,
						a.SNTInf,a.Serialized,a.Labelled,a.Units,a.HTypeID,
						QtyDisp=isnull(s.QtyDisp,0),IngDate=t.UpdDate,
						IngID=isnull(t.DocID,0),
						Remito=isnull(t.Remito,''),
						Factura=isnull(t.Factura,''),
						a.Discontinued,a.AlfDate,a.CreDate,a.CreUser
						From [pro].[Products] a
						Left Outer Join [alf].[Laboratories] b On a.LaboratoryID=b.LaboratoryID
						Left Outer Join [alf].[Drugs] c On a.DrugID=c.DrugID
						Left Outer Join [pro].[ConservationTemps] d On a.CTempID=d.CTempID
						Left Outer Join [sto].[ProductStock] s On a.ProductID=s.ProductID and s.StockID=1
						Left Outer Join (Select a.ProductID,a.UpdDate,a.DocID,
							Remito=case when b.RemNum=0 then '' else Right('00'+Convert(varchar(2),b.RemPto),2)+Right('00000000'+Convert(varchar(8),b.RemNum),8) end,
							Factura=case when b.InvNum=0 then '' else Right('00'+Convert(varchar(2),b.InvPto),2)+Right('00000000'+Convert(varchar(8),b.InvNum),8) end,
							row_number() over (partition by a.ProductID Order By a.ProductID,a.UpdDate Desc) as rn
							From [sto].[Transactions] a
							Left Outer Join [pur].[Receivings] b On a.DocID=b.DocID
							Where a.Doc='IC') t On a.ProductID=t.ProductID and t.rn=1
						Where Convert(int,@SearchText)=a.ProductID
						--Where (Convert(int,@SearchText)=a.ProductID
						--		or (a.LaboratoryID=@LaboratoryID and a.DrugID=@DrugID)
						--		or a.DrugID=@DrugID)
						--	and (@LaboratoryID=0 or a.LaboratoryID=@LaboratoryID)
						--	and (case when a.ProductID<90000 then 1 else case when a.ProdFoxID>0 then 0 else 1 end end=1)
				Else
						Select a.ProductID,a.Name,a.Detail,
							a.LaboratoryID,LaboratoryName=isnull(b.name,''),
							a.DrugID,DrugName=isnull(c.name,''),a.Active,
							a.BarCode,a.Troquel,a.Gtin,
							a.CTempID,CTempName=isnull(d.name,''),a.CTempNote,
							a.SNTInf,a.Serialized,a.Labelled,a.Units,a.HTypeID,
							QtyDisp=isnull(s.QtyDisp,0),IngDate=t.UpdDate,
							IngID=isnull(t.DocID,0),
							Remito=isnull(t.Remito,''),
							Factura=isnull(t.Factura,''),
							a.Discontinued,a.AlfDate,a.CreDate,a.CreUser
						From [pro].[Products] a
						Left Outer Join [alf].[Laboratories] b On a.LaboratoryID=b.LaboratoryID
						Left Outer Join [alf].[Drugs] c On a.DrugID=c.DrugID
						Left Outer Join [pro].[ConservationTemps] d On a.CTempID=d.CTempID
						Left Outer Join [sto].[ProductStock] s On a.ProductID=s.ProductID and s.StockID=1
						Left Outer Join (Select a.ProductID,a.UpdDate,a.DocID,
							Remito=case when b.RemNum=0 then '' else Right('00'+Convert(varchar(2),b.RemPto),2)+Right('00000000'+Convert(varchar(8),b.RemNum),8) end,
							Factura=case when b.InvNum=0 then '' else Right('00'+Convert(varchar(2),b.InvPto),2)+Right('00000000'+Convert(varchar(8),b.InvNum),8) end,
							row_number() over (partition by a.ProductID Order By a.ProductID,a.UpdDate Desc) as rn
							From [sto].[Transactions] a
							Left Outer Join [pur].[Receivings] b On a.DocID=b.DocID
							Where a.Doc='IC') t On a.ProductID=t.ProductID and t.rn=1
						Where (((Len(@SearchText)<9 and Substring(a.Troquel,1,len(@SearchText))=@SearchText)
							or (Len(@SearchText)=13 and a.BarCode=@SearchText)
							or (Len(@SearchText)=14 and a.Gtin=@SearchText)))
						--Where (((Len(@SearchText)<9 and Substring(a.Troquel,1,len(@SearchText))=@SearchText)
						--	or (Len(@SearchText)=13 and a.BarCode=@SearchText)
						--	or (Len(@SearchText)=14 and a.Gtin=@SearchText))
						--	or a.DrugID=@DrugID)
						--and (@LaboratoryID=0 or a.LaboratoryID=@LaboratoryID)
						--and (case when a.ProductID<90000 then 1 else case when a.ProdFoxID>0 then 0 else 1 end end=1)
			End
	End Try
	Begin Catch
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
GO

Create Or Alter Procedure [pro].[uspGetProductsFox]
(
	@LaboratoryID int,@DrugID int,
	@SearchText varchar(100),@UserLog varchar(20)
)
As
Begin
	Begin Try
		If IsNumeric(@SearchText)=0
			Select a.ProductID,a.Name,a.Detail,
				a.LaboratoryID,LaboratoryName=isnull(b.name,''),
				a.DrugID,DrugName=isnull(c.name,''),a.Active,
				a.BarCode,a.Troquel,a.Gtin
				From [ERPBosch].[products].[Products] a
				Left Outer Join [ERPBosch].[alfabeta].[Laboratories] b On a.LaboratoryID=b.LaboratoryID
				Left Outer Join [ERPBosch].[alfabeta].[Drugs] c On a.DrugID=c.DrugID
				Where (@SearchText='' 
					OR Substring(a.Name,1,len(@SearchText))=@SearchText)
					and (@LaboratoryID=0 or a.LaboratoryID=@LaboratoryID)
					and (@DrugID=0 or a.DrugID=@DrugID)
		Else
			Begin
				If Len(@SearchText)<7
					Select a.ProductID,a.Name,a.Detail,
						a.LaboratoryID,LaboratoryName=isnull(b.name,''),
						a.DrugID,DrugName=isnull(c.name,''),a.Active,
						a.BarCode,a.Troquel,a.Gtin
						From [ERPBosch].[products].[Products] a
						Left Outer Join [ERPBosch].[alfabeta].[Laboratories] b On a.LaboratoryID=b.LaboratoryID
						Left Outer Join [ERPBosch].[alfabeta].[Drugs] c On a.DrugID=c.DrugID
						Where Convert(int,@SearchText)=a.ProductID
							and (@LaboratoryID=0 or a.LaboratoryID=@LaboratoryID)
							and (@DrugID=0 or a.DrugID=@DrugID)
				Else
						Select a.ProductID,a.Name,a.Detail,
							a.LaboratoryID,LaboratoryName=isnull(b.name,''),
							a.DrugID,DrugName=isnull(c.name,''),a.Active,
							a.BarCode,a.Troquel,a.Gtin
							From [ERPBosch].[products].[Products] a
							Left Outer Join [ERPBosch].[alfabeta].[Laboratories] b On a.LaboratoryID=b.LaboratoryID
							Left Outer Join [ERPBosch].[alfabeta].[Drugs] c On a.DrugID=c.DrugID
						Where ((Len(@SearchText)<9 and a.Troquel>0 
								and Substring(rtrim(convert(char(7),a.Troquel)),1,len(@SearchText))=@SearchText)
							or (Len(@SearchText)=13 and a.BarCode=@SearchText)
							or (Len(@SearchText)=14 and a.Gtin=@SearchText))
							and (@LaboratoryID=0 or a.LaboratoryID=@LaboratoryID)
							and (@DrugID=0 or a.DrugID=@DrugID)
			End
	End Try
	Begin Catch
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
GO

Create Or Alter Procedure [pro].[uspGetProdCod90000]
(
	@LaboratoryID int,@DrugID int,
	@Pendientes bit,@Relacionados bit,
	@Nuevos bit,@AlfaBeta bit,
	@Revision bit,@Discontinued bit,
	@UserLog varchar(20)
)
As
--EXEC [pro].[uspGetProdCod90000] 0,0,1,0,0,0,0,0,'MC'
Begin
	Begin Try
		--PRODUCTOS CODIGOS>90000
		Select ProdCliID=a.ProductID,ProdCliDesc=rtrim(a.Name)+' '+rtrim(a.Detail),
			CodBarras=a.BarCode,Troquel=a.Troquel,
			LabCliID=a.LaboratoryID,LabCliName=isnull(b.Name,''),
			DrugCliID=a.DrugID,DrugCliName=isnull(c.Name,''),
			UnitsCli=a.Units,
			ProductID=isnull(y.ProductID,0),
			ProductName=isnull(y.name,''),Detail=isnull(y.detail,''),
			UnitsNue=isnull(y.UnitsNue,1),
			Units=isnull(y.Units,0),Discontinued=isnull(y.Discontinued,0),
			HTypeID=isnull(y.HTypeID,0)
			From [pro].[Products] a
			Left Outer Join [alf].[Laboratories] b On a.LaboratoryID=b.LaboratoryID
			Left Outer Join [alf].[Drugs] c On a.DrugID=c.DrugID
			Left Outer Join [pro].[Products] y On a.ProdNueID=y.ProductID
			Where a.ProductID>=90000
			and (@LaboratoryID=0 or a.LaboratoryID=@LaboratoryID)
			and (@DrugID=0 or a.DrugID=@DrugID)
			and (@Pendientes=0 or isnull(y.ProdNueID,0)=0)
			and (@Relacionados=0 or y.ProductID>0)
			and (@Nuevos=0 or y.ProductID>=80000)
			and (@AlfaBeta=0 or y.AlfaBetaID>0)
			and (@Revision=0 or isnull(y.UnitsNue,1)=0)
			and (@Discontinued=0 or isnull(y.Discontinued,0)=1)
	End Try
	Begin Catch
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
GO

Create Or Alter Procedure [pro].[uspUpdProdCod90000]
(
	@XmlPath varchar(50),@XmlCollection nvarchar(max),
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
			Set @XmlDoc=substring(@XmlCollection,2,len(@XmlCollection)-1)
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Update [pro].[Products]
				Set ProdNueID=z.ProdNueID,UnitsNue=z.UnitsNue,
					Active=1,
					UpdUser=@UserLog,UpdDate=getdate()
				From [pro].[Products] y,
				(Select ProductID=x.ProdCliID,
					ProdNueID=x.ProductID,UnitsNue=x.Units
					From OpenXml (@iDoc,@XmlPath,2) 
					With (ProdCliID int,ProductID int,Units int) x
					Where x.ProductID>0) z
				Where y.ProductID=z.ProductID 
					and (y.ProdNueID<>z.ProdNueID or y.Active=0)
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

Create Or Alter Procedure [pro].[uspGetProductsNue]
(
	@LaboratoryID int,@DrugID int,
	@SearchText varchar(100),@UserLog varchar(20)
)
As
--EXEC [pro].[uspGetProductsNue] 328,1088,'OLA','MC'
Begin
	Begin Try
		If IsNumeric(@SearchText)=0
			Select a.ProductID,a.Name,a.Detail,
				a.LaboratoryID,LaboratoryName=isnull(b.name,''),
				a.DrugID,DrugName=isnull(c.name,''),a.Active,
				a.BarCode,a.Troquel,a.Gtin,
				a.CTempID,CTempName=isnull(d.name,''),a.CTempNote,
				a.SNTInf,a.Serialized,a.Labelled,a.Units,a.HTypeID,
				a.Discontinued,a.AlfDate,a.CreDate,a.CreUser
				From [pro].[Products] a
				Left Outer Join [alf].[Laboratories] b On a.LaboratoryID=b.LaboratoryID
				Left Outer Join [alf].[Drugs] c On a.DrugID=c.DrugID
				Left Outer Join [pro].[ConservationTemps] d On a.CTempID=d.CTempID
				Where ((@SearchText='' 
							or Substring(a.Name,1,len(@SearchText))=@SearchText)
							or a.DrugID=@DrugID)
					and (@LaboratoryID=0 or a.LaboratoryID=@LaboratoryID)
					and a.ProductID<90000
		Else
			Begin
				If Len(@SearchText)<6
					Select a.ProductID,a.Name,a.Detail,
						a.LaboratoryID,LaboratoryName=isnull(b.name,''),
						a.DrugID,DrugName=isnull(c.name,''),a.Active,
						a.BarCode,a.Troquel,a.Gtin,
						a.CTempID,CTempName=isnull(d.name,''),a.CTempNote,
						a.SNTInf,a.Serialized,a.Labelled,a.Units,a.HTypeID,
						a.Discontinued,a.AlfDate,a.CreDate,a.CreUser
						From [pro].[Products] a
						Left Outer Join [alf].[Laboratories] b On a.LaboratoryID=b.LaboratoryID
						Left Outer Join [alf].[Drugs] c On a.DrugID=c.DrugID
						Left Outer Join [pro].[ConservationTemps] d On a.CTempID=d.CTempID
						Where (Convert(int,@SearchText)=a.ProductID
								or (a.LaboratoryID=@LaboratoryID and a.DrugID=@DrugID)
								or a.DrugID=@DrugID)
							and (@LaboratoryID=0 or a.LaboratoryID=@LaboratoryID)
							and a.ProductID<90000
				Else
						Select a.ProductID,a.Name,a.Detail,
							a.LaboratoryID,LaboratoryName=isnull(b.name,''),
							a.DrugID,DrugName=isnull(c.name,''),a.Active,
							a.BarCode,a.Troquel,a.Gtin,
							a.CTempID,CTempName=isnull(d.name,''),a.CTempNote,
							a.SNTInf,a.Serialized,a.Labelled,a.Units,a.HTypeID,
							a.Discontinued,a.AlfDate,a.CreDate,a.CreUser
						From [pro].[Products] a
						Left Outer Join [alf].[Laboratories] b On a.LaboratoryID=b.LaboratoryID
						Left Outer Join [alf].[Drugs] c On a.DrugID=c.DrugID
						Left Outer Join [pro].[ConservationTemps] d On a.CTempID=d.CTempID
						Where (((Len(@SearchText)<9 and Substring(a.Troquel,1,len(@SearchText))=@SearchText)
							or (Len(@SearchText)=13 and a.BarCode=@SearchText)
							or (Len(@SearchText)=14 and a.Gtin=@SearchText))
							or a.DrugID=@DrugID)
						and (@LaboratoryID=0 or a.LaboratoryID=@LaboratoryID)
						and a.ProductID<90000
			End
	End Try
	Begin Catch
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
GO

--Create Or Alter Procedure [pro].[uspGetProductsCli]
--(
--	@LaboratoryID int,@DrugID int,
--	@Pendientes bit,@Relacionados bit,
--	@Nuevos bit,@AlfaBeta bit,
--	@Revision bit,@Discontinued bit,
--	@UserLog varchar(20)
--)
--As
----EXEC [pro].[uspGetProductsCli] 0,0,1,0,0,0,0,0,'MC'
----EXEC [pro].[uspGetProductsCli] 0,0,0,1,0,0,0,0,'MC'
--Begin
--	Begin Try
--		--PRODUCTOS FACTURADOS EN CLIPPER CODIGOS>70000 Y NO RELACIONADOS EN ERP
--		Select ProdCliID=x.ProductID,ProdCliDesc=x.ProdDesc,
--			CodBarras=isnull(q.Bar,''),
--			Troquel=case when q.tro is null or q.tro=0 then '' else rtrim(str(q.tro)) end,
--			Lista=isnull(q.Lis,''),InfDate=m.UpdDate,FacClip=isnull(m.Factura,''),
--			Proveedor=isnull(m.Proveedor,0),
--			Cantidad=isnull(m.Cantidad,0),Lote=isnull(m.Lote,''),
--			QtyClip=ISNULL(q.Sto-q.rev+q.rec-q.dec+q.dev,0),
--			LabCliID=x.LaboratoryID,LabCliName=x.LaboratoryName,
--			DrugCliID=x.DrugID,
--			DrugCliName=case when x.DrugName='' then w.NOM else x.DrugName end,
--			ProdFoxID=isnull(f.ProductID,0),
--			ProdFoxDesc=rtrim(rtrim(isnull(f.name,''))+' '+rtrim(isnull(f.detail,''))),
--			ProductID=isnull(y.ProductID,0),
--			ProductName=isnull(y.name,''),Detail=isnull(y.detail,''),
--			InPriceList=case when z.EntityID is null then 0 else 1 end,
--			UnitsCli=isnull(y.UnitsCli,1),UnitsFox=isnull(y.UnitsFox,0),
--			Units=isnull(y.Units,0),Discontinued=isnull(y.Discontinued,0),
--			HTypeID=isnull(y.HTypeID,0),
--			QtyDisp=isnull(s.QtyDisp,0),IngDate=t.UpdDate,
--			IngID=isnull(t.DocID,0),
--			Remito=isnull(t.Remito,''),
--			Factura=isnull(t.Factura,'')
--			From (
--		Select a.ProductID,a.ProdDesc,a.LaboratoryID,a.LaboratoryName,a.DrugID,a.DrugName,
--			row_number() over (partition by a.ProductID
--				order by a.ProductID,b.CreDate Desc) as r
--		From [sal].[InvDesProds] a
--		Left Outer Join [sal].[Invoices] b On a.DocID=b.DocID
--		Where a.ProductID>70000 and b.CreDate>'20181101' 
--			and a.ProductID not in (82714,80040,95013)
--			and substring(a.ProdDesc,1,1) not in ('-','*')) x
--		Left Outer Join [pro].[Products] y On x.ProductID=y.ProdCliID
--		Left Outer Join [pro].[ProductGroupsDetail] z On z.GroupID=13
--			and z.GroupName='PRODUCTOS' and x.ProductID=z.EntityID
--		Left Outer Join [ERPBosch].[Products].[Products] f On y.ProdFoxID=f.ProductID
--		Left Outer Join [256DBF].[dbf].[prdStoBOS] q On x.ProductID=q.COD
--		Left Outer Join [256DBF].[dbf].[alfMonBos] w On q.Mon=w.COD
--		Left Outer Join [sto].[ProductStock] s On y.ProductID=s.ProductID and s.StockID=1
--		Left Outer Join (Select a.ProductID,a.UpdDate,a.DocID,
--			Remito=case when b.RemNum=0 then '' else Right('00'+Convert(varchar(2),b.RemPto),2)+Right('00000000'+Convert(varchar(8),b.RemNum),8) end,
--			Factura=case when b.InvNum=0 then '' else Right('00'+Convert(varchar(2),b.InvPto),2)+Right('00000000'+Convert(varchar(8),b.InvNum),8) end,
--			row_number() over (partition by a.ProductID Order By a.ProductID,a.UpdDate Desc) as rn
--			From [sto].[Transactions] a
--			Left Outer Join [pur].[Receivings] b On a.DocID=b.DocID
--			Where a.Doc='IC') t On y.ProductID=t.ProductID and t.rn=1
--		Left Outer Join (Select ProductID=ART,UpdDate=FEC,Proveedor=COD,Cantidad=can,Lote=LOT,
--			Factura=Right('00'+Convert(varchar(2),SUC),2)+Right('00000000'+Convert(varchar(8),NRO),8),
--			row_number() over (partition by ART Order By ART,FEC Desc) as rn
--			From [256DBF].[dbf].[stoMstBOS]
--			Where TIP='C' and COM='FC') m On x.ProductID=m.ProductID and m.rn=1
--		Where x.r=1 
--			and (@LaboratoryID=0 or x.LaboratoryID=@LaboratoryID)
--			and (@DrugID=0 or x.DrugID=@DrugID)
--			--and (@Pendientes=0 or (y.ProdCliID is null or y.ProdFoxID=0))
--			and (@Pendientes=0 or isnull(y.ProdCliID,0)=0)
--			and (@Relacionados=0 or y.ProductID>0)
--			and (@Nuevos=0 or y.ProductID>=80000)
--			and (@AlfaBeta=0 or y.AlfaBetaID>0)
--			and (@Revision=0 or isnull(y.UnitsCli,1)=0)
--			and (@Discontinued=0 or isnull(y.Discontinued,0)=1)
--		Union
--		--PRODUCTOS EN ERP CODIGO>80000 NO RELACIONADOS CON FACTURADOS EN CLIPPER
--		Select ProdCliID=a.ProdCliID,ProdCliDesc=case when a.ProdCliID=0 
--				then rtrim(a.Name)+' '+rtrim(a.Detail) else isnull(d.NOM,'') end,
--			CodBarras=isnull(q.Bar,''),
--			Troquel=case when q.tro is null or q.tro=0 then '' else rtrim(str(q.tro)) end,
--			Lista=isnull(q.Lis,''),InfDate=m.UpdDate,FacClip=isnull(m.Factura,''),
--			Proveedor=isnull(m.Proveedor,0),
--			Cantidad=isnull(m.Cantidad,0),Lote=isnull(m.Lote,''),
--			QtyClip=ISNULL(q.Sto-q.rev+q.rec-q.dec+q.dev,0),
--			LabCliID=a.LaboratoryID,LabCliName=isnull(b.Name,''),
--			DrugCliID=a.DrugID,
--			DrugCliName=case when isnull(c.Name,'')='' then w.NOM else isnull(c.Name,'') end,
--			ProdFoxID=a.ProdFoxID,ProdFoxDesc=case when e.Name is null
--				then rtrim(a.Name)+' '+rtrim(a.Detail) 
--				else rtrim(e.Name)+' '+rtrim(e.Detail) end,
--			a.ProductID,ProductName=a.Name,a.Detail,a.InPriceList,
--			a.UnitsCli,a.UnitsFox,a.Units,a.Discontinued,a.HTypeID,
--			QtyDisp=isnull(s.QtyDisp,0),IngDate=t.UpdDate,
--			IngID=isnull(t.DocID,0),
--			Remito=isnull(t.Remito,''),
--			Factura=isnull(t.Factura,'')
--			From [pro].[Products] a
--			Left Outer Join [alf].[Laboratories] b  On a.LaboratoryID=b.LaboratoryID
--			Left Outer Join [alf].[Drugs] c On a.DrugID=c.DrugID
--			Left Outer Join [256DBF].[dbf].[prdStoBOS] d On a.ProdCliID=d.COD
--			Left Outer Join [ERPBosch].[Products].[Products] e On a.ProdFoxID=e.ProductID
--			Left Outer Join [256DBF].[dbf].[prdStoBOS] q On a.ProdCliID=q.COD
--				and a.ProdCliID>0
--			Left Outer Join [256DBF].[dbf].[alfMonBos] w On q.Mon=w.COD
--			Left Outer Join [sto].[ProductStock] s On a.ProductID=s.ProductID and s.StockID=1
--			Left Outer Join (Select a.ProductID,a.UpdDate,a.DocID,
--				Remito=case when b.RemNum=0 then '' else Right('00'+Convert(varchar(2),b.RemPto),2)+Right('00000000'+Convert(varchar(8),b.RemNum),8) end,
--				Factura=case when b.InvNum=0 then '' else Right('00'+Convert(varchar(2),b.InvPto),2)+Right('00000000'+Convert(varchar(8),b.InvNum),8) end,
--				row_number() over (partition by a.ProductID Order By a.ProductID,a.UpdDate Desc) as rn
--				From [sto].[Transactions] a
--				Left Outer Join [pur].[Receivings] b On a.DocID=b.DocID
--				Where a.Doc='IC') t On a.ProductID=t.ProductID and t.rn=1
--			Left Outer Join (Select ProductID=ART,UpdDate=FEC,Proveedor=COD,Cantidad=can,Lote=LOT,
--				Factura=Right('00'+Convert(varchar(2),SUC),2)+Right('00000000'+Convert(varchar(8),NRO),8),
--				row_number() over (partition by ART Order By ART,FEC Desc) as rn
--				From [256DBF].[dbf].[stoMstBOS]
--				Where TIP='C' and COM='FC') m On a.ProdCliID=m.ProductID and m.rn=1
--			Where (a.ProductID>=80000 or a.ProdCliID>80000)
--				and a.ProductID Not In 
--				(Select y.ProductID
--					From [sal].[InvDesProds] a
--					Left Outer Join [sal].[Invoices] b On a.DocID=b.DocID
--					Left Outer Join [pro].[Products] y On a.ProductID=y.ProdCliID
--					Where a.ProductID>70000 and b.CreDate>'20181101' 
--						and substring(a.ProdDesc,1,1) not in ('-','*')
--						and y.ProductID is not null
--					Group By y.ProductID)
--				and (@LaboratoryID=0 or a.LaboratoryID=@LaboratoryID)
--				and (@DrugID=0 or a.DrugID=@DrugID)
--				and @Pendientes=0
--				and (@Relacionados=0 or a.ProdCliID>0)
--				and	(@Nuevos=0 or a.ProductID>=80000)
--				and (@AlfaBeta=0 or a.AlfaBetaID>0)
--				and (@Revision=0 or ((a.UnitsCli=0 and a.ProdCliID>0) or (ProdCliID=0 and ProdFoxID>0)))
--				and (@Discontinued=0 or a.Discontinued=1)
--			Group By a.ProdCliID,a.ProdFoxID,a.ProductID,a.Name,a.Detail,
--				a.LaboratoryID,b.Name,a.DrugID,c.Name,d.Nom,e.Name,e.Detail,
--				a.InPriceList,a.UnitsCli,a.UnitsFox,a.Units,
--				a.Discontinued,a.HTypeID,q.bar,q.tro,
--				q.Lis,q.Sto,q.Rev,q.Rec,q.Dec,q.Dev,w.NOM,
--				s.QtyDisp,t.UpdDate,t.DocID,t.Remito,t.Factura,
--				m.UpdDate,m.Factura,m.Proveedor,m.Cantidad,m.Lote
--	End Try
--	Begin Catch
--		Declare @ErrorID int,@RaisError bit=1
--		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
--		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
--	End Catch
--End
--GO


--Create Or Alter Procedure [pro].[uspUpdProductsHos]
--(
--	@XmlPath varchar(50),@XmlCollection nvarchar(max),
--	@UserLog varchar(20)
--)
--As
--Begin
--	Set Xact_Abort, NoCount On
--	Declare @Flag int
--	Declare @iDoc int,@XmlDoc varchar(max)	
--	Begin Try
--		Set @Flag=1
--		Begin Transaction
--			Set @XmlDoc=substring(@XmlCollection,2,len(@XmlCollection)-1)
--			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
--			Update [pro].[Products]
--				Set ProdCliID=z.ProdCliID,ProdFoxID=z.ProdFoxID,
--					UnitsCli=z.UnitsCli,UnitsFox=z.UnitsFox,
--					InPriceList=z.InPriceList,Enabled=1,
--					Active=case when Discontinued=1 then 0 else 1 end,
--					UpdUser=@UserLog,UpdDate=getdate()
--				From [pro].[Products] y,
--				(Select ProdCliID=x.ProdCliID,ProdFoxID=x.ProdFoxID,
--					UnitsCli=x.UnitsCli,UnitsFox=x.UnitsFox,
--					ProductID=x.ProductID,InPriceList=x.InPriceList
--					From OpenXml (@iDoc,@XmlPath,2) 
--					With (ProdCliID int,ProdFoxID int,
--						ProductID int,InPriceList bit,
--						UnitsCli int,UnitsFox int) x
--					Where x.ProductID>0) z
--				Where y.ProductID=z.ProductID 
--					and (y.ProdCliID<>z.ProdCliID 
--						or y.ProdFoxID<>z.ProdFoxID or y.InPriceList<>z.InPriceList
--						or y.UnitsCli<>z.UnitsCli or y.UnitsFox<>z.UnitsFox
--						or y.Enabled=0 
--						or (y.Active=0 and y.Discontinued=0))
--			Exec sp_xml_removedocument @iDoc
--		Commit Transaction
--	End Try
--	Begin Catch
--		Set @Flag=-1
--		Begin Try
--			Exec sp_xml_removedocument @idoc
--		End Try	Begin Catch	End Catch
--		If @@Trancount>0 Rollback Transaction
--		Declare @ErrorID int,@RaisError bit=1
--		Declare @ErrorProcedure nvarchar(126)=OBJECT_NAME(@@PROCID)
--		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog,@ErrorProcedure
--		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
--	End Catch
--End
--Return @Flag
--GO

CREATE TABLE [pro].[ProductsErpFox](
	[ProductID] [pro].[ProductID]  NOT NULL,
	[ProdFoxID] [pro].[ProductID]  NOT NULL,
	[UnitsFox] [int] NOT NULL,
	[Description] [varchar](80) NOT NULL,
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
 CONSTRAINT [PK_pro.ProductsErpFox] PRIMARY KEY CLUSTERED 
([ProductID] ASC, [ProdFoxID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

Insert Into [pro].[ProductsErpHos]
	(ProductID,ProdCliID,UnitsCli,UpdUser,UpdDate,Description)
	Select a.ProductID,a.ProdCliID,
		UnitsCli=case when a.UnitsCli=0 then 1 else a.UnitsCli end,
		a.UpdUser,a.UpdDate,
		Description=isnull(b.nom,'')
		From [pro].[Products] a
		Left Outer Join [256DBF].[dbf].[prdStoBOS] b On a.ProdCliID=b.COD
		Left Outer Join [pro].[ProductsErpHos] c On a.ProductID=c.ProductID
		Where a.ProdCliID>0 and rtrim(b.nom)<>'X.SIBLIX 15 mg comp.x 90'
			and c.ProductID is null
GO

Insert Into [pro].[ProductsErpFox]
	(ProductID,ProdFoxID,UnitsFox,UpdUser,UpdDate,Description)
	Select a.ProductID,a.ProdCliID,
		UnitsFox=case when a.UnitsFox=0 then 1 else a.UnitsCli end,
		a.UpdUser,a.UpdDate,
		Description=isnull(rtrim(b.name)+' '+rtrim(b.detail),'')
		From [pro].[Products] a
		Left Outer Join [ERPBosch].[products].[Products] b On a.ProdFoxID=b.ProductID
		Where a.ProdFoxID>0
GO

Create or Alter View [pro].[vProductsErpCliFox]
As
Select a.ProductID,a.Name,a.Detail,a.Enabled,a.Active,
	a.HTypeID,a.AlfaBetaID,a.Discontinued,a.InPriceList,
	a.Units,a.LaboratoryID,a.DrugID,a.CreUser,a.CreDate,
	ProdCliID=isnull(b.ProdCliID,0),UnitsCli=isnull(b.UnitsCli,0),
	ProdFoxID=isnull(c.ProdFoxID,0),UnitsFox=isnull(c.UnitsFox,0)
	From [pro].[Products] a
	Left Outer Join [pro].[ProductsErpHos] b On a.ProductID=b.ProductID
	Left Outer Join [pro].[ProductsErpFox] c On a.ProductID=c.ProductID	
GO

Create or Alter Procedure [pro].[uspGetProductsCli]
(
	@LaboratoryID int,@DrugID int,
	@Pendientes bit,@Relacionados bit,
	@Nuevos bit,@AlfaBeta bit,
	@Revision bit,@Discontinued bit,
	@UserLog varchar(20)
)
As
--EXEC [pro].[uspGetProductsCli] 0,0,1,0,0,0,0,0,'MC'
--EXEC [pro].[uspGetProductsCli] 0,0,0,1,0,0,0,0,'MC'
Begin
	Begin Try
		--PRODUCTOS FACTURADOS EN CLIPPER CODIGOS>70000 Y NO RELACIONADOS EN ERP
		Select ProdCliID=x.ProductID,ProdCliDesc=q.Nom,
			CodBarras=isnull(q.Bar,''),
			Troquel=case when q.tro is null or q.tro=0 then '' else rtrim(str(q.tro)) end,
			Lista=isnull(q.Lis,''),InfDate=m.UpdDate,FacClip=isnull(m.Factura,''),
			Proveedor=isnull(m.Proveedor,0),
			Cantidad=isnull(m.Cantidad,0),Lote=isnull(m.Lote,''),
			QtyClip=ISNULL(q.Sto-q.rev+q.rec-q.dec+q.dev,0),
			LabCliID=x.LaboratoryID,LabCliName=x.LaboratoryName,
			DrugCliID=x.DrugID,
			DrugCliName=case when x.DrugName='' then w.NOM else x.DrugName end,
			ProdFoxID=isnull(f.ProductID,0),
			ProdFoxDesc=rtrim(rtrim(isnull(f.name,''))+' '+rtrim(isnull(f.detail,''))),
			ProductID=isnull(y.ProductID,0),
			ProductName=isnull(y.name,''),Detail=isnull(y.detail,''),
			InPriceList=case when z.EntityID is null then 0 else 1 end,
			UnitsCli=isnull(y.UnitsCli,1),UnitsFox=isnull(y.UnitsFox,0),
			Units=isnull(y.Units,0),Discontinued=isnull(y.Discontinued,0),
			HTypeID=isnull(y.HTypeID,0),
			QtyDisp=isnull(s.QtyDisp,0),IngDate=t.UpdDate,
			IngID=isnull(t.DocID,0),
			Remito=isnull(t.Remito,''),
			Factura=isnull(t.Factura,'')
			From (
		Select a.ProductID,a.ProdDesc,a.LaboratoryID,a.LaboratoryName,a.DrugID,a.DrugName,
			row_number() over (partition by a.ProductID
				order by a.ProductID,b.CreDate Desc) as r
		From [sal].[InvDesProds] a
		Left Outer Join [sal].[Invoices] b On a.DocID=b.DocID
		Where a.ProductID>70000 and b.CreDate>'20181101' 
			and a.ProductID not in (82714,80040,95013)
			and substring(a.ProdDesc,1,1) not in ('-','*')) x
		Left Outer Join [pro].[vProductsErpCliFox] y On x.ProductID=y.ProdCliID
		Left Outer Join [pro].[ProductGroupsDetail] z On z.GroupID=13
			and z.GroupName='PRODUCTOS' and x.ProductID=z.EntityID
		Left Outer Join [ERPBosch].[Products].[Products] f On y.ProdFoxID=f.ProductID
		Left Outer Join [256DBF].[dbf].[prdStoBOS] q On x.ProductID=q.COD
		Left Outer Join [256DBF].[dbf].[alfMonBos] w On q.Mon=w.COD
		Left Outer Join [sto].[ProductStock] s On y.ProductID=s.ProductID and s.StockID=1
		Left Outer Join (Select a.ProductID,a.UpdDate,a.DocID,
			Remito=case when b.RemNum=0 then '' else Right('00'+Convert(varchar(2),b.RemPto),2)+Right('00000000'+Convert(varchar(8),b.RemNum),8) end,
			Factura=case when b.InvNum=0 then '' else Right('00'+Convert(varchar(2),b.InvPto),2)+Right('00000000'+Convert(varchar(8),b.InvNum),8) end,
			row_number() over (partition by a.ProductID Order By a.ProductID,a.UpdDate Desc) as rn
			From [sto].[Transactions] a
			Left Outer Join [pur].[Receivings] b On a.DocID=b.DocID
			Where a.Doc='IC') t On y.ProductID=t.ProductID and t.rn=1
		Left Outer Join (Select ProductID=ART,UpdDate=FEC,Proveedor=COD,Cantidad=can,Lote=LOT,
			Factura=Right('00'+Convert(varchar(2),SUC),2)+Right('00000000'+Convert(varchar(8),NRO),8),
			row_number() over (partition by ART Order By ART,FEC Desc) as rn
			From [256DBF].[dbf].[stoMstBOS]
			Where TIP='C' and COM='FC') m On x.ProductID=m.ProductID and m.rn=1
		Where x.r=1 
			and (@LaboratoryID=0 or x.LaboratoryID=@LaboratoryID)
			and (@DrugID=0 or x.DrugID=@DrugID)
			--and (@Pendientes=0 or (y.ProdCliID is null or y.ProdFoxID=0))
			and (@Pendientes=0 or isnull(y.ProdCliID,0)=0)
			and (@Relacionados=0 or y.ProductID>0)
			and (@Nuevos=0 or y.ProductID>=80000)
			and (@AlfaBeta=0 or y.AlfaBetaID>0)
			and (@Revision=0 or isnull(y.UnitsCli,1)=0)
			and (@Discontinued=0 or isnull(y.Discontinued,0)=1)
		Union
		--PRODUCTOS EN ERP CODIGO>80000 NO RELACIONADOS CON FACTURADOS EN CLIPPER
		Select ProdCliID=a.ProdCliID,ProdCliDesc=case when a.ProdCliID=0 
				then rtrim(a.Name)+' '+rtrim(a.Detail) else isnull(d.NOM,'') end,
			CodBarras=isnull(q.Bar,''),
			Troquel=case when q.tro is null or q.tro=0 then '' else rtrim(str(q.tro)) end,
			Lista=isnull(q.Lis,''),InfDate=m.UpdDate,FacClip=isnull(m.Factura,''),
			Proveedor=isnull(m.Proveedor,0),
			Cantidad=isnull(m.Cantidad,0),Lote=isnull(m.Lote,''),
			QtyClip=ISNULL(q.Sto-q.rev+q.rec-q.dec+q.dev,0),
			LabCliID=a.LaboratoryID,LabCliName=isnull(b.Name,''),
			DrugCliID=a.DrugID,
			DrugCliName=case when isnull(c.Name,'')='' then w.NOM else isnull(c.Name,'') end,
			ProdFoxID=a.ProdFoxID,ProdFoxDesc=case when e.Name is null
				then rtrim(a.Name)+' '+rtrim(a.Detail) 
				else rtrim(e.Name)+' '+rtrim(e.Detail) end,
			a.ProductID,ProductName=a.Name,a.Detail,a.InPriceList,
			a.UnitsCli,a.UnitsFox,a.Units,a.Discontinued,a.HTypeID,
			QtyDisp=isnull(s.QtyDisp,0),IngDate=t.UpdDate,
			IngID=isnull(t.DocID,0),
			Remito=isnull(t.Remito,''),
			Factura=isnull(t.Factura,'')
			From [pro].[vProductsErpCliFox] a
			Left Outer Join [alf].[Laboratories] b  On a.LaboratoryID=b.LaboratoryID
			Left Outer Join [alf].[Drugs] c On a.DrugID=c.DrugID
			Left Outer Join [256DBF].[dbf].[prdStoBOS] d On a.ProdCliID=d.COD
			Left Outer Join [ERPBosch].[Products].[Products] e On a.ProdFoxID=e.ProductID
			Left Outer Join [256DBF].[dbf].[prdStoBOS] q On a.ProdCliID=q.COD
				and a.ProdCliID>0
			Left Outer Join [256DBF].[dbf].[alfMonBos] w On q.Mon=w.COD
			Left Outer Join [sto].[ProductStock] s On a.ProductID=s.ProductID and s.StockID=1
			Left Outer Join (Select a.ProductID,a.UpdDate,a.DocID,
				Remito=case when b.RemNum=0 then '' else Right('00'+Convert(varchar(2),b.RemPto),2)+Right('00000000'+Convert(varchar(8),b.RemNum),8) end,
				Factura=case when b.InvNum=0 then '' else Right('00'+Convert(varchar(2),b.InvPto),2)+Right('00000000'+Convert(varchar(8),b.InvNum),8) end,
				row_number() over (partition by a.ProductID Order By a.ProductID,a.UpdDate Desc) as rn
				From [sto].[Transactions] a
				Left Outer Join [pur].[Receivings] b On a.DocID=b.DocID
				Where a.Doc='IC') t On a.ProductID=t.ProductID and t.rn=1
			Left Outer Join (Select ProductID=ART,UpdDate=FEC,Proveedor=COD,Cantidad=can,Lote=LOT,
				Factura=Right('00'+Convert(varchar(2),SUC),2)+Right('00000000'+Convert(varchar(8),NRO),8),
				row_number() over (partition by ART Order By ART,FEC Desc) as rn
				From [256DBF].[dbf].[stoMstBOS]
				Where TIP='C' and COM='FC') m On a.ProdCliID=m.ProductID and m.rn=1
			Where (a.ProductID>=80000 or a.ProdCliID>80000)
				and a.ProductID Not In 
				(Select y.ProductID
					From [sal].[InvDesProds] a
					Left Outer Join [sal].[Invoices] b On a.DocID=b.DocID
					Left Outer Join [pro].[vProductsErpCliFox] y On a.ProductID=y.ProdCliID
					Where a.ProductID>70000 and b.CreDate>'20181101' 
						and substring(a.ProdDesc,1,1) not in ('-','*')
						and y.ProductID is not null
					Group By y.ProductID)
				and (@LaboratoryID=0 or a.LaboratoryID=@LaboratoryID)
				and (@DrugID=0 or a.DrugID=@DrugID)
				and @Pendientes=0
				and (@Relacionados=0 or a.ProdCliID>0)
				and	(@Nuevos=0 or a.ProductID>=80000)
				and (@AlfaBeta=0 or a.AlfaBetaID>0)
				and (@Revision=0 or ((a.UnitsCli=0 and a.ProdCliID>0) or (ProdCliID=0 and ProdFoxID>0)))
				and (@Discontinued=0 or a.Discontinued=1)
			Group By a.ProdCliID,a.ProdFoxID,a.ProductID,a.Name,a.Detail,
				a.LaboratoryID,b.Name,a.DrugID,c.Name,d.Nom,e.Name,e.Detail,
				a.InPriceList,a.UnitsCli,a.UnitsFox,a.Units,
				a.Discontinued,a.HTypeID,q.bar,q.tro,
				q.Lis,q.Sto,q.Rev,q.Rec,q.Dec,q.Dev,w.NOM,
				s.QtyDisp,t.UpdDate,t.DocID,t.Remito,t.Factura,
				m.UpdDate,m.Factura,m.Proveedor,m.Cantidad,m.Lote
		UNION
		--PRODUCTOS NO FACTURADOS EN CLIPPER CODIGOS>70000 Y NO RELACIONADOS EN ERP 
		--PERO INCLUIDOS EN LA LISTA DE PRECIOS
		Select ProdCliID=a.cod,ProdCliDesc=a.Nom,
			CodBarras=isnull(a.Bar,''),
			Troquel=case when a.tro is null or a.tro=0 then '' else rtrim(str(a.tro)) end,
			Lista=isnull(a.Lis,''),InfDate='20230101',FacClip='',
			Proveedor=0,
			Cantidad=0,Lote='',
			QtyClip=ISNULL(a.Sto-a.rev+a.rec-a.dec+a.dev,0),
			LabCliID=a.Lab,LabCliName=isnull(x.Nom,''),
			DrugCliID=a.mon,DrugCliName=isnull(w.nom,''),
			ProdFoxID=0,ProdFoxDesc='',
			ProductID=0,ProductName='',Detail='',
			InPriceList=case when isnull(a.Lis,'')<>'S' then 0 else 1 end,
			UnitsCli=isnull(a.uni,1),UnitsFox=0,Units=0,Discontinued=0,
			HTypeID=0,QtyDisp=0,IngDate='20010101',
			IngID=0,Remito=0,Factura=0
			From [256DBF].[dbf].[prdStoBOS] a
			Left Outer Join [256DBF].[dbf].[alfLabBOS] b on a.LAB=b.cod
			Left Outer Join [256DRO].[pro].[ProductsErpHos] c On a.cod=c.ProdCliID
			Left Outer Join [256DBF].[dbf].[alfLabBos] x On a.Lab=x.COD
			Left Outer Join [256DBF].[dbf].[alfMonBos] w On a.Mon=w.COD
			Where a.COD>80000 and a.LIS='S' 
				and c.ProdCliID is null and a.nom is not null
				and a.cod not in (Select ProductID From  [sal].[InvDesProds] Group By ProductID)
				and @Pendientes=1
	End Try
	Begin Catch
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
GO


Create Or Alter Procedure [pro].[uspUpdProductsHos]
(
	@XmlPath varchar(50),@XmlCollection nvarchar(max),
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
			Set @XmlDoc=substring(@XmlCollection,2,len(@XmlCollection)-1)
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Insert Into [pro].[ProductsErpHos]
				(ProductID,ProdCliID,UnitsCli,Description,UpdUser,UpdDate)
				Select x.ProductID,x.ProdCliID,x.UnitsCli,x.ProdCliDesc,
					@UserLog,getdate()
					From OpenXml (@iDoc,@XmlPath,2) 
					With (ProductID int,ProdCliID int,UnitsCli int,ProdCliDesc varchar(80)) x
					Left Outer Join [pro].[ProductsErpHos] z On x.ProductID=z.ProductID
						and x.ProdCliID=z.ProdCliID
					Where x.ProductID>0 and x.ProdCliID>0
						and z.ProductID is null
			Insert Into [pro].[ProductsErpFox]
				(ProductID,ProdFoxID,UnitsFox,Description,UpdUser,UpdDate)
				Select x.ProductID,x.ProdFoxID,x.UnitsFox,x.ProdFoxDesc,
					@UserLog,getdate()
					From OpenXml (@iDoc,@XmlPath,2) 
					With (ProductID int,ProdFoxID int,UnitsFox int,ProdFoxDesc varchar(80)) x
					Left Outer Join [pro].[ProductsErpFox] z On x.ProductID=z.ProductID
						and x.ProdFoxID=z.ProdFoxID
					Where x.ProductID>0 and x.ProdFoxID>0
						and z.ProductID is null

			Update [pro].[Products]
				Set ProdCliID=z.ProdCliID,ProdFoxID=z.ProdFoxID,
					UnitsCli=z.UnitsCli,UnitsFox=z.UnitsFox,
					InPriceList=z.InPriceList,Enabled=1,
					Active=case when Discontinued=1 then 0 else 1 end,
					UpdUser=@UserLog,UpdDate=getdate()
				From [pro].[Products] y,
				(Select ProdCliID=x.ProdCliID,ProdFoxID=x.ProdFoxID,
					UnitsCli=x.UnitsCli,UnitsFox=x.UnitsFox,
					ProductID=x.ProductID,InPriceList=x.InPriceList
					From OpenXml (@iDoc,@XmlPath,2) 
					With (ProdCliID int,ProdFoxID int,
						ProductID int,InPriceList bit,
						UnitsCli int,UnitsFox int) x
					Where x.ProductID>0) z
				Where y.ProductID=z.ProductID 
					and (y.ProdCliID<>z.ProdCliID 
						or y.ProdFoxID<>z.ProdFoxID or y.InPriceList<>z.InPriceList
						or y.UnitsCli<>z.UnitsCli or y.UnitsFox<>z.UnitsFox
						or y.Enabled=0 
						or (y.Active=0 and y.Discontinued=0))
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

Select a.ProductID,b.Name,b.Detail,b.Units,
	a.ProdCliID,a.UnitsCli,a.Description
	From [pro].[ProductsErpHos] a
	Left Outer Join [pro].[Products] b On a.ProductID=b.ProductID
	Where a.ProductID In (Select ProductID From [pro].[ProductsErpHos] Group By ProductID Having Count(ProductID)>1)
GO

Create Or Alter Procedure [pro].[uspGetProductsClr]
(
	@LaboratoryID int,@DrugID int,
	@Pendientes bit,@Relacionados bit,
	@Nuevos bit,@AlfaBeta bit,
	@Revision bit,@Discontinued bit,
	@UserLog varchar(20)
)
As
--EXEC [pro].[uspGetProductsCli] 0,0,1,0,0,0,0,0,'MC'
--EXEC [pro].[uspGetProductsCli] 0,0,0,1,0,0,0,0,'MC'
Begin
	Begin Try
		--PRODUCTOS FACTURADOS EN CLIPPER CODIGOS>70000 Y NO RELACIONADOS EN ERP
		Select ProdCliID=x.ProductID,ProdCliDesc=q.Nom,
			CodBarras=isnull(q.Bar,''),
			Troquel=case when q.tro is null or q.tro=0 then '' else rtrim(str(q.tro)) end,
			Lista=isnull(q.Lis,''),InfDate=m.UpdDate,FacClip=isnull(m.Factura,''),
			Proveedor=isnull(m.Proveedor,0),
			Cantidad=isnull(m.Cantidad,0),Lote=isnull(m.Lote,''),
			QtyClip=ISNULL(q.Sto-q.rev+q.rec-q.dec+q.dev,0),
			LabCliID=x.LaboratoryID,LabCliName=x.LaboratoryName,
			DrugCliID=x.DrugID,
			DrugCliName=case when x.DrugName='' then w.NOM else x.DrugName end,
			ProdFoxID=isnull(f.ProductID,0),
			ProdFoxDesc=rtrim(rtrim(isnull(f.name,''))+' '+rtrim(isnull(f.detail,''))),
			ProductID=isnull(y.ProductID,0),
			ProductName=isnull(y.name,''),Detail=isnull(y.detail,''),
			InPriceList=case when z.EntityID is null then 0 else 1 end,
			UnitsCli=isnull(y.UnitsCli,1),UnitsFox=isnull(y.UnitsFox,0),
			Units=isnull(y.Units,0),Discontinued=isnull(y.Discontinued,0),
			HTypeID=isnull(y.HTypeID,0),
			QtyDisp=isnull(s.QtyDisp,0),IngDate=t.UpdDate,
			IngID=isnull(t.DocID,0),
			Remito=isnull(t.Remito,''),
			Factura=isnull(t.Factura,'')
			From (
		Select a.ProductID,a.ProdDesc,a.LaboratoryID,a.LaboratoryName,a.DrugID,a.DrugName,
			row_number() over (partition by a.ProductID
				order by a.ProductID,b.CreDate Desc) as r
		From [sal].[InvDesProds] a
		Left Outer Join [sal].[Invoices] b On a.DocID=b.DocID
		Where a.ProductID>70000 and b.CreDate>'20181101' 
			and a.ProductID not in (82714,80040,95013)
			and substring(a.ProdDesc,1,1) not in ('-','*')) x
		Left Outer Join [pro].[vProductsErpCliFox] y On x.ProductID=y.ProdCliID
		Left Outer Join [pro].[ProductGroupsDetail] z On z.GroupID=13
			and z.GroupName='PRODUCTOS' and x.ProductID=z.EntityID
		Left Outer Join [ERPBosch].[Products].[Products] f On y.ProdFoxID=f.ProductID
		Left Outer Join [256DBF].[dbf].[prdStoBOS] q On x.ProductID=q.COD
		Left Outer Join [256DBF].[dbf].[alfMonBos] w On q.Mon=w.COD
		Left Outer Join [sto].[ProductStock] s On y.ProductID=s.ProductID and s.StockID=1
		Left Outer Join (Select a.ProductID,a.UpdDate,a.DocID,
			Remito=case when b.RemNum=0 then '' else Right('00'+Convert(varchar(2),b.RemPto),2)+Right('00000000'+Convert(varchar(8),b.RemNum),8) end,
			Factura=case when b.InvNum=0 then '' else Right('00'+Convert(varchar(2),b.InvPto),2)+Right('00000000'+Convert(varchar(8),b.InvNum),8) end,
			row_number() over (partition by a.ProductID Order By a.ProductID,a.UpdDate Desc) as rn
			From [sto].[Transactions] a
			Left Outer Join [pur].[Receivings] b On a.DocID=b.DocID
			Where a.Doc='IC') t On y.ProductID=t.ProductID and t.rn=1
		Left Outer Join (Select ProductID=ART,UpdDate=FEC,Proveedor=COD,Cantidad=can,Lote=LOT,
			Factura=Right('00'+Convert(varchar(2),SUC),2)+Right('00000000'+Convert(varchar(8),NRO),8),
			row_number() over (partition by ART Order By ART,FEC Desc) as rn
			From [256DBF].[dbf].[stoMstBOS]
			Where TIP='C' and COM='FC') m On x.ProductID=m.ProductID and m.rn=1
		Where x.r=1 
			and (@LaboratoryID=0 or x.LaboratoryID=@LaboratoryID)
			and (@DrugID=0 or x.DrugID=@DrugID)
			--and (@Pendientes=0 or (y.ProdCliID is null or y.ProdFoxID=0))
			and (@Pendientes=0 or isnull(y.ProdCliID,0)=0)
			and (@Relacionados=0 or y.ProductID>0)
			and (@Nuevos=0 or y.ProductID>=80000)
			and (@AlfaBeta=0 or y.AlfaBetaID>0)
			and (@Revision=0 or isnull(y.UnitsCli,1)=0)
			and (@Discontinued=0 or isnull(y.Discontinued,0)=1)
		--Union
		----PRODUCTOS EN ERP CODIGO>80000 NO RELACIONADOS CON FACTURADOS EN CLIPPER
		--Select ProdCliID=a.ProdCliID,ProdCliDesc=case when a.ProdCliID=0 
		--		then rtrim(a.Name)+' '+rtrim(a.Detail) else isnull(d.NOM,'') end,
		--	CodBarras=isnull(q.Bar,''),
		--	Troquel=case when q.tro is null or q.tro=0 then '' else rtrim(str(q.tro)) end,
		--	Lista=isnull(q.Lis,''),InfDate=m.UpdDate,FacClip=isnull(m.Factura,''),
		--	Proveedor=isnull(m.Proveedor,0),
		--	Cantidad=isnull(m.Cantidad,0),Lote=isnull(m.Lote,''),
		--	QtyClip=ISNULL(q.Sto-q.rev+q.rec-q.dec+q.dev,0),
		--	LabCliID=a.LaboratoryID,LabCliName=isnull(b.Name,''),
		--	DrugCliID=a.DrugID,
		--	DrugCliName=case when isnull(c.Name,'')='' then w.NOM else isnull(c.Name,'') end,
		--	ProdFoxID=a.ProdFoxID,ProdFoxDesc=case when e.Name is null
		--		then rtrim(a.Name)+' '+rtrim(a.Detail) 
		--		else rtrim(e.Name)+' '+rtrim(e.Detail) end,
		--	a.ProductID,ProductName=a.Name,a.Detail,a.InPriceList,
		--	a.UnitsCli,a.UnitsFox,a.Units,a.Discontinued,a.HTypeID,
		--	QtyDisp=isnull(s.QtyDisp,0),IngDate=t.UpdDate,
		--	IngID=isnull(t.DocID,0),
		--	Remito=isnull(t.Remito,''),
		--	Factura=isnull(t.Factura,'')
		--	From [pro].[vProductsErpCliFox] a
		--	Left Outer Join [alf].[Laboratories] b  On a.LaboratoryID=b.LaboratoryID
		--	Left Outer Join [alf].[Drugs] c On a.DrugID=c.DrugID
		--	Left Outer Join [256DBF].[dbf].[prdStoBOS] d On a.ProdCliID=d.COD
		--	Left Outer Join [ERPBosch].[Products].[Products] e On a.ProdFoxID=e.ProductID
		--	Left Outer Join [256DBF].[dbf].[prdStoBOS] q On a.ProdCliID=q.COD
		--		and a.ProdCliID>0
		--	Left Outer Join [256DBF].[dbf].[alfMonBos] w On q.Mon=w.COD
		--	Left Outer Join [sto].[ProductStock] s On a.ProductID=s.ProductID and s.StockID=1
		--	Left Outer Join (Select a.ProductID,a.UpdDate,a.DocID,
		--		Remito=case when b.RemNum=0 then '' else Right('00'+Convert(varchar(2),b.RemPto),2)+Right('00000000'+Convert(varchar(8),b.RemNum),8) end,
		--		Factura=case when b.InvNum=0 then '' else Right('00'+Convert(varchar(2),b.InvPto),2)+Right('00000000'+Convert(varchar(8),b.InvNum),8) end,
		--		row_number() over (partition by a.ProductID Order By a.ProductID,a.UpdDate Desc) as rn
		--		From [sto].[Transactions] a
		--		Left Outer Join [pur].[Receivings] b On a.DocID=b.DocID
		--		Where a.Doc='IC') t On a.ProductID=t.ProductID and t.rn=1
		--	Left Outer Join (Select ProductID=ART,UpdDate=FEC,Proveedor=COD,Cantidad=can,Lote=LOT,
		--		Factura=Right('00'+Convert(varchar(2),SUC),2)+Right('00000000'+Convert(varchar(8),NRO),8),
		--		row_number() over (partition by ART Order By ART,FEC Desc) as rn
		--		From [256DBF].[dbf].[stoMstBOS]
		--		Where TIP='C' and COM='FC') m On a.ProdCliID=m.ProductID and m.rn=1
		--	Where (a.ProductID>=80000 or a.ProdCliID>80000)
		--		and a.ProductID Not In 
		--		(Select y.ProductID
		--			From [sal].[InvDesProds] a
		--			Left Outer Join [sal].[Invoices] b On a.DocID=b.DocID
		--			Left Outer Join [pro].[vProductsErpCliFox] y On a.ProductID=y.ProdCliID
		--			Where a.ProductID>70000 and b.CreDate>'20181101' 
		--				and substring(a.ProdDesc,1,1) not in ('-','*')
		--				and y.ProductID is not null
		--			Group By y.ProductID)
		--		and (@LaboratoryID=0 or a.LaboratoryID=@LaboratoryID)
		--		and (@DrugID=0 or a.DrugID=@DrugID)
		--		and @Pendientes=0
		--		and (@Relacionados=0 or a.ProdCliID>0)
		--		and	(@Nuevos=0 or a.ProductID>=80000)
		--		and (@AlfaBeta=0 or a.AlfaBetaID>0)
		--		and (@Revision=0 or ((a.UnitsCli=0 and a.ProdCliID>0) or (ProdCliID=0 and ProdFoxID>0)))
		--		and (@Discontinued=0 or a.Discontinued=1)
		--	Group By a.ProdCliID,a.ProdFoxID,a.ProductID,a.Name,a.Detail,
		--		a.LaboratoryID,b.Name,a.DrugID,c.Name,d.Nom,e.Name,e.Detail,
		--		a.InPriceList,a.UnitsCli,a.UnitsFox,a.Units,
		--		a.Discontinued,a.HTypeID,q.bar,q.tro,
		--		q.Lis,q.Sto,q.Rev,q.Rec,q.Dec,q.Dev,w.NOM,
		--		s.QtyDisp,t.UpdDate,t.DocID,t.Remito,t.Factura,
		--		m.UpdDate,m.Factura,m.Proveedor,m.Cantidad,m.Lote
	End Try
	Begin Catch
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
GO
