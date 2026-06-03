Public Class Fm_Calcs
    Public Property SQLquery As String

    Public Project As ProjectData = Fm_main.Config.Projects(Fm_main.Config.ActiveProject)

    Private Sub Fm_Calcs_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' Tunnels
        cbx_TunnelName.DataSource = Project.Tunnels
        cbx_TunnelName.DisplayMember = "Name"
        cbx_TunnelName.Enabled = (Project.Tunnels.Count >= 2)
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

        Dim rings = Project.Tunnels(cbx_TunnelName.SelectedIndex).Rings

        cbx_RingName.DataSource = Nothing   ' ✅ important (same fix as before)
        cbx_RingName.DataSource = rings
        cbx_RingName.DisplayMember = "Name"

        cbx_RingName.Enabled = (rings.Count >= 2)

    End Sub
    Private isUpdatingUI As Boolean = False

    Private Sub cbx_RingName_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cbx_RingName.SelectedIndexChanged

        If cbx_TunnelName.SelectedIndex < 0 OrElse cbx_RingName.SelectedIndex < 0 Then Exit Sub
        Project.Tunnels(Project.ActiveTunnelID).ActiveRingID = cbx_RingName.SelectedIndex
        Dim Tunnel = Project.Tunnels(Project.ActiveTunnelID)
        Dim Ring = Tunnel.Rings(Tunnel.ActiveRingID)

        ' ✅ Prevent event loop
        isUpdatingUI = True
        RB_Computed.Checked = True
        RB_Computed_CheckedChanged(sender, e)
        isUpdatingUI = False
        'check if centre point exisits in geomos points list

        Dim CentreName As String = Ring.Name & "_Center"
        Dim Existing = Project.Prisms.FirstOrDefault(Function(p) p.Name = CentreName)

        If Existing IsNot Nothing Then Ring.Point.Point_ID = Existing.Point_ID

        'create new point in GMM, but only if GMM project is not active, otherwise write XYZ for import
        'Ask, do you want to create points automaticallly (if so GeoMoS Monitor must be stopped) YES,
        'or write them to file and import to manually later NO
        'If IsGeoMoSactive(Project.GeoMoS_Project) Then
        '    Dim result As DialogResult = MessageBox.Show("Stop GeoMoS Monitor!!!", "Unable to complete", MessageBoxButtons.RetryCancel, MessageBoxIcon.Exclamation)
        '    Select Case result
        '        Case DialogResult.Retry
        '            Dim NewPrism As New Prism()

        '            ' Assign values
        '            NewPrism.Name = CentreName
        '            NewPrism.Coordinate = Ring.Coordinate

        '            ' Create / get Point_ID (assuming your function returns it)
        '            AddAmmend_Point(CentreName, Ring.Coordinate, NewPrism.Point_ID)
        '            Existing.Point_ID = NewPrism.Point_ID

        '        Case DialogResult.Cancel
        '            Exit Sub
        '    End Select
        'Else

        '    Return
        'End If



        TB_CentreName.Text = cbx_RingName.SelectedItem.Name & "_Centre"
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
        GB_StdDev.Enabled = RB_Defined.Checked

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

        Dim ring = Project.Tunnels(cbx_TunnelName.SelectedIndex).Rings(cbx_RingName.SelectedIndex)
        ring.IsComputed = RB_Computed.Checked
        If RB_Computed.Checked Then

            Dim result = FitCircle3D(ring.Prisms.Where(Function(p) p.Point_ID <> 0).ToList())

            ' Example: store results
            ring.ComputedCenter = result.Center
            ring.ComputedRadius = result.Radius
            ring.ComputedStdDev = result.StdDev
        End If

        If ring.Point Is Nothing Then ring.Point = New Prism()

        Dim radius As Double
        Dim StdDev As Double

        If ring.IsComputed Then
            ring.Point.Coordinate = ring.ComputedCenter
            radius = ring.ComputedRadius
            StdDev = ring.ComputedStdDev
        Else
            ring.Point.Coordinate = ring.DefinedCenter
            radius = ring.DefinedRadius
            StdDev = 0
        End If

        NUD_East.Value = ring.Point.Coordinate.Easting
        NUD_North.Value = ring.Point.Coordinate.Northing
        NUD_Height.Value = ring.Point.Coordinate.Height
        NUD_Radius.Value = radius
        TB_Radius.Text = StdDev.ToString("F4")
    End Sub

    Private Sub NUD_East_ValueChanged(sender As Object, e As EventArgs) Handles NUD_East.ValueChanged
        Project.Tunnels(cbx_TunnelName.SelectedIndex).Rings(cbx_RingName.SelectedIndex).Point.Coordinate.Easting = NUD_East.Value
    End Sub

    Private Sub NUD_North_ValueChanged(sender As Object, e As EventArgs) Handles NUD_North.ValueChanged
        Project.Tunnels(cbx_TunnelName.SelectedIndex).Rings(cbx_RingName.SelectedIndex).Point.Coordinate.Northing = NUD_North.Value
    End Sub

    Private Sub NUD_Height_ValueChanged(sender As Object, e As EventArgs) Handles NUD_Height.ValueChanged
        Project.Tunnels(cbx_TunnelName.SelectedIndex).Rings(cbx_RingName.SelectedIndex).Point.Coordinate.Height = NUD_Height.Value
    End Sub

    Private Sub NUD_Radius_ValueChanged(sender As Object, e As EventArgs) Handles NUD_Radius.ValueChanged
        Project.Tunnels(cbx_TunnelName.SelectedIndex).Rings(cbx_RingName.SelectedIndex).DefinedRadius = NUD_Radius.Value
    End Sub
End Class