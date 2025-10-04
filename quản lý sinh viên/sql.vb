Imports System.Data.SqlClient

Module sql
    ' Chuỗi kết nối đến SQL Server
    Public conn As SqlConnection
    Public connectionString As String = "Data Source=LAPTOPDELL\SQLEXPRESS;Initial Catalog=qlsinhvien;Integrated Security=True;TrustServerCertificate=True"

    ' Hàm mở kết nối
    Public Sub OpenConnection()
        If conn Is Nothing Then
            conn = New SqlConnection(connectionString)
        End If
        If conn.State = ConnectionState.Closed Then
            conn.Open()
        End If
    End Sub

    ' Hàm đóng kết nối
    Public Sub CloseConnection()
        If conn IsNot Nothing AndAlso conn.State = ConnectionState.Open Then
            conn.Close()
        End If
    End Sub
End Module
