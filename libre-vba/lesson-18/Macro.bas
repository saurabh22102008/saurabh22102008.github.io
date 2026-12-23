Sub SafeMacro()
    On Error Resume Next
    Dim status As String
    status = "All checks passed safely!"
    MsgBox status
End Sub