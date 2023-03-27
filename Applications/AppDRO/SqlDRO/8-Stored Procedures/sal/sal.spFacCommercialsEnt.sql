IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspUpdCrudFacDocumentsEnt]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspUpdCrudFacDocumentsEnt]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspUpdCrudFacCommercialsEnt]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspUpdCrudFacCommercialsEnt]
GO

Create Or Alter Procedure [sal].[uspUpdCrudFacCommercialsEnt]
(
	@XmlPath varchar(100),@XmlCollection nvarchar(max),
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
			Insert Into [sal].[FacCommercials]
				(PayTypeID,PayMethID,DaysVal,DaysDue,DiscDue,
					DaysFin,DiscFin,FDiscount,DiscountG,
					Discount1,Discount2,CreUser,
					Discount3,Discount4,PListID)
				Select x.PayTypeID,x.PayMethID,x.DaysVal,x.DaysDue,x.DiscDue,
					x.DaysFin,x.DiscFin,x.FDiscount,x.DiscountG,
					x.Discount1,x.Discount2,@UserLog,
					x.Discount3,x.Discount4,x.PListID
					From OpenXml (@iDoc,@XmlPath,2)
					With (PayTypeID int,PayMethID int,DaysVal int,
						DaysDue int,DiscDue smallmoney,
						DaysFin int,DiscFin smallmoney,
						FDiscount bit,DiscountG smallmoney,
						Discount1 smallmoney,Discount2 smallmoney,
						Discount3 smallmoney,Discount4 smallmoney,PListID int) x 
					Left Outer Join [sal].[FacCommercials] y On
						x.PayTypeID=y.PayTypeID and x.PayMethID=y.PayMethID
						and x.DaysVal=y.DaysVal and 
						x.DaysDue=y.DaysDue and x.DiscDue=y.DiscDue and
						x.DaysFin=y.DaysFin and x.DiscFin=y.DiscFin and
						x.FDiscount=y.FDiscount and x.DiscountG=y.DiscountG and
						x.Discount1=y.Discount1 and x.Discount2=y.Discount2 and
						x.Discount3=y.Discount3 and x.Discount4=y.Discount4 and
						x.PListID=y.PListID
					Where y.FacComID is null
					Group By x.PayTypeID,x.PayMethID,x.DaysVal,
						x.DaysDue,x.DiscDue,x.DaysFin,x.DiscFin,
						x.FDiscount,x.DiscountG,x.Discount1,x.Discount2,
						x.Discount3,x.Discount4,x.PListID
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

Create Or Alter Procedure [sal].[uspUpdCrudFacDocumentsEnt]
(
	@XmlPath varchar(100),@XmlCollection nvarchar(max),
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
			Insert Into [sal].[FacDocuments]
				(DocTypeID,NoteDoc,InvCopies,InvCopDif,CreUser,
					RemCopies,RemCopDif,FinPrice,DocFormID)
				Select x.DocTypeID,x.NoteDoc,x.InvCopies,x.InvCopDif,@UserLog,
					x.RemCopies,x.RemCopDif,x.FinPrice,x.DocFormID
					From OpenXml (@iDoc,@XmlPath,2)
					With (DocTypeID int,NoteDoc varchar(250),
						InvCopies int,InvCopDif int,
						RemCopies int,RemCopDif int,
						FinPrice bit,DocFormID int) x 
					Left Outer Join [sal].[FacDocuments] y On
						x.DocTypeID=y.DocTypeID and x.NoteDoc=y.NoteDoc and
						x.InvCopies=y.InvCopies and x.InvCopDif=y.InvCopDif and
						x.RemCopies=y.RemCopies and x.RemCopDif=y.RemCopDif and
						x.FinPrice=y.FinPrice and x.DocFormID=y.DocFormID
					Where y.DocTypeID Is Null
					Group By x.DocTypeID,x.NoteDoc,x.InvCopies,x.InvCopDif,
						x.RemCopies,x.RemCopDif,x.FinPrice,x.DocFormID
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

