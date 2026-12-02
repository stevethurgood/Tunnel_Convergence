Imports System.Drawing.Drawing2D
Imports System.IO
Imports System.Net
Imports System.Net.NetworkInformation
Imports System.Reflection
Imports System.Security.Cryptography
Imports System.Text
Imports System.Windows.Forms.VisualStyles.VisualStyleElement

Public Class Fm_Export
    Public Project As ProjectData = Fm_main.Config.Projects(Fm_main.Config.ActiveProject)
    Private bsRings As New BindingSource()
    Private SQLquery As String

    Private Sub Fm_Export_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        CLB_TunnelName.DataSource = Project.Tunnels
        CLB_TunnelName.DisplayMember = "Name"

        For i = 0 To CLB_TunnelName.Items.Count - 1
            Dim Tunnel = CType(CLB_TunnelName.Items(i), Tunnel)
            CLB_TunnelName.SetItemChecked(i, Tunnel.Export)
        Next

        CLB_RingName.DataSource = bsRings
        CLB_RingName.DisplayMember = "RingName"
        tb_GeoMoS_Project.Text = Project.GeoMoS_Project

    End Sub

    Private Sub UpdateRingList()

        If CLB_TunnelName.SelectedIndex < 0 Then
            bsRings.DataSource = Nothing
            CLB_RingName.Enabled = False
            Exit Sub
        End If

        Dim selectedIndex = CLB_TunnelName.SelectedIndex
        Dim tunnel = Project.Tunnels(selectedIndex)

        bsRings.DataSource = tunnel.Rings

        ' ✅ Enable only if tunnel is checked
        CLB_RingName.Enabled = CLB_TunnelName.GetItemChecked(selectedIndex)

        ' ✅ Restore checked states from model
        For i = 0 To CLB_RingName.Items.Count - 1
            Dim ring = CType(CLB_RingName.Items(i), Ring)
            CLB_RingName.SetItemChecked(i, ring.Export)
        Next

        GB_VirtualSensor.Enabled = Project?.Tunnels?.Any(Function(t) t.Export AndAlso t.Rings?.Any(Function(r) r.Export)) = True

    End Sub

    Private Sub CLB_Tunnels_SelectedIndexChanged(sender As Object, e As EventArgs) Handles CLB_TunnelName.SelectedIndexChanged
        UpdateRingCombo()
        UpdateRingList()
    End Sub
    Private Sub CLB_Rings_CheckedChanged(sender As Object, e As ItemCheckEventArgs) Handles CLB_RingName.ItemCheck
        Dim clb = DirectCast(sender, CheckedListBox)
        Dim item = clb.Items(e.Index)

        Dim Tunnel = Project.Tunnels(CLB_TunnelName.SelectedIndex)
        Dim Ring = Project.Tunnels(CLB_TunnelName.SelectedIndex).Rings(e.Index)

        If e.NewValue = CheckState.Checked Then
            ' Item being ticked
            Ring.Export = True
        Else
            ' Item being unticked
            Ring.Export = False
        End If


        Dim hasChecked = CLB_TunnelName.CheckedItems.Count > 0

        Dim hasExportable = Project?.Tunnels?.Any(Function(t)
                                                      Dim hasRing = If(t.Rings IsNot Nothing, t.Rings.Any(Function(r) r.Export), False)
                                                      Return t.Export AndAlso hasRing
                                                  End Function) = True

        BeginInvoke(Sub()
                        GB_VirtualSensor.Enabled = hasChecked AndAlso hasExportable
                    End Sub)

    End Sub

    Private Sub CLB_Tunnels_CheckedChanged(sender As Object, e As ItemCheckEventArgs) Handles CLB_TunnelName.ItemCheck

        Dim clb = DirectCast(sender, CheckedListBox)
        Dim item = clb.Items(e.Index)

        Dim Tunnel = Project.Tunnels(e.Index)

        If e.NewValue = CheckState.Checked Then
            ' Item being ticked
            Tunnel.Export = True
        Else
            ' Item being unticked
            Tunnel.Export = False
        End If


        Dim hasChecked = CLB_TunnelName.CheckedItems.Count > 0

        Dim hasExportable = Project?.Tunnels?.Any(Function(t)
                                                      Dim hasRing = If(t.Rings IsNot Nothing, t.Rings.Any(Function(r) r.Export), False)
                                                      Return t.Export AndAlso hasRing
                                                  End Function) = True

        BeginInvoke(Sub()
                        GB_VirtualSensor.Enabled = hasChecked AndAlso hasExportable
                    End Sub)

    End Sub

    Private Sub UpdateRingCombo()

        If CLB_TunnelName.SelectedIndex < 0 Then
            CLB_RingName.DataSource = Nothing
            CLB_RingName.Enabled = False
            Exit Sub
        End If

        Dim rings = Project.Tunnels(CLB_TunnelName.SelectedIndex).Rings

        CLB_RingName.DataSource = Nothing   ' ✅ important (same fix as before)
        CLB_RingName.DataSource = rings
        CLB_RingName.DisplayMember = "RingName"

    End Sub
    Private Sub CLB_TunnelName_ItemCheck(sender As Object, e As ItemCheckEventArgs) Handles CLB_TunnelName.ItemCheck

        Dim tunnel = Project.Tunnels(e.Index)

        tunnel.Export = (e.NewValue = CheckState.Checked)

        ' Delay update until after check state changes
        Me.BeginInvoke(Sub()
                           UpdateRingList()
                       End Sub)

    End Sub
    Private Sub CLB_RingName_ItemCheck(sender As Object, e As ItemCheckEventArgs) Handles CLB_RingName.ItemCheck

        Dim ring = CType(CLB_RingName.Items(e.Index), Ring)

        ring.Export = (e.NewValue = CheckState.Checked)

    End Sub

    Private Sub RingCentreWrite()

        Dim GMMpath = Path.Combine("C:\Leica Geosystems\GeoMoS\Projects", Project.GeoMoS_Project, "ImportExport")
        CreateRecursiveFolders(GMMpath)

        Dim filePath = Path.Combine(GMMpath, "TunnelCentrePoints.csv")

        ' ✅ Overwrite check with Yes / No / Cancel
        If File.Exists(filePath) Then
            Dim overwrite = MessageBox.Show(Me,
            $"File already exists:{vbNewLine}{filePath}{vbNewLine}{vbNewLine}" &
            "Yes = Overwrite" & vbNewLine &
            "No = Cancel export" & vbNewLine &
            "Cancel = Open existing file",
            "Confirm Overwrite",
            MessageBoxButtons.YesNoCancel,
            MessageBoxIcon.Warning
        )

            Select Case overwrite
                Case DialogResult.Yes
                ' continue → overwrite

                Case DialogResult.No
                    Exit Sub ' cancel export

                Case DialogResult.Cancel
                    ' open existing file and exit
                    Process.Start("explorer.exe", $"/select,""{filePath}""")
                    Exit Sub
            End Select
        End If

        ' ✅ Write file
        Try
            Using sw As New StreamWriter(filePath)
                sw.WriteLine("Point_ID,Easting,Northing,Height")

                For Each tunnel In Project.Tunnels.Where(Function(t) t.Export)
                    For Each ring In tunnel.Rings.Where(Function(r) r.Export)
                        If ring.RingCentre Is Nothing Then Continue For

                        sw.WriteLine($"{ring.RingName}," &
                             $"{ring.RingCentre.Coordinate.Easting:F4}," &
                             $"{ring.RingCentre.Coordinate.Northing:F4}," &
                             $"{ring.RingCentre.Coordinate.Height:F4}")
                    Next
                Next
            End Using

        Catch ex As IOException
            MessageBox.Show(Me,
        $"Could not write file:{vbNewLine}{filePath}{vbNewLine}{vbNewLine}" &
        "The file is likely open in another application (e.g. Excel)." & vbNewLine &
        "Please close it and try again.",
        "File In Use",
        MessageBoxButtons.OK,
        MessageBoxIcon.Error
    )
            Exit Sub

        Catch ex As Exception
            MessageBox.Show(Me,
        $"Unexpected error:{vbNewLine}{ex.Message}",
        "Error",
        MessageBoxButtons.OK,
        MessageBoxIcon.Error
    )
            Exit Sub
        End Try

        ' ✅ Completion message
        Dim result = MessageBox.Show(Me,
        $"Check file in:{vbNewLine}[{Project.GeoMoS_Project}]/ImportExport{vbNewLine}{vbNewLine}Open the file?",
        "Export Complete",
        MessageBoxButtons.YesNo,
        MessageBoxIcon.Information
    )

        If result = DialogResult.Yes Then
            Process.Start("explorer.exe", GMMpath)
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

    Private Sub Fm_Export_VisibleChanged(sender As Object, e As EventArgs) Handles Me.VisibleChanged
        tb_GeoMoS_Project.Text = Project.GeoMoS_Project
    End Sub

    Private Sub nud_D_ValueChanged(sender As Object, e As EventArgs) Handles nud_D.ValueChanged
        If nud_D.Value = 0 AndAlso nud_H.Value = 0 AndAlso nud_M.Value = 0 Then nud_S.Minimum = 1

        If nud_D.Value = 7 Then
            nud_H.Value = 0
            nud_H.Enabled = False

            nud_M.Value = 0
            nud_M.Enabled = False

            nud_S.Minimum = 0
            nud_S.Value = 0
            nud_S.Enabled = False
        Else
            nud_H.Enabled = True
            nud_M.Enabled = True
            nud_S.Enabled = True
        End If
        tb_Age_UPDATE()
    End Sub


    Private Sub tb_Age_UPDATE()
        Project.DataAge = nud_D.Value * 24 + nud_H.Value + nud_M.Value / 60 + nud_S.Value / 3600
        tb_Age.Text = Project.DataAge.ToString("0.000000")
    End Sub

    Private Sub nud_S_ValueChanged(sender As Object, e As EventArgs) Handles nud_S.ValueChanged

        If nud_D.Value = 0 AndAlso nud_H.Value = 0 AndAlso nud_M.Value = 0 Then
            nud_S.Minimum = 1
        Else
            nud_S.Minimum = 0
        End If
        tb_Age_UPDATE()
    End Sub

    Private Sub nud_H_ValueChanged(sender As Object, e As EventArgs) Handles nud_H.ValueChanged
        If nud_D.Value = 0 AndAlso nud_H.Value = 0 AndAlso nud_M.Value = 0 Then
            nud_S.Minimum = 1
        Else
            nud_S.Minimum = 0
        End If
        tb_Age_UPDATE()
    End Sub

    Private Sub nud_M_ValueChanged(sender As Object, e As EventArgs) Handles nud_M.ValueChanged
        If nud_D.Value = 0 AndAlso nud_H.Value = 0 AndAlso nud_M.Value = 0 Then
            nud_S.Minimum = 1
        Else
            nud_S.Minimum = 0
        End If
        tb_Age_UPDATE()
    End Sub

    Private Sub BTN_CreateVS_Click(sender As Object, e As EventArgs) Handles BTN_CreateVS.Click
        Dim MessageText As New StringBuilder()
        Dim NewPoints As New List(Of String)
        Dim NewVS As New List(Of String)
        TB_Messages.Clear()
        Me.Refresh()



        Project.GeoMoS_Status = IsGeoMoSactive(Project.GeoMoS_Project)
        If Project.GeoMoS_Status AndAlso Not Debugger.IsAttached Then
            MessageBox.Show(Me,
                    "Cannot create virtual sensors while GeoMoS project is running. Please stop project and try again.",
                    "GeoMoS Monitor project is running:" & Project.GeoMoS_Project,
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                )
            Exit Sub
        End If
        If Not Fm_GeoMoS_Connection.Checknames() = True Then
            MessageBox.Show(Me,
                    "Cannot create virtual sensors. Please fix the issues with the point names and try again.",
                    "Mathematic symbols in point names",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                )
            Exit Sub
        End If

        SQLquery = IO.File.ReadAllText(IO.Path.Combine(Application.StartupPath, "GetBestFitCentre.sql"))
        SQLsend(Project.Connection, SQLquery)

        Dim PointIds = Project.Tunnels.SelectMany(Function(t) t.Rings) _
                                      .Where(Function(r) r.Export) _
                                      .SelectMany(Function(r) r.Prisms) _
                                      .Select(Function(p) p.Point_ID) _
                                      .ToList()

        For Each tunnel In Project.Tunnels
            If tunnel.Rings Is Nothing Then Continue For
            TB_Messages.AppendText($"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] Tunnel: {tunnel.Name}{Environment.NewLine}")
            For Each ring In tunnel.Rings
                Dim Origin As Prism
                Dim Direction As Prism

                Select Case ring.ArrayItems
                    Case 0
                        Origin = ring.Prisms(0)
                        Direction = ring.Prisms(2)
                    Case 1, 2, 4
                        Origin = ring.Prisms(1)
                        Direction = ring.Prisms(ring.ArrayItems + 1)
                    Case 3, 5
                        Origin = ring.Prisms(1)
                        Direction = ring.Prisms(ring.ArrayItems)
                End Select
                ring.LocalBearing = Bearing(Origin.Coordinate.Easting, Origin.Coordinate.Northing, Direction.Coordinate.Easting, Direction.Coordinate.Northing)
                If ring.Point_ID Is Nothing Then
                    'create new point and store point_id back to list
                    Dim RingPoint As New Prism With {.Name = ring.RingName,
                                                     .Coordinate = New Coordinate With {.Easting = ring.Coordinate.Easting,
                                                                                        .Northing = ring.Coordinate.Northing,
                                                                                        .Height = ring.Coordinate.Height}
                                                    }
                    CreatePointInGeoMoS(RingPoint)
                    ring.Point_ID = RingPoint.Point_ID
                    NewPoints.Add(ring.RingName)
                    ' theres an issue here when we don't have the point existing so no ID to update the ring with - need to re-think this bit

                End If
                PointIds.Add(ring.Point_ID)

            Next
        Next

        Dim Triplets As New List(Of String) From {"E", "N", "H"}
        Dim ObservationType As Integer
        Dim ShiftTypes As New List(Of String) From {"d", "a", "n"}
        Dim ShiftNumber As Integer

        'Alias update/insert as required
        TB_Messages.AppendText($"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] Creating/validating {PointIds.Count} VS aliases{Environment.NewLine}")
        For Each PointID In PointIds

            'ProgressBar1.Value = ProgressBar1.Value + 1
            'declaration
            SQLquery = "DECLARE @Name NVARCHAR(128), " & vbCrLf _
                     & "        @TPSSensor_ID INT, " & vbCrLf _
                     & "        @Point_ID INT, " & vbCrLf _
                     & "        @PointName nvarchar(64), " & vbCrLf _
                     & "        @ObservationType_ID INT, " & vbCrLf _
                     & "        @Shift INT,  " & vbCrLf _
                     & "        @MaxAgeInHours INT;" & vbCrLf _
                     & "--General Settings" & vbCrLf _
                     & "SET @Point_ID = " & PointID & "; " & vbCrLf _
                     & "SET @PointName =(SELECT [Name] FROM [Points] WHERE ID=@Point_ID)" & vbCrLf _
                     & "SET @TPSSensor_ID = (SELECT DISTINCT a.[TPSSensor_ID] FROM [PointGroupItems] a LEFT JOIN [PointGroupItems] b ON a.TPSMeasPointGroup_ID =b.PointGroup_ID WHERE b.Point_ID=@Point_ID)" & vbCrLf _
                     & "SET @MaxAgeInHours = " & Project.DataAge * 3600 & "; " & vbCrLf _
                     & vbCrLf

            'loops
            For Each Triplet As String In Triplets
                Select Case Triplet
                    Case "E"
                        ObservationType = 404
                    Case "N"
                        ObservationType = 405
                    Case "H"
                        ObservationType = 406
                End Select

                'For Each ShiftType As String In ShiftTypes
                'Select Case ShiftType
                '        Case "d"
                '            ShiftNumber = 2
                '        Case "a"
                ShiftNumber = 0
                '    Case "n"
                '        ShiftNumber = 1
                'End Select
                'SQLquery &= "SET @Name = '" & Ring.Name & "_" & Triplet & ShiftType & "'; " & vbCrLf

                SQLquery &= "--Point specific settings" & vbCrLf _
                              & "SET @Name = CONCAT(@PointName,'_" & Triplet & "'); " & vbCrLf _
                              & "SET @ObservationType_ID = " & ObservationType & "; " & vbCrLf _
                              & "SET @Shift = " & ShiftNumber & "; " & vbCrLf _
                              & vbCrLf _
                              & "MERGE INTO [Aliases] As Target " & vbCrLf _
                              & "Using (Select @Point_ID As [Point_ID],  " & vbCrLf _
                              & "              @ObservationType_ID As [ObservationType_ID], " & vbCrLf & vbCrLf _
                              & "              @Shift As [Shift]) As Source " & vbCrLf _
                              & "On Target.Point_ID = Source.Point_ID And Target.ObservationType_ID = Source.ObservationType_ID  And Target.[Shift] = Source.[Shift] " & vbCrLf _
                              & vbCrLf _
                              & "When MATCHED Then  " & vbCrLf _
                              & "    UPDATE Set  " & vbCrLf _
                              & "        [Name] = @Name, " & vbCrLf _
                              & "        [TPSSensor_ID] = @TPSSensor_ID, " & vbCrLf _
                              & "        [Point_ID] = Source.[Point_ID], " & vbCrLf _
                              & "        [ObservationType_ID] = Source.[ObservationType_ID], " & vbCrLf _
                              & "        [Shift] = @Shift, " & vbCrLf _
                              & "        [MaxAgeInHours] = @MaxAgeInHours " & vbCrLf _
                              & vbCrLf _
                              & "When Not MATCHED Then  " & vbCrLf _
                              & "    INSERT ([Name], [TPSSensor_ID], [Point_ID], [ObservationType_ID], [Shift], [MaxAgeInHours]) " & vbCrLf _
                              & "    VALUES (@Name, @TPSSensor_ID, @Point_ID, @ObservationType_ID, @Shift, @MaxAgeInHours);" & vbCrLf _
                              & vbCrLf
                'Next
                SQLsend(Project.Connection, SQLquery)
            Next
        Next

        'create VS formula for the rings
        Dim Formula As String = String.Empty
        Dim NewSQL As New List(Of String)
        '1st calculate tunnel perpendicular bearing
        TB_Messages.AppendText($"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] Creating/validating new data{Environment.NewLine}")
        For Each tunnel In Project.Tunnels
            If tunnel.Rings Is Nothing Then Continue For
            For Each ring In tunnel.Rings
                Dim Origin As Prism
                Dim Direction As Prism
                Dim RingPointIds As String = String.Join(",", ring.Prisms.Select(Function(p) "(" & p.Point_ID & ")"))

                Select Case ring.ArrayItems
                    Case 0
                        Origin = ring.Prisms(0)
                        Direction = ring.Prisms(2)
                    Case 1, 2, 4
                        Origin = ring.Prisms(1)
                        Direction = ring.Prisms(ring.ArrayItems + 1)
                    Case 3, 5
                        Origin = ring.Prisms(1)
                        Direction = ring.Prisms(ring.ArrayItems)
                End Select
                ring.LocalBearing = Bearing(Origin.Coordinate.Easting, Origin.Coordinate.Northing, Direction.Coordinate.Easting, Direction.Coordinate.Northing)

                If CB_CentroidDeparture.Checked Then
                    'add centroid computation folders
                    CreateRecursiveFolders(Path.Combine(Project.ProjectPath, "ConvergenceData"))
                    'CreateRecursiveFolders(Path.Combine(Project.ProjectPath, "Convergence", "Scripts"))

                    'add new SQL Procedure to GeoMoS
                    SQLquery = "CREATE OR ALTER VIEW dbo.View_BestFitCentre_" & ring.RingName & vbCrLf _
                             & "AS" & vbCrLf _
                             & "WITH " & vbCrLf _
                             & "Parameters AS (" & vbCrLf _
                             & "    SELECT CAST('" & ring.RingName & "' AS varchar(50)) AS CentreName)," & vbCrLf _
                             & "IDs AS (" & vbCrLf _
                             & "    SELECT DISTINCT Point_ID" & vbCrLf _
                             & "    FROM (VALUES" & RingPointIds & ") V(Point_ID)),"
                    SQLquery += IO.File.ReadAllText(IO.Path.Combine(Application.StartupPath, "GetBestFitCentre.sql"))
                    SQLsend(Project.Connection, SQLquery)
                    NewSQL.Add("View_BestFitCentre_" & ring.RingName)

                    For Each Node In ring.Prisms
                        Formula = "sqrt((" & ring.RingName & "_E - " & Node.Name & "_E)^2 + (" & ring.RingName & "_N - " & Node.Name & "_N)^2 + (" & ring.RingName & "_H - " & Node.Name & "_H)^2)"
                        CreateVS(ring.RingName & ":" & Node.Name, Node.Point_ID, Formula, 408)
                        NewVS.Add(ring.RingName & ":" & Node.Name)
                    Next
                    'Vector X to Y = sqrt((X_E - Y_E)^2 + (X_N - Y_N)^2 + (X_H - Y_H)^2)
                    Dim Vector As Decimal = PythagAB(Origin.Coordinate.Easting - Direction.Coordinate.Easting,
                                                     Origin.Coordinate.Northing - Direction.Coordinate.Northing)
                    Dim VirtualSensorType As Int16 = 5 'Distance
                    '408	3D Vector
                    '    'DG=sqrt((URL00_Ea - URR00_Ea)^2 + (URL00_Na - URR00_Na)^2 + (URL00_Ha - URR00_Ha)^2) - sqrt((URL00_En - URR00_En)^2 + (URL00_Nn - URR00_Nn)^2 + (URL00_Hn - URR00_Hn)^2)                    

                    '    'create the data at a new point if needed
                    '    If Project.Geometry.AssignDataP1 Then
                    '        VirtualSensorPointID = Pair.Prism1.ID
                    '    Else
                    '        AddAmmend_Point(Pair.Name, Pair.Coordinate, Pair.ID)
                    '        VirtualSensorPointID = Pair.ID
                    '    End If
                    '    If Project.OverwriteVirtualSensors Then
                    '        'Overwrite VS
                    '        SQLquery = "DECLARE @GS INT " & vbCrLf _
                    '                     & "SELECT @GS =s.GenericSensor_ID " & vbCrLf _
                    '                     & "FROM [GenericSetups] s JOIN [ObservationType2GenericSensor] o ON o.GenericSensor_ID=s.GenericSensor_ID " & vbCrLf _
                    '                     & "WHERE Point_ID=" & VirtualSensorPointID & " AND ObservationType_ID=" & VirtualSensorType & vbCrLf _
                    '                     & " " & vbCrLf _
                    '                     & "UPDATE [dbo].[GenericSensors] " & vbCrLf _
                    '                     & "   SET [LGSSMInstanceGUID] = null " & vbCrLf _
                    '                     & "WHERE ID=@GS and [LGSSMInstanceGUID] = 'NewVirtualSensor1_ACTIVE' AND [type]=99 " & vbCrLf
                    '        SQLsend(Config.Projects(Config.ActiveProject).Connection, SQLquery)
                    '    End If
                    '

                    'Stop
                End If

                If CB_Vectors.Checked Then
                    'Create Vectors between all points                    
                    For n = 0 To ring.ArrayItems + 3
                        For i = n + 1 To ring.ArrayItems + 2
                            'Create new point for 3D vector
                            Dim MidPoint As New Prism
                            MidPoint.Coordinate.Easting = (ring.Prisms(n).Coordinate.Easting + ring.Prisms(i).Coordinate.Easting) / 2
                            MidPoint.Coordinate.Northing = (ring.Prisms(n).Coordinate.Northing + ring.Prisms(i).Coordinate.Northing) / 2
                            MidPoint.Coordinate.Height = (ring.Prisms(n).Coordinate.Height + ring.Prisms(i).Coordinate.Height) / 2
                            MidPoint.Name = ring.Prisms(n).Name & ":" & ring.Prisms(i).Name

                            'add to GMM database

                            MidPoint.Point_ID = CInt(SQLvalue(Project.Connection, "SELECT ISNULL((SELECT TOP 1 [ID] FROM [dbo].[Points] WHERE [Name] = '" & MidPoint.Name & "'), 0)"))

                            If MidPoint.Point_ID = 0 Then
                                TB_Messages.AppendText($"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] Point: {MidPoint.Name}{Environment.NewLine}")
                                CreatePointInGeoMoS(MidPoint)
                                NewPoints.Add(MidPoint.Name)
                            End If

                            'Configure Formula for VS
                            Formula = "sqrt((" & ring.Prisms(n).Name & "_E - " & ring.Prisms(i).Name & "_E)^2 + (" & ring.Prisms(n).Name & "_N - " & ring.Prisms(i).Name & "_N)^2 + (" & ring.Prisms(n).Name & "_H - " & ring.Prisms(i).Name & "_H)^2)"

                            'Add New VS to GMM
                            TB_Messages.AppendText($"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] VS: Vector_{MidPoint.Name}{Environment.NewLine}")
                            CreateVS("Vector_" & MidPoint.Name, MidPoint.Point_ID, Formula, 408)
                            NewVS.Add(MidPoint.Name)
                        Next
                    Next
                End If
            Next
        Next

        'add ACTION to GeoMoS, the string join here adds all of the list of sting views that were created
        If NewSQL.Any() Then
            SQLquery = "DECLARE @RingSQL NVARCHAR(MAX)" & vbCrLf _
                     & "SET @RingSQL= '" & String.Join(vbCrLf & "UNION" & vbCrLf, NewSQL.Select(Function(v) "SELECT * FROM [" & v & "]")) & vbCrLf _
                     & "~C:\Leica Geosystems\GeoMoS\Projects\" & Project.GeoMoS_Project & "\ConvergenceData\Centroid.txt'" & vbCrLf _
                     & "Update dbo.[Actions]" & vbCrLf _
                     & "SET [Description] = @RingSQL" & vbCrLf _
                     & "WHERE [Command] = 'RingCentres';" & vbCrLf _
                     & "IF @@ROWCOUNT = 0" & vbCrLf _
                     & "BEGIN" & vbCrLf _
                     & "    INSERT INTO dbo.[Actions] ([Command],[Description],[Type],[MonitoringSys_ID])" & vbCrLf _
                     & "    VALUES ('RingCentres', @RingSQL,6,1);" & vbCrLf _
                     & "END"
            SQLsend(Project.Connection, SQLquery)
        End If

        If NewPoints.Count > 0 Then
            If MessageText.Length > 0 Then
                MessageText.AppendLine()
                MessageText.AppendLine()
            End If
            MessageText.Append("New points:" & vbCrLf)
            For Each NewPoint In NewPoints
                MessageText.Append(NewPoint & ", ")
            Next
            MessageText.Length -= 2

        End If
        If NewVS.Count > 0 Then
            If MessageText.Length > 0 Then
                MessageText.AppendLine()
                MessageText.AppendLine()
            End If
            MessageText.Append("New/updated virtual sensor:" & vbCrLf)
            For Each VS In NewVS
                MessageText.Append(VS & ", ")
            Next
            MessageText.Length -= 2
        End If
        MessageBox.Show(Me, MessageText.ToString, "", MessageBoxButtons.OK, MessageBoxIcon.Information)
        RingCentreWrite()
    End Sub
    Public Sub CreatePointInGeoMoS(NewPoint As Prism)
        TB_Messages.AppendText($"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] Creating ring centrepoint: {NewPoint.Name}{Environment.NewLine}")
        Dim SQLquery As String = $"DECLARE @PointName NVARCHAR(64) = '{NewPoint.Name}', " & vbCrLf _
                               & "        @Point_ID INT, " & vbCrLf _
                               & "        @Epoch DATETIME = CURRENT_TIMESTAMP, " & vbCrLf _
                               & $"        @Easting FLOAT = {NewPoint.Coordinate.Easting.ToString("F4")}, " & vbCrLf _
                               & $"        @Northing FLOAT ={NewPoint.Coordinate.Northing.ToString("F4")}, " & vbCrLf _
                               & $"        @Height FLOAT = {NewPoint.Coordinate.Height.ToString("F4")}; " & vbCrLf _
                               & " " & vbCrLf _
                               & "-- Get existing Point_ID " & vbCrLf _
                               & "SELECT TOP 1 @Point_ID = ID " & vbCrLf _
                               & "FROM [dbo].[Points] " & vbCrLf _
                               & "WHERE [Name] = @PointName " & vbCrLf _
                               & "ORDER BY ID DESC; " & vbCrLf _
                               & " " & vbCrLf _
                               & "-- Insert if not exists " & vbCrLf _
                               & "IF @Point_ID IS NULL " & vbCrLf _
                               & "BEGIN " & vbCrLf _
                               & "    INSERT INTO [dbo].[Points] " & vbCrLf _
                               & "           ([Name], [Description], [Epoch], [ExAcross], [ExLength], [ReflectorHeight], " & vbCrLf _
                               & "            [ReflectorConstant], [ReflectorType], [ScanType], [Temporary], [MonitoringSys_ID], [Role]) " & vbCrLf _
                               & "    VALUES " & vbCrLf _
                               & "           (@PointName, '', @Epoch, 0, 0, 0, 0, 4, -1, 0, 1, 0); " & vbCrLf _
                               & "    SET @Point_ID = SCOPE_IDENTITY(); " & vbCrLf _
                               & "END; " & vbCrLf _
                               & " " & vbCrLf _
                               & "-- Upsert Coordinates for Types 1-4 " & vbCrLf _
                               & ";WITH Types AS ( " & vbCrLf _
                               & "    SELECT 1 AS Type UNION ALL " & vbCrLf _
                               & "    SELECT 2 UNION ALL " & vbCrLf _
                               & "    SELECT 3 UNION ALL " & vbCrLf _
                               & "    SELECT 4 " & vbCrLf _
                               & ") " & vbCrLf _
                               & "MERGE INTO [dbo].[Coordinates] AS Target " & vbCrLf _
                               & "USING ( " & vbCrLf _
                               & "    SELECT @Point_ID AS [Point_ID], " & vbCrLf _
                               & "           @Epoch AS [Epoch], " & vbCrLf _
                               & "           @Easting AS [Easting], " & vbCrLf _
                               & "           @Northing AS [Northing], " & vbCrLf _
                               & "           @Height AS [Height], " & vbCrLf _
                               & "           0 AS [Qxx], 0 AS [Qyy], 0 AS [Qzz], " & vbCrLf _
                               & "           0 AS [Qxy], 0 AS [Qxz], 0 AS [Qyz], " & vbCrLf _
                               & "           T.Type " & vbCrLf _
                               & "    FROM Types T " & vbCrLf _
                               & ") AS Source " & vbCrLf _
                               & "ON Target.[Point_ID] = Source.[Point_ID] AND Target.[Type] = Source.[Type] " & vbCrLf _
                               & "WHEN MATCHED THEN " & vbCrLf _
                               & "    UPDATE SET " & vbCrLf _
                               & "        Target.[Epoch] = Source.[Epoch], " & vbCrLf _
                               & "        Target.[Easting] = Source.[Easting], " & vbCrLf _
                               & "        Target.[Northing] = Source.[Northing], " & vbCrLf _
                               & "        Target.[Height] = Source.[Height], " & vbCrLf _
                               & "        Target.[Qxx] = 0, Target.[Qyy] = 0, Target.[Qzz] = 0, " & vbCrLf _
                               & "        Target.[Qxy] = 0, Target.[Qxz] = 0, Target.[Qyz] = 0 " & vbCrLf _
                               & "WHEN NOT MATCHED THEN " & vbCrLf _
                               & "    INSERT ([Point_ID], [Epoch], [Easting], [Northing], [Height], [Qxx], [Qyy], [Qzz], [Qxy], [Qxz], [Qyz], [Type]) " & vbCrLf _
                               & "    VALUES (Source.[Point_ID], Source.[Epoch], Source.[Easting], Source.[Northing], Source.[Height], 0, 0, 0, 0, 0, 0, Source.[Type]); " & vbCrLf _
                               & " " & vbCrLf _
                               & "SELECT @Point_ID AS PointID;"
        NewPoint.Point_ID = SQLvalue(Project.Connection, SQLquery)
    End Sub

    Sub CreateVS(PointName As String, PointID As Int16, Formula As String, ObservationType As Int16)


        SQLquery = "-- Parameters" & vbNewLine _
                 & "DECLARE" & vbNewLine _
                 & "    @GenericSensorID INT," & vbNewLine _
                 & "    @PointName NVARCHAR(128) = '" & PointName & "',
    @PointID INT = " & PointID & ",
    @Formula NVARCHAR(MAX) = '" & Formula & "',
    @ObservationType INT = " & ObservationType & ";

