Public Class Fm_Points
    Public Project As ProjectData = Fm_main.Config.Projects(Fm_main.Config.ActiveProject)

    'Public ReadOnly PrismButtons As New List(Of Button) From {Btn_P1, Btn_P2, Btn_P3, Btn_P4, Btn_P5, Btn_P6, Btn_P7, Btn_P8}

    Public ReadOnly PrismButtons As New List(Of Button)
    Public ReadOnly PrismNames As New List(Of TextBox)
    Private ReadOnly PrismToolTip As New ToolTip()


    Private Sub Fm_Points_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        ' Initialise button list AFTER InitializeComponent
        PrismButtons.AddRange({Btn_P1, Btn_P2, Btn_P3, Btn_P4, Btn_P5, Btn_P6, Btn_P7, Btn_P8})
        PrismNames.AddRange({TB_Name1, TB_Name2, TB_Name3, TB_Name4, TB_Name5, TB_Name6, TB_Name7, TB_Name8})

        ' Wire button click events
        For i = 0 To PrismButtons.Count - 1
            PrismButtons(i).Tag = i
            'AddHandler PrismButtons(i).MouseClick, AddressOf PrismButton_Click
            AddHandler PrismButtons(i).MouseDown, AddressOf PrismButton_Click
        Next

        ' Project‑level points
        Lbx_Points.DataSource = Project.Prisms
        Lbx_Points.DisplayMember = "Name"

        ' Tunnels
        cbx_TunnelName.DataSource = Project.Tunnels
        cbx_TunnelName.DisplayMember = "Name"
        Lbx_Points_SelectedIndexChanged(sender, e)

    End Sub

    Private Sub cbx_TunnelName_SelectedIndexChanged(sender As Object, e As EventArgs) _
    Handles cbx_TunnelName.SelectedIndexChanged

        If cbx_TunnelName.SelectedIndex < 0 Then Exit Sub
        cbx_RingName.DataSource = Project.Tunnels(cbx_TunnelName.SelectedIndex).Rings
        cbx_RingName.DisplayMember = "RingName"
        Project.ActiveTunnelID = cbx_TunnelName.SelectedIndex
    End Sub

    Private Sub cbx_RingName_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cbx_RingName.SelectedIndexChanged
        Project.Tunnels(cbx_TunnelName.SelectedIndex).ActiveRingID = cbx_RingName.SelectedIndex
        RefreshRingDisplay()
    End Sub
    Private Sub RefreshRingDisplay()

        If cbx_TunnelName.SelectedIndex < 0 OrElse cbx_RingName.SelectedIndex < 0 Then Exit Sub
        Dim Tunnel = Project.Tunnels(Project.ActiveTunnelID)
        Dim Ring = Tunnel.Rings(Tunnel.ActiveRingID)

        Dim itemCount = Math.Max(0, Ring.ArrayItems + 3)
        itemCount = Math.Min(itemCount, PrismButtons.Count)

        ' Image
        Dim img = My.Resources.ResourceManager.GetObject($"Tunnel_Convergence_{itemCount}")
        PB_TunnelArray.Image = TryCast(img, Image)

        ' Buttons
        For i = 0 To PrismButtons.Count - 1
            PrismButtons(i).Visible = (i < itemCount)
            PrismNames(i).Text = If(i < ring.Prisms.Count AndAlso ring.Prisms(i) IsNot Nothing, ring.Prisms(i).Name, "")
        Next

        Dim assignedCount = Ring.Prisms.Where(Function(p) p IsNot Nothing AndAlso p.Assigned).Count()
        Dim isComplete As Boolean = (assignedCount = itemCount)

        For i = 0 To PrismButtons.Count - 1

            PrismButtons(i).Visible = (i < itemCount)

            ' Set name
            PrismNames(i).Text = If(i < Ring.Prisms.Count AndAlso Ring.Prisms(i) IsNot Nothing, Ring.Prisms(i).Name, "")

            ' Default colour
            PrismButtons(i).BackColor = Color.Black

            ' If assigned → red
            If i < Ring.Prisms.Count AndAlso Ring.Prisms(i) IsNot Nothing AndAlso Ring.Prisms(i).Assigned Then
                PrismButtons(i).BackColor = Color.Red
            End If

            ' If ALL assigned → override to green
            If isComplete AndAlso i < itemCount Then
                PrismButtons(i).BackColor = Color.Green
                'If Complete Then Create the point and add all details

                Dim result = FitCircle3D(ring.Prisms.Where(Function(p) p.Point_ID <> 0).ToList())

                ' Example: store results
                Ring.RingCentre.Coordinate = result.Center
                Ring.ComputedRadius = result.Radius
                Ring.ComputedStdDev = result.StdDev

                'Ring.Coordinate = New Coordinate With {.Easting = result.Center.Easting,
                '    .Northing = result.Center.Northing,
                '                                                                .Height = result.Center.Height
                '                                                               }

            End If
        Next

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



    Private Sub TextBox1_TextChanged(sender As Object, e As EventArgs) Handles tb_AllPointsFilter.TextChanged
        Dim assignedIds = Project.Tunnels _
    .SelectMany(Function(t) t.Rings) _
    .SelectMany(Function(r) r.Prisms) _
    .Where(Function(p) p IsNot Nothing AndAlso p.Point_ID.HasValue AndAlso p.Point_ID.Value <> 0) _
    .Select(Function(p) p.Point_ID.Value) _
    .ToHashSet()

        'Dim assignedIds = Project.Tunnels.SelectMany(Function(t) t.Rings).SelectMany(Function(r) r.Prisms) _
        '                                 .Where(Function(p) p IsNot Nothing AndAlso p.Point_ID <> 0).Select(Function(p) p.Point_ID).ToHashSet()

        Dim filterText As String = tb_AllPointsFilter.Text

        Dim filteredList = Project.Prisms.Where(Function(p)
                                                    If assignedIds.Contains(p.Point_ID) Then Return False

                                                    If String.IsNullOrEmpty(p.Name) Then Return False

                                                    Return p.Name.IndexOf(filterText, StringComparison.OrdinalIgnoreCase) >= 0
                                                End Function).ToList()

        ' Update ListBox
        Lbx_Points.DataSource = Nothing
        Lbx_Points.DataSource = filteredList
        Lbx_Points.DisplayMember = "Name"
        Lbx_Points.ClearSelected()
        LL_Clear.Visible = (tb_AllPointsFilter.TextLength > 0)
    End Sub
    Sub PrismButton_Click(sender As Object, e As MouseEventArgs)

        Dim btn = CType(sender, Button)
        Dim index As Integer = CInt(btn.Tag)
        Dim Tunnel = Project.Tunnels(Project.ActiveTunnelID)
        Dim Ring = Tunnel.Rings(cbx_RingName.SelectedIndex)

        Select Case e.Button 'Assign
            Case MouseButtons.Left
                If Lbx_Points.SelectedItem Is Nothing Then Exit Sub
                Dim newPrism As Prism = CType(Lbx_Points.SelectedItem, Prism)
                ' Unassign old prism
                If ring.Prisms.Count > index AndAlso ring.Prisms(index) IsNot Nothing Then
                    Dim old As Prism

                    Try
                        old = Project.Prisms.FirstOrDefault(Function(p) p.Point_ID = ring.Prisms(index).Point_ID)
                    Catch ex As Exception

                    End Try
                    If old IsNot Nothing Then old.Assigned = False
                End If

                ' Ensure list size
                While ring.Prisms.Count <= index
                    ring.Prisms.Add(New Prism())
                End While

                ' Assign new prism
                ring.Prisms(index) = newPrism
                newPrism.Assigned = True

                ' ✅ Set button red
                btn.BackColor = Color.Green

                Ring.RecalculateIfComplete()
                If Tunnel.Rings.Count > 1 AndAlso Tunnel.Rings(0).Coordinate IsNot Nothing AndAlso Ring.Coordinate IsNot Nothing Then
                    If Tunnel.ActiveRingID = 0 Then
                        Ring.Chainage = Tunnel.ChainageStart
                    Else
                        If Tunnel.directionPositive Then
                            Ring.Chainage = Tunnel.Rings(Tunnel.ActiveRingID - 1).Chainage + Vector3D(Tunnel.Rings(Tunnel.ActiveRingID - 1).Coordinate, Ring.Coordinate)
                        Else
                            Ring.Chainage = Tunnel.Rings(Tunnel.ActiveRingID - 1).Chainage - Vector3D(Tunnel.Rings(Tunnel.ActiveRingID - 1).Coordinate, Ring.Coordinate)
                        End If
                    End If
                End If

            Case MouseButtons.Right 'remove
                If ring.Prisms.Count > index AndAlso ring.Prisms(index) IsNot Nothing Then

                    Dim old = Project.Prisms.FirstOrDefault(Function(p) p.Point_ID = ring.Prisms(index).Point_ID)
                    If old IsNot Nothing Then old.Assigned = False

                    ' Remove or clear the slot
                    ring.Prisms(index) = Nothing
                    ' ✅ Set button red
                    btn.BackColor = Color.Black
                    Ring.RecalculateIfComplete()
                End If
        End Select
        Me.Refresh()


        ' ✅ Update UI
        TextBox1_TextChanged(sender, EventArgs.Empty)
        RefreshRingDisplay()

    End Sub
    Public Function Vector3D(StartPoint As Coordinate, EndPoint As Coordinate) As Double
        Dim dE As Double
        Dim dN As Double
        Dim dH As Double

        dE = EndPoint.Easting - StartPoint.Easting
        dN = EndPoint.Northing - StartPoint.Northing
        dH = EndPoint.Height - StartPoint.Height

        Vector3D = PythagAB(PythagAB(dE, dN), dH)
        Return Vector3D

    End Function

    Private Sub Lbx_Points_SelectedIndexChanged(sender As Object, e As EventArgs) Handles Lbx_Points.SelectedIndexChanged
        If cbx_TunnelName.SelectedIndex = -1 OrElse cbx_RingName.SelectedIndex = -1 Then Exit Sub
        RefreshRingDisplay()
    End Sub

    Private Sub LB_RingPrisms_DrawItem(sender As Object, e As DrawItemEventArgs)
        If e.Index < 0 Then Exit Sub

        Dim lb As ListBox = DirectCast(sender, ListBox)
        Dim prism As Prism = DirectCast(lb.Items(e.Index), Prism)

        Dim isSelected As Boolean =
        (e.State And DrawItemState.Selected) = DrawItemState.Selected AndAlso
        lb.Focused

        ' Simulated transparent background
        Dim backColor As Color =
        If(isSelected, lb.Parent.BackColor, lb.BackColor)

        Using backBrush As New SolidBrush(backColor)
            e.Graphics.FillRectangle(backBrush, e.Bounds)
        End Using

        ' Red text only after click (focus)
        Dim textColor As Color =
        If(isSelected, Color.Red, lb.ForeColor)

        TextRenderer.DrawText(
        e.Graphics,
        prism.Name,
        e.Font,
        e.Bounds,
        textColor,
        TextFormatFlags.Left Or TextFormatFlags.VerticalCenter)

        e.DrawFocusRectangle()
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

    'Private Sub Btn_P1_Click(sender As Object, e As EventArgs) Handles Btn_P1.DoubleClick
    '    Dim SelectedPrism As Prism = Project.Tunnels(cbx_TunnelName.SelectedIndex).Rings(cbx_RingName.SelectedIndex).Prisms(0)

    '    If selectedPrism Is Nothing Then Exit Sub
    '    selectedPrism.Assigned = False
    '    Dim Blank As New Prism
    '    Project.Tunnels(cbx_TunnelName.SelectedIndex).Rings(cbx_RingName.SelectedIndex).Prisms(0) = Blank
    '    TextBox1_TextChanged(sender, e)
    '    RefreshRingDisplay()

    'End Sub

    Private Sub LL_Clear_LinkClicked(sender As Object, e As LinkLabelLinkClickedEventArgs) Handles LL_Clear.LinkClicked
        tb_AllPointsFilter.Clear()
    End Sub
End Class