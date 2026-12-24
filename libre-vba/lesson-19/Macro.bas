Sub InvoiceTotal()
Dim P As double
Dim R As double
Dim T As double
Dim interest As double
DIm total As double 
dim i As integer
P=InputBox("enter the principal amount")
R=InputBox("enter the rate of interest")
T=InputBox("enter the time duration")
for i=1 to t
interest =P*R*i/100
total =p+interest
MsgBox "amount in" & i & "st year=" & total
next i
End sub


