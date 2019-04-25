IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[fin].[uspGetCrudCheckTBook]') AND type in (N'P', N'PC'))
	DROP Procedure [fin].[uspGetCrudCheckTBook]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[fin].[uspUpdCrudCheckTBook]') AND type in (N'P', N'PC'))
	DROP Procedure [fin].[uspUpdCrudCheckTBook]
GO

Create Procedure [fin].[uspGetCrudCheckTBook] 
	(
		@Condition varchar(200),@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Declare @Source varchar(100),@Columns varchar(900),@Sql varchar(1000)
		Set @Source='[fin].[vCheckTBook]'
		Set @Columns='TBankID,bankid,bankname,checknum,checkdate,depodate,
			amount,bankdate,docidb,hsa,own,docidi,doci,docido,doco,stdid,
			cityid,city,cityname,provinceid,provincename,citypostalcode,
			own,currency,currencyid,upduser,upddate,creuser,credate'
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

Create Procedure [fin].[uspUpdCrudCheckTBook]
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
			Update [fin].[CheckTBook]
				Set CheckNum=x.CheckNum,CheckDate=x.CheckDate,
					DepoDate=x.DepoDate,Hsa=x.Hsa,Own=x.Own,
					UpdUser=@UserLog,UpdDate=GETDATE()
				From [fin].[CheckTBook] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (TBankID int,CheckNum char(8),
						CheckDate date,DepoDate date,
						Hsa int,Own bit) x
				Where a.TBankID=x.TBankID	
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


