Imports System.Threading

Namespace Global.Exercism.TestRunner.VBNet
    Public Module Program
        Private Const StackSize As Integer = 8 * 1024 * 1024

        ' On Alpine, the native runtime only sees the part of the main thread's stack that is already in use.
        ' Roslyn checks the remaining stack before each level of recursion, so on the main thread it would stop
        ' with an InsufficientExecutionStackException on a test file with deeply nested expressions.
        ' A thread that we start ourselves has a stack of a known size.
        Public Function Main(args As String()) As Integer
            Dim exitCode = 0
            Dim thread As New Thread(Sub() exitCode = Run(args), StackSize)
            thread.Start()
            thread.Join()
            Return exitCode
        End Function

        Private Function Run(args As String()) As Integer
            ' bin/build-shapes.sh calls this at image build, after building each shape's template project.
            If args.Length = 2 AndAlso args(0) = "--prepare-shape" Then
                Return FastPath.PrepareShape(args(1))
            End If

            If args.Length <> 3 Then
                Console.Error.WriteLine("usage: Exercism.TestRunner.VBNet <exercise slug> <solution directory> <output directory>")
                Return 1
            End If

            CreateTestResults(New RunnerOptions(args(0), args(1), args(2)))
            Return 0
        End Function

        Private Sub CreateTestResults(options As RunnerOptions)
            Console.WriteLine($"[{DateTimeOffset.UtcNow:u}] Running test runner for '{options.Slug}' solution...")

            Dim testRun As TestRun

            Try
                testRun = TestSuite.FromOptions(options).Run()
            Catch exception As Exception
                testRun = New TestRun With {
                    .Status = TestStatus.Error,
                    .Message = exception.Message.Replace(vbCrLf, vbLf)
                }
            End Try

            testRun.WriteToFile(options.ResultsJsonFilePath)

            Console.WriteLine($"[{DateTimeOffset.UtcNow:u}] Ran test runner for '{options.Slug}' solution")
        End Sub
    End Module
End Namespace
