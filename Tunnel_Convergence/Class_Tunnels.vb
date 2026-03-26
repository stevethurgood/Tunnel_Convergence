Public Class ProjectData
    Public Property Name As String
    Public Property Hosatname As String
    Public Property GeoMoSProject As String
    Public Property Tunnels As List(Of Tunnel)
End Class

Public Class Tunnel
    Public Property Name As String
    Public Property Rings As List(Of Ring)
    Public Property Diameter As Double
End Class

Public Class Ring
    Public Property Points As List(Of points)
    Public Property Chainage As Double
    Public Property Name As String
End Class

Public Class Points
    Public Property Name As String
    Public Property ID As Integer
    Public Property Coordinate As Coordinate
End Class
Public Class Coordinate
    Public Property Easting As Decimal = 0D
    Public Property Northing As Decimal = 0D
    Public Property Height As Decimal = 0D
End Class
