IF EXISTS(SELECT 1 from sys.views where name='vFacTypesEntCommercials' and type='v')
	DROP VIEW [sal].[vFacTypesEntCommercials]
GO

Create View [sal].[vFacTypesEntCommercials]
As
	Select a.FacComID,
		IdStr=Right('00000'+Convert(varchar(5),a.FacComID),5)+
			Right('00'+Convert(varchar(2),b.PayTypeID),2)+
			Right('00'+Convert(varchar(2),b.PayMethID),2)+
			Right('00'+Convert(varchar(3),b.DaysExp),3)+
			Right('00'+Convert(varchar(2),b.PListID),2),
		Name=case when rtrim(b.PayTypeName)='' then 'SIN DEFINIR' else + rtrim(b.PayTypeName) end+
		' - VTO: '+str(b.DaysExp,3)+' DIAS'+
		case when b.FDiscount=1 then ' - (DF)' else '' end+
		case when b.PListID>0 then ' - LISTA '+Right('00'+Convert(varchar(2),b.PListID),2) else '' end+
		' - '+rtrim(b.PayMethName),
		b.PayTypeName,b.PayMethName,b.DaysExp,b.FDiscount,b.PListID
	From [sal].[FacTypesEnt] a
	Left Outer Join [sal].[vFacCommercials] b On a.FacComID=b.FacComID
	Group By a.FacComID,b.PayTypeID,b.PayTypeName,
		b.PayMethID,b.PayMethName,
		b.DaysExp,b.FDiscount,b.PListID
GO

IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspGetFacTypesEntCommercials]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspGetFacTypesEntCommercials]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspGetFacTypesEntPriceList]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspGetFacTypesEntPriceList]
GO

Create Procedure [sal].[uspGetFacTypesEntCommercials]
(
	@Filter int,@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select b.IdStr,b.Name,Items=count(a.EntityID),
			b.PayTypeName,b.PayMethName,b.DaysExp,b.FDiscount,b.PListID
			From [sal].[FacTypesEnt] a
			Left Outer Join [sal].[vFacTypesEntCommercials] b On a.FacComID=b.FacComID
			Left Outer Join [sal].[Customers] c On a.EntityID=c.CustomerID
			Where case 
					when @Filter=0 and c.Active=1 then 1
					when @Filter=1 and c.Active=0 then 1
					when @Filter=2 then 1 else 0 end=1
			Group By b.IdStr,b.Name,
				b.PayTypeName,b.PayMethName,b.DaysExp,b.FDiscount,b.PListID
			Having count(a.EntityID)>0
	End Try
	Begin Catch
		Set @Flag=-1
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO

Create Procedure [sal].[uspGetFacTypesEntPriceList]
(
	@Filter int,@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select a.PListID,a.Name,Items=count(b.CustomerID)
			From [sal].[PriceList] a
			Left Outer Join [sal].[vCustomersBase] b On a.PListID=b.PListID
			Where case
					when @Filter=0 and b.Active=1 then 1
					when @Filter=1 and b.Active=0 then 1
					when @Filter=2 then 1 else 0 end=1
			Group By a.PListID,a.Name
			Having count(b.CustomerID)>0
	End Try
	Begin Catch
		Set @Flag=-1
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO
