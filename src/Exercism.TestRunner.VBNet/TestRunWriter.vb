Imports System.IO
Imports System.Text
Imports System.Text.Json

Namespace Global.Exercism.TestRunner.VBNet
    ' The runner is compiled to native code, where JsonSerializer can't inspect types at run time, and VB has
    ' no JSON source generator. So we write each field ourselves, in the order and form used before.
    Friend Module TestRunWriter
        <System.Runtime.CompilerServices.Extension>
        Public Sub WriteToFile(testRun As TestRun, resultsJsonFilePath As String)
            Directory.CreateDirectory(Path.GetDirectoryName(resultsJsonFilePath))
            File.WriteAllText(resultsJsonFilePath, ToJson(testRun))
        End Sub

        Private Function ToJson(testRun As TestRun) As String
            Using buffer As New MemoryStream()
                Using writer As New Utf8JsonWriter(buffer, New JsonWriterOptions With {.Indented = True})
                    writer.WriteStartObject()
                    writer.WriteStartObject("features")
                    writer.WriteStartArray("tests")
                    writer.WriteStringValue("results_per_test")
                    writer.WriteStringValue("task_ids")
                    writer.WriteEndArray()
                    writer.WriteEndObject()
                    writer.WriteString("status", StatusName(testRun.Status))
                    WriteIfSet(writer, "message", testRun.Message)
                    writer.WriteStartArray("tests")
                    For Each result In testRun.Tests
                        writer.WriteStartObject()
                        writer.WriteString("name", result.Name)
                        writer.WriteString("status", StatusName(result.Status))
                        If result.TaskId.HasValue Then
                            writer.WriteNumber("task_id", result.TaskId.Value)
                        End If
                        WriteIfSet(writer, "message", result.Message)
                        WriteIfSet(writer, "output", result.Output)
                        writer.WriteString("test_code", result.TestCode)
                        writer.WriteEndObject()
                    Next
                    writer.WriteEndArray()
                    writer.WriteEndObject()
                End Using

                Return Encoding.UTF8.GetString(buffer.ToArray()).TrimEnd() & Environment.NewLine
            End Using
        End Function

        Private Sub WriteIfSet(writer As Utf8JsonWriter, name As String, value As String)
            If value IsNot Nothing Then
                writer.WriteString(name, value)
            End If
        End Sub

        Private Function StatusName(status As TestStatus) As String
            Select Case status
                Case TestStatus.Pass
                    Return "pass"
                Case TestStatus.Fail
                    Return "fail"
                Case Else
                    Return "error"
            End Select
        End Function
    End Module
End Namespace
