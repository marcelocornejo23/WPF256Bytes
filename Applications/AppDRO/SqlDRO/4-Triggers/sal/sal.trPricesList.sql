--Create Or Alter Trigger [sal].[fiPricesList] On [sal].[PricesList] For Insert As
--Begin
--	Set Xact_Abort, NoCount On
--	Begin Try
--		Update [sal].[PricesList] Set Name=z.Name
--			From [sal].[PricesList] y,
--			(Select i.PListID,Name=rtrim(isnull(p.Name,''))+' '+
--				case when i.DaysDue>0 then ltrim(rtrim(str(i.DaysDue)))+' DIAS ' else '' end+
--				'('+Right('000'+Convert(varchar(3),i.PListID),3)+')'
--				From Inserted i
--				Left Outer Join [sal].[PriceListTypes] p On i.PListTypeID=p.PListTypeID) z
--			Where y.PListID=z.PListID
--	End Try
--	Begin Catch
--		If @@Trancount>0 Rollback Transaction
--		Declare @ErrorID int,@RaisError bit=0
--		Exec [dbo].[uspErrorLog] @ErrorID Output
--		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError	
--	End Catch
--End
--GO

--Create Or Alter Trigger [sal].[fuPricesList] On [sal].[PricesList] For Update As
--Begin
--	Set Xact_Abort, NoCount On
--	Begin Try
--		If Update(PListTypeID) or Update(DaysDue) 
--			Update [sal].[PricesList] Set Name=z.Name
--				From [sal].[PricesList] y,
--				(Select i.PListID,Name=rtrim(isnull(p.Name,''))+' '+
--					case when i.DaysDue>0 then ltrim(rtrim(str(i.DaysDue)))+' DIAS ' else '' end+
--					'('+Right('000'+Convert(varchar(3),i.PListID),3)+')'
--					From Inserted i
--					Left Outer Join [sal].[PriceListTypes] p On i.PListTypeID=p.PListTypeID) z
--				Where y.PListID=z.PListID
--	End Try
--	Begin Catch
--		If @@Trancount>0 Rollback Transaction
--		Declare @ErrorID int,@RaisError bit=0
--		Exec [dbo].[uspErrorLog] @ErrorID Output
--		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError	
--	End Catch
--End
--GO

Create Or Alter Trigger [sal].[fdPricesList] On [sal].[PricesList] For Delete As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Delete [sal].[PricesListProducts]
			Where PListID In (Select PListID From Deleted)
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError	
	End Catch
End
GO
