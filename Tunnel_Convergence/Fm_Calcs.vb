Imports System.ComponentModel

Public Class Fm_Calcs
    Public Property SQLquery As String

    Public Project As ProjectData = Fm_main.Config.Projects(Fm_main.Config.ActiveProject)
    Public Tunnel As Tunnel = Project.Tunnels(Project.ActiveTunnelID)
    Public Rings As BindingList(Of Ring) = Tunnel.Rings
    Public Ring As Ring = Rings(Tunnel.ActiveRingID)
    Private _isLoaded As Boolean = False
    Private _lastSelectedIndex As Integer = -1

    Private Sub Fm_Calcs_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        _isLoaded = False
        ' Tunnels
        cbx_TunnelName.DataSource = Project.Tunnels
        cbx_TunnelName.DisplayMember = "Name"
        cbx_TunnelName.Enabled = (Project.Tunnels.Count >= 2)

        'LB_PointList.DataSource = Project.Prisms
        'LB_PointList.DisplayMember = "Name"
        'LB_PointList.ValueMember = "Point_ID"
        _isLoaded = True
    End Sub

    Private Sub cbx_TunnelName_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cbx_TunnelName.SelectedIndexChanged
        If cbx_TunnelName.SelectedIndex < 0 Then Exit Sub

        UpdateRingCombo()
    End Sub
    Private Sub UpdateRingCombo()

        If cbx_TunnelName.SelectedIndex < 0 Then
            cbx_RingName.DataSource = Nothing
            cbx_RingName.Enabled = False
            Exit Sub
        End If


        cbx_RingName.DataSource = Nothing   ' ✅ important (same fix as before)
        cbx_RingName.DataSource = Rings
        cbx_RingName.DisplayMember = "RingName"

        cbx_RingName.Enabled = (Rings.Count >= 2)

    End Sub
    Private isUpdatingUI As Boolean = False

    Private Sub cbx_RingName_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cbx_RingName.SelectedIndexChanged

        If cbx_TunnelName.SelectedIndex < 0 OrElse cbx_RingName.SelectedIndex < 0 Then Exit Sub
        Tunnel.ActiveRingID = cbx_RingName.SelectedIndex

        ' ✅ Prevent event loop
        isUpdatingUI = True
        RB_Computed.Checked = Ring.IsComputed
        RB_Computed_CheckedChanged(sender, e)
        'RB_CreateNew.Checked = Ring.CreateNew


        isUpdatingUI = False
        'check if centre point exisits in geomos points list

        Dim Existing = Project.Prisms.FirstOrDefault(Function(p) p.Name = Ring.RingName)

        If Existing IsNot Nothing Then
            Ring.RingCentre.Point_ID = Existing.Point_ID
            PB_Found.Image = My.Resources.Resources._TRUE
        Else
            PB_Found.Image = My.Resources.Resources._FALSE
        End If
    End Sub
    Function IsGeoMoSactive(ProjectName As String) As Boolean
        SQLquery = "SELECT " & vbCrLf _
                 & "      CASE " & vbCrLf _
                 & "        WHEN 'STOPPED' = [StringValue]  THEN 0" & vbCrLf _
                 & "        ELSE 1" & vbCrLf _
                 & "    END AS [Status] " & vbCrLf _
                 & "FROM [Settings] " & vbCrLf _
                 & "WHERE [Category]='SequenceManager' AND [Key] ='MeasurementStatus'"

        Return SQLvalue(Project.Connection, SQLquery)
    End Function

    Private Sub RB_Defined_CheckedChanged(sender As Object, e As EventArgs) Handles RB_Defined.CheckedChanged
        GB_Coordinate.Enabled = RB_Defined.Checked
        If RB_Defined.Checked Then TB_Radius.Text = "0.000"
    End Sub
    Public Sub OnDisplayed()
        Dim TunnelID = Project.ActiveTunnelID
        cbx_TunnelName.SelectedIndex = -1
        cbx_TunnelName.SelectedIndex = TunnelID
        Try
            Dim RingID = Project.Tunnels(Project.ActiveTunnelID).ActiveRingID
            cbx_RingName.SelectedIndex = -1
            cbx_RingName.SelectedIndex = RingID
        Catch ex As Exception
            cbx_RingName.Enabled = False
        End Try
        cbx_TunnelName.Enabled = (Project.Tunnels.Count >= 2)
        cbx_RingName.Enabled = (Project.Tunnels(Project.ActiveTunnelID).Rings.Count >= 2)
    End Sub

    Public Function FitCircle3D(points As List(Of Prism)) As (Center As Coordinate, Radius As Double, StdDev As Double)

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

    Private Sub RB_Computed_CheckedChanged(sender As Object, e As EventArgs) Handles RB_Computed.CheckedChanged

        'Ring.IsComputed = RB_Computed.Checked
        'If RB_Computed.Checked Then

        ' At the call site
        Dim result = FitCircle3D(DirectCast(Ring.Prisms, IEnumerable(Of Prism)).Where(Function(p) p.Point_ID <> 0).ToList())

            ' Example: store results
            Ring.RingCentre.Coordinate = result.Center
            Ring.ComputedRadius = result.Radius
            Ring.ComputedStdDev = result.StdDev
        'End If

        'If ring.Point Is Nothing Then ring.Point = New Prism()

        NUD_East.Value = Ring.Coordinate.Easting
        NUD_North.Value = Ring.Coordinate.Northing
        NUD_Height.Value = Ring.Coordinate.Height
        NUD_Radius.Value = Ring.ComputedRadius
        TB_Radius.Text = Ring.ComputedStdDev.ToString("F3")
        GB_Coordinate.Enabled = Not RB_Computed.Checked
    End Sub

    Private Sub NUD_East_ValueChanged(sender As Object, e As EventArgs) Handles NUD_East.ValueChanged
        Ring.Coordinate.Easting = NUD_East.Value
    End Sub

    Private Sub NUD_North_ValueChanged(sender As Object, e As EventArgs) Handles NUD_North.ValueChanged
        Ring.Coordinate.Northing = NUD_North.Value
    End Sub

    Private Sub NUD_Height_ValueChanged(sender As Object, e As EventArgs) Handles NUD_Height.ValueChanged
        Ring.Coordinate.Height = NUD_Height.Value
    End Sub

    Private Sub NUD_Radius_ValueChanged(sender As Object, e As EventArgs) Handles NUD_Radius.ValueChanged
        Ring.DefinedRadius = NUD_Radius.Value
    End Sub
    'Private Sub LB_PointList_SelectedIndexChanged(sender As Object, e As EventArgs)
    '    If Not _isLoaded Then Exit Sub

    '    If LB_PointList.SelectedIndex = _lastSelectedIndex Then Exit Sub
    '    _lastSelectedIndex = LB_PointList.SelectedIndex
    '    UpdateSelection()

    'End Sub

    'Private Sub UpdateSelection()
    '    If LB_PointList.SelectedItem Is Nothing Then Exit Sub
    '    Ring.Point_ID = CType(LB_PointList.SelectedItem, Prism).Point_ID
    'End Sub

    'Private Sub LB_PointList_MouseClick(sender As Object, e As MouseEventArgs)

    '    If LB_PointList.SelectedIndex = _lastSelectedIndex Then Exit Sub
    '    _lastSelectedIndex = LB_PointList.SelectedIndex

    '    UpdateSelection()
    'End Sub

    Private Sub TB_CentroidText_TextChanged(sender As Object, e As EventArgs) Handles TB_CentroidText.TextChanged

    End Sub
End Class