
Function square(x As integer) As integer
square=x*x
End function
 
Sub lesson14 ()
x=inputBox("enter the number")
msgbox "square of "& x & " is "& square(x)
End Sub