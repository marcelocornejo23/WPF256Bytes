Create Or Alter Procedure [pro].[uspGetProductsCli]
(
	@LaboratoryID int,@DrugID int,
	@Pendientes bit,@Relacionados bit,
	@Nuevos bit,@AlfaBeta bit,
	@Revision bit,@Discontinued bit,
	@UserLog varchar(20)
)
As
--EXEC [pro].[uspGetProductsCli] 0,0,1,0,0,0,0,0,'MC'
Begin
	Begin Try
		--PRODUCTOS FACTURADOS EN CLIPPER CODIGOS>70000 Y NO RELACIONADOS EN ERP
		Select ProdCliID=x.ProductID,ProdCliDesc=x.ProdDesc,
			CodBarras=isnull(q.Bar,''),
			Troquel=case when q.tro is null or q.tro=0 then '' else rtrim(str(q.tro)) end,
			Lista=isnull(q.Lis,''),Stock=ISNULL(q.Sto-q.rev+q.rec-q.dec+q.dev,0),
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
			HTypeID=isnull(y.HTypeID,0) From (
		Select a.ProductID,a.ProdDesc,a.LaboratoryID,a.LaboratoryName,a.DrugID,a.DrugName,
			row_number() over (partition by a.ProductID
				order by a.ProductID,b.CreDate Desc) as r
		From [sal].[InvDesProds] a
		Left Outer Join [sal].[Invoices] b On a.DocID=b.DocID
		Where a.ProductID>70000 and b.CreDate>'20181101' 
			and substring(a.ProdDesc,1,1) not in ('-','*')) x
		Left Outer Join [pro].[Products] y On x.ProductID=y.ProdCliID
		Left Outer Join [pro].[ProductGroupsDetail] z On z.GroupID=13
			and z.GroupName='PRODUCTOS' and x.ProductID=z.EntityID
		Left Outer Join [ERPBosch].[Products].[Products] f On y.ProdFoxID=f.ProductID
		Left Outer Join [256DBF].[dbf].[prdStoBOS] q On x.ProductID=q.COD
		Left Outer Join [256DBF].[dbf].[alfMonBos] w On q.Mon=w.COD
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
			Lista=isnull(q.Lis,''),Stock=ISNULL(q.Sto-q.rev+q.rec-q.dec+q.dev,0),
			LabCliID=a.LaboratoryID,LabCliName=isnull(b.Name,''),
			DrugCliID=a.DrugID,
			DrugCliName=case when isnull(c.Name,'')='' then w.NOM else isnull(c.Name,'') end,
			ProdFoxID=a.ProdFoxID,ProdFoxDesc=case when e.Name is null
				then rtrim(a.Name)+' '+rtrim(a.Detail) 
				else rtrim(e.Name)+' '+rtrim(e.Detail) end,
			a.ProductID,ProductName=a.Name,a.Detail,a.InPriceList,
			a.UnitsCli,a.UnitsFox,a.Units,a.Discontinued,a.HTypeID
			From [pro].[Products] a
			Left Outer Join [alf].[Laboratories] b  On a.LaboratoryID=b.LaboratoryID
			Left Outer Join [alf].[Drugs] c On a.DrugID=c.DrugID
			Left Outer Join [256DBF].[dbf].[prdStoBOS] d On a.ProdCliID=d.COD
			Left Outer Join [ERPBosch].[Products].[Products] e On a.ProdFoxID=e.ProductID
			Left Outer Join [256DBF].[dbf].[prdStoBOS] q On a.ProdCliID=q.COD
				and a.ProdCliID>0
			Left Outer Join [256DBF].[dbf].[alfMonBos] w On q.Mon=w.COD
			Where (a.ProductID>=80000 or a.ProdCliID>80000)
				and a.ProductID Not In 
				(Select y.ProductID
					From [sal].[InvDesProds] a
					Left Outer Join [sal].[Invoices] b On a.DocID=b.DocID
					Left Outer Join [pro].[Products] y On a.ProductID=y.ProdCliID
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
				q.Lis,q.Sto,q.Rev,q.Rec,q.Dec,q.Dev,w.NOM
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

Create Or Alter Procedure [pro].[uspGetProductsHos]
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
				a.BarCode,a.Troquel,a.Gtin,
				a.CTempID,CTempName=isnull(d.name,''),a.CTempNote,
				a.SNTInf,a.Serialized,a.Labelled,a.Units,a.HTypeID,
				a.Discontinued,a.AlfDate,a.CreDate,a.CreUser
				From [pro].[Products] a
				Left Outer Join [alf].[Laboratories] b On a.LaboratoryID=b.LaboratoryID
				Left Outer Join [alf].[Drugs] c On a.DrugID=c.DrugID
				Left Outer Join [pro].[ConservationTemps] d On a.CTempID=d.CTempID
				Where (@SearchText='' 
					OR Substring(a.Name,1,len(@SearchText))=@SearchText)
					and (@LaboratoryID=0 or a.LaboratoryID=@LaboratoryID)
					and (@DrugID=0 or a.DrugID=@DrugID)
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
						Where Convert(int,@SearchText)=a.ProductID
							and (@LaboratoryID=0 or a.LaboratoryID=@LaboratoryID)
							and (@DrugID=0 or a.DrugID=@DrugID)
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
						Where ((Len(@SearchText)<9 and Substring(a.Troquel,1,len(@SearchText))=@SearchText)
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

