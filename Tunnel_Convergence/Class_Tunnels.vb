Imports System.ComponentModel
Imports System.Data.SqlClient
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
    <JsonIgnore>
    Public Property ActiveTunnelID As Integer
    Public Property Hostname As String
    Public Property GeoMoS_Project As String
    Public Property OverwriteVirtualSensors As Boolean = True
    Public Property DataAge As Double = 6.0
    <JsonIgnore>
    Public Property GeoMoS_Status As Boolean = True
    Private _Connection As String
    <JsonIgnore>
    Public ReadOnly Property Connection As String
        Get
            If String.IsNullOrEmpty(_Connection) Then
                _Connection = "Data Source=" & Hostname & ";user=geomos_admin2;password=geomos_admin_2006;Initial Catalog=" & GeoMoS_Project
            End If
            Return _Connection
        End Get
    End Property
    Private _ProjectPath As String
    <JsonIgnore>
    Public ReadOnly Property ProjectPath As String
        Get
            If String.IsNullOrEmpty(_ProjectPath) Then
                _ProjectPath = "C:\Leica Geosystems\GeoMoS\Projects\" & GeoMoS_Project & "\"
            End If
            Return _ProjectPath
        End Get
    End Property
    Public Property Tunnels As BindingList(Of Tunnel)
    Public Function AddTunnel(Name As String, chainageStart As Integer, directionPositive As Boolean) As Tunnel
        If Not Tunnels.Any(Function(t) t.Name = Name) Then
            Dim newTunnel As New Tunnel() With {
                .Name = Name,
                .chainageStart = chainageStart,
                .directionPositive = directionPositive
                }
            Tunnels.Add(newTunnel)
            Return newTunnel

        End If
    End Function
    <JsonIgnore>
    Public Property Prisms As List(Of Prism)
    Public Sub New()
        Tunnels = New BindingList(Of Tunnel)()
        Prisms = New List(Of Prism)
    End Sub

    Public Sub LoadPrisms()
        Prisms.Clear()

        Using conn As New SqlConnection(Connection)
            Using Command As New SqlCommand("SELECT" & vbCrLf &
                                        "    p.[ID]," & vbCrLf &
                                        "    p.[Name]," & vbCrLf &
                                        "    c.[Easting]," & vbCrLf &
                                        "    c.[Northing]," & vbCrLf &
                                        "    c.[Height]" & vbCrLf &
                                        "FROM [Points] p JOIN [Coordinates] c ON p.[ID] = c.[Point_ID]" & vbCrLf &
                                        "WHERE c.[Type] = 1", conn)
                conn.Open()

                Using reader As SqlDataReader = Command.ExecuteReader()
                    While reader.Read()
                        Dim prism As New Prism With {.Point_ID = reader.GetInt32(reader.GetOrdinal("ID")),
                                                     .Name = reader.GetString(reader.GetOrdinal("Name")),
                                                     .Coordinate = New Coordinate With {.Easting = reader.GetDouble(reader.GetOrdinal("Easting")),
                                                                                        .Northing = reader.GetDouble(reader.GetOrdinal("Northing")),
                                                                                        .Height = reader.GetDouble(reader.GetOrdinal("Height"))}}
                        Prisms.Add(prism)
                    End While
                End Using
            End Using
        End Using
    End Sub
End Class


Public Class Tunnel
    Public Property Name As String
    <JsonIgnore>
    Public Property ActiveRingID As Integer
    Public Property ChainageStart As Double = 0D
    Public Property ChainageInterval As Double = 10D
    Public Property DirectionPositive As Boolean
    Public Property Export As Boolean = True
    Public Property Rings As BindingList(Of Ring)
    Public Function AddRing(RingName As String, NumberOfPoints As Integer) As Ring
        If Rings.Any(Function(r) r.RingName = RingName) Then
            Return Nothing
        End If

        Dim newRing As New Ring() With {.RingName = RingName,
                                        .ArrayItems = NumberOfPoints}

        Rings.Add(newRing)
        'For p = 0 To NumberOfPoints
        '    newRing.Prisms.AddNew()
        'Next
        Return newRing
    End Function

    Public Sub New()
        Rings = New BindingList(Of Ring)()
        AddHandler Rings.ListChanged, AddressOf Rings_ListChanged
    End Sub
    Private Sub Rings_ListChanged(sender As Object, e As ComponentModel.ListChangedEventArgs)

        If e.ListChangedType = ComponentModel.ListChangedType.ItemAdded Then

            Dim r = Rings(e.NewIndex)

            If r IsNot Nothing Then
                r.WireEvents()
            End If

        End If

    End Sub

