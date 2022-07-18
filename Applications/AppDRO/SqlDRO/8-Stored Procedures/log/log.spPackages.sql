Create Or Alter Procedure [log].[uspUpdPackages]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
	@XmlPathDetail varchar(100),
	@UserLog varchar(20),@PackID int Output
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)
	Begin Try
		Set @PackID=0
		Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)					
		Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
		Insert Into [log].[Packages]
			(CarrierID,ServiceTypeID,ShipTypeID,Boxes,EntityID,EntityName,
				AgentID,AgentName,Address,CityID,PostalCode,AddressNote,
				Priority,DeliveryPayment,ColdType,Note,UpdUser)
			Select CarrierID,ServiceTypeID,ShipTypeID,Boxes,EntityID,EntityName,
				AgentID,AgentName,Address,CityID,PostalCode,isnull(AddressNote,''),
				Priority,DeliveryPayment,ColdType,isnull(Note,''),@UserLog
				From OpenXml (@iDoc,@XmlPath,2) 
				With (CarrierID int,ServiceTypeID int,
					ShipTypeID int,Boxes int,EntityID int,EntityName varchar(60),
					AgentID int,AgentName varchar(60),Address varchar(100),
					CityID int,PostalCode varchar(8),AddressNote varchar(200),
					Priority int,DeliveryPayment bit,
					ColdType int,Note varchar(250))
		Set @PackID=(Select Scope_Identity())
		Insert Into [256DRO].[log].[PackagesDetail]
			(PackID,SendID)
			Select @PackID,SendID
				From OpenXml (@iDoc,@XmlPathDetail,2) 
				With (SendID int)
		Exec sp_xml_removedocument @iDoc
	End Try
	Begin Catch
		Set @Flag=-1
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO

