IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspGetRegsPricesBaseProducts]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspGetRegsPricesBaseProducts]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspUpdRegsPricesBaseProducts]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspUpdRegsPricesBaseProducts]
GO

Create Or Alter Procedure [pur].[uspGetRegsPricesBaseProducts]
	(
		@LaboratoryID int,@PTypeID int,@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select a.ProductID,a.Active,a.Discontinued,a.TempLack,
			ProductName=isnull(a.Name,''),Detail=isnull(a.detail,''),
			a.Units,Discount1=0,Discount2=0,Discount3=0,
			UPrice=a.PPrice,UPriceDate=a.PPriceDate,a.HTypeID,PerAdjust=0,
			PricePur=0,CostBas=0,CostUni=0,LabNote=''
			From [pro].[Products] a
			Where a.LaboratoryID=@LaboratoryID and
				(@PTypeID=0 or a.PTypeID=@PTypeID)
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

Create Or Alter Procedure [pur].[uspUpdRegsPricesBaseProducts]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@XmlPathProducts varchar(100),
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
			Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)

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

