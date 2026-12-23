Sub CheckGrade()
Dim grade As string
grade=InputBox("enter your grade")
select case grade
case "A"
msgBox "excellent!"
case "B"
Msgbox "good job!"
case else
msgbox "keep practicing"
End Select
end sub