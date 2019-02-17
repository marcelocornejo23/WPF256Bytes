IF EXISTS (SELECT * FROM sysobjects WHERE id = 
	object_id(N'[log].[ufnGetShipDocs]') 
    AND xtype IN (N'FN', N'IF', N'TF'))
    DROP FUNCTION [log].[ufnGetShipDocs]
GO

Create Function [log].[ufnGetShipDocs]
(
		@ShipTypeID tinyint,@PackID int
)
Returns @Query Table (PackID int,Docs nvarchar(max))
As
Begin
	Declare @RetVal nvarchar(max)=''
	If @ShipTypeID=1
		Select @RetVal=COALESCE(@RetVal + ', ', '')+Doc
			From (
				Select Doc=c.DocLet+'-'+Right('00'+Convert(varchar(2),c.DocPto),2)+
					'-'+Right('00000000'+Convert(varchar(8),c.DocNum),8)
					From [log].[PackagesDetail] a
					Left Outer Join [sal].[WorkOrders] b On a.SendID=b.WorkID
					Left Outer Join [sal].[DispatchNotes] c On b.WorkID=c.WorkID
					Where a.PackID=@PackID and c.docid is not null
				Union
				Select Doc=c.DocLet+'-'+Right('00'+Convert(varchar(2),c.DocPto),2)+
					'-'+Right('00000000'+Convert(varchar(8),c.DocNum),8)
					From [log].[PackagesDetail] a
					Left Outer Join [sal].[WorkOrders] b On a.SendID=b.WorkID
					Left Outer Join [sal].[Invoices] c On b.WorkID=c.WorkID
					Where a.PackID=@PackID and c.docid is not null) x 
	If @ShipTypeID=2
		Select @RetVal=COALESCE(@RetVal + ', ', '')+
			b.DocLet+'-'+Right('00'+Convert(varchar(2),b.DocPto),2)+
			'-'+Right('00000000'+Convert(varchar(8),b.DocNum),8)
			From [log].[PackagesDetail] a
			Left Outer Join [pur].[Devolutions] b On a.SendID=b.DocID
			Where a.PackID=@PackID and b.DocID is not null
	If @ShipTypeID=3
		Select @RetVal=COALESCE(@RetVal + ', ', '')+
			b.DocLet+'-'+Right('00'+Convert(varchar(2),b.DocPto),2)+
			'-'+Right('00000000'+Convert(varchar(8),b.DocNum),8)
			From [log].[PackagesDetail] a
			Left Outer Join [sto].[Destructions] b On a.SendID=b.DocID
			Where a.PackID=@PackID and b.DocID is not null
	If @ShipTypeID=4
		Select @RetVal=COALESCE(@RetVal + ', ', '')+
			b.DocLet+'-'+Right('00'+Convert(varchar(2),b.DocPto),2)+
			'-'+Right('00000000'+Convert(varchar(8),b.DocNum),8)
			From [log].[PackagesDetail] a
			Left Outer Join [sal].[DevRejected] b On a.SendID=b.DocID
			Where a.PackID=@PackID and b.DocID is not null
	IF LEN(@RetVal)>0
		Begin
			Set @RetVal=substring(@RetVal,2,len(@RetVal)-1)
			Insert Into @Query (PackID,Docs) Values (@PackID,@RetVal)
		End
	Return
End
GO

--ALTER Function [log].[zufnGetShipDocs]
--	(@ShipTypeID tinyint,@PackID int)
--Returns nvarchar(max)
--As
--Begin
--	Declare @RetVal nvarchar(max)=''
--	If @ShipTypeID=1
--		Select @RetVal=COALESCE(@RetVal + ', ', '')+Doc
--			From (
--				Select Doc=c.DocLet+'-'+Right('00'+Convert(varchar(2),c.DocPto),2)+
--					'-'+Right('00000000'+Convert(varchar(8),c.DocNum),8)
--					From [log].[PackagesDetail] a
--					Left Outer Join [sal].[WorkOrders] b On a.SendID=b.WorkID
--					Left Outer Join [sal].[DispatchNotes] c On b.WorkID=c.WorkID
--					Where a.PackID=@PackID and c.docid is not null
--				Union
--				Select Doc=c.DocLet+'-'+Right('00'+Convert(varchar(2),c.DocPto),2)+
--					'-'+Right('00000000'+Convert(varchar(8),c.DocNum),8)
--					From [log].[PackagesDetail] a
--					Left Outer Join [sal].[WorkOrders] b On a.SendID=b.WorkID
--					Left Outer Join [sal].[Invoices] c On b.WorkID=c.WorkID
--					Where a.PackID=@PackID and c.docid is not null) x 
--	If @ShipTypeID=2
--		Select @RetVal=COALESCE(@RetVal + ', ', '')+
--			b.DocLet+'-'+Right('00'+Convert(varchar(2),b.DocPto),2)+
--			'-'+Right('00000000'+Convert(varchar(8),b.DocNum),8)
--			From [log].[PackagesDetail] a
--			Left Outer Join [pur].[Devolutions] b On a.SendID=b.DocID
--			Where a.PackID=@PackID and b.DocID is not null
--	If @ShipTypeID=3
--		Select @RetVal=COALESCE(@RetVal + ', ', '')+
--			b.DocLet+'-'+Right('00'+Convert(varchar(2),b.DocPto),2)+
--			'-'+Right('00000000'+Convert(varchar(8),b.DocNum),8)
--			From [log].[PackagesDetail] a
--			Left Outer Join [sto].[Destructions] b On a.SendID=b.DocID
--			Where a.PackID=@PackID and b.DocID is not null
--	If @ShipTypeID=4
--		Select @RetVal=COALESCE(@RetVal + ', ', '')+
--			b.DocLet+'-'+Right('00'+Convert(varchar(2),b.DocPto),2)+
--			'-'+Right('00000000'+Convert(varchar(8),b.DocNum),8)
--			From [log].[PackagesDetail] a
--			Left Outer Join [sal].[DevRejected] b On a.SendID=b.DocID
--			Where a.PackID=@PackID and b.DocID is not null
--	Return @RetVal
--End
--GO