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
            'AllPoints_Load()
            'Project.PopulateRailLines()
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


        Catch ex As Exception
            CreateRecursiveFolders(AppPath)
            If Not Environment.UserName = "THST" Then
                Dim result As DialogResult = MessageBox.Show("Have you read the manual for this application?", "First run detected", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
                If result = DialogResult.No Then Application.Exit()
                If result = DialogResult.Yes Then Readmecheck = True
            End If
            btn_Project_Click(sender, e)
            '  Finally
            '      btn_info_Click(sender, e)
        End Try



    End Sub
    Private Sub Btn_Exit_Click(sender As Object, e As EventArgs) Handles Btn_Exit.Click
        Me.Close()
    End Sub

    Private Sub Btn_AddTunnel_Click(sender As Object, e As EventArgs) Handles Btn_AddTunnel.Click
        P_Main.Controls.Clear()
        P_Main.Visible = True
        For Each btn As Button In P_Menu.Controls.OfType(Of Button)()
            btn.BackColor = Color.Transparent  ' Use the form's background color            
        Next
        Btn_AddTunnel.BackColor = Color.LightSteelBlue
        Btn_Exit.BackColor = Color.Black
        Btn_Exit.Enabled = True
        With Fm_TunnelRing
            .TopLevel = False
            .BringToFront()
            P_Main.Controls.Add(Fm_TunnelRing)
            .Show()
        End With
    End Sub

    Private Sub Btn_Points_Click(sender As Object, e As EventArgs) Handles Btn_Points.Click
        P_Main.Controls.Clear()
        P_Main.Visible = True
        For Each btn As Button In P_Menu.Controls.OfType(Of Button)()
            btn.BackColor = Color.Transparent  ' Use the form's background color            
            'btn.Enabled = False
        Next
        Btn_Points.BackColor = Color.LightSteelBlue
        Btn_Exit.BackColor = Color.Black
        Btn_Exit.Enabled = True
        With Fm_RingConfig
            .TopLevel = False
            .BringToFront()
            P_Main.Controls.Add(Fm_RingConfig)
            .Show()
        End With
    End Sub

    Private Sub Btn_Vectors_Click(sender As Object, e As EventArgs) Handles Btn_Vectors.Click
        P_Main.Controls.Clear()
        P_Main.Visible = True
        For Each btn As Button In P_Menu.Controls.OfType(Of Button)()
            btn.BackColor = Color.Transparent  ' Use the form's background color            
        Next
        Btn_Vectors.BackColor = Color.LightSteelBlue
        Btn_Exit.BackColor = Color.Black
        Btn_Exit.Enabled = True
        With Fm_Calcs
            .TopLevel = False
            .BringToFront()
            P_Main.Controls.Add(Fm_Calcs)
            .Show()
        End With
    End Sub
    Private Sub Btn_Rings_Click(sender As Object, e As EventArgs) Handles Btn_Rings.Click
        P_Main.Controls.Clear()
        P_Main.Visible = True
        For Each btn As Button In P_Menu.Controls.OfType(Of Button)()
            btn.BackColor = Color.Transparent  ' Use the form's background color            
        Next
        Btn_Vectors.BackColor = Color.LightSteelBlue
        Btn_Exit.BackColor = Color.Black
        Btn_Exit.Enabled = True
        With Fm_TunnelRings
            .TopLevel = False
            .BringToFront()
            P_Main.Controls.Add(Fm_TunnelRings)
            .Show()
        End With
    End Sub
    Private Sub Btn_Export_Click(sender As Object, e As EventArgs) Handles Btn_Export.Click
        P_Main.Controls.Clear()
        P_Main.Visible = True
        For Each btn As Button In P_Menu.Controls.OfType(Of Button)()
            btn.BackColor = Color.Transparent  ' Use the form's background color            
        Next
        Btn_Export.BackColor = Color.LightSteelBlue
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


End Class
