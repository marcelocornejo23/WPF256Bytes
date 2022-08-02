IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[snt].[uspGetTransacAnn]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [snt].[uspGetTransacAnn]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[snt].[uspUpdTransacAnn]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [snt].[uspUpdTransacAnn]
GO

Create Or Alter Procedure [snt].[uspGetTransacAnn]
(
	@Doc char(2),@DocPto int,@DocNum int,
	@ProductID int,@SerialID int,
	@TransNum bigint,@UserLog varchar(20)
)
As
Begin
	Begin Try
		Select *
			From [snt].[vTransacInfDet]
			Where State=' ' and ErrMsg=''
				and (@Doc='  ' or Doc=@Doc)
				and (@DocPto=0 or DocPto=@DocPto)
				and (@DocNum=0 or DocNum=@DocNum)
				and (@ProductID=0 or ProductID=@ProductID)
				and (@SerialID=0 or SerialID=@SerialID)
				and (@TransNum=0 or TransNum=@TransNum)
	End Try
	Begin Catch
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO

Create Or Alter Procedure [snt].[uspUpdTransacAnn]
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
			Declare @ProcType char(1)
			Select Top 1 @ProcType=State
				From OpenXml (@iDoc,@XmlPath,2)
					With (State char(1))
			Update [snt].[TransacInf]
				Set State=@ProcType,UpdDate=getdate(),UpdUser=@UserLog
				From [snt].[TransacInf] y,
				(Select Doc=x.Doc,DocID=x.DocID,SerialID=x.SerialID,
					TransNum=x.TransNum,InfTransNum=x.InfTransNum,
					InfErrMsg=x.InfErrMsg
					From OpenXml (@iDoc,@XmlPath,2)
					With (Doc char(2),DocID int,SerialID int,TransNum bigint,
						InfTransNum bigint,InfErrMsg varchar(8000)) x) z
				Where y.Doc=z.Doc and y.DocID=z.DocID 
					and y.SerialID=z.SerialID 
					and y.TransNum=z.TransNum
					and z.InfTransNum>0 and z.InfErrMsg=''
			Insert Into [snt].[TransacAnn]
				(Doc,DocID,SerialID,TransNum,
					AnnTransNum,ErrMsg,Note,CreDate,CreUser)
				Select Doc,DocID,SerialID,TransNum,
					InfTransNum,InfErrMsg,Note,getdate(),@UserLog
					From OpenXml (@iDoc,@XmlPath,2)
					With (Doc char(2),DocID int,SerialID int,TransNum bigint,
						InfTransNum bigint,InfErrMsg varchar(8000),Note varchar(250))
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
