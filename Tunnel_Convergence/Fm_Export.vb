Imports System.Drawing.Drawing2D
Imports System.IO

Public Class Fm_Export
    Public Project As ProjectData = Fm_main.Config.Projects(Fm_main.Config.ActiveProject)
    Private bsRings As New BindingSource()
    Private SQLquery As String
    Private WithEvents refreshTimer As New Timer()
    Private isRunning As Boolean = False

    Private Sub Fm_Export_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        refreshTimer.Interval = 10000 ' 10 seconds
        CLB_TunnelName.DataSource = Project.Tunnels
        CLB_TunnelName.DisplayMember = "Name"

        CLB_RingName.DataSource = bsRings
        CLB_RingName.DisplayMember = "Name"
        cb_Overwrite.Checked = Project.OverwriteVirtualSensors
        update_GMM_Status()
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

    End Sub


    Private Sub CLB_Tunnels_SelectedIndexChanged(sender As Object, e As EventArgs) Handles CLB_TunnelName.SelectedIndexChanged
        UpdateRingCombo()
        UpdateRingList()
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
        CLB_RingName.DisplayMember = "Name"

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

    Private Sub BTN_RingCentre_Click(sender As Object, e As EventArgs) Handles BTN_RingCentre.Click
        Dim GMMpath = Path.Combine("C:\Leica Geosystems\GeoMoS\Projects", Project.GeoMoS_Project, "ImportExport")
        CreateRecursiveFolders(GMMpath)
        Using sw As New StreamWriter(GMMpath & "\TunnelCentrePoints.csv")
            sw.WriteLine("Point_ID,Easting,Northing,Height")
            For Each tunnel In Project.Tunnels.Where(Function(t) t.Export)
                For Each ring In tunnel.Rings.Where(Function(r) r.Export)
                    If ring.Point Is Nothing Then Continue For
                    Dim p = ring.Point
                    sw.WriteLine($"{p.Name},{p.Coordinate.Easting.ToString("F4")},{p.Coordinate.Northing.ToString("F4")},{p.Coordinate.Height.ToString("F4")}")
                Next
            Next
        End Using
    End Sub
    Private Sub update_GMM_Status()
        Project.GeoMoS_Status = IsGeoMoSactive(Project.GeoMoS_Project)
        Select Case Project.GeoMoS_Status
            Case True
                tb_GeoMoS_Status.Text = Project.GeoMoS_Project & " is running"
                tb_GeoMoS_Status.BackColor = Color.Red

            Case False
                tb_GeoMoS_Status.Text = Project.GeoMoS_Project & " is NOT running"
                tb_GeoMoS_Status.BackColor = Color.Green
        End Select
        BTN_CreateVS.Enabled = Not Project.GeoMoS_Status
    End Sub

    Private Sub ll_refresh_LinkClicked(sender As Object, e As LinkLabelLinkClickedEventArgs) Handles ll_refresh.LinkClicked
        update_GMM_Status()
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

        If Me.Visible Then
            refreshTimer.Interval = 10000 ' 10 seconds
            refreshTimer.Start()
        Else
            refreshTimer.Stop()
        End If

    End Sub

    Private Sub refreshTimer_Tick(sender As Object, e As EventArgs) Handles refreshTimer.Tick
        If isRunning Then Exit Sub

        Try
            isRunning = True
            update_GMM_Status()
        Finally
            isRunning = False
        End Try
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

    Private Sub cb_Overwrite_CheckedChanged(sender As Object, e As EventArgs) Handles cb_Overwrite.CheckedChanged
        Project.OverwriteVirtualSensors = cb_Overwrite.Checked
    End Sub




    Private Sub BTN_CreateVS_Click(sender As Object, e As EventArgs) Handles BTN_CreateVS.Click

        Dim PointIds = Project.Tunnels.SelectMany(Function(t) t.Rings) _
                                      .Where(Function(r) r.Export) _
                                      .SelectMany(Function(r) r.Prisms) _
                                      .Select(Function(p) p.Point_ID) _
                                      .ToList()

        For Each tunnel In Project.Tunnels
            If tunnel.Rings Is Nothing Then Continue For
            For Each ring In tunnel.Rings
                If ring.Point.Point_ID Is Nothing Then
                    'create new point and store point_id back to list
                    Stop
                    AddAmmend_Point(ring.Point.Name, ring.Point.Coordinate, ring.Point.Point_ID)
                    ' theres an issue here when we don't have the point existing so no ID to update the ring with - need to re-think this bit

                End If
                PointIds.Add(ring.Point.Point_ID)
            Next
        Next



        For Each ID In PointIds
            'Alias update/insert as required

            'use dataAge


            'create VS formula for the rings
            If CB_Align2Axis.Checked Then

                'If Project.Geometry.Gauge.Active Then
                '    VirtualSensorType = 365
                '    'DG=sqrt((URL00_Ea - URR00_Ea)^2 + (URL00_Na - URR00_Na)^2 + (URL00_Ha - URR00_Ha)^2) - sqrt((URL00_En - URR00_En)^2 + (URL00_Nn - URR00_Nn)^2 + (URL00_Hn - URR00_Hn)^2)                    
                '    Formula = "sqrt((" & Pair.Prism1.Name & "_Ea - " & Pair.Prism2.Name & "_Ea)^2 + (" & Pair.Prism1.Name & "_Na - " & Pair.Prism2.Name & "_Na)^2 + (" & Pair.Prism1.Name & "_Ha - " & Pair.Prism2.Name & "_Ha)^2) - " _
                '                & "sqrt((" & Pair.Prism1.Name & "_En - " & Pair.Prism2.Name & "_En)^2 + (" & Pair.Prism1.Name & "_Nn - " & Pair.Prism2.Name & "_Nn)^2 + (" & Pair.Prism1.Name & "_Hn - " & Pair.Prism2.Name & "_Hn)^2)"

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
                '    CreateVS(Pair.Name, VirtualSensorPointID, Formula, VirtualSensorType)
                'End If

            End If

            If CB_CentroidDeparture.Checked Then
                'Vector X to Y = sqrt((X_E - Y_E)^2 + (X_N - Y_N)^2 + (X_H - Y_H)^2)

            End If

            If CB_CentroidLong.Checked Then
                'Height difference = P1_H - P2_H

            End If
        Next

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

    Sub AddAmmend_Point(PointName As String, Coordinates As Coordinate, ByRef PointID As Int16)
        Dim SQLquery As String = "DECLARE @PointName NVARCHAR(64) = '" & PointName & "', " & vbCrLf _
                 & "        @Point_ID INT, " & vbCrLf _
                 & "        @Epoch DATETIME = CURRENT_TIMESTAMP, " & vbCrLf _
                 & "        @Easting FLOAT = " & Coordinates.Easting.ToString("F4") & ", " & vbCrLf _
                 & "        @Northing FLOAT = " & Coordinates.Northing.ToString("F4") & ", " & vbCrLf _
                 & "        @Height FLOAT = " & Coordinates.Height.ToString("F4") & ", " & vbCrLf _
                 & "        @Type INT=1; " & vbCrLf _
                 & " " & vbCrLf _
                 & "-- Check if the PointName already exists in the Points table " & vbCrLf _
                 & "SELECT @Point_ID = ID " & vbCrLf _
                 & "FROM [dbo].[Points] " & vbCrLf _
                 & "WHERE [Name] = @PointName; " & vbCrLf _
                 & " " & vbCrLf _
                 & "-- If the PointName does not exist, insert a new record " & vbCrLf _
                 & "IF @Point_ID IS NULL " & vbCrLf _
                 & "BEGIN " & vbCrLf _
                 & "    INSERT INTO [dbo].[Points] " & vbCrLf _
                 & "           ([Name], [Description], [Epoch], [ExAcross], [ExLength], [ReflectorHeight],  " & vbCrLf _
                 & "            [ReflectorConstant], [ReflectorType], [ScanType], [Temporary], [MonitoringSys_ID], [Role]) " & vbCrLf _
                 & "    VALUES " & vbCrLf _
                 & "           (@PointName, '', @Epoch, 0, 0, 0, 0, 4, -1, 0, 1, 0); " & vbCrLf _
                 & " " & vbCrLf _
                 & "    -- Retrieve the ID of the newly inserted record " & vbCrLf _
                 & "    SET @Point_ID = SCOPE_IDENTITY(); " & vbCrLf _
                 & "END; " & vbCrLf _
                 & "    -- Loop through Type values 1 to 4 " & vbCrLf _
                 & "    WHILE @Type <= 4 " & vbCrLf _
                 & "    BEGIN " & vbCrLf _
                 & "        MERGE INTO [dbo].[Coordinates] AS Target " & vbCrLf _
                 & "        USING (SELECT @Point_ID AS [Point_ID], " & vbCrLf _
                 & "                      @Epoch AS [Epoch], " & vbCrLf _
                 & "                      @Easting AS [Easting], " & vbCrLf _
                 & "                      @Northing AS [Northing], " & vbCrLf _
                 & "                      @Height AS [Height], " & vbCrLf _
                 & "                      0 AS [Qxx], " & vbCrLf _
                 & "                      0 AS [Qyy], " & vbCrLf _
                 & "                      0 AS [Qzz], " & vbCrLf _
                 & "                      0 AS [Qxy], " & vbCrLf _
                 & "                      0 AS [Qxz], " & vbCrLf _
                 & "                      0 AS [Qyz], " & vbCrLf _
                 & "                      @Type AS [Type]) AS Source " & vbCrLf _
                 & "           ON Target.[Point_ID] = Source.[Point_ID] AND Target.[Type] = Source.[Type] " & vbCrLf _
                 & "           WHEN MATCHED THEN " & vbCrLf _
                 & "               UPDATE SET  " & vbCrLf _
                 & "                   Target.[Epoch] = Source.[Epoch], " & vbCrLf _
                 & "                   Target.[Easting] = Source.[Easting], " & vbCrLf _
                 & "                   Target.[Northing] = Source.[Northing], " & vbCrLf _
                 & "                   Target.[Height] = Source.[Height], " & vbCrLf _
                 & "                   Target.[Qxx] = Source.[Qxx], " & vbCrLf _
                 & "                   Target.[Qyy] = Source.[Qyy], " & vbCrLf _
                 & "                   Target.[Qzz] = Source.[Qzz], " & vbCrLf _
                 & "                   Target.[Qxy] = Source.[Qxy], " & vbCrLf _
                 & "                   Target.[Qxz] = Source.[Qxz], " & vbCrLf _
                 & "                   Target.[Qyz] = Source.[Qyz] " & vbCrLf _
                 & "           WHEN NOT MATCHED THEN " & vbCrLf _
                 & "               INSERT ([Point_ID], [Epoch], [Easting], [Northing], [Height], [Qxx], [Qyy], [Qzz], [Qxy], [Qxz], [Qyz], [Type]) " & vbCrLf _
                 & "               VALUES (Source.[Point_ID], Source.[Epoch], Source.[Easting], Source.[Northing], Source.[Height], Source.[Qxx], Source.[Qyy], Source.[Qzz], Source.[Qxy], Source.[Qxz], Source.[Qyz], Source.[Type]); " & vbCrLf _
                 & "           -- Increment the Type value for the next iteration " & vbCrLf _
                 & "           SET @Type = @Type + 1; " & vbCrLf _
                 & "    END; " & vbCrLf _
                 & "SELECT @Point_ID AS PointID;"
        PointID = SQLvalue(Project.Connection, SQLquery)
    End Sub
End Class