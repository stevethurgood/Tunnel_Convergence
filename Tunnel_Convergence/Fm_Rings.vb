Imports System.ComponentModel
Imports System.Drawing.Text
Imports System.Windows.Forms.VisualStyles.VisualStyleElement

Public Class Fm_Rings
    Public Project As ProjectData = Fm_main.Config.Projects(Fm_main.Config.ActiveProject)

    Private Sub Fm_TunnelRings_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        Cbx_NumberOfPoints.DataSource = Enumerable.Range(3, 6).ToList()
        tb_NewRingName.Location = cbx_RingName.Location

        btn_Add.Image.Tag = "Add"
        btn_Remove.Image.Tag = "Remove"

        If Project IsNot Nothing AndAlso
       Project.Tunnels IsNot Nothing AndAlso
       Project.Tunnels.Count > 0 Then

            cbx_TunnelName.DataSource = Project.Tunnels
            cbx_TunnelName.DisplayMember = "Name"
            cbx_TunnelName.Enabled = True

            ' ✅ Use index directly
            If Project.ActiveTunnelID >= 0 AndAlso Project.ActiveTunnelID < Project.Tunnels.Count Then
                cbx_TunnelName.SelectedIndex = Project.ActiveTunnelID
            Else
                cbx_TunnelName.SelectedIndex = 0
            End If

            btn_Add.Enabled = True
            If Project.Tunnels(Project.ActiveTunnelID).Rings.Count = 1 Then CB_default.Checked = True
        Else
            cbx_TunnelName.DataSource = Nothing
            cbx_TunnelName.Enabled = False
            btn_Add.Enabled = False
        End If

    End Sub
    Public Sub OnDisplayed()
        Dim TunnelID As Int16 = Project.ActiveTunnelID
        cbx_TunnelName.SelectedIndex = -1
        cbx_TunnelName.SelectedIndex = TunnelID
        Try
            Dim RingID As Int16 = Project.Tunnels(Project.ActiveTunnelID).ActiveRingID
            cbx_RingName.SelectedIndex = -1
            cbx_RingName.SelectedIndex = RingID
        Catch ex As Exception
            cbx_RingName.Enabled = False
            Fm_main.Btn_Calculations.Enabled = False
            Fm_main.Btn_Points.Enabled = False
        End Try
        cbx_TunnelName.Enabled = (Project.Tunnels.Count >= 2)
        cbx_RingName.Enabled = (Project.Tunnels(Project.ActiveTunnelID).Rings.Count >= 2)

    End Sub
    Private Sub Cbx_NumberOfPoints_SelectedIndexChanged(sender As Object, e As EventArgs) Handles Cbx_NumberOfPoints.SelectedIndexChanged

        Select Case Cbx_NumberOfPoints.SelectedItem
            Case 3
                PB_TunnelArray.Image = My.Resources.Tunnel_Convergence_3
            Case 4
                PB_TunnelArray.Image = My.Resources.Tunnel_Convergence_4
            Case 5
                PB_TunnelArray.Image = My.Resources.Tunnel_Convergence_5
            Case 6
                PB_TunnelArray.Image = My.Resources.Tunnel_Convergence_6
            Case 7
                PB_TunnelArray.Image = My.Resources.Tunnel_Convergence_7
            Case 8
                PB_TunnelArray.Image = My.Resources.Tunnel_Convergence_8
        End Select
        Try
            If CB_default.Checked Then
                For Each ring In Project.Tunnels(cbx_TunnelName.SelectedIndex).Rings
                    ring.ArrayItems = Cbx_NumberOfPoints.SelectedIndex
                Next
            Else
                Project.Tunnels(cbx_TunnelName.SelectedIndex).Rings(cbx_RingName.SelectedIndex).ArrayItems = Cbx_NumberOfPoints.SelectedIndex
            End If

        Catch ex As Exception

        End Try

        Update_List()
    End Sub


    Private Sub cbx_TunnelName_DataSourceChanged(sender As Object, e As EventArgs) Handles cbx_TunnelName.DataSourceChanged
        cbx_RingName.Enabled = (cbx_TunnelName.Items.Count > 0)
    End Sub

    Private Sub btn_Add_Click(sender As Object, e As EventArgs) Handles btn_Add.Click
        Dim Tunnel = Project.Tunnels(Project.ActiveTunnelID)
        Dim TunnelRings As BindingList(Of Ring) = Tunnel.Rings

        If btn_Add.Image.Tag = "Add" Then
            tb_NewRingName.Visible = True

            Dim RingCH As Double
            If Tunnel.directionPositive Then
                RingCH = Tunnel.ChainageStart + TunnelRings.Count * Tunnel.ChainageInterval
            Else
                RingCH = Tunnel.ChainageStart - TunnelRings.Count * Tunnel.ChainageInterval
            End If

            Dim baseName As String = "CH" & Format(RingCH, "0000")
            Dim newName As String = baseName

            Dim suffixIndex As Integer = 0
            Dim exists As Boolean

            Do
                exists = Tunnel.Rings.Any(Function(r) r.RingName.Equals(newName, StringComparison.OrdinalIgnoreCase))
                If exists Then
                    ' Convert 0=a, 1=b, 2=c etc.
                    Dim suffix As String = Chr(97 + suffixIndex) ' 97 = "a"
                    newName = baseName & suffix
                    suffixIndex += 1
                End If

            Loop While exists

            If suffixIndex > 0 Then
                MessageBox.Show("Ring already exists. Using next available name: " & newName,
                    "Duplicate",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information)
            End If

            ' ✅ Only set if valid
            tb_NewRingName.Text = newName
            tb_NewRingName.Focus()
            Return
        End If

        Dim NewRing = Project.Tunnels(cbx_TunnelName.SelectedIndex).AddRing(tb_NewRingName.Text, Cbx_NumberOfPoints.SelectedIndex)
        update_RingNameCBX()

        cbx_RingName.Enabled = True
        cbx_RingName.SelectedItem = NewRing
        Project.Tunnels(Project.ActiveTunnelID).ActiveRingID = cbx_RingName.SelectedIndex

        tb_NewRingName.Visible = False
        Cbx_NumberOfPoints.Enabled = (TunnelRings.Count > 0)
        btn_Remove.Enabled = (cbx_RingName.Enabled And TunnelRings.Count > 1)
        CB_default.Enabled = (TunnelRings.Count > 0)

        If TunnelRings.Count = 1 Then CB_default.Checked = True

    End Sub
    Sub update_RingNameCBX()

        cbx_RingName.DataSource = Nothing

        If Project IsNot Nothing AndAlso
           Project.Tunnels IsNot Nothing AndAlso
           Project.ActiveTunnelID >= 0 AndAlso
           Project.ActiveTunnelID < Project.Tunnels.Count AndAlso
           Project.Tunnels(Project.ActiveTunnelID) IsNot Nothing AndAlso
           Project.Tunnels(Project.ActiveTunnelID).Rings IsNot Nothing Then
            cbx_RingName.DataSource = Project.Tunnels(Project.ActiveTunnelID).Rings
            cbx_RingName.DisplayMember = "RingName"
        End If

        Update_List()

    End Sub
    Sub Update_List()

        Lbx_Rings.Items.Clear()

        If Project Is Nothing OrElse
           Project.Tunnels Is Nothing OrElse
           cbx_TunnelName.SelectedIndex < 0 OrElse
           cbx_TunnelName.SelectedIndex >= Project.Tunnels.Count Then Exit Sub

        Dim tunnel = Project.Tunnels(cbx_TunnelName.SelectedIndex)

        If tunnel Is Nothing OrElse tunnel.Rings Is Nothing Then Exit Sub

        For Each item As Ring In tunnel.Rings
            Lbx_Rings.Items.Add($"{item.RingName}: {item.ArrayItems + 3}")
        Next

    End Sub

    Private Sub tb_NewRingName_VisibleChanged(sender As Object, e As EventArgs) Handles tb_NewRingName.VisibleChanged

        For Each btn As Windows.Forms.Button In Fm_main.P_Title.Controls.OfType(Of Windows.Forms.Button)()
            btn.Enabled = Not tb_NewRingName.Visible
            Me.Refresh()
        Next
        For Each btn As Windows.Forms.Button In Fm_main.P_Menu.Controls.OfType(Of Windows.Forms.Button)()
            btn.Enabled = Not tb_NewRingName.Visible
            Me.Refresh()
        Next

        If tb_NewRingName.Visible Then
            btn_Add.Image = My.Resources.save
            btn_Add.Image.Tag = "Save"
            btn_Remove.Image = My.Resources.cancel
            btn_Remove.Image.Tag = "Cancel"
        Else
            btn_Add.Image = My.Resources.add
            btn_Add.Image.Tag = "Add"
            btn_Remove.Image = My.Resources.remove
            btn_Remove.Image.Tag = "Remove"
        End If
    End Sub

    Private Sub btn_Remove_Click(sender As Object, e As EventArgs) Handles btn_Remove.Click
        If btn_Remove.Image.Tag = "Cancel" Then
            tb_NewRingName.Visible = False
            tb_NewRingName.Text = String.Empty
            Return
        End If
        Project.Tunnels(cbx_TunnelName.SelectedIndex).Rings.Remove(cbx_RingName.SelectedItem)

        update_RingNameCBX()
        btn_Remove.Enabled = (Project.Tunnels(cbx_TunnelName.SelectedIndex).Rings.Count > 1)
        Update_List()
    End Sub

    Private Sub CB_default_CheckedChanged(sender As Object, e As EventArgs) Handles CB_default.CheckedChanged
        If Not CB_default.Checked Then Return
        For Each ring In Project.Tunnels(cbx_TunnelName.SelectedIndex).Rings
            ring.ArrayItems = Cbx_NumberOfPoints.SelectedIndex
        Next
        Update_List()
    End Sub

    'Private Sub Cbx_NumberOfPoints_EnabledChanged(sender As Object, e As EventArgs) Handles Cbx_NumberOfPoints.EnabledChanged
    '    'If Cbx_NumberOfPoints.SelectedIndex Is Nothing Then
    '    Dim value As Integer = Cbx_NumberOfPoints.SelectedValue ' default value
    '    Try
    '        If cbx_RingName.SelectedIndex >= 0 Then
    '            value = Project.Tunnels(cbx_TunnelName.SelectedIndex).Rings(cbx_RingName.SelectedIndex).ArrayItems
    '        End If
    '    Catch ex As Exception

    '    End Try
    '    Try
    '        RemoveHandler Btn_Calculations.EnabledChanged, AddressOf Cbx_NumberOfPoints_EnabledChanged
    '        Btn_Calculations.Enabled = False
    '        AddHandler Btn_Calculations.EnabledChanged, AddressOf Cbx_NumberOfPoints_EnabledChanged

    '        Cbx_NumberOfPoints.SelectedIndex = value

    '    Catch ex As Exception

    '    End Try
    '    'Lbx_CH.Visible = Cbx_NumberOfPoints.Enabled
    '    CB_default.Enabled = Cbx_NumberOfPoints.Enabled
    'End Sub

    Private Sub cbx_TunnelName_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cbx_TunnelName.SelectedIndexChanged
        Project.ActiveTunnelID = cbx_TunnelName.SelectedIndex
        update_RingNameCBX()
    End Sub

    Private Sub cbx_RingName_Changed(sender As Object, e As EventArgs) Handles cbx_RingName.DisplayMemberChanged
        cbx_RingName.Enabled = cbx_RingName.Items.Count > 0
        btn_Remove.Enabled = Project IsNot Nothing AndAlso
                             Project.Tunnels IsNot Nothing AndAlso
                             Project.ActiveTunnelID >= 0 AndAlso
                             Project.ActiveTunnelID < Project.Tunnels.Count AndAlso
                             Project.Tunnels(Project.ActiveTunnelID)?.Rings?.Count > 1
        btn_Add.Enabled = True

    End Sub

    Private Sub cbx_RingName_EnabledChanged(sender As Object, e As EventArgs) Handles cbx_RingName.EnabledChanged
        Cbx_NumberOfPoints.Enabled = cbx_RingName.Enabled
    End Sub

    Private Sub cbx_RingName_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cbx_RingName.SelectedIndexChanged
        If cbx_RingName.SelectedIndex = -1 Then Exit Sub
        Try
            Project.Tunnels(cbx_TunnelName.SelectedIndex).ActiveRingID = cbx_RingName.SelectedIndex
            Cbx_NumberOfPoints.SelectedIndex = Project.Tunnels(Project.ActiveTunnelID).Rings(Project.Tunnels(Project.ActiveTunnelID).ActiveRingID).ArrayItems

        Catch ex As Exception

        End Try
    End Sub

    Private Sub NUD_Interval_ValueChanged(sender As Object, e As EventArgs) Handles NUD_Interval.ValueChanged

        If cbx_TunnelName.SelectedIndex >= 0 AndAlso cbx_TunnelName.SelectedIndex < Project.Tunnels.Count Then
            Project.Tunnels(cbx_TunnelName.SelectedIndex).ChainageInterval = NUD_Interval.Value
        End If

    End Sub
End Class