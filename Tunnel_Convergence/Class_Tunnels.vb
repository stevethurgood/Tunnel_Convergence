Imports System.ComponentModel
Imports System.Net.NetworkInformation
Imports Newtonsoft
Imports Newtonsoft.Json

Public Class TunnelConvergence_Settings
    Public Property ActiveProject As String
    Public Property README As Boolean
    Public Property Projects As Dictionary(Of String, ProjectData)
    Public Sub New()
        ActiveProject = String.Empty
        README = False
        Projects = New Dictionary(Of String, ProjectData)()
    End Sub
    Public Sub AddProject(projectName As String, GeoMoS_Project As String, hostname As String)
        If Not Projects.ContainsKey(projectName) Then
            ' Create a new RailwayProjects instance
            Dim newProject As New ProjectData() With {
                .Hostname = hostname,
                .GeoMoS_Project = GeoMoS_Project
            }

            ' Add the new project to the Projects dictionary
            Projects.Add(projectName, newProject)

            ' Optionally set the newly added project as the active project
            ActiveProject = projectName

        End If
    End Sub
    Public Sub UpdateProject(projectName As String, GeoMoS_Project As String, hostname As String)
        Projects(projectName).GeoMoS_Project = GeoMoS_Project
        Projects(projectName).Hostname = hostname
    End Sub
End Class
Public Class ProjectData
    Public Property Active As Integer
    Public Property Name As String
    Public Property Hostname As String
    Public Property GeoMoS_Project As String
    Public Property Tunnels As List(Of Tunnel)
    Public Sub AddTunnel(Name As String, chainageStart As Integer, directionPositive As Boolean)
        If Not Tunnels.Any(Function(t) t.Name = Name) Then
            Dim newTunnel As New Tunnel() With {
                .Name = Name,
                .chainageStart = chainageStart,
                .directionPositive = directionPositive
                }
            Tunnels.Add(newTunnel)
        End If
    End Sub
    Public Sub New()
        Tunnels = New List(Of Tunnel)()
    End Sub
End Class


Public Class Tunnel
    Public Property Name As String
    Public Property Rings As BindingList(Of Ring)
    Public Property Diameter As Double = 0D
    Public Property chainageStart As Integer = 0
    Public Property directionPositive As Boolean


    Public Function AddRing(name As String, Optional chainage As Double = 0D) As Ring
        If Rings.Any(Function(r) r.Name = name) Then
            Return Nothing
        End If

        Dim newRing As New Ring() With {
        .Name = name,
        .Chainage = chainage
    }

        Rings.Add(newRing)
        Return newRing
    End Function

    Public Sub New()
        Rings = New BindingList(Of Ring)()
    End Sub
End Class

Public Class Ring
    Public Property Prisms As BindingList(Of Prism)
    Private _arrayItems As Integer = 2

    Public Property ArrayItems As Integer
        Get
            Return _arrayItems
        End Get
        Set(value As Integer)
            _arrayItems = value
        End Set
    End Property

    Public Property Chainage As Double
    Public Property Name As String
    <JsonIgnore>
    Public ReadOnly Property DisplayText As String
        Get
            Dim count = If(Prisms Is Nothing, 0, Prisms.Count)
            Return $"{Name} – {ArrayItems} points"
        End Get
    End Property

    Public Sub New()
        Prisms = New BindingList(Of Prism)()
    End Sub
End Class

Public Class Prism
    Public Property Name As String
    Public Property ID As Integer
    Public Property Coordinate As Coordinate
End Class
Public Class Coordinate
    Public Property Easting As Decimal = 0D
    Public Property Northing As Decimal = 0D
    Public Property Height As Decimal = 0D
End Class
