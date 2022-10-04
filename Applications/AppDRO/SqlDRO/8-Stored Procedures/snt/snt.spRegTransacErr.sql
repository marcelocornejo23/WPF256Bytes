Create Or Alter Procedure [snt].[uspGetTransacErr]
(
	@State char(1),
	@Doc char(2),@DocPto int,@DocNum int,
	@SAgentID int,@PAgentID int,
	@ProductID int,@SerialID int,
	@TransNum bigint,@ErrorID int,
	@UserLog varchar(20)
)
As
Begin
	Begin Try
		Select *
			From [snt].[vTransacInfDer]
			Where State=@State and ErrMsg<>''
				and (@Doc='  ' or Doc=@Doc)
				and (@DocPto=0 or DocPto=@DocPto)
				and (@DocNum=0 or DocNum=@DocNum)
				and (@SAgentID=0 or (OperadorID=@SAgentID and Doc In ('RV','FV','ID')))
				and (@PAgentID=0 or (OperadorID=@PAgentID and Doc In ('IC','DC')))
				and (@ProductID=0 or ProductID=@ProductID)
				and (@SerialID=0 or SerialID=@SerialID)
				and (@TransNum=0 or TransNum=@TransNum)
				and (@ErrorID=0 or Convert(int,substring(ErrMsg,1,4))=@ErrorID)
	End Try
	Begin Catch
		Declare @ErrID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrID,@RaisError
	End Catch
End	
GO

Create Or Alter Procedure [snt].[uspUpdTransacErr]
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
				(Select Doc=x.Doc,DocID=x.DocID,SerialID=x.SerialID,CreDate=x.CreDate
					From OpenXml (@iDoc,@XmlPath,2)
					With (Doc char(2),DocID int,SerialID int,CreDate datetime) x) z
				Where y.Doc=z.Doc and y.DocID=z.DocID 
					and y.SerialID=z.SerialID 
					and y.CreDate=z.CreDate
					and @ProcType<>'C'
			If @ProcType='R'
				Exec [snt].[uspUpdTransacInf] @XmlPath,@XmlCollection,@UserLog
			Else
				Begin
					If @ProcType='C'
						Update [snt].[TransacInf]
							Set TransNum=ErrTransNum,ErrMsg='',
								CreDate=ErrTransDate,CreUser=@UserLog,
								UpdDate=getdate(),UpdUser=@UserLog
							From [snt].[TransacInf] y,
							(Select Doc=x.Doc,DocID=x.DocID,
								SerialID=x.SerialID,CreDate=x.CreDate,
								ErrTransNum=x.ErrTransNum,ErrTransDate=x.ErrTransDate
								From OpenXml (@iDoc,@XmlPath,2)
								With (Doc char(2),DocID int,
									SerialID int,CreDate datetime,
									ErrTransDate datetime,ErrTransNum bigint) x) z
							Where y.Doc=z.Doc and y.DocID=z.DocID and 
								y.SerialID=z.SerialID and y.CreDate=z.CreDate
					Else
						Insert Into [snt].[TransacErr]
							(Doc,DocID,SerialID,TransNum,ErrDate,ErrMsg,
								ErrState,Note,CreDate,CreUser)
							Select Doc,DocID,SerialID,TransNum,CreDate,ErrMsg,
								ErrState=case when @ProcType='G' then 'GESTIONADO'
									when @ProcType='F' then 'FINALIZADO' end,
								Note,getdate(),@UserLog
								From OpenXml (@iDoc,@XmlPath,2)
								With (Doc char(2),DocID int,SerialID int,TransNum bigint,
									CreDate datetime,ErrMsg varchar(8000),Note varchar(250))
				End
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