Create Or Alter Procedure [log].[uspGetPackServiceCode]
(
	@CarrierID int,@ShipTypeID int,
	@ColdType int,@Urgent bit,
	@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select a.ServiceTypeID,ServiceTypeName=a.Name,
			ServiceCode=case when b.ServiceCode is not null then 
				b.ServiceCode else a.ServiceCode end
			From [log].[ServiceTypes] a
			Left Outer Join [log].[ServiceTypesCarr] b On b.CarrierID=@CarrierID
				and a.ServiceTypeID=b.ServiceTypeID
			Where a.ShipTypeID=@ShipTypeID and a.ColdType=@ColdType
				and a.Urgent=@Urgent
	End Try
	Begin Catch
		Set @Flag=-1
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO

Create Or Alter Procedure [log].[uspGetPackCarrierZone]
(
	@AgentID int,@CityID int,
	@CarrierID int,@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select CarrierZoneID=isnull(c.CarrierZoneID,d.CarrierZoneID),
			CarrierZoneName=isnull(c.Name,isnull(d.name,''))
			From [log].[Carriers] a
			Left Outer Join [log].[CarrierCoverage] b On a.CarrierID=b.CarrierID
				and ((b.EntityType='A' and b.EntityID=@AgentID) or
					(b.EntityType='C' and b.EntityID=@CityID) or 
					(b.EntityType='P' and b.EntityID=(Select ProvinceID From [gen].[Cities] Where CityID=@CityID)))
			Left Outer Join [log].[CarrierZones] c On c.CarrierID=a.CarrierID 
				and b.CarrierZoneID=c.CarrierZoneID
			Left Outer Join [log].[CarrierZones] d On d.CarrierID=a.CarrierID 
				and d.Name='GENERAL'
			Where a.CarrierID=@CarrierID
	End Try
	Begin Catch
		Set @Flag=-1
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO


Create Or Alter Procedure [log].[uspGetDocsPackagesDetail]
(
	@PackID int,@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select *
			From [log].[vPackagesDetail]
			Where PackID=@PackID
		Set @Flag=@@Rowcount
	End Try
	Begin Catch
		Set @Flag=-1
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

Create or Alter  Procedure [log].[uspUpdDocsPackagesDetail]
(
	@XmlPath varchar(100),@XmlCollection nvarchar(max),
	@PackID int,@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @Flag=1
		Begin Transaction
			Declare @ShipTypeID int,@EntityID int,@AgentID int,
				@CarrierID int,@UpdDate datetime
			Select @ShipTypeID=ShipTypeID,@UpdDate=UpdDate,
				@EntityID=EntityID,@AgentID=AgentID,@CarrierID=CarrierID
				From [log].[Packages] Where PackID=@PackID
			Set @XmlDoc=substring(@XmlCollection,2,len(@XmlCollection)-1)
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc

			Delete y From [log].[PackagesDetail] y
				Left Outer Join OpenXml (@iDoc,@XmlPath,2)
					With (PackID int,SendID int) z
					On y.PackID=z.PackID and y.SendID=z.SendID
					Where y.PackID=@PackID and z.SendID is null

			Update [log].[PackagesDetail]
				Set PackID=@PackID
				From [log].[PackagesDetail] y,
				(Select PackID=x.PackID
					From OpenXml (@iDoc,@XmlPath,2)
					With (PackID int) x
					Where x.PackID>0 and x.PackID<>@PackID) z
				Where y.PackID=z.PackID

			Update [log].[Packages]
				Set StdID='A',UpdUser=@UserLog,UpdDate=getdate()
				From [log].[Packages] y,
				(Select PackID=x.PackID
					From OpenXml (@iDoc,@XmlPath,2)
					With (PackID int) x
					Where x.PackID>0 and x.PackID<>@PackID) z
				Where y.PackID=z.PackID

			If @ShipTypeID=1
				Begin
					Declare @WorkID int=0,@PrepType int=1,@DocTypeID int=99,@Cai char(14)=''
					Declare @InvTypeID int=1,@FacTypeID int=1,@FacItemID int=1,
						@PayTypeID int=0,@PayMethID int=0
					Select @InvTypeID=InvTypeID,@FacTypeID=FacTypeID,@FacItemID=FacItemID,
						@PayTypeID=PayTypeID,@PayMethID=PayMethID
						From [sal].[vCustomersBase]
						Where CustomerID=@EntityID

					Select Top 1 @WorkID=y.WorkID
						From OpenXml (@iDoc,@XmlPath,2)
							With (DocPto int,DocNum int) x
						Left Outer Join [sal].[DispatchNotes] y On x.DocPto=y.DocPto
							and x.DocNum=y.DocNum
						Where y.WorkID is not null
					If @WorkID=0
						Begin
							Insert Into [sal].[WorkOrders]
								(CustomerID,AgentID,CarrierID,InvTypeID,FacTypeID,FacItemID,
									ColdType,PrepType,Priority,DeliveryPayment,CreUser,PackID,
									UpdUser,UpdDate,PreUser,PreDate,PrnUser,PrnDate) 
								Select EntityID,AgentID,CarrierID,@InvTypeID,@FacTypeID,@FacItemID,
									ColdType,@PrepType,Priority,DeliveryPayment,UpdUser,@PackID,
									UpdUser,UpdDate,UpdUser,UpdDate,UpdUser,UpdDate
									From [log].[Packages] Where PackID=@PackID
							Set @WorkID=(Select Scope_Identity())
							Insert Into [log].[PackagesDetail]
								(PackID,SendID) Values (@PackID,@WorkID)
						End
					Else
						Begin
							Update [sal].[WorkOrders]
								Set AgentID=@AgentID,CarrierID=@CarrierID
								From [sal].[WorkOrders] 
								Where WorkID In (Select SendID From [log].[PackagesDetail]
									Where PackID=@PackID) and
									(AgentID<>@AgentID or CarrierID<>@CarrierID)
							Select @InvTypeID=InvTypeID,@FacTypeID=FacTypeID,@FacItemID=FacItemID
								From [sal].[WorkOrders] Where WorkID=@WorkID
						End
					--Update [sal].[Orders]
					--	Set AgentID=@AgentID,CarrierID=@CarrierID
					--	From [sal].[Orders] 
					--	Where WorkID In (Select SendID From [log].[PackagesDetail]
					--		Where PackID=@PackID) and
					--		(AgentID<>@AgentID or CarrierID<>@CarrierID)
					Update [sal].[Orders]
						Set CarrierID=@CarrierID
						From [sal].[Orders] 
						Where WorkID In (Select SendID From [log].[PackagesDetail]
							Where PackID=@PackID) and CarrierID<>@CarrierID
					Update [sal].[DispatchNotes] Set WorkID=@WorkID
						From [sal].[DispatchNotes] y,
						(Select DocPto=x.DocPto,DocNum=x.DocNum
							FROM OpenXml (@iDoc,@XmlPath,2)
								With (DocPto int,DocNum int) x) z
						Where y.DocPto=z.DocPto and y.DocNum=z.DocNum
							and y.WorkID=0
					Update [sal].[DispatchNotes]
						Set AgentID=@AgentID
						From [sal].[DispatchNotes] 
						Where WorkID In (Select SendID From [log].[PackagesDetail]
							Where PackID=@PackID) and AgentID<>@AgentID
					Insert Into [sal].[DispatchNotes]
						(DocPto,DocNum,WorkID,DocDate,InvTypeID,FacTypeID,FacItemID,DocTypeID,
							CustomerID,CustInvID,CustPayID,AgentID,PayTypeID,PayMethID,Cai,
							CreUser,CreDate,Trans)
						Select x.DocPto,x.DocNum,
							@WorkID,@UpdDate,@InvTypeID,@FacTypeID,@FacItemID,@DocTypeID,
							@EntityID,@EntityID,@EntityID,@AgentID,@PayTypeID,@PayMethID,
							@Cai,@UserLog,@UpdDate,Trans=0
						From OpenXml (@iDoc,@XmlPath,2)
							With (DocPto int,DocNum int) x
						Left Outer Join [sal].[DispatchNotes] y On x.DocPto=y.DocPto
							and x.DocNum=y.DocNum
						Where y.DocNum is null
					Insert Into [log].[PackagesDetail]
						(PackID,SendID)
						Select @PackID,SendID=y.WorkID
							From OpenXml (@iDoc,@XmlPath,2)
								With (PackID int,DocPto int,DocNum int) x
							Left Outer Join [sal].[DispatchNotes] y On x.DocPto=y.DocPto
								and x.DocNum=y.DocNum
							Left Outer Join [log].[PackagesDetail] z On z.PackID=@PackID
								and z.SendID=y.WorkID
							Where x.PackID=0 and z.SendID is null
								and y.CustomerID=@EntityID and y.AgentID=@AgentID
								and y.WorkID>0
							Group By y.WorkID
					Update [sal].[WorkOrders]
						Set CarrierID=@CarrierID
						From [sal].[WorkOrders] y,
						(Select WorkID=a.SendID
							From [log].[PackagesDetail] a
							Group By a.SendID) z
						Where y.WorkID=z.WorkID 
							and y.CarrierID<>@CarrierID
				End
			If @ShipTypeID=2
				Begin
					Insert Into [log].[PackagesDetail]
						(PackID,SendID)
						Select @PackID,z.SendID From (
							Select SendID=w.WorkID
								From OpenXml (@iDoc,@XmlPath,2)
									With (PackID int,DocPto int,DocNum int) x
								Left Outer Join [sto].[DispatchNotes] y On x.DocPto=y.DocPto
									and x.DocNum=y.DocNum
								Left Outer Join [pur].[Devolutions] w On y.DocID=w.DisID
								Left Outer Join [pur].[WorkOrdersDev] q On w.WorkID=q.WorkID
								Left Outer Join [log].[PackagesDetail] z On z.PackID=@PackID
									and z.SendID=w.WorkID
								Where x.PackID=0 and x.DocNum>0 and z.SendID is null
									and q.SupplierID=@EntityID and q.AgentID=@AgentID
								Group By w.WorkID
							Union
							Select SendID=w.WorkID
								From OpenXml (@iDoc,@XmlPath,2)
									With (PackID int,DocID int,DocNum int) x
								Left Outer Join [pur].[Devolutions] w On x.DocID=w.DocID
								Left Outer Join [pur].[WorkOrdersDev] q On w.WorkID=q.WorkID
								Left Outer Join [log].[PackagesDetail] z On z.PackID=@PackID
									and z.SendID=w.WorkID
								Where x.PackID=0 and x.DocID>0 and x.DocNum=0 
									and z.SendID is null
									and q.SupplierID=@EntityID and q.AgentID=@AgentID
								Group By w.WorkID) z
						Group By z.SendID
						Update [pur].[WorkOrdersDev]
							Set CarrierID=@CarrierID
							From [pur].[WorkOrdersDev] y,
							(Select WorkID=a.SendID
								From [log].[PackagesDetail] a
								Group By a.SendID) z
							Where y.WorkID=z.WorkID 
								and y.CarrierID<>@CarrierID
				End
			If @ShipTypeID=3
				Begin
					Insert Into [log].[PackagesDetail]
						(PackID,SendID)
						Select @PackID,z.SendID From (
							Select SendID=w.WorkID
								From OpenXml (@iDoc,@XmlPath,2)
									With (PackID int,DocPto int,DocNum int) x
								Left Outer Join [sto].[DispatchNotes] y On x.DocPto=y.DocPto
									and x.DocNum=y.DocNum
								Left Outer Join [sto].[Destructions] w On y.DocID=w.DisID
								Left Outer Join [sto].[WorkOrdersDes] q On w.WorkID=q.WorkID
								Left Outer Join [log].[PackagesDetail] z On z.PackID=@PackID
									and z.SendID=w.WorkID
								Where x.PackID=0 and x.DocNum>0 and z.SendID is null
									and q.SupplierID=@EntityID and q.AgentID=@AgentID
								Group By w.WorkID
							Union
							Select SendID=w.WorkID
								From OpenXml (@iDoc,@XmlPath,2)
									With (PackID int,DocID int,DocNum int) x
								Left Outer Join [sto].[Destructions] w On x.DocID=w.DocID
								Left Outer Join [sto].[WorkOrdersDes] q On w.WorkID=q.WorkID
								Left Outer Join [log].[PackagesDetail] z On z.PackID=@PackID
									and z.SendID=w.WorkID
								Where x.PackID=0 and x.DocID>0 and x.DocNum=0 
									and z.SendID is null
									and q.SupplierID=@EntityID and q.AgentID=@AgentID
								Group By w.WorkID) z
						Group By z.SendID
						Update [sto].[WorkOrdersDes]
							Set CarrierID=@CarrierID
							From [sto].[WorkOrdersDes] y,
							(Select WorkID=a.SendID
								From [log].[PackagesDetail] a
								Group By a.SendID) z
							Where y.WorkID=z.WorkID 
								and y.CarrierID<>@CarrierID
				End
			If @ShipTypeID=4
				Begin
					Insert Into [log].[PackagesDetail]
						(PackID,SendID)
						Select @PackID,SendID=w.WorkID
							From OpenXml (@iDoc,@XmlPath,2)
								With (PackID int,DocPto int,DocNum int) x
							Left Outer Join [sto].[DispatchNotes] y On x.DocPto=y.DocPto
								and x.DocNum=y.DocNum
							Left Outer Join [sal].[DevRejected] w On y.DocID=w.DisID
							Left Outer Join [sal].[WorkOrdersRej] q On w.WorkID=q.WorkID
							Left Outer Join [log].[PackagesDetail] z On z.PackID=@PackID
								and z.SendID=w.WorkID
							Where x.PackID=0 and z.SendID is null
								and q.CustomerID=@EntityID and q.AgentID=@AgentID
							Group By w.WorkID
						Update [sal].[WorkOrdersRej]
							Set CarrierID=@CarrierID
							From [sal].[WorkOrdersRej] y,
							(Select WorkID=a.SendID
								From [log].[PackagesDetail] a
								Group By a.SendID) z
							Where y.WorkID=z.WorkID 
								and y.CarrierID<>@CarrierID
				End
			If @ShipTypeID=9
				Begin
					Insert Into [log].[PackagesDetail]
						(PackID,SendID)
						Select @PackID,SendID=x.SendID
							From OpenXml (@iDoc,@XmlPath,2)
								With (PackID int,SendID int) x
							Left Outer Join [log].[PackagesDetail] z On z.PackID=@PackID
								and z.SendID=x.SendID
							Where x.PackID=0 and z.SendID is null
							Group By x.SendID
				End
			Set @Flag=@@Rowcount
			Exec sp_xml_removedocument @iDoc
		Commit Transaction
	End Try
	Begin Catch
		Set @Flag=-1
		If @idoc is not null Exec sp_xml_removedocument @idoc
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO


Create Or Alter Procedure [log].[uspAddDocsPackages]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@XmlPathDetail varchar(100),
		@UserLog varchar(20),@RetVal Varchar(12) output
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @Flag=1
		Begin Transaction
			Declare @PackID int=0
			Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)					
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Insert Into [log].[Packages]
				(CarrierID,ServiceTypeID,ShipTypeID,Boxes,EntityID,EntityName,
					AgentID,AgentName,Address,CityID,PostalCode,AddressNote,
					Priority,DeliveryPayment,ColdType,Note,UpdUser)
				Select CarrierID,ServiceTypeID,ShipTypeID,Boxes,EntityID,EntityName,
					AgentID,AgentName,Address,CityID,PostalCode,isnull(AddressNote,''),
					Priority,DeliveryPayment,ColdType,isnull(Note,''),@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (CarrierID int,ServiceTypeID int,
						ShipTypeID int,Boxes int,EntityID int,EntityName varchar(60),
						AgentID int,AgentName varchar(60),Address varchar(100),
						CityID int,PostalCode varchar(8),AddressNote varchar(200),
						Priority int,DeliveryPayment bit,
						ColdType int,Note varchar(250))
			Set @PackID=(Select Scope_Identity())		
			Set @RetVal=Convert(char(12),@PackID)
			Exec sp_xml_removedocument @iDoc
			Exec [log].[uspUpdDocsPackagesDetail] @XmlPathDetail,@XmlEntity,@PackID,@UserLog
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

Create Or Alter Procedure [log].[uspUpdDocsPackages]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@XmlPathDetail varchar(100),
		@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int,@PackID int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @Flag=1
		Begin Transaction
			Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Set @PackID=(Select PackID From OpenXml (@iDoc,@XmlPath,2) 
					With (PackID int))
			Update [log].[Packages]
				Set CarrierID=x.CarrierID,ServiceTypeID=x.ServiceTypeID,
					ShipTypeID=x.ShipTypeID,Boxes=x.Boxes,
					EntityID=x.EntityID,EntityName=x.EntityName,
					AgentID=x.AgentID,AgentName=x.AgentName,
					Address=x.Address,AddressNote=x.AddressNote,
					CityID=x.CityID,PostalCode=x.PostalCode,
					Priority=x.Priority,DeliveryPayment=x.DeliveryPayment,
					ColdType=x.ColdType,Note=x.Note,
					StdID=x.StdID,UpdUser=@UserLog,UpdDate=GETDATE()
				From [log].[Packages] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (PackID int,CarrierID int,ServiceTypeID int,
						ShipTypeID int,Boxes int,EntityID int,EntityName varchar(60),
						AgentID int,AgentName varchar(60),Address varchar(100),
						CityID int,PostalCode varchar(8),AddressNote varchar(200),
						Priority int,DeliveryPayment bit,
						ColdType int,Note varchar(250),StdID char(1))  x
				Where a.PackID=x.PackID	
			Set @Flag=@@Rowcount
			Exec sp_xml_removedocument @iDoc
			Exec [log].[uspUpdDocsPackagesDetail] @XmlPathDetail,@XmlEntity,@PackID,@UserLog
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

Create Or Alter Procedure [log].[uspDelDocsPackages] 
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
	@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
		Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
		Delete From [log].[Packages]
			Where PackID In (Select PackID From 
				OpenXml (@iDoc,@XmlPath,2) 
				With (PackID int))
		Set @Flag=@@Rowcount
		Exec sp_xml_removedocument @iDoc
	End Try
	Begin Catch
		Set @Flag=-1
		If @idoc is not null Exec sp_xml_removedocument @idoc
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

Create Or Alter Procedure [log].[uspActDocsPackages] 
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
	@StdID char(1),@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
		Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
		Update [log].[Packages] 
			Set StdID=@StdID,UpdUser=@UserLog,UpdDate=getdate() 
			From [log].[Packages]
			Where PackID In (Select PackID From 
				OpenXml (@iDoc,@XmlPath,2) 
				With (PackID int))
		Set @Flag=@@Rowcount
		Exec sp_xml_removedocument @iDoc
	End Try
	Begin Catch
		Set @Flag=-1
		If @idoc is not null Exec sp_xml_removedocument @idoc
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

Create Or Alter Procedure [log].[uspGetDocsPackages] 
(
	@Condition varchar(200),@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Declare @Source varchar(100),@Sql varchar(1000)
		Set @Source='[log].[vDocPackages]'
		Set @Sql='Select * From '+@Source+' Where '+@Condition
		Exec(@Sql)
		Set @Flag=@@Rowcount
	End Try
	Begin Catch
		Set @Flag=-1
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO


Create Or Alter Procedure [log].[uspGetPackageDocs]
(
	@PackID int,@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select a.PackID,a.ShipTypeID,a.StdID,
			a.EntityID,a.EntityName,a.AgentID,a.AgentName,
			b.SendID,b.DocTyp,b.DocID,b.DocTypeID,
			b.DocLet,b.DocPto,b.DocNum
			From [log].[Packages] a
			Left Outer Join [log].[vPackagesDetail] b On a.PackID=b.PackID
			Where a.PackID=@PackID 
		Set @Flag=@@Rowcount
	End Try
	Begin Catch
		Set @Flag=-1
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

Create or Alter Procedure [log].[uspGetPackagePack]
(
	@ShipTypeID int,@SendID int,
	@DocLet char(1),@DocPto int,@DocNum int,
	@UserLog varchar(20),@PackID int output
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select Top 1 @PackID=a.PackID
			From [log].[vPackagesDetail] a
			Where a.ShipTypeID=@ShipTypeID
				and ((a.SendID=@SendID and @SendID>0) or (a.DocLet=@DocLet and a.DocPto=@DocPto and a.DocNum=@DocNum))
				and a.StdID<>'A'
		If @PackID is null Set @PackID=0
		Set @Flag=@@Rowcount
	End Try
	Begin Catch
		Set @Flag=-1
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

