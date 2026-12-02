Imports System.ComponentModel
Imports System.IO
Imports System.Reflection
Imports Newtonsoft.Json

Public Class Fm_main
    Public Shared Config As New TunnelConvergence_Settings
    Public Project As ProjectData

    Public Const AppPath = "C:\Leica Geosystems\GeoMoS\TunnelRings"
    Public Const SettingsJSON = "C:\Leica Geosystems\GeoMoS\TunnelRings\settings.json"
    Public Readmecheck As Boolean

    Private isDragging As Boolean = False
    Private startPoint As Point

    ' MouseDown event for the panel
    Private Sub Panel1_MouseDown(sender As Object, e As MouseEventArgs) Handles P_Title.MouseDown, Btn_Project.MouseDown, btn_info.MouseDown, l_Title.MouseDown
        If e.Button = MouseButtons.Left Then
            isDragging = True
            ' Record the starting point of the mouse
            startPoint = e.Location
        End If
        If e.Button = MouseButtons.Right AndAlso sender Is btn_info Then
            If File.Exists(SettingsJSON) Then
                Process.Start(SettingsJSON)
            Else
                MessageBox.Show(SettingsJSON, "File not found")
            End If
        End If
    End Sub

    ' MouseMove event for the panel
    Private Sub Panel1_MouseMove(sender As Object, e As MouseEventArgs) Handles P_Title.MouseMove, Btn_Project.MouseMove, btn_info.MouseMove, l_Title.MouseMove
        If isDragging Then
            ' Calculate the new position of the form
            Dim newPosition As Point = Me.Location
            newPosition.X += e.X - startPoint.X
            newPosition.Y += e.Y - startPoint.Y
            Me.Location = newPosition
        End If
    End Sub

    ' MouseUp event for the panel
    Private Sub Panel1_MouseUp(sender As Object, e As MouseEventArgs) Handles P_Title.MouseUp, Btn_Project.MouseUp, btn_info.MouseUp, l_Title.MouseUp
        If e.Button = MouseButtons.Left Then
            isDragging = False
        End If
    End Sub
    Private Sub fm_Main_Load(sender As Object, e As EventArgs) Handles Me.Load
        P_Main.Dock = DockStyle.Fill
        Dim Assem As Assembly = Assembly.GetEntryAssembly()
        Dim AssemName As AssemblyName = Assem.GetName()
        Dim Ver As Version = AssemName.Version
        l_Build.Text = Ver.Major & "." & Ver.Minor
        l_appname.Text = AssemName.Name.ToString

        Try
            Dim json As String = File.ReadAllText(SettingsJSON)
            Config = JsonConvert.DeserializeObject(Of TunnelConvergence_Settings)(json)
            Project = Config.Projects(Config.ActiveProject)
            UpdateAssignedFlags(Project)
            For Each tunnel In Config.Projects(Config.ActiveProject).Tunnels
                For Each ring In tunnel.Rings
                    ring.WireEvents()
                Next
            Next
            Project.LoadPrisms()
            l_Project.Text = Config.ActiveProject



            'Initialise forms and load data
            With Fm_GeoMoS_Connection
                .TopLevel = False
                .BringToFront()
                p_Overlay.Controls.Add(Fm_GeoMoS_Connection)
                .Show()
            End With
            p_Overlay.Controls.Clear()
            'With Fm_RingConfig
            '    .TopLevel = False
            '    .BringToFront()
            '    p_Overlay.Controls.Add(Fm_RingConfig)
            '    .Show()
            'End With
            'p_Overlay.Controls.Clear()

            'With Fm_TunnelRing
            '    .TopLevel = False
            '    .BringToFront()
            '    p_Overlay.Controls.Add(Fm_TunnelRing)
            '    .Show()
            'End With
            'p_Overlay.Controls.Clear()

            'With Fm_TunnelRings
            '    .TopLevel = False
            '    .BringToFront()
            '    p_Overlay.Controls.Add(Fm_TunnelRings)
            '    .Show()
            'End With
            'p_Overlay.Controls.Clear()
            btn_info_Click(sender, e)

        Catch ex As Exception
            CreateRecursiveFolders(AppPath)
            If Not Environment.UserName = "THST" Then
                Dim result As DialogResult = MessageBox.Show("Have you read the manual for this application?", "First run detected", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
                If result = DialogResult.No Then Application.Exit()
                If result = DialogResult.Yes Then Readmecheck = True
            End If
            btn_Project_Click(sender, e)
            '  Finally

        End Try



    End Sub

    Private Sub UpdateAssignedFlags(project As ProjectData)

        ' 1. Build a lookup of assigned prism IDs from ALL tunnels/rings
        Dim assignedIds = project.Tunnels _
        .SelectMany(Function(t) t.Rings) _
        .SelectMany(Function(r) r.Prisms) _
        .Where(Function(p) p IsNot Nothing AndAlso p.Point_ID <> 0) _
        .Select(Function(p) p.Point_ID) _
        .ToHashSet()

        ' 2. Apply to the master prism list (from DB)
        For Each p In project.Prisms
            p.Assigned = assignedIds.Contains(p.Point_ID)
        Next

    End Sub

    Private Sub Btn_Exit_Click(sender As Object, e As EventArgs) Handles Btn_Exit.Click
        Me.Close()
    End Sub

    Sub Btn_AddTunnel_Click(sender As Object, e As EventArgs) Handles Btn_Tunnel.Click, Btn_Tunnel.Click
        P_Main.Controls.Clear()
        P_Main.Visible = True
        For Each btn As Button In P_Menu.Controls.OfType(Of Button)()
            btn.BackColor = Color.Transparent  ' Use the form's background color            
        Next
        Btn_Tunnel.BackColor = Color.MediumAquamarine
        Btn_Exit.BackColor = Color.Black
        Btn_Exit.Enabled = True
        With Fm_Tunnel
            .TopLevel = False
            .BringToFront()
            P_Main.Controls.Add(Fm_Tunnel)
            .Show()
        End With
        Fm_Tunnel.OnDisplayed()
    End Sub

    Private Sub Btn_Points_Click(sender As Object, e As EventArgs) Handles Btn_Points.Click
        P_Main.Controls.Clear()
        P_Main.Visible = True
        For Each btn As Button In P_Menu.Controls.OfType(Of Button)()
            btn.BackColor = Color.Transparent  ' Use the form's background color            
            'btn.Enabled = False
        Next
        Btn_Points.BackColor = Color.MediumAquamarine
        Btn_Exit.BackColor = Color.Black
        Btn_Exit.Enabled = True
        With Fm_Points
            .TopLevel = False
            .BringToFront()
            P_Main.Controls.Add(Fm_Points)
            .Show()
        End With
        Fm_Points.OnDisplayed()
    End Sub

    Private Sub Btn_Calculations_Click(sender As Object, e As EventArgs) Handles Btn_Calculations.Click
        P_Main.Controls.Clear()
        P_Main.Visible = True
        For Each btn As Button In P_Menu.Controls.OfType(Of Button)()
            btn.BackColor = Color.Transparent  ' Use the form's background color            
        Next
        Btn_Calculations.BackColor = Color.MediumAquamarine
        Btn_Exit.BackColor = Color.Black
        Btn_Exit.Enabled = True
        With Fm_Calcs
            .TopLevel = False
            .BringToFront()
            P_Main.Controls.Add(Fm_Calcs)
            .Show()
        End With
        Fm_Calcs.OnDisplayed()
    End Sub
    Private Sub Btn_Rings_Click(sender As Object, e As EventArgs) Handles Btn_Rings.Click
        P_Main.Controls.Clear()
        P_Main.Visible = True
        For Each btn As Button In P_Menu.Controls.OfType(Of Button)()
            btn.BackColor = Color.Transparent  ' Use the form's background color            
        Next
        Btn_Rings.BackColor = Color.MediumAquamarine
        Btn_Exit.BackColor = Color.Black
        Btn_Exit.Enabled = True
        With Fm_Rings
            .TopLevel = False
            .BringToFront()
            P_Main.Controls.Add(Fm_Rings)
            .Show()
        End With
        Fm_Rings.OnDisplayed()
    End Sub
    Private Sub Btn_Export_Click(sender As Object, e As EventArgs) Handles Btn_Export.Click
        P_Main.Controls.Clear()
        P_Main.Visible = True
        For Each btn As Button In P_Menu.Controls.OfType(Of Button)()
            btn.BackColor = Color.Transparent  ' Use the form's background color            
        Next
        Btn_Export.BackColor = Color.MediumAquamarine
        Btn_Exit.BackColor = Color.Black
        Btn_Exit.Enabled = True
        With Fm_Export
            .TopLevel = False
            .BringToFront()
            P_Main.Controls.Add(Fm_Export)
            .Show()
        End With
    End Sub

    Private Sub btn_Project_Click(sender As Object, e As EventArgs) Handles Btn_Project.Click
        P_Main.Controls.Clear()
        P_Main.Visible = True
        For Each btn As Button In P_Menu.Controls.OfType(Of Button)()
            btn.BackColor = Color.Transparent  ' Use the form's background color            
            btn.Enabled = False
        Next
        Btn_Exit.BackColor = Color.Black
        Btn_Exit.Enabled = True
        With Fm_GeoMoS_Connection
            .TopLevel = False
            .BringToFront()
            P_Main.Controls.Add(Fm_GeoMoS_Connection)
            .Show()
        End With
    End Sub



    Private Sub P_Main_Paint(sender As Object, e As PaintEventArgs) Handles P_Main.Paint
        Dim g As Graphics = e.Graphics
        Dim borderColor As Color = Color.Black
        Dim thickness As Integer = 1

        ' Right border
        g.DrawLine(New Pen(borderColor, thickness),
               P_Main.ClientRectangle.Width - 1, 0,
               P_Main.ClientRectangle.Width - 1, P_Main.ClientRectangle.Height)

        ' Bottom border
        g.DrawLine(New Pen(borderColor, thickness),
               0, P_Main.ClientRectangle.Height - 1,
               P_Main.ClientRectangle.Width, P_Main.ClientRectangle.Height - 1)

    End Sub

    Private Sub Fm_Main_Closing(sender As Object, e As CancelEventArgs) Handles Me.Closing
        Try
            If Readmecheck Then Config.README = Readmecheck
        Catch ex As Exception

        End Try

        If Not Config Is Nothing Then File.WriteAllText(SettingsJSON, JsonConvert.SerializeObject(Config, Formatting.Indented))

    End Sub

    Private Sub btn_info_Click(sender As Object, e As EventArgs) Handles btn_info.Click
        P_Main.Controls.Clear()
        P_Main.Visible = False
        For Each btn As Button In P_Menu.Controls.OfType(Of Button)()
            btn.BackColor = Color.Transparent  ' Use the form's background color            
        Next
        Btn_Exit.BackColor = Color.Black
    End Sub

    Private Sub LL_JSON_LinkClicked(sender As Object, e As LinkLabelLinkClickedEventArgs)

        If File.Exists(SettingsJSON) Then
            Process.Start(SettingsJSON)
        Else
            MessageBox.Show(SettingsJSON, "File not found")
        End If

    End Sub

    Private Sub Btn_Rings_EnabledChanged(sender As Object, e As EventArgs) Handles Btn_Rings.EnabledChanged
        Try
            Dim ThisProject = Config.Projects(Config.ActiveProject)
            Btn_Rings.Enabled = ThisProject IsNot Nothing AndAlso
                                ThisProject.Tunnels IsNot Nothing AndAlso
                                ThisProject.Tunnels.Any()
            If Not Me.Btn_Project.Enabled Then Throw New Exception("Project not enabled")
        Catch ex As Exception
            RemoveHandler Btn_Rings.EnabledChanged, AddressOf Btn_Rings_EnabledChanged
            Btn_Rings.Enabled = False
            AddHandler Btn_Rings.EnabledChanged, AddressOf Btn_Rings_EnabledChanged
        End Try
    End Sub

    Private Sub Btn_Points_EnabledChanged(sender As Object, e As EventArgs) Handles Btn_Points.EnabledChanged

        Try
            Dim ThisProject = Config.Projects(Config.ActiveProject)
            Btn_Points.Enabled = ThisProject IsNot Nothing AndAlso
                                 ThisProject.Tunnels IsNot Nothing AndAlso
                                 ThisProject.Tunnels.Any(Function(t) t.Rings IsNot Nothing AndAlso
                                                                     t.Rings.Any())
            If Not Me.Btn_Project.Enabled Then Throw New Exception("Project not enabled")
        Catch ex As Exception
            RemoveHandler Btn_Points.EnabledChanged, AddressOf Btn_Points_EnabledChanged
            Btn_Points.Enabled = False
            AddHandler Btn_Points.EnabledChanged, AddressOf Btn_Points_EnabledChanged
        End Try
    End Sub

    Private Sub Btn_Export_EnabledChanged(sender As Object, e As EventArgs) Handles Btn_Export.EnabledChanged
        Try
            Dim ThisProject = Config.Projects(Config.ActiveProject)
            Btn_Export.Enabled = ThisProject IsNot Nothing AndAlso
                                 ThisProject.Tunnels IsNot Nothing AndAlso
                                 ThisProject.Tunnels.Any() AndAlso
                                 ThisProject.Tunnels.All(Function(t) t.Rings IsNot Nothing AndAlso
                                                                     t.Rings.Any() AndAlso
                                                                     t.Rings.All(Function(r) r.Prisms IsNot Nothing AndAlso
                                                                                             r.Prisms.Any() AndAlso
                                                                                             r.Prisms.All(Function(p) p.Assigned)))
            If Not Me.Btn_Project.Enabled Then Throw New Exception("Project not enabled")
        Catch ex As Exception
            RemoveHandler Btn_Export.EnabledChanged, AddressOf Btn_Export_EnabledChanged
            Btn_Export.Enabled = False
            AddHandler Btn_Export.EnabledChanged, AddressOf Btn_Export_EnabledChanged
            RemoveHandler Btn_Calculations.EnabledChanged, AddressOf Btn_Calculations_EnabledChanged
            Btn_Calculations.Enabled = False
            AddHandler Btn_Calculations.EnabledChanged, AddressOf Btn_Calculations_EnabledChanged
        End Try

    End Sub

    Private Sub Btn_Tunnel_EnabledChanged(sender As Object, e As EventArgs) Handles Btn_Tunnel.EnabledChanged
        'Try
        '    If btn_info.Enabled AndAlso Btn_AddTunnel.Enabled Then
        '        Dim ThisProject = Config.Projects(Config.ActiveProject)
        '        Dim ThisTunnel = ThisProject.Tunnels(ThisProject.Tunnels.Count - 1)

        '        Btn_Points.Enabled = (ThisTunnel.Rings.Count > 0)
        '    End If

        'Catch ex As Exception
        '    Btn_Points.Enabled = False
        '    Btn_Export.Enabled = False
        '    Btn_Rings.Enabled = False
        '    Btn_Calculations.Enabled = False
        'End Try

        Try
            Dim ThisProject = Config.Projects(Config.ActiveProject)
            Btn_Tunnel.Enabled = IsNumeric(ThisProject.ActiveTunnelID)

            'ThisProject IsNot Nothing AndAlso
            '                     ThisProject.Tunnels IsNot Nothing AndAlso
            '                     ThisProject.Tunnels.Any() AndAlso
            '                     ThisProject.Tunnels.All(Function(t) t.Rings IsNot Nothing AndAlso
            '                                                         t.Rings.Any() AndAlso
            '                                                         t.Rings.All(Function(r) r.Prisms IsNot Nothing AndAlso
            '                                                                                 r.Prisms.Any() AndAlso
            '                                                                                 r.Prisms.All(Function(p) p.Assigned)))
            If Not Me.Btn_Project.Enabled Then Throw New Exception("Project not enabled")
        Catch ex As Exception
            RemoveHandler Btn_Tunnel.EnabledChanged, AddressOf Btn_Tunnel_EnabledChanged
            Btn_Tunnel.Enabled = False
            AddHandler Btn_Tunnel.EnabledChanged, AddressOf Btn_Tunnel_EnabledChanged
            Btn_Calculations.Enabled = False
        End Try
    End Sub

    Private Sub Btn_Calculations_EnabledChanged(sender As Object, e As EventArgs) Handles Btn_Calculations.EnabledChanged
        Try

            Dim ThisProject = Config.Projects(Config.ActiveProject)


            Dim allPrisms = ThisProject?.Tunnels?.Where(Function(t) t IsNot Nothing AndAlso t.Rings IsNot Nothing).SelectMany(Function(t) t.Rings).
                                                  Where(Function(r) r IsNot Nothing AndAlso r.Prisms IsNot Nothing).SelectMany(Function(r) r.Prisms).
                                                  Where(Function(p) p IsNot Nothing)
            Btn_Calculations.Enabled = allPrisms?.Any() AndAlso allPrisms.All(Function(p) p.Assigned)


            '        Btn_Calculations.Enabled =
            'ThisProject?.Tunnels?.
            '    Where(Function(t) t.Rings IsNot Nothing).
            '    SelectMany(Function(t) t.Rings).
            '    Where(Function(r) r.Prisms IsNot Nothing).
            '    SelectMany(Function(r) r.Prisms).
            '    Any() AndAlso
            'ThisProject.Tunnels.
            '    Where(Function(t) t.Rings IsNot Nothing).
            '    SelectMany(Function(t) t.Rings).
            '    Where(Function(r) r.Prisms IsNot Nothing).
            '    SelectMany(Function(r) r.Prisms).
            '    All(Function(p) p IsNot Nothing AndAlso p.Assigned)


            If Not Me.Btn_Project.Enabled Then Throw New Exception("Project not enabled")

        Catch ex As Exception
            RemoveHandler Btn_Calculations.EnabledChanged, AddressOf Btn_Calculations_EnabledChanged
            Btn_Calculations.Enabled = False
            AddHandler Btn_Calculations.EnabledChanged, AddressOf Btn_Calculations_EnabledChanged
        End Try
    End Sub
End Class
