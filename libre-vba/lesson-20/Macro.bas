Sub SmartReport()
on error resume next
Dim GST As double
Dim Amount As double
Dim Rate As Double
Dim total As double
Amount=inputBox("enter the amount of item")
Rate=inputbox("enter the Rate of GST")
GST=Amount*Rate/100
total=Amount+GST
msgbox "date: "& date() & " | total: Rs."& total
end sub