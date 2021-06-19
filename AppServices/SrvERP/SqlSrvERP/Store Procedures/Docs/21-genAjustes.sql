Update sal.DispatchNotes Set StdID='X'
	Where DocID In (Select DisID From sal.InvDesProds
	Group By DisID)
Update sal.DispatchNotes Set StdID='X'
	Where DocDate<'20210101' and StdID=''
GO
