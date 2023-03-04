CREATE TABLE [tmp].[Customers](
	[CustomerID] [int] NOT NULL,
	[SPersonID] [int] NOT NULL,
	[CustTypeID] [int] NOT NULL,
	[DaysDue] [int] NOT NULL,
	[LimCredInv] [money] NOT NULL,
	[LimCredDay] [int] NOT NULL,
	[LimCredCtr] [bit] NOT NULL,
	[UpdDate] [datetime] NOT NULL,
 CONSTRAINT [PK_tmp.Customers] PRIMARY KEY CLUSTERED 
([CustomerID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

Create or Alter Procedure [dbf].[uspUpdCustomers]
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
			Delete [tmp].[Customers]
			Insert Into [tmp].[Customers]
				(CustomerID,LimCredInv,DaysDue,LimCredDay,LimCredCtr,
				SPersonID,CustTypeID,UpdDate)
				Select CustomerID=COD,LimCred=CRE,DaysDue=VTO,LimCredDay=VTH,
					LimCredCtr=case when LCR='S' then 1 else 0 end,
					SPersonID=VEN,CustTypeID=case when RUB=39 then 99 else RUB end,
					getdate()
					From OpenXml (@iDoc,@XmlPath,2) 
					With (COD int,CRE money,VTO int,VTH int,LCR char(1),VEN int,RUB int)
			Update [256DRO].[sal].[Customers]
				Set LimCredInv=z.LimCred,LimCredDay=z.LimCredDay,
					DaysDue=z.DaysDue,LimCredCtr=z.LimCredCtr,
					SPersonID=z.SPersonID,CustTypeID=z.CustTypeID
				From [256DRO].[sal].[Customers] y,
				(Select CustomerID=COD,LimCred=CRE,
					DaysDue=VTO,LimCredDay=VTH,
					LimCredCtr=case when LCR='S' then 1 else 0 end,
					SPersonID=VEN,CustTypeID=case when RUB=39 then 99 else RUB end
					From OpenXml (@iDoc,@XmlPath,2) 
					With (COD int,CRE money,VTO int,VTH int,LCR char(1),VEN int,RUB int)) z
				Where y.CustomerID=z.CustomerID
					and (y.LimCredInv<>z.LimCred or y.LimCredDay<>z.LimCredDay
						or y.DaysDue<>z.DaysDue or y.LimCredCtr<>z.LimCredCtr
						or y.SPersonID<>z.SPersonID
						or y.CustTypeID<>z.CustTypeID)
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
				Set FinDate=dateadd(dd,z.DaysTol,DueDate)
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
