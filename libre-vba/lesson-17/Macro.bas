Sub ShowSubjects()
  dim subject(3) As string
subject(1)=InputBox("enter your first subject")
subject(2)=InputBox("enter your second subject")
subject(3)=InputBox("enter your thired subject")
msgbox "tracks: " & ucase (subject(1)) &","& ucase (subject(2))&","&ucase (subject(3))
end sub