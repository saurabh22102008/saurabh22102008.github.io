Sub CalcTotal()
Dim price As integer
Dim total As integer
Dim quntity As integer
price =InputBox("enter the price") 
quntity=InputBox("enter the quntity")
total=price*quntity
MsgBox "total bil: Rs."& total
End Sub
