IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspUpdCrudFacAccountingEnt]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspUpdCrudFacAccountingEnt]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspUpdCrudFacCommercialsEnt]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspUpdCrudFacCommercialsEnt]
GO

Create or Alter Procedure [pur].[uspUpdCrudFacCommercialsEnt]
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
			Insert Into [pur].[FacCommercials]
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
					Left Outer Join [pur].[FacCommercials] y On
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

Create Procedure [pur].[uspUpdCrudFacAccountingEnt]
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
			Insert Into [pur].[FacAccounting]
				(GciaTypeID,AccDeuID,AccAcrID,CreUser)
				Select x.GciaTypeID,x.AccDeuID,x.AccAcrID,@UserLog
					From OpenXml (@iDoc,@XmlPath,2)
					With (GciaTypeID int,AccDeuID char(7),AccAcrID char(7)) x 
					Left Outer Join [pur].[FacAccounting] y On
						x.GciaTypeID=y.GciaTypeID 
						and x.AccAcrID=y.AccAcrID
						and x.AccDeuID=y.AccDeuID
					Where y.GciaTypeID Is Null
					Group By x.GciaTypeID,x.AccDeuID,x.AccAcrID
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

