IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbo].[uspUpdCrudPrinterTrays]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspUpdCrudPrinterTrays]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbo].[uspGetCrudPrinterTrays]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspGetCrudPrinterTrays]
GO

Create Procedure [dbo].[uspGetCrudPrinterTrays] 
(
		@EntityID int,@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Declare @i tinyint=1,@Trays tinyint=
			(Select Trays From [dbo].[Printers] Where PrinterID=@EntityID)
		Create Table #Trays (Tray tinyint)
		While @i<=@Trays
			Begin
				Insert Into #Trays (Tray) Values (@i)
				Set @i=@i+1
			End
		Select PrinterID=@EntityID,a.Tray,PrintTrayID=isnull(b.PrintTrayID,0),
			Active=isnull(b.Active,0),IsPrivate=isnull(b.IsPrivate,0),
			PrintFormID=isnull(b.PrintFormID,0),PrintFormName=isnull(c.Name,''),
			PaperSize=isnull(c.PaperSize,''),PaperType=isnull(c.PaperType,''),
			Orientation=isnull(c.Orientation,''),BothSides=isnull(c.BothSides,''),
			PagesPerSheet=isnull(c.PagesPerSheet,0)
			From #Trays a
			Left Outer Join [dbo].[PrinterTrays] b On b.PrinterID=@EntityID
				and a.Tray=b.Tray
			Left Outer Join [dbo].[vPrintForms] c On b.PrintFormID=c.PrintFormID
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

Create Procedure [dbo].[uspUpdCrudPrinterTrays] 
(
	@XmlPath varchar(100),@XmlCollection nvarchar(max),
	@EntityID int,@UserLog varchar(20)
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
			Update [dbo].[PrinterTrays]
				Set PrintFormID=x.PrintFormID,
					Active=x.Active,IsPrivate=x.IsPrivate
				From [dbo].[PrinterTrays] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (PrintTrayID int,PrintFormID int,
						Active bit,IsPrivate bit) x
				Where a.PrintTrayID=x.PrintTrayID
			Insert Into [dbo].[PrinterTrays]
				(PrinterID,Tray,PrintFormID,Active,IsPrivate)
				Select @EntityID,x.Tray,x.PrintFormID,x.Active,x.IsPrivate
					From OpenXml (@iDoc,@XmlPath,2) 
					With (PrinterID int,Tray tinyint,PrintFormID int,
						Active bit,IsPrivate bit) x
					Left Outer Join [dbo].[PrinterTrays] y On 
						@EntityID=y.PrinterID and x.Tray=y.Tray
					Where y.PrinterID Is Null
			Set @Flag=@@Rowcount
			Exec sp_xml_removedocument @iDoc
		Commit Transaction
	End Try
	Begin Catch
		Set @Flag=-1
		If @idoc is not null Exec sp_xml_removedocument @idoc
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO