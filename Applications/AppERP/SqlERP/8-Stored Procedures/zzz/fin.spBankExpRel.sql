IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[fin].[uspUpdCrudBankExpRel]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [fin].[uspUpdCrudBankExpRel]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[fin].[uspGetCrudBankExpRel]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [fin].[uspGetCrudBankExpRel]
GO

Create Procedure [fin].[uspGetCrudBankExpRel] 
	(
		@EntityID int,@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select a.BExpID,BExpName=a.Name,
			Amount=case when b.Amount is null then 0 else b.Amount end,
			Active=case when b.BExpID is null then 0 else 1 end
			From [fin].[BankExpenses] a
			Left Outer Join [fin].[BankExpRel] b On a.BExpID=b.BExpID
				and b.BankID=@EntityID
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

Create Procedure [fin].[uspUpdCrudBankExpRel]
(
	@XmlPath varchar(100),@XmlCollection nvarchar(max),
	@EntityID int,@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @Flag=1
		Begin Transaction
			Set @XmlDoc=substring(@XmlCollection,2,len(@XmlCollection)-1)
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Delete From [fin].[BankExpRel]
				Where BankID=@EntityID and BExpID In
					(Select BExpID
						From OpenXml (@iDoc,@XmlPath,2) 
						With (BExpID int,Active bit)
						Where Active=0) 
			Update [fin].[BankExpRel]
				Set Amount=x.Amount
				From [fin].[BankExpRel] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (BExpID int,Amount money) x
				Where a.BankID=@EntityID and a.BExpID=x.BExpID
			Insert Into [fin].[BankExpRel]
				(BankID,BExpID,Amount)
				Select @EntityID,x.BExpID,x.Amount
					From OpenXml (@iDoc,@XmlPath,2) 
					With (BExpID int,Amount money,Active bit) x
					Left Outer Join [fin].[BankExpRel] y On 
						@EntityID=y.BankID and x.BExpID=y.BExpID
					Where x.Active=1 and y.BankID Is Null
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

