IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbo].[uspGetPadMenu]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspGetPadMenu]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbo].[uspGetRegsPadMenu]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspGetRegsPadMenu]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbo].[uspUpdRegsPadMenu]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspUpdRegsPadMenu]
GO

Create Procedure [dbo].[uspGetPadMenu]
As
Begin
	Select PadID,Name,OrdNum
		From [dbo].[PadMenu]
End	
GO

Create Procedure [dbo].[uspGetRegsPadMenu] 
	(
		@Condition varchar(200),@UserLog varchar(20)
	)
As
Begin
	Set Nocount On
	Declare @Flag int
	Begin Try
		Declare @Source varchar(100),@Columns varchar(500),@Sql varchar(1000)
		Set @Source='[dbo].[PadMenu]'
		Set @Columns='padid,name,icon,ordnum'
		Set @Sql='Select '+@Columns+' From '+@Source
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

Create Procedure [dbo].[uspUpdRegsPadMenu]
(
	@XmlPath varchar(50),@XmlCollection nvarchar(max),
		@UserLog varchar(20)
)
As
Begin
	Set Nocount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @Flag=1
		Begin Transaction
			Set @XmlDoc=substring(@XmlCollection,2,len(@XmlCollection)-1)
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Delete From [dbo].[PadMenu]	
				Where PadID Not In (Select PadID
				From OpenXml (@iDoc,@XmlPath,2) 
					With (PadID int))
			Update [dbo].[PadMenu]
				Set Name=x.Name,Icon=x.Icon,
					OrdNum=x.OrdNum,
					UpdUser=@UserLog,UpdDate=GETDATE()
				From [dbo].[PadMenu] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (PadID int,Name varchar(50),
						Icon varchar(50),OrdNum int) x
				Where a.PadID=x.PadID	
			Insert Into [dbo].[PadMenu]
				(Name,Icon,OrdNum)
				Select x.Name,x.Icon,x.OrdNum
					From OpenXml (@iDoc,@XmlPath,2) 
					With (PadID int,Name varchar(50),
						Icon varchar(50),OrdNum int) x
					Left Outer Join [dbo].[PadMenu] y On x.PadID=y.PadID
					Where y.PadID Is Null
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