End Class

Public Class Ring
    Public Property RingName As String
    Public Property Chainage As Double
    Public Property Point_ID As Integer?
    Public ReadOnly Property Coordinate As Coordinate
        Get
            Return If(IsComputed, RingCentre.Coordinate, DefinedCenter)
        End Get
    End Property
    <JsonIgnore>
    Public ReadOnly Property Radius As Double
        Get
            Return If(IsComputed, ComputedRadius, DefinedRadius)
        End Get
    End Property
    <JsonIgnore>
    Public ReadOnly Property StdDevRadius As Double
        Get
            Return If(IsComputed, ComputedStdDev, 0)
        End Get
    End Property
    Public Property LocalBearing As Double
    Public Property Export As Boolean = True
    <JsonIgnore>
    Public Property IsComputed As Boolean = True
    <JsonIgnore>
    Public Property CreateNew As Boolean = True
    Public Property Prisms As BindingList(Of Prism)
    Private _arrayItems As Integer = 2
    <JsonIgnore>
    Public Property ArrayItems As Integer
        Get
            Return _arrayItems
        End Get
        Set(value As Integer)
            If value < 0 Then value = 0
            If _arrayItems = value Then Exit Property
            _arrayItems = value
            EnsurePrismCount()
        End Set
    End Property


    <JsonIgnore>
    Public Property RingCentre As Prism = New Prism
    <JsonIgnore>
    Public ReadOnly Property DisplayText As String
        Get
            Return $"{RingName} – {ArrayItems} points"
        End Get
    End Property

    ' ✅ Computed results
    '<JsonIgnore>
    'Public Property ComputedCenter As Coordinate = New Coordinate()
    <JsonIgnore>
    Public Property ComputedRadius As Double = 0.0
    <JsonIgnore>
    Public Property ComputedStdDev As Double = 0.0

    ' ✅ Defined values (when user overrides)
    <JsonIgnore>
    Public Property DefinedCenter As Coordinate = New Coordinate()
    <JsonIgnore>
    Public Property DefinedRadius As Double = 0.0





    Public Sub New()
        Prisms = New BindingList(Of Prism)()
        'EnsurePrismCount()
        AddHandler Prisms.ListChanged, AddressOf Prisms_ListChanged
    End Sub

    Private Sub Prisms_ListChanged(sender As Object, e As ComponentModel.ListChangedEventArgs)
        If e.ListChangedType = ComponentModel.ListChangedType.ItemAdded Then
            Dim p = Prisms(e.NewIndex)

            If p?.Coordinate IsNot Nothing Then
                AddHandler p.Coordinate.PropertyChanged, AddressOf CoordinateChanged
            End If
        End If

    End Sub

    Private Sub EnsurePrismCount()
        While Prisms.Count < _arrayItems + 3
            Prisms.Add(New Prism())
        End While

        While Prisms.Count > _arrayItems + 3
            Prisms.RemoveAt(Prisms.Count - 1)
        End While
    End Sub

    Public Sub RecalculateIfComplete()
        Fm_main.Btn_Calculations.Enabled = False
        Fm_main.Btn_Export.Enabled = False

        ' Fail fast if list is missing, empty, or not fully assigned
        If Prisms Is Nothing OrElse Not Prisms.Any() OrElse Not Prisms.All(Function(p) p IsNot Nothing AndAlso p.Assigned) Then
            RingCentre.Coordinate = Nothing
            ComputedRadius = Nothing
            ComputedStdDev = Nothing
            Return
        End If

        ' Continue only if safe
        Dim valid = Prisms.Where(Function(p) p.Point_ID.HasValue AndAlso p.Point_ID <> 0).ToList()

        ' Define your own “complete” rule
        If valid.Count < 3 Then Exit Sub

        Dim result = FitCircle3D(valid)

        RingCentre.Coordinate = result.Center
        ComputedRadius = result.Radius
        ComputedStdDev = result.StdDev

        Fm_main.Btn_Calculations.Enabled = True
        Fm_main.Btn_Export.Enabled = True

    End Sub
    Public Sub ComputeChainage(tunnelStart As Double, directionPositive As Boolean)
        If directionPositive Then
            Chainage = tunnelStart + RingCentre.Coordinate.Easting
        Else
            Chainage = tunnelStart - RingCentre.Coordinate.Easting
        End If
    End Sub

    Public Shared Function FitCircle3D(points As List(Of Prism)) As (Center As Coordinate, Radius As Double, StdDev As Double)

        Dim n = points.Count
        If n < 3 Then Throw New Exception("Need at least 3 points")

        ' -----------------------------
        ' 1. Compute centroid
        ' -----------------------------
        Dim cx = points.Average(Function(p) CDbl(p.Coordinate.Easting))
        Dim cy = points.Average(Function(p) CDbl(p.Coordinate.Northing))
        Dim cz = points.Average(Function(p) CDbl(p.Coordinate.Height))

        ' -----------------------------
        ' 2. Translate points to origin
        ' -----------------------------
        Dim pts = points.Select(Function(p) New With {
            .X = CDbl(p.Coordinate.Easting) - cx,
            .Y = CDbl(p.Coordinate.Northing) - cy,
            .Z = CDbl(p.Coordinate.Height) - cz
        }).ToList()

        ' -----------------------------
        ' 3. Fit plane (simple normal via cross products)
        ' (Approximation: assume near-planar)
        ' -----------------------------
        Dim v1 = pts(1)
        Dim v2 = pts(2)

        Dim nx = v1.Y * v2.Z - v1.Z * v2.Y
        Dim ny = v1.Z * v2.X - v1.X * v2.Z
        Dim nz = v1.X * v2.Y - v1.Y * v2.X

        Dim norm = Math.Sqrt(nx * nx + ny * ny + nz * nz)
        nx /= norm : ny /= norm : nz /= norm

        ' -----------------------------
        ' 4. Define local 2D axes
        ' -----------------------------
        Dim ux = v1.X : Dim uy = v1.Y : Dim uz = v1.Z
        Dim uNorm = Math.Sqrt(ux * ux + uy * uy + uz * uz)
        ux /= uNorm : uy /= uNorm : uz /= uNorm

        ' v = normal × u
        Dim vx = ny * uz - nz * uy
        Dim vy = nz * ux - nx * uz
        Dim vz = nx * uy - ny * ux

        ' -----------------------------
        ' 5. Project to 2D
        ' -----------------------------
        Dim pts2D = pts.Select(Function(p)
                                   Return New With {
                                       .x = p.X * ux + p.Y * uy + p.Z * uz,
                                       .y = p.X * vx + p.Y * vy + p.Z * vz
                                   }
                               End Function).ToList()

        ' -----------------------------
        ' 6. Circle fit (least squares)
        ' -----------------------------
        Dim sumX = pts2D.Sum(Function(p) p.x)
        Dim sumY = pts2D.Sum(Function(p) p.y)
        Dim sumX2 = pts2D.Sum(Function(p) p.x * p.x)
        Dim sumY2 = pts2D.Sum(Function(p) p.y * p.y)
        Dim sumXY = pts2D.Sum(Function(p) p.x * p.y)

        Dim sumX3 = pts2D.Sum(Function(p) p.x * p.x * p.x)
        Dim sumY3 = pts2D.Sum(Function(p) p.y * p.y * p.y)
        Dim sumX1Y2 = pts2D.Sum(Function(p) p.x * p.y * p.y)
        Dim sumX2Y1 = pts2D.Sum(Function(p) p.x * p.x * p.y)

        Dim Cn = n * sumX2 - sumX * sumX
        Dim Dn = n * sumXY - sumX * sumY
        Dim En = n * (sumX3 + sumX1Y2) - (sumX2 + sumY2) * sumX
        Dim Gn = n * sumY2 - sumY * sumY
        Dim Hn = n * (sumX2Y1 + sumY3) - (sumX2 + sumY2) * sumY

        Dim a = (En * Gn - Hn * Dn) / (Cn * Gn - Dn * Dn)
        Dim b = (Cn * Hn - Dn * En) / (Cn * Gn - Dn * Dn)

        ' Radius
        Dim r = Math.Sqrt((pts2D.Average(Function(p) (p.x - a) ^ 2 + (p.y - b) ^ 2)))

        ' -----------------------------
        ' 7. Convert centre back to 3D
        ' -----------------------------
        Dim centerX = cx + a * ux + b * vx
        Dim centerY = cy + a * uy + b * vy
        Dim centerZ = cz + a * uz + b * vz

        ' -----------------------------
        ' 8. Compute standard deviation
        ' -----------------------------
        Dim residuals = points.Select(Function(p)
                                          Dim dx = CDbl(p.Coordinate.Easting) - centerX
                                          Dim dy = CDbl(p.Coordinate.Northing) - centerY
                                          Dim dz = CDbl(p.Coordinate.Height) - centerZ
                                          Dim dist = Math.Sqrt(dx * dx + dy * dy + dz * dz)
                                          Return dist - r
                                      End Function).ToList()

        Dim stdDev = Math.Sqrt(residuals.Sum(Function(v) v * v) / (n - 1))

        Return (New Coordinate With {.Easting = centerX, .Northing = centerY, .Height = centerZ}, r, stdDev)

    End Function
    Public Sub WireEvents()

        ' Wire RingCentre
        If RingCentre?.Coordinate IsNot Nothing Then
            AddHandler RingCentre.Coordinate.PropertyChanged, AddressOf CoordinateChanged
        End If

        ' Wire all Prisms
        If Prisms IsNot Nothing Then
            For Each p In Prisms
                If p?.Coordinate IsNot Nothing Then
                    AddHandler p.Coordinate.PropertyChanged, AddressOf CoordinateChanged
                End If
            Next
        End If

    End Sub

    Private Sub CoordinateChanged(sender As Object, e As ComponentModel.PropertyChangedEventArgs)
        RecalculateIfComplete()
    End Sub

