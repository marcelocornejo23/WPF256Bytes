Create Or Alter Procedure [pro].[uspGetProductsHos]
(
	@LaboratoryID int,@DrugID int,
	@SearchText varchar(100),@UserLog varchar(20)
)
As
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
						a.Discontinued,a.AlfDate,a.CreDate,a.CreUser
						From [pro].[Products] a
						Left Outer Join [alf].[Laboratories] b On a.LaboratoryID=b.LaboratoryID
						Left Outer Join [alf].[Drugs] c On a.DrugID=c.DrugID
						Left Outer Join [pro].[ConservationTemps] d On a.CTempID=d.CTempID
						Where (Convert(int,@SearchText)=a.ProductID
								or (a.LaboratoryID=@LaboratoryID and a.DrugID=@DrugID)
								or a.DrugID=@DrugID)
							and (@LaboratoryID=0 or a.LaboratoryID=@LaboratoryID)
							and (case when a.ProductID<90000 then 1 else case when a.ProdFoxID>0 then 0 else 1 end end=1)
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
						and (case when a.ProductID<90000 then 1 else case when a.ProdFoxID>0 then 0 else 1 end end=1)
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

Create Or Alter Procedure [pro].[uspGetProductsHos]
(
	@LaboratoryID int,@DrugID int,
	@SearchText varchar(100),@UserLog varchar(20)
)
As
--EXEC [pro].[uspGetProductsHos] 328,1088,'OLA','MC'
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
							or (@DrugID=0 or a.DrugID=@DrugID))
					and (@LaboratoryID=0 or a.LaboratoryID=@LaboratoryID)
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
								or (@DrugID=0 or a.DrugID=@DrugID))
							and (@LaboratoryID=0 or a.LaboratoryID=@LaboratoryID)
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
							or (@DrugID=0 or a.DrugID=@DrugID))
						and (@LaboratoryID=0 or a.LaboratoryID=@LaboratoryID)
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

