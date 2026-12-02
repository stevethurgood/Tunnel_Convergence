Imports System.IO
Imports Newtonsoft.Json

Module Module1
    Public Config As New TunnelConvergence_Settings
    Public Project As ProjectData

    Public Const AppPath = "C:\Leica Geosystems\GeoMoS\TunnelRings"
    Public Const SettingsJSON = "C:\programdata\Leica Geosystems\TunnelRings\settings.json"
    Public Readmecheck As Boolean



    Sub Main()
        ' # Read Json
        Dim json As String = File.ReadAllText(SettingsJSON)
        Config = JsonConvert.DeserializeObject(Of TunnelConvergence_Settings)(json)
        Project = Config.Projects(Config.ActiveProject)


        ' Query SQL
        ' Create drawing- and write to JPG in Import Export folder
    End Sub

End Module
