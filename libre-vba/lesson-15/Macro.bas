Sub CheckGrade()
    Dim grade As String
    grade = "A"
    Select Case grade
        Case "A"
            MsgBox "Excellent! Top 10%"
        Case "B"
            MsgBox "Good Job!"
        Case Else
            MsgBox "Keep Practicing!"
    End Select
End Sub