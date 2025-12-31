Imports System.IO
Imports System.IO.Compression

Public Class FotoTransferencia
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Dim indice As String = Request.QueryString("Indice")
        If indice Is Nothing OrElse indice = "0" Then Exit Sub

        Dim dv As DataView
        SqlDataSourceSeleccion.SelectCommand = "SELECT FotoComprobante FROM DepositosTickets WHERE idDepositoTicket = '" & indice & "'"
        dv = CType(SqlDataSourceSeleccion.Select(DataSourceSelectArguments.Empty), DataView)

        For Each dr As DataRow In dv.Table.Rows
            Dim base64Foto As String = dr("FotoComprobante").ToString()
            Dim imagenBytes() As Byte

            If EsGZIP(base64Foto) Then
                imagenBytes = DescomprimirBase64GZIP(base64Foto)
            Else
                imagenBytes = Convert.FromBase64String(base64Foto)
            End If

            Dim formato As String = DetectarFormatoImagen(imagenBytes)
            Dim imagenBase64Final As String = Convert.ToBase64String(imagenBytes)

            ' Asignar tipo MIME correcto
            imgTransferencia.ImageUrl = "data:image/" & formato & ";base64," & imagenBase64Final
        Next
    End Sub

    Public Function EsGZIP(base64 As String) As Boolean
        Try
            Dim bytes() As Byte = Convert.FromBase64String(base64)
            Return bytes.Length > 2 AndAlso bytes(0) = &H1F AndAlso bytes(1) = &H8B
        Catch
            Return False
        End Try
    End Function

    Public Function DescomprimirBase64GZIP(base64Gzip As String) As Byte()
        Dim gzipData As Byte() = Convert.FromBase64String(base64Gzip)
        Using msEntrada As New MemoryStream(gzipData)
            Using gzStream As New System.IO.Compression.GZipStream(msEntrada, IO.Compression.CompressionMode.Decompress)
                Using msSalida As New MemoryStream()
                    gzStream.CopyTo(msSalida)
                    Return msSalida.ToArray()
                End Using
            End Using
        End Using
    End Function

    Public Function DetectarFormatoImagen(imagenBytes As Byte()) As String
        If imagenBytes.Length >= 4 Then
            ' JPEG
            If imagenBytes(0) = &HFF AndAlso imagenBytes(1) = &HD8 Then
                Return "jpeg"
            End If
            ' PNG
            If imagenBytes(0) = &H89 AndAlso imagenBytes(1) = &H50 Then
                Return "png"
            End If
            ' GIF
            If imagenBytes(0) = &H47 AndAlso imagenBytes(1) = &H49 AndAlso imagenBytes(2) = &H46 Then
                Return "gif"
            End If
            ' BMP
            If imagenBytes(0) = &H42 AndAlso imagenBytes(1) = &H4D Then
                Return "bmp"
            End If
        End If
        Return "octet-stream"
    End Function



End Class