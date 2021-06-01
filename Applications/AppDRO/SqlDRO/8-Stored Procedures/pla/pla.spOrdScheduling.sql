IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pla].[uspGetOrdScheduling]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pla].[uspGetOrdScheduling]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pla].[uspAddCrudOrdScheduling]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pla].[uspAddCrudOrdScheduling]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pla].[uspUpdCrudOrdScheduling]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pla].[uspUpdCrudOrdScheduling]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pla].[uspDelCrudOrdScheduling]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pla].[uspDelCrudOrdScheduling]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pla].[uspActCrudOrdScheduling]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pla].[uspActCrudOrdScheduling]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pla].[uspGetCrudOrdScheduling]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pla].[uspGetCrudOrdScheduling]
GO

Create Or Alter Procedure [pla].[uspGetOrdScheduling]
(
	@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select ScheduleID,Name,Active,
			DMon,DTue,DWed,DThu,DFri,DSat,HourIni,HourEnd
			From [pla].[OrdScheduling]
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

Create Or Alter Procedure [pla].[uspAddCrudOrdScheduling]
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
			Insert Into [pla].[OrdScheduling]
				(Name,Active,DMon,DTue,DWed,DThu,DFri,DSat,HourIni,HourEnd,CreUser)
				Select Name,Active,DMon,DTue,DWed,DThu,DFri,DSat,HourIni,HourEnd,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (Name varchar(50),Active bit,DMon bit,DTue bit,DWed bit,
						DThu bit,DFri bit,DSat bit,HourIni char(5),HourEnd char(5))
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

Create Or Alter Procedure [pla].[uspUpdCrudOrdScheduling]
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
			Update [pla].[OrdScheduling]
				Set Name=x.Name,Active=x.Active,DMon=x.DMon,DTue=x.DTue,
					DWed=x.DWed,DThu=x.DThu,DFri=x.DFri,DSat=x.DSat,
					HourIni=x.HourIni,HourEnd=x.HourEnd,
					UpdUser=@UserLog,UpdDate=GETDATE()
				From [pla].[OrdScheduling] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (ScheduleID int,Name varchar(50),Active bit,DMon bit,
						DTue bit,DWed bit,DThu bit,DFri bit,DSat bit,
						HourIni char(5),HourEnd char(5)) x
				Where a.ScheduleID=x.ScheduleID	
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

Create Or Alter Procedure [pla].[uspDelCrudOrdScheduling] 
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
		Delete From [pla].[OrdScheduling]
			Where ScheduleID In (Select ScheduleID From 
				OpenXml (@iDoc,@XmlPath,2) 
				With (ScheduleID int))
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

Create Or Alter Procedure [pla].[uspActCrudOrdScheduling] 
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
		Update [pla].[OrdScheduling] 
			Set Active=case when @Active is null then Active else @Active end,
				Enabled=case when @Enabled is null then Enabled else @Enabled end,
			UpdUser=@UserLog,UpdDate=getdate() 
			From [pla].[OrdScheduling]
			Where ScheduleID In (Select ScheduleID From 
				OpenXml (@iDoc,@XmlPath,2) 
				With (ScheduleID int))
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


Create Or Alter Procedure [pla].[uspGetCrudOrdScheduling] 
	(
		@Condition varchar(200),@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Declare @Source varchar(100),@Columns varchar(900),@Sql varchar(1000)
		Set @Source='[pla].[OrdScheduling]'
		Set @Columns='ScheduleID,name,active,enabled,
			DMon,DTue,DWed,DThu,DFri,DSat,HourIni,HourEnd,
			upduser,upddate,creuser,credate' 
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
