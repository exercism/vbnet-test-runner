Imports System.IO
Imports System.Text.Json
Imports System.Text.Json.Serialization

Namespace Global.Exercism.TestRunner.VBNet
    Friend Module TestRunWriter
        <System.Runtime.CompilerServices.Extension>
        Public Sub WriteToFile(testRun As TestRun, resultsJsonFilePath As String)
            Directory.CreateDirectory(Path.GetDirectoryName(resultsJsonFilePath))
            File.WriteAllText(resultsJsonFilePath, ToJson(testRun))
        End Sub

        Private Function ToJson(testRun As TestRun) As String
#If NATIVE_AOT Then
            Using buffer As New MemoryStream()
                Using writer As New Utf8JsonWriter(buffer, New JsonWriterOptions With {.Indented = True})
                    writer.WriteStartObject()
                    writer.WriteNumber("version", testRun.Version)
                    writer.WriteString("status", testRun.Status.ToString().ToLowerInvariant())
                    If testRun.Message IsNot Nothing Then writer.WriteString("message", testRun.Message)
                    writer.WriteStartArray("tests")
                    For Each result In testRun.Tests
                        writer.WriteStartObject()
                        writer.WriteString("name", result.Name)
                        writer.WriteString("status", result.Status.ToString().ToLowerInvariant())
                        If result.TaskId.HasValue Then writer.WriteNumber("task_id", result.TaskId.Value)
                        If result.Message IsNot Nothing Then writer.WriteString("message", result.Message)
                        If result.Output IsNot Nothing Then writer.WriteString("output", result.Output)
                        writer.WriteString("test_code", result.TestCode)
                        writer.WriteEndObject()
                    Next
                    writer.WriteEndArray()
                    writer.WriteEndObject()
                End Using
                Return System.Text.Encoding.UTF8.GetString(buffer.ToArray()).TrimEnd() & Environment.NewLine
            End Using
#Else
            Return JsonSerializer.Serialize(testRun, CreateSerializerOptions()).TrimEnd() & Environment.NewLine
#End If
        End Function

        Private Function CreateSerializerOptions() As JsonSerializerOptions
            Dim options = New JsonSerializerOptions With {
                .DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
                .WriteIndented = True
            }
            options.Converters.Add(New JsonStringEnumConverter(JsonNamingPolicy.CamelCase))
            Return options
        End Function
    End Module
End Namespace
