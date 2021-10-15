IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspUpdCrudFacCommissionsEnt]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspUpdCrudFacCommissionsEnt]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspUpdCrudFacDocumentsEnt]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspUpdCrudFacDocumentsEnt]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspUpdCrudFacAccountingEnt]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspUpdCrudFacAccountingEnt]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspUpdCrudFacCommercialsEnt]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspUpdCrudFacCommercialsEnt]
GO
Create or Alter Procedure [sal].[uspUpdCrudFacCommercialsEnt]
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
					Discount1,Discount2,CreUser)
				Select x.PayTypeID,x.PayMethID,x.DaysVal,x.DaysDue,x.DiscDue,
					x.DaysFin,x.DiscFin,x.FDiscount,x.DiscountG,
					x.Discount1,x.Discount2,@UserLog
					From OpenXml (@iDoc,@XmlPath,2)
					With (PayTypeID int,PayMethID int,DaysVal int,
						DaysDue int,DiscDue smallmoney,
						DaysFin int,DiscFin smallmoney,
						FDiscount bit,DiscountG smallmoney,
						Discount1 smallmoney,Discount2 smallmoney) x 
					Left Outer Join [sal].[FacCommercials] y On
						x.PayTypeID=y.PayTypeID and x.PayMethID=y.PayMethID
						and x.DaysVal=y.DaysVal and 
						x.DaysDue=y.DaysDue and x.DiscDue=y.DiscDue and
						x.DaysFin=y.DaysFin and x.DiscFin=y.DiscFin and
						x.FDiscount=y.FDiscount and x.DiscountG=y.DiscountG and
						x.Discount1=y.Discount1 and x.Discount2=y.Discount2
					Where y.FacComID is null
					Group By x.PayTypeID,x.PayMethID,x.DaysVal,
						x.DaysDue,x.DiscDue,x.DaysFin,x.DiscFin,
						x.FDiscount,x.DiscountG,x.Discount1,x.Discount2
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
Create Procedure [sal].[uspUpdCrudFacAccountingEnt]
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
			Insert Into [sal].[FacAccounting]
				(ConceptoID,AccDeuID,AccAcrID,CreUser)
				Select x.ConceptoID,x.AccDeuID,x.AccAcrID,@UserLog
					From OpenXml (@iDoc,@XmlPath,2)
					With (ConceptoID int,AccDeuID char(7),AccAcrID char(7)) x 
					Left Outer Join [sal].[FacAccounting] y On
						x.ConceptoID=y.ConceptoID 
						and x.AccDeuID=y.AccDeuID
						and x.AccAcrID=y.AccAcrID
					Where y.ConceptoID Is Null
					Group By x.ConceptoID,x.AccDeuID,x.AccAcrID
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
Create Procedure [sal].[uspUpdCrudFacDocumentsEnt]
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
				(DocTypeID,NoteDoc,InvCopies,InvCopDif,CreUser)
				Select x.DocTypeID,x.NoteDoc,x.InvCopies,x.InvCopDif,@UserLog
					From OpenXml (@iDoc,@XmlPath,2)
					With (DocTypeID int,NoteDoc varchar(250),
						InvCopies int,InvCopDif int) x 
					Left Outer Join [sal].[FacDocuments] y On
						x.DocTypeID=y.DocTypeID and x.NoteDoc=y.NoteDoc and
						x.InvCopies=y.InvCopies and x.InvCopDif=y.InvCopDif
					Where y.DocTypeID Is Null
					Group By x.DocTypeID,x.NoteDoc,x.InvCopies,x.InvCopDif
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
Create Procedure [sal].[uspUpdCrudFacCommissionsEnt]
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
			Insert Into [sal].[FacCommissions]
				(SPersonID,PerSale,PerPaid,CreUser)
				Select x.SPersonID,x.PerSale,x.PerPaid,@UserLog
					From OpenXml (@iDoc,@XmlPath,2)
					With (SPersonID int,PerSale smallmoney,PerPaid smallmoney) x 
					Left Outer Join [sal].[FacCommissions] y On
						x.SPersonID=y.SPersonID and
						x.PerSale=y.PerSale and x.PerPaid=y.PerPaid
					Where y.SPersonID Is Null
					Group By x.SPersonID,x.PerSale,x.PerPaid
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