BEGIN TRY
    BEGIN TRAN;

    ----------------------------------------------------------------------
    -- 1) Resolve existing sensor by business key (adjust if needed)
    ----------------------------------------------------------------------
    SELECT @GenericSensorID = gs.ID
    FROM dbo.GenericSensors AS gs
    WHERE gs.Name = @PointName;  -- <-- adjust if your business key differs

    ----------------------------------------------------------------------
    -- 2) If exists => update only LGSSMInstanceGUID (and optionally Epoch)
    ----------------------------------------------------------------------
    IF (@GenericSensorID IS NOT NULL)
    BEGIN
        UPDATE dbo.GenericSensors
        SET [LGSSMInstanceGUID] = 'NewVirtualSensor1_ACTIVE',
            [Epoch]=CURRENT_TIMESTAMP,
            [Formula]=@Formula
        WHERE ID = @GenericSensorID;

        SELECT @GenericSensorID AS GenericSensor_ID, 'UPDATED_FLAG_SET' AS ActionTaken;
        COMMIT;
        RETURN;
    END

    ----------------------------------------------------------------------
    -- 3) If not exists => INSERT + children
    ----------------------------------------------------------------------
    INSERT INTO dbo.GenericSensors
        (MonitoringSys_ID, LGSSMInstanceGUID, [Name], [Description], [Epoch],
         CustomFloat1, CustomFloat2, CustomFloat3, CustomFloat4,
         CustomText1, CustomText2, [Type], [Formula], [Options])
    VALUES
        (1, 'NewVirtualSensor1_ACTIVE', @PointName, '', CURRENT_TIMESTAMP,
         0, 0, 0, 0,
         '', '', 99, @Formula, 1);

    SET @GenericSensorID = SCOPE_IDENTITY();

    INSERT INTO dbo.GenericSensorParams (GenericSensor_ID, ParamName, ParamValueText)
    VALUES 
        (@GenericSensorID, 'MaxValue', '1000000000000.0000000000'),
        (@GenericSensorID, 'MinValue', '-1000000000000.0000000000'),
        (@GenericSensorID, 'TriggerDelayInSeconds', '0');

    INSERT INTO dbo.ObservationType2GenericSensor (ObservationType_ID, GenericSensor_ID)
    VALUES (@ObservationType, @GenericSensorID);

    INSERT INTO dbo.GenericSetups
        (GenericSensor_ID, Point_ID, [Name], [Description], [Epoch],
         ExEasting, ExNorthing, ExHeight, CustomFloat1, CustomFloat2, CustomFloat3, CustomFloat4, CustomText1)
    VALUES
        (@GenericSensorID, @PointID, @PointName, '', CURRENT_TIMESTAMP,
         0, 0, 0, 0, 0, 0, 0, '');

    SELECT @GenericSensorID AS GenericSensor_ID, 'INSERTED_NEW' AS ActionTaken;

    COMMIT;
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK;
    THROW;
END CATCH;"


        SQLsend(Project.Connection, SQLquery)
    End Sub

    Private Sub CB_CheckedChanged(sender As Object, e As EventArgs) Handles CB_Vectors.CheckedChanged, CB_CentroidDeparture.CheckedChanged
        BTN_CreateVS.Enabled = CB_Vectors.Checked OrElse CB_CentroidDeparture.Checked
    End Sub
End Class