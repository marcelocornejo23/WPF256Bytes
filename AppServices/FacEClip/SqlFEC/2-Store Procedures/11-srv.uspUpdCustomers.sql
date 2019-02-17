IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[srv].[uspUpdCustomers]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [srv].[uspUpdCustomers]
GO


Create Procedure [srv].[uspUpdCustomers]
(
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
			Set Identity_Insert [256DRO].[sal].[Customers] On
			Insert Into [256DRO].[sal].[Customers]
				(CustomerID,Name,Active,AdmDoc,CustTypeID,PayTypeID,DaysExp,DaysFin,
					TaxName,Cuit,IvaID,GciaTypeID,GciaInsc,
					IngBTypeID,IngBInsc,AccDeuID,AccAcrID,AddressStreet,
					AddressNumber,AddressFloor,AddressNote,CityID,
					PostalCode,Email,Phone,Fax,Contact,Schedule,Note,
					Discount1,Discount2,DiscFinc,
					VacationsDateIni,VacationsDateEnd,
					LimCredCtr,LimCredInv,LimCredVal,LimCredDay,
					ATypeID,Gln,GlnActive,CreUser,CreDate,Enabled)
				Select a.CustomerID,a.Name,a.Active,a.AdmDoc,a.CustTypeID,a.PayTypeID,a.DaysExp,
					DaysFin=0,a.TaxName,Cuit=case when SUBSTRING(a.cuit,1,7)='NOPOSEE' then '' else a.Cuit end,
					a.IvaID,GciaTypeID=0,GciaInsc='',
					IngBTypeID=a.PIBType,IngBInsc=a.IngBrutos,
					AccDeuID='',AccAcrID='',AddressStreet=a.Address,
					AddressNumber='',AddressFloor='',AddressNote='',a.CityID,
					a.PostalCode,a.Email,a.Phone,a.Fax,Contact='',Schedule='',a.Note,
					Discount1=a.disc1,Discount2=a.disc2,DiscFinc=0,
					VacationsDateIni=null,VacationsDateEnd=null,
					LimCredCtr=a.CtrLimCred,LimCredInv=a.LimCreSal,
					LimCredVal=a.limcreval,LimCredDay=a.limcreday,
					ATypeID=a.AgentID,Gln=case when substring(a.gln,1,4)='1111' then '' else a.gln end,
					GlnActive=case when a.Active=0 or a.gln='' or substring(a.gln,1,4)='1111' then 0 else 1 end,
					a.UpdUser,a.UpdDate,Enabled=1
					From [WS02].[ERPBosch].[Sales].[Customers] a
					Left Outer Join [256DRO].[sal].[Customers] b On a.CustomerID=b.CustomerID
					Where b.CustomerID Is Null and rtrim(a.Name)<>'CLIENTE A COMPLETAR'
			Set Identity_Insert [256DRO].[sal].[Customers] Off
			Update [256DRO].[sal].[Customers]
				Set Name=z.Name,TaxName=z.TaxName,Active=z.Active,
					CustTypeID=z.CustTypeID,PayTypeID=z.PayTypeID,DaysExp=z.DaysExp,
					Cuit=z.Cuit,IvaID=z.IvaID,IngBTypeID=z.IngBTypeID,IngBInsc=z.IngBInsc,
					GlnActive=z.GlnActie,Gln=z.Gln,ATypeID=z.ATypeID,
					AddressStreet=z.AddressStreet,CityID=z.CityID,PostalCode=z.PostalCode,
					Phone=z.Phone,Fax=z.Fax,Email=z.Email,
					UpdUser=z.UpdUser,UpdDate=z.UpdDate
				From [256DRO].[sal].[Customers] y,
				(Select a.CustomerID,a.Name,a.Active,a.AdmDoc,a.CustTypeID,a.PayTypeID,a.DaysExp,
					DaysFin=0,a.TaxName,Cuit=case when SUBSTRING(a.cuit,1,7)='NOPOSEE' then '' else a.Cuit end,
					a.IvaID,GciaTypeID=0,GciaInsc='',IngBTypeID=a.PIBType,IngBInsc=a.IngBrutos,
					AccDeuID='',AccAcrID='',AddressStreet=a.Address,
					AddressNumber='',AddressFloor='',AddressNote='',a.CityID,
					a.PostalCode,a.Email,a.Phone,a.Fax,Contact='',Schedule='',a.Note,
					Discount1=a.disc1,Discount2=a.disc2,DiscFinc=0,
					VacationsDateIni=null,VacationsDateEnd=null,
					LimCredCtr=a.CtrLimCred,LimCredInv=a.LimCreSal,
					LimCredVal=a.limcreval,LimCredDay=a.limcreday,
					ATypeID=a.AgentID,Gln=case when substring(a.gln,1,4)='1111' then '' else a.gln end,
					GlnActie=case when a.Active=0 or a.gln='' or substring(a.gln,1,4)='1111' then 0 else 1 end,
					a.UpdUser,a.UpdDate
					From [WS02].[ERPBosch].[Sales].[Customers] a) z
				Where y.CustomerID=z.CustomerID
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
