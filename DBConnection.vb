Imports MySql.Data.MySqlClient

Public Class DBConnection
    Private Shared conn As MySqlConnection

    Public Shared Function GetConnection() As MySqlConnection
        If conn Is Nothing Then
            conn = New MySqlConnection("Server=localhost;Database=petdb;Uid=root;Pwd=;")
        End If
        Return conn
    End Function
End Class

