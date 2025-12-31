Option Explicit
Dim objlEA
Set objlEA = CreateObject("InternetExplorer.Application")
objlEA.Navigate "http://192.168.1.101/Actualizacion/ActualizacionPretups.aspx"
objlEA.visible = true
While objlEA.Busy
Wend
objlEA.Quit
Set objlEA = Nothing