Imports CommandLine

Namespace Global.Exercism.TestRunner.VBNet
    Public Module Program
        Public Function Main(args As String()) As Integer
            ' bin/build-shapes.sh calls this at image build, after building each shape's template project.
            If args.Length = 2 AndAlso args(0) = "--prepare-shape" Then
                Return FastPath.PrepareShape(args(1))
            End If

#If NATIVE_AOT Then
            Return CreateTestResults(New RunnerOptions(args(0), args(1), args(2)))
#Else
            Parser.Default.
                ParseArguments(Of RunnerOptions)(args).
                WithParsed(Sub(options) CreateTestResults(options))
            Return 0
#End If
        End Function

        Private Function CreateTestResults(options As RunnerOptions) As Integer
#If Not NATIVE_AOT Then
            Dim nativeRunner = "/opt/test-runner/Exercism.TestRunner.VBNet.Native"
            If System.IO.File.Exists(nativeRunner) AndAlso Environment.GetEnvironmentVariable("EXERCISM_FAST_PATH") <> "off" Then
                Dim startInfo As New System.Diagnostics.ProcessStartInfo(nativeRunner) With {.UseShellExecute = False}
                startInfo.ArgumentList.Add(options.Slug)
                startInfo.ArgumentList.Add(options.InputDirectory)
                startInfo.ArgumentList.Add(options.OutputDirectory)
                Try
                    Using runningProcess = System.Diagnostics.Process.Start(startInfo)
                        runningProcess.WaitForExit()
                        If runningProcess.ExitCode = 0 Then
                            Console.WriteLine("Native fast path used")
                            Return 0
                        End If
                    End Using
                Catch exception As System.ComponentModel.Win32Exception
                    Console.Error.WriteLine($"Native fast path not used: {exception.Message}")
                End Try
            End If
#End If
            Console.WriteLine($"[{DateTimeOffset.UtcNow:u}] Running test runner for '{options.Slug}' solution...")

            Dim testRun As TestRun

            Try
                testRun = TestSuite.FromOptions(options).Run()
            Catch exception As Exception
#If NATIVE_AOT Then
                Console.Error.WriteLine($"Native fast path not used: {exception.Message}")
                Return 1
#Else
                testRun = New TestRun With {
                    .Status = TestStatus.Error,
                    .Message = exception.Message.Replace(vbCrLf, vbLf)
                }
#End If
            End Try

            If testRun Is Nothing Then
                Return 1
            End If

            testRun.WriteToFile(options.ResultsJsonFilePath)

            Console.WriteLine($"[{DateTimeOffset.UtcNow:u}] Ran test runner for '{options.Slug}' solution")
            Return 0
        End Function
    End Module
End Namespace
