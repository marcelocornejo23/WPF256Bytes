IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[log].[uspUpdFromErpCarriers]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [log].[uspUpdFromErpCarriers]
GO

Create Procedure [log].[uspUpdFromErpCarriers]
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
			Set Identity_Insert [256DRO].[log].[Carriers] On
			Insert Into [256DRO].[log].[Carriers]
				(CarrierID,Name,ShortName,Active,OwnCarrier,DirDispatch,SupplierID,AddressStreet,AddressNumber,AddressFloor,
					CityID,PostalCode,Email,Phone,Fax,Contact,Schedule,Note,PickupTime,PickupRequest,
					ShipFileEmail,ShipFileEsp,ShipFileTxt,DCarrierZoneID,
					ShipFileXls,ShipFilePdf,UpdUser,UpdDate,CreUser,CreDate)
				Select CarrierID=case when a.CarrierID=2 then 999 when a.CarrierID=3 then 998 else a.CarrierID end,
					Name=case when a.CarrierID=2 then '[RETIRO EN DROGUERIA]' when a.CarrierID=3 then '[TRANSPORTE SIN ASIGNAR]' else a.name end,
					ShortName=case when Acronym in ('INDIRECTO','DIRECTO') then '' else acronym end,
					Active=case when a.CarrierID in (2,3) then 0 else a.Active end,OwnCarrier=case when a.CarrierID=1 then 1 else 0 end,
					DirDispatch=case when Acronym='INDIRECTO' then 0 else 1 end,SupplierID=0,AddressStreet=Address,
					AddresNumber='',AddressFloor='',
					CityID=case when a.cityid=0 and (substring(a.phone,1,4)='0341' or a.CarrierID=1) then 11468 else a.cityid end,
					a.PostalCode,a.Email,a.Phone,Fax='',
					Contact=case when a.fax='Transporte alternativo' then '' else REPLACE(a.fax,'Contacto: ','') end,
					Schedule='',Note=case when a.Fax='Transporte alternativo' then a.Fax else '' end+
						case when a.Email='Transporte alternativo' then a.Email else '' end+
						REPLACE(delhour,'de Despacho','Despacho'),
					PickupTime=HourMax,
					PickupRequest=case when PATINDEX('%contactar%',DelHour)>0 then 1 else 0 end,
					FileEmail,FileEsp,FileTxt,FileXls,FilePdf,DCarrierZoneID=0,
					a.UpdUser,a.UpdDate,a.UpdUser,a.UpdDate
					From [ERPBosch].[Logistics].[Carriers] a
					Left Outer Join [256DRO].[log].[Carriers] b On case when a.CarrierID=2 then 999 when a.CarrierID=3 then 998 else a.CarrierID end=b.CarrierID
					Where a.CarrierID Not In (5,58,65) and 
						(a.Active=1 or a.CarrierID In (Select SCarrierID From [ERPBosch].[Sales].[JobOrders] Group By SCarrierID))	
						and b.CarrierID is null
			Set Identity_Insert [256DRO].[log].[Carriers] Off	
			Update [256DRO].[log].[Carriers]
				Set Name=z.Name,Active=z.Active,DirDispatch=z.DirDispatch,CityID=z.CityID,
					AddressStreet=z.AddressStreet,PostalCode=z.PostalCode,Email=z.Email,Phone=z.Phone,PickupTime=z.PickupTime,
					ShipFileEmail=z.FileEmail,ShipFileEsp=z.FileEsp,ShipFileTxt=z.FileTxt,ShipFileXls=z.FileXls,
					ShipFilePdf=z.FilePdf,UpdUser=z.UpdUser,UpdDate=z.UpdDate,
					DCarrierZoneID=case when z.DirDispatch=1 then 0 else (Select CarrierZoneID From [256DRO].[log].[CarrierZones] Where CarrierID=1) end,
					ShortName=
						case when z.ShortName<>'' then z.ShortName 
							when substring(z.Name,1,11)='TRANSPORTE' then replace(z.Name,'TRANSPORTE ','') 
							when substring(z.Name,1,09)='COLECTIVO' then replace(z.Name,'COLECTIVO ','')
							when substring(z.Name,1,12)='COMISIONISTA' then replace(z.Name,'COMISIONISTA ','')
							when substring(z.Name,1,12)='COMISONISTA' then replace(z.Name,'COMISONISTA ','')
							when substring(z.Name,1,10)='COMISIONES' then replace(z.Name,'COMISIONES ','') 
							when substring(z.Name,len(rtrim(z.name))-9,10)='COMISIONES' then replace(z.Name,'COMISIONES','') 
							when substring(z.Name,1,07)='EXPRESO' then replace(z.Name,'EXPRESO ','') 
							when substring(z.Name,len(rtrim(z.name))-6,7)='EXPRESO' then replace(z.Name,'EXPRESO','') 
							else substring(z.Name,1,20) end
				From [256DRO].[log].[Carriers] y,
				(Select CarrierID=case when a.CarrierID=2 then 999 when a.CarrierID=3 then 998 else a.CarrierID end,
					Name=case when a.CarrierID=2 then '[RETIRO EN DROGUERIA]' when a.CarrierID=3 then '[TRANSPORTE SIN ASIGNAR]' else a.name end,
					ShortName=case when Acronym in ('INDIRECTO','DIRECTO') then '' else acronym end,
					Active=case when a.CarrierID in (2,3) then 0 else a.Active end,OwnCarrier=case when a.CarrierID=1 then 1 else 0 end,
					DirDispatch=case when Acronym='INDIRECTO' then 0 else 1 end,SupplierID=0,AddressStreet=Address,
					CityID=case when a.cityid=0 and (substring(a.phone,1,4)='0341' or a.CarrierID=1) then 11468 else a.cityid end,
					a.PostalCode,a.Email,a.Phone,
					Contact=case when a.fax='Transporte alternativo' then '' else REPLACE(a.fax,'Contacto: ','') end,
					Schedule='',Note=case when a.Fax='Transporte alternativo' then a.Fax else '' end+
						case when a.Email='Transporte alternativo' then a.Email else '' end+
						REPLACE(delhour,'de Despacho','Despacho'),
					PickupTime=HourMax,
					PickupRequest=case when PATINDEX('%contactar%',DelHour)>0 then 1 else 0 end,
					FileEmail,FileEsp,FileTxt,FileXls,FilePdf,a.UpdUser,a.UpdDate
					From [ERPBosch].[Logistics].[Carriers] a
					Left Outer Join [256DRO].[log].[Carriers] b On a.CarrierID=b.CarrierID
					Where a.CarrierID Not In (5,58,65) and 
						(a.Active=1 or a.CarrierID In (Select SCarrierID From [ERPBosch].[Sales].[JobOrders] Group By SCarrierID))) z
				Where y.CarrierID=z.CarrierID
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
