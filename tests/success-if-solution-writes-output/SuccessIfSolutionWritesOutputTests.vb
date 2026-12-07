Imports Exercism.Tests

Public Class GreeterTests
    <Fact, Task(1)>
    Public Sub Greet_should_return_a_greeting()
        Assert.Equal("Hello!", Greeter.Greet())
    End Sub
End Class
