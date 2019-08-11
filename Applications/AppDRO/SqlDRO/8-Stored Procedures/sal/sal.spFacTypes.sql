IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspGetFacTypes]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspGetFacTypes]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspAddCrudFacTypes]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspAddCrudFacTypes]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspUpdCrudFacTypes]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspUpdCrudFacTypes]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspDelCrudFacTypes]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspDelCrudFacTypes]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspActCrudFacTypes]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspActCrudFacTypes]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspGetCrudFacTypes]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspGetCrudFacTypes]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspGetFacTypeCust]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspGetFacTypeCust]
GO

Create Procedure [sal].[uspGetFacTypes]
(
	@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select FacTypeID,Name,InvTypeID,Active,AccAcrID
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

Create Procedure [sal].[uspGetFacTypeCust] 
	(
		@EntityID int,@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		If @EntityID=0
			Select CustomerID=0,a.FacTypeID,a.Name,
			    a.InvTypeID,InvTypeName=isnull(b.Name,''),
				AccAcrID='',AccAcrName='',a.Active,IsDefault=0,OrdNum=0,
				DatDefault=0,DocTypeID=0,StockID=1,CustInvID=0,CustPayID=0,
				NoteInv='',NoteDoc='',RemCopies=2,InvCopies=2,RemCopDif=0,
				InvCopDif=0,TemplateID=0,PayTypeID=1,Discount1=0,Discount2=0,
				DaysExp=0,DaysFin=0,DiscFinc=0,FinPrice=0,PListID=0,
				LimCredCtr=1,SignDispatchNotes=0,a.PurTypeID,
				FixPrice=0,DecPrice=2,DruPrice=0,UtiPrice=0,UniPrice=0,
				EnabledPBase=0,EnabledDisc1=0,EnabledDisc2=1,EnabledPrice=0,
				EnabledPCost=0,EnabledPUtil=1
				From [sal].[FacTypes] a
				Left Outer Join [sal].[InvTypes] b On a.InvTypeID=b.InvTypeID
		Else
			Select a.CustomerID,a.FacTypeID,Name=isnull(b.Name,''),
				b.InvTypeID,InvTypeName=isnull(c.Name,''),
				AccAcrID=case when a.AccAcrID='' then b.AccAcrID else a.AccAcrID end,
				AccAcrName=isnull(d.Name,''),
				Active=case when a.Active=0 or b.Active=0 then 0 else 1 end,
				a.IsDefault,a.OrdNum,
				b.DatDefault,b.DocTypeID,b.StockID,b.CustInvID,b.CustPayID,
				b.NoteInv,b.NoteDoc,b.RemCopies,b.InvCopies,b.RemCopDif,
				b.InvCopDif,b.TemplateID,b.PayTypeID,b.Discount1,b.Discount2,
				b.DaysExp,b.DaysFin,b.DaysFin,b.DiscFinc,b.FinPrice,b.PListID,
				b.LimCredCtr,b.SignDispatchNotes,b.PurTypeID,
				b.FixPrice,b.DecPrice,b.DruPrice,b.UtiPrice,b.UniPrice,
				b.EnabledPBase,b.EnabledDisc1,b.EnabledDisc2,b.EnabledPrice,
				b.EnabledPCost,b.EnabledPUtil
				From [sal].[FacTypeCust] a
				Left Outer Join [sal].[FacTypes] b On a.FacTypeID=b.FacTypeID
				Left Outer Join [sal].[InvTypes] c On b.InvTypeID=c.InvTypeID
				Left Outer Join [acc].[Accounts] d 
					On case when a.AccAcrID='' then b.AccAcrID else a.AccAcrID end=d.AccountID
				Where a.CustomerID=@EntityID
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


Create Procedure [sal].[uspAddCrudFacTypes]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@UserLog varchar(20),
		@RetVal Varchar(100) output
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
			Insert Into [sal].[FacTypes]
				(Name,Active,InvTypeID,AccAcrID,DatDefault,CustInvID,CustPayID,DocTypeID,
					StockID,NoteInv,NoteDoc,RemCopies,InvCopies,RemCopDif,InvCopDif,
					TemplateID,PayTypeID,DaysExp,Discount1,Discount2,DaysFin,DiscFinc,
					FinPrice,PListID,LimCredCtr,SignDispatchNotes,PurTypeID,
					FixPrice,DecPrice,DruPrice,UtiPrice,UniPrice,EnabledPBase,
					EnabledDisc1,EnabledDisc2,EnabledPrice,EnabledPCost,
					EnabledPUtil,CreUser)
				Select Name,Active,InvTypeID,AccAcrID,DatDefault,CustInvID,CustPayID,DocTypeID,
					StockID,NoteInv,NoteDoc,RemCopies,InvCopies,RemCopDif,InvCopDif,
					TemplateID,PayTypeID,DaysExp,Discount1,Discount2,DaysFin,DiscFinc,
					FinPrice,PListID,LimCredCtr,SignDispatchNotes,PurTypeID,
					FixPrice,DecPrice,DruPrice,UtiPrice,UniPrice,EnabledPBase,
					EnabledDisc1,EnabledDisc2,EnabledPrice,EnabledPCost,
					EnabledPUtil,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (Name char(30),Active bit,InvTypeID tinyint,AccAcrID char(7),DatDefault bit,
						CustInvID int,CustPayID int,DocTypeID tinyint,StockID tinyint,
						NoteInv varchar(250),NoteDoc varchar(250),RemCopies tinyint,
						InvCopies tinyint,RemCopDif tinyint,InvCopDif tinyint,
						TemplateID tinyint,PayTypeID tinyint,DaysExp int,
						Discount1 smallmoney,Discount2 smallmoney,DaysFin int,
						DiscFinc smallmoney,FinPrice bit,PListID tinyint,
						LimCredCtr bit,SignDispatchNotes bit,PurTypeID int,
						FixPrice tinyint,DecPrice tinyint,DruPrice bit,UtiPrice bit,
						UniPrice bit,EnabledPBase bit,EnabledDisc1 bit,
						EnabledDisc2 bit,EnabledPrice bit,EnabledPCost bit,
						EnabledPUtil bit)
			Set @RetVal=Convert(varchar(100),(Select Scope_Identity()))
			Exec sp_xml_removedocument @iDoc
		Commit Transaction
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

Create Procedure [sal].[uspUpdCrudFacTypes]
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
			Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Update [sal].[FacTypes]
				Set Name=x.Name,Active=x.Active,InvTypeID=x.InvTypeID,AccAcrID=x.AccAcrID,
					DatDefault=x.DatDefault,CustInvID=x.CustInvID,CustPayID=x.CustPayID,
					DocTypeID=x.DocTypeID,StockID=x.StockID,NoteInv=x.NoteInv,
					NoteDoc=x.NoteDoc,RemCopies=x.RemCopies,InvCopies=x.InvCopies,
					RemCopDif=x.RemCopDif,InvCopDif=x.InvCopDif,TemplateID=x.TemplateID,
					PayTypeID=x.PayTypeID,DaysExp=x.DaysExp,Discount1=x.Discount1,
					DaysFin=x.DaysFin,DiscFinc=x.DiscFinc,FinPrice=x.FinPrice,
					PListID=x.PListID,LimCredCtr=x.LimCredCtr,
					SignDispatchNotes=x.SignDispatchNotes,PurTypeID=x.PurTypeID,
					FixPrice=x.FixPrice,DecPrice=x.DecPrice,DruPrice=x.DruPrice,
					UniPrice=x.UniPrice,UtiPrice=x.UtiPrice,EnabledPBase=x.EnabledPBase,
					EnabledDisc1=x.EnabledDisc1,EnabledDisc2=x.EnabledDisc2,
					EnabledPrice=x.EnabledPrice,EnabledPCost=x.EnabledPCost,
					EnabledPUtil=x.EnabledPUtil,UpdUser=@UserLog,UpdDate=GETDATE()
				From [sal].[FacTypes] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (FacTypeID int,Name char(30),
					Active bit,InvTypeID tinyint,AccAcrID char(7),DatDefault bit,
					CustInvID int,CustPayID int,DocTypeID tinyint,StockID tinyint,
					NoteInv varchar(250),NoteDoc varchar(250),RemCopies tinyint,
					InvCopies tinyint,RemCopDif tinyint,InvCopDif tinyint,
					TemplateID tinyint,PayTypeID tinyint,DaysExp int,
					Discount1 smallmoney,Discount2 smallmoney,DaysFin int,
					DiscFinc smallmoney,FinPrice bit,PListID tinyint,
					LimCredCtr bit,SignDispatchNotes bit,PurTypeID int,
					FixPrice tinyint,DecPrice tinyint,DruPrice bit,UtiPrice bit,
					UniPrice bit,EnabledPBase bit,EnabledDisc1 bit,
					EnabledDisc2 bit,EnabledPrice bit,EnabledPCost bit,
					EnabledPUtil bit) x
				Where a.FacTypeID=x.FacTypeID	
			Set @Flag=@@Rowcount
			Exec sp_xml_removedocument @iDoc
		Commit Transaction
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

Create Procedure [sal].[uspDelCrudFacTypes] 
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

Create Procedure [sal].[uspActCrudFacTypes] 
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

Create Procedure [sal].[uspGetCrudFacTypes] 
	(
		@Condition varchar(200),@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Declare @Source varchar(100),@Columns varchar(900),@Sql varchar(1000)
		Set @Source='[sal].[vFacTypes]'
		Set @Columns='FacTypeID,name,active,enabled,InvTypeID,accacrid,accacrname,
			DatDefault,DocTypeID,StockID,CustInvID,CustPayID,NoteInv,NoteDoc,
			RemCopies,InvCopies,RemCopDif,InvCopDif,TemplateID,PayTypeID,DaysExp,
			Discount1,Discount2,DaysFin,DiscFinc,FinPrice,PListID,LimCredCtr,
			SignDispatchNotes,FixPrice,DecPrice,PurTypeID,DruPrice,UniPrice,UtiPrice,
			EnabledPBase,EnabledDisc1,EnabledDisc2,EnabledPrice,EnabledPCost,
			EnabledPUtil,upduser,upddate,creuser,credate' 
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
Return @Flag
GO
