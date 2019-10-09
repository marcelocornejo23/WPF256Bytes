IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspUpdCrudFacCommercials]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspUpdCrudFacCommercials]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspGetCrudFacCommercials]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspGetCrudFacCommercials]
GO

Create Procedure [sal].[uspGetCrudFacCommercials]
(
	@Condition varchar(200),@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Declare @Source varchar(100),@Columns varchar(1000),@Sql varchar(4000)
		Set @Source='[sal].[vFacCommercials]'
		Set @Columns='faccomid,name,paytypeid,paytypename,paymethid,paymethname,
			daysval,daysexp,discexp,daysfin,discfin,fdiscount,discountg,
			discount1,discount2,upduser,upddate,creuser,credate,
			discount3,discount4,plistid' 
		Set @Sql='Select '+@Columns+' From '+@Source+' Where '+@Condition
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
GO

Create Procedure [sal].[uspUpdCrudFacCommercials]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@UserLog varchar(20),
		@RetVal int output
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
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Declare @EntityID int=(Select FacComID
				From OpenXml (@iDoc,@XmlPath,2) With (FacComID int))
			Select Top 1 @RetVal=y.FacComID
				From OpenXml (@iDoc,@XmlPath,2) 
				With (PayTypeID tinyint,PayMethID tinyint,DaysVal int,
					DaysExp int,DiscExp smallmoney,
					DaysFin int,DiscFin smallmoney,
					FDiscount bit,DiscountG smallmoney,
					Discount1 smallmoney,Discount2 smallmoney,
					Discount3 smallmoney,Discount4 smallmoney,PListID int) x
				Left Outer Join [sal].[FacCommercials] y On x.PayTypeID=y.PayTypeID
					and x.PayMethID=y.PayMethID and x.DaysVal=y.DaysVal
					and x.DaysExp=y.DaysExp and x.DiscExp=y.DiscExp
					and x.DaysFin=y.DaysFin and x.DiscFin=y.DiscFin
					and x.FDiscount=y.FDiscount and x.DiscountG=y.DiscountG
					and x.Discount1=y.Discount1 and x.Discount2=y.Discount2
					and x.Discount3=y.Discount3 and x.Discount4=y.Discount4
					and x.PListID=y.PListID
			If @RetVal is null
				Begin
					If @EntityID>0 and (Select count(FacTypeID) From [sal].[FacTypes] Where FacComID=@EntityID)=1
						Begin
							Update [sal].[FacCommercials]
								Set PayTypeID=x.PayTypeID,PayMethID=x.PayMethID,
									DaysVal=x.DaysVal,
									DaysExp=x.DaysExp,DiscExp=x.DiscExp,
									DaysFin=x.DaysFin,DiscFin=x.DiscFin,
									FDiscount=x.FDiscount,DiscountG=x.DiscountG,
									Discount1=x.Discount1,Discount2=x.Discount2,
									UpdUser=@UserLog,UpdDate=getdate(),
									Discount3=x.Discount3,Discount4=x.Discount4,
									PListID=x.PListID
								From [sal].[FacCommercials] y,
								(Select PayTypeID,PayMethID,DaysVal,DaysExp,DiscExp,
									DaysFin,DiscFin,FDiscount,DiscountG,
									Discount1,Discount2,
									Discount3,Discount4,PListID
									From OpenXml (@iDoc,@XmlPath,2) 
									With (PayTypeID tinyint,PayMethID tinyint,DaysVal int,
										DaysExp int,DiscExp smallmoney,
										DaysFin int,DiscFin smallmoney,
										FDiscount bit,DiscountG smallmoney,
										Discount1 smallmoney,Discount2 smallmoney,
										Discount3 smallmoney,Discount4 smallmoney,PListID int)) x
								Where y.FacComID=@EntityID
							Set @RetVal=@EntityID
						End
					Else
						Begin
							Insert Into [sal].[FacCommercials]
								(PayTypeID,PayMethID,DaysVal,DaysExp,DiscExp,
									DaysFin,DiscFin,FDiscount,DiscountG,
									Discount1,Discount2,CreUser,
									Discount3,Discount4,PListID)
								Select PayTypeID,PayMethID,DaysVal,DaysExp,DiscExp,
									DaysFin,DiscFin,FDiscount,DiscountG,
									Discount1,Discount2,@UserLog,
									Discount3,Discount4,PListID
									From OpenXml (@iDoc,@XmlPath,2) 
									With (PayTypeID tinyint,PayMethID tinyint,DaysVal int,
										DaysExp int,DiscExp smallmoney,
										DaysFin int,DiscFin smallmoney,
										FDiscount bit,DiscountG smallmoney,
										Discount1 smallmoney,Discount2 smallmoney,
										Discount3 smallmoney,Discount4 smallmoney,PListID int)	
							Set @RetVal=(Select Scope_Identity())
						End
				End
			--Else
			--	Begin
			--		If @RetVal<>@EntityID and (Select count(FacTypeID) From [sal].[FacTypes] Where FacComID=@EntityID)=1
			--			Delete [sal].[FacCommercials] Where FacComID=@EntityID
			--	End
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
