Namespace Global.Exercism.TestRunner.VBNet
    Friend Enum TestStatus
        Pass
        Fail
        [Error]
    End Enum

    Friend NotInheritable Class TestResult
        Public Property Name As String = String.Empty

        Public Property Status As TestStatus

        Public Property TaskId As Integer?

        Public Property Message As String

        Public Property Output As String

        Public Property TestCode As String = String.Empty
    End Class

    Friend NotInheritable Class TestRun
        Public Property Version As Integer = 3

        Public Property Status As TestStatus

        Public Property Message As String

        Public Property Tests As TestResult() = Array.Empty(Of TestResult)()
    End Class
End Namespace
