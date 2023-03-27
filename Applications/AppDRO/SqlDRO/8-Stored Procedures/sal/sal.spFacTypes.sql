IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspAddCrudFacTypes]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspAddCrudFacTypes]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspUpdCrudFacTypes]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspUpdCrudFacTypes]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspGetCrudFacTypes]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspGetCrudFacTypes]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspGetFacTypes]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspGetFacTypes]
GO

Create Or Alter Procedure [sal].[uspGetFacTypes]
(
	@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select FacTypeID,Name,InvTypeID,Active
			From [sal].[FacTypes]
			Where Enabled=1
	End Try
	Begin Catch
		Set @Flag=-1
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO

Create Or Alter Procedure [sal].[uspGetCrudFacTypes]
(
	@Condition varchar(200),@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Declare @Source varchar(100),@Columns varchar(1000),@Sql varchar(4000)
		Set @Source='[sal].[vFacTypes]'
		Set @Columns='FacTypeID,Name,InvTypeID,InvTypeName,Active,Enabled,
			upduser,upddate,creuser,credate,
			FacComID,FacComRO,FacAccID,FacAccRO,
			FacDocID,FacDocRO,FacSalID,FacSalRO,
			FacExtID,FacExtRO,
			PayTypeID,PayTypeName,PayMethID,PayMethName,DaysVal,
			DaysDue,DiscDue,DaysFin,DiscFin,FDiscount,DiscountG,
			DisCount1,Discount2,
			ConceptoID,AccDeuID,AccDeuName,AccAcrID,AccAcrName,
			DocTypeID,NoteDoc,InvCopies,InvCopDif,
			SPersonID,PerSale,PerPaid,
			StockID,CustInvID,CustPayID,TemplateID,
			DecPrice,PriceUnit,FixPrice,PurTypeID,
			Discount3,Discount4,PListID,
			RemCopies,RemCopDif,FinPrice,DocFormID' 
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

Create Or Alter Procedure [sal].[uspAddCrudFacTypes]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
	@UserLog varchar(20),@RetVal Varchar(100) output
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @Flag=1
		Begin Transaction
			Declare @FacComID int,@FacAccID int,@FacDocID int,@FacSalID int
			Exec [sal].[uspUpdCrudFacCommercials] @XmlPath,@XmlEntity,@UserLog,@FacComID output
			Exec [sal].[uspUpdCrudFacAccounting] @XmlPath,@XmlEntity,@UserLog,@FacAccID output
			Exec [sal].[uspUpdCrudFacDocuments] @XmlPath,@XmlEntity,@UserLog,@FacDocID output
			Exec [sal].[uspUpdCrudFacCommissions] @XmlPath,@XmlEntity,@UserLog,@FacSalID output
			Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Insert Into [sal].[FacTypes]
				(Name,Active,InvTypeID,CreUser,
					FacComRO,FacAccRO,FacDocRO,FacSalRO,
					FacComID,FacAccID,FacDocID,FacSalID,
					StockID,CustInvID,CustPayID,TemplateID,
					DecPrice,PriceUnit,FixPrice,PurTypeID)
				Select Name,Active,InvTypeID,@UserLog,
					FacComRO,FacAccRO,FacDocRO,FacSalRO,
					@FacComID,@FacAccID,@FacDocID,@FacSalID,
					StockID,CustInvID,CustPayID,TemplateID,
					DecPrice,PriceUnit,FixPrice,PurTypeID
					From OpenXml (@iDoc,@XmlPath,2) 
					With (Name char(30),Active bit,InvTypeID tinyint,
						FacComRO bit,FacAccRO bit,FacDocRO bit,FacSalRO bit,
						StockID int,CustInvID int,CustPayID int,TemplateID int,
						DecPrice smallmoney,PriceUnit bit,FixPrice int,PurTypeID int)
			Set @RetVal=Convert(varchar(100),(Select Scope_Identity()))
			Exec sp_xml_removedocument @iDoc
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

Create Or Alter Procedure [sal].[uspUpdCrudFacTypes]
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
		Set @Flag=1
		Begin Transaction
			Declare @FacComID int,@FacAccID int,@FacDocID int,@FacSalID int
			Exec [sal].[uspUpdCrudFacCommercials] @XmlPath,@XmlEntity,@UserLog,@FacComID output
			Exec [sal].[uspUpdCrudFacAccounting] @XmlPath,@XmlEntity,@UserLog,@FacAccID output
			Exec [sal].[uspUpdCrudFacDocuments] @XmlPath,@XmlEntity,@UserLog,@FacDocID output
			Exec [sal].[uspUpdCrudFacCommissions] @XmlPath,@XmlEntity,@UserLog,@FacSalID output
			Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Update [sal].[FacTypes]
				Set Name=x.Name,Active=x.Active,InvTypeID=x.InvTypeID,
					FacComRO=x.FacComRO,FacAccRO=x.FacAccRO,
					FacDocRO=x.FacDocRO,FacSalRO=x.FacSalRO,
					FacComID=@FacComID,FacAccID=@FacAccID,
					FacDocID=@FacDocID,FacSalID=@FacSalID,
					UpdUser=@UserLog,UpdDate=GETDATE(),
					StockID=x.StockID,CustInvID=x.CustInvID,
					CustPayID=x.CustPayID,TemplateID=x.TemplateID,
					DecPrice=x.DecPrice,PriceUnit=x.PriceUnit,
					FixPrice=x.FixPrice,PurTypeID=x.PurTypeID
				From [sal].[FacTypes] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (FacTypeID int,Name char(30),
					Active bit,InvTypeID tinyint,
					FacComRO bit,FacAccRO bit,FacDocRO bit,FacSalRO bit,
					StockID int,CustInvID int,CustPayID int,TemplateID int,
					DecPrice smallmoney,PriceUnit bit,FixPrice int,PurTypeID int) x
				Where a.FacTypeID=x.FacTypeID	
			Set @Flag=@@Rowcount
			Exec sp_xml_removedocument @iDoc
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


IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspDelCrudFacTypes]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspDelCrudFacTypes]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspActCrudFacTypes]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspActCrudFacTypes]
GO

Create Or Alter Procedure [sal].[uspDelCrudFacTypes] 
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
		Delete From [sal].[FacTypes]
			Where FacTypeID In (Select FacTypeID From 
				OpenXml (@iDoc,@XmlPath,2) 
				With (FacTypeID int))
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

Create Or Alter Procedure [sal].[uspActCrudFacTypes] 
	(
		@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@Active bit,@Enabled bit,@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
		Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
		Update [sal].[FacTypes] 
			Set Active=case when @Active is null then Active else @Active end,
				Enabled=case when @Enabled is null then Enabled else @Enabled end,
			UpdUser=@UserLog,UpdDate=getdate() 
			From [sal].[FacTypes]
			Where FacTypeID In (Select FacTypeID From 
				OpenXml (@iDoc,@XmlPath,2) 
				With (FacTypeID int))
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

