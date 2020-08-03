IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[sal].[fuCustomersExt]'))
	Drop Trigger [sal].[fuCustomersExt]
GO

Create Trigger [sal].[fuCustomersExt] On [sal].[Customers] For Update As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Declare @FacTypeID int,@FacComID int,@FacAccID int,
		@FacDocID int,@FacSalID int,@PListID int,
		@CustomerID int,@DaysDue int,@PayTypeID int,
		@InvTypeID int,@SPersonID int,@FDiscount bit,
		@CreUser varchar(20),@UpdUser varchar(20),
		@Description varchar(30),@Rows int
		Declare C_CUSTOMERS Cursor Static For
			Select CustomerID,InvTypeID,PayTypeID,DaysDue,
				FDiscount,SPersonID,CreUser,UpdUser
				From Inserted 
		Open C_CUSTOMERS
		Fetch Next From C_CUSTOMERS Into @CustomerID,
			@InvTypeID,@PayTypeID,@DaysDue,
			@FDiscount,@SPersonID,@CreUser,@UpdUser
		While @@FETCH_STATUS<>-1
			Begin
				If @InvTypeID=0 Set @InvTypeID=1
				Set @PListID=case when @DaysDue<=60 then 1 when @DaysDue<=90 then 2 else 3 end
				Set @FacTypeID=(Select Top 1 FacTypeID From [sal].[FacTypes] Where InvTypeID=@InvTypeID)
				If @FacTypeID is null Set @FacTypeID=1
				Set @FacComID=(Select Top 1 FacComID From [sal].[FacCommercials]
								Where PayTypeID=@PayTypeID
									and PayMethID=1 and DaysDue=@DaysDue and FDiscount=@FDiscount
									and FacComID In (Select FacComID From [sal].[FacTypesEnt] Where EntityID=@CustomerID))
				If @FacComID Is Null
					Set @FacComID=(Select Top 1 FacComID From [sal].[FacCommercials] Where PayTypeID=@PayTypeID
						and PayMethID=1 and DaysDue=@DaysDue and FDiscount=@FDiscount)
				If @FacComID Is Null
					Begin
						Insert Into [sal].[FacCommercials]
							(PayTypeID,PayMethID,DaysDue,FDiscount,PListID,
								DiscDue,DaysVal,DaysFin,DiscFin,DiscountG,
								Discount1,Discount2,Discount3,Discount4,CreUser)	
							Values (@PayTypeID,1,@DaysDue,@FDiscount,@PListID,
								0,0,0,0,0,0,0,0,0,
								case when @UpdUser='' then @CreUser else @UpdUser end)
						Set @FacComID=(Select Scope_Identity())
					End
				Set @FacAccID=1
				Set @FacDocID=@InvTypeID
				Set @FacSalID=(Select Top 1 FacSalID From [sal].[FacCommissions] Where SPersonID=@SPersonID)
				Set @Description=(Select Top 1 Description From [sal].[FacTypesEnt]
					Where EntityID=@CustomerID and FacTypeID=@FacTypeID
						and FacComID=@FacComID and FacAccID=@FacAccID
						and FacDocID=@FacDocID and FacSalID=@FacSalID)
				If @Description Is Null
					Begin
						Set @Description=''
						Set @Rows=(Select count(FacTypeID) From [sal].[FacTypesEnt]
									Where EntityID=@CustomerID and FacTypeID=@FacTypeID)
						If @Rows is null Set @Rows=0
						If @Rows>0 Set @Description='ESPECIAL '+case when @Rows>1 then str(@Rows,2) else '' end
					End

				If (Select Top 1 FacTypeID From [sal].[FacTypesEnt] Where EntityID=@CustomerID
						and FacTypeID=@FacTypeID and Description=@Description) Is Null
					Insert Into [sal].[FacTypesEnt]
						(EntityID,FacTypeID,Description,Active,IsDefault,OrdNum,
							FacComID,FacAccID,FacDocID,FacSalID,UpdUser)
						values (@CustomerID,@FacTypeID,@Description,1,1,0,
							@FacComID,@FacAccID,@FacDocID,@FacSalID,@UpdUser)

				Set @Description=(Select Top 1 Description From [sal].[FacTypesEnt]
					Where EntityID=@CustomerID and FacTypeID=@FacTypeID
						and FacComID=@FacComID and FacAccID=@FacAccID
						and FacDocID=@FacDocID and FacSalID=@FacSalID)

				--Update [sal].[FacTypesEnt] Set IsDefault=case when y.Description=@Description then 1 else 0 end
				--	From [sal].[FacTypesEnt] y,
				--	(Select a.EntityID,a.FacTypeID,a.Description
				--		From [sal].[FacTypesEnt] a
				--		Where a.EntityID=@CustomerID) z
				--	Where y.EntityID=z.EntityID
				--		and y.FacTypeID=z.FacTypeID and y.Description=z.Description
				Fetch Next From C_CUSTOMERS Into @CustomerID,
					@InvTypeID,@PayTypeID,@DaysDue,
					@FDiscount,@SPersonID,@CreUser,@UpdUser
			End
		Close C_CUSTOMERS
		Deallocate C_CUSTOMERS

		If Update(SPersonID)
			Begin
				Update [sal].[Invoices] 
					Set SPersonID=z.SPersonID
					From [sal].[Invoices] y,
					(Select a.DocID,i.SPersonID
						From [sal].[Invoices] a
						Left Outer Join Inserted i On a.CustomerID=i.CustomerID
						Where a.CustomerID In (Select i.CustomerID 
							From Inserted i
							Left Outer Join Deleted d On i.CustomerID=d.CustomerID
							Where i.SPersonID<>d.SPersonID)) z
					Where y.DocID=z.DocID
			End
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError	
	End Catch
End
GO
