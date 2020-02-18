IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbf].[uspUpdCustomers]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbf].[uspUpdCustomers]
GO

Create Procedure [dbf].[uspUpdCustomers]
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
			Update [256DRO].[sal].[Customers]
				Set LimCredInv=z.LimCred,LimCredDay=z.LimCredDay,
					DaysExp=z.DaysExp,LimCredCtr=z.LimCredCtr
				From [256DRO].[sal].[Customers] y,
				(Select CustomerID=COD,LimCred=CRE,
					DaysExp=VTO,LimCredDay=VTH,
					LimCredCtr=case when LCR='S' then 1 else 0 end
					From OpenXml (@iDoc,@XmlPath,2) 
					With (COD int,CRE money,VTO int,VTH int,LCR char(1))) z
				Where y.CustomerID=z.CustomerID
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

IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbf].[uspUpdInvFinDate]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbf].[uspUpdInvFinDate]
GO

Create Procedure [dbf].[uspUpdInvFinDate]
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
			Update [256DRO].[sal].[Invoices]
				Set FinDate=dateadd(dd,z.DaysTol,ExpDate)
				From [256DRO].[sal].[Invoices] y,
				(Select CustomerID=COD,Doc=COM,
					DocPto=SUC,DocNum=NRO,DaysTol=VTH
					From OpenXml (@iDoc,@XmlPath,2) 
					With (COD int,COM char(2),SUC int,NRO int,VTH int)) z
				Where y.CustomerID=z.CustomerID
					and y.Doc=z.Doc
					and y.DocPto=z.DocPto and y.DocNum=z.DocNum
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