End Class

Public Class Prism

    <JsonIgnore>
    Public Property Assigned As Boolean = False

    Private _name As String
    Public Property Name As String
        Get
            Return _name
        End Get
        Set(value As String)
            _name = value

            ' Auto-update Assigned based on Name
            Assigned = Not String.IsNullOrWhiteSpace(value)
        End Set
    End Property

    Public Property Point_ID As Integer?
    Public Property Coordinate As Coordinate = New Coordinate()

End Class



Public Class Coordinate
    Implements INotifyPropertyChanged

    Private _easting As Double = 0D
    Public Property Easting As Double
        Get
            Return _easting
        End Get
        Set(value As Double)
            If _easting <> value Then
                _easting = value
                RaiseEvent PropertyChanged(Me, New PropertyChangedEventArgs(NameOf(Easting)))
            End If
        End Set
    End Property

    Private _northing As Double = 0D
    Public Property Northing As Double
        Get
            Return _northing
        End Get
        Set(value As Double)
            If _northing <> value Then
                _northing = value
                RaiseEvent PropertyChanged(Me, New PropertyChangedEventArgs(NameOf(Northing)))
            End If
        End Set
    End Property

    Private _height As Double = 0D
    Public Property Height As Double
        Get
            Return _height
        End Get
        Set(value As Double)
            If _height <> value Then
                _height = value
                RaiseEvent PropertyChanged(Me, New PropertyChangedEventArgs(NameOf(Height)))
            End If
        End Set
    End Property

    Public Event PropertyChanged As PropertyChangedEventHandler Implements INotifyPropertyChanged.PropertyChanged

End Class
