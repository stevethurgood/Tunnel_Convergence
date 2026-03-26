Imports System.ComponentModel
Imports System.Drawing.Text

Public Class Fm_TunnelRings
    Public Project As ProjectData = Fm_main.Config.Projects(Fm_main.Config.ActiveProject)

    Private Sub Fm_TunnelRings_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Cbx_NumberOfPoints.DataSource = Enumerable.Range(3, 6).ToList()
        tb_NewRingName.Location = cbx_RingName.Location

        btn_Add.Image.Tag = "Add"
        btn_Remove.Image.Tag = "Remove"

        If Project.Tunnels.Count > 0 Then
            cbx_TunnelName.DataSource = Project.Tunnels
            cbx_TunnelName.DisplayMember = "Name"
            cbx_TunnelName.Enabled = True
            For Each item As Tunnel In cbx_TunnelName.Items
                ' Check if the key matches the stored string
                If item.Name.Equals(Project.Active, StringComparison.OrdinalIgnoreCase) Then
                    ' Set the selected item
                    cbx_TunnelName.SelectedItem = item
                    Exit For
                End If
            Next
        Else
            cbx_TunnelName.DataSource = Nothing
            cbx_TunnelName.Enabled = False
            btn_Add.Enabled = True
        End If
    End Sub
    Private Sub Cbx_NumberOfPoints_SelectedIndexChanged(sender As Object, e As EventArgs) Handles Cbx_NumberOfPoints.SelectedIndexChanged
        If Cbx_NumberOfPoints.Enabled = False Then Exit Sub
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
        Dim TunnelRings As BindingList(Of Ring) = Project.Tunnels(cbx_TunnelName.SelectedIndex).Rings

        If btn_Add.Image.Tag = "Add" Then
            tb_NewRingName.Visible = True
            Dim i As Int16 = 1
            While TunnelRings.Any(Function(t) t.Name = "Ring" & Format(TunnelRings.Count + i, "00"))
                i += 1
            End While

            tb_NewRingName.Text = "Ring" & Format(TunnelRings.Count + i, "00")
            tb_NewRingName.Focus()
            Return
        End If

        Dim NewRing = Project.Tunnels(cbx_TunnelName.SelectedIndex).AddRing(tb_NewRingName.Text)
        update_RingNameCBX()

        Update_List()
        cbx_RingName.Enabled = True
        cbx_RingName.SelectedItem = NewRing

        tb_NewRingName.Visible = False
        Cbx_NumberOfPoints.Enabled = (TunnelRings.Count > 0)
        btn_Remove.Enabled = (cbx_RingName.Enabled And TunnelRings.Count > 1)
    End Sub
    Sub update_RingNameCBX()
        If cbx_RingName.DataSource Is Nothing Then
            cbx_RingName.DataSource =
            Project.Tunnels(cbx_TunnelName.SelectedIndex).Rings
            cbx_RingName.DisplayMember = "Name"
        End If
    End Sub
    Sub Update_List()

        Lbx_CH.Items.Clear()
        Try
            For Each item As Ring In Project.Tunnels(cbx_TunnelName.SelectedIndex).Rings
                Lbx_CH.Items.Add($"{item.Name}: {item.ArrayItems + 3}")
            Next
        Catch ex As Exception

        End Try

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
            ring.ArrayItems = Cbx_NumberOfPoints.SelectedValue
        Next
        Update_List()
    End Sub

    Private Sub Cbx_NumberOfPoints_EnabledChanged(sender As Object, e As EventArgs) Handles Cbx_NumberOfPoints.EnabledChanged
        Dim value As Integer = 5 ' default value

        If cbx_RingName.SelectedIndex >= 0 Then
            value = Project.Tunnels(cbx_TunnelName.SelectedIndex) _
                .Rings(cbx_RingName.SelectedIndex) _
                .ArrayItems
        End If
        Try
            Cbx_NumberOfPoints.SelectedIndex = value
        Catch ex As Exception

        End Try
        Lbx_CH.Visible = Cbx_NumberOfPoints.Enabled
        CB_default.Enabled = Cbx_NumberOfPoints.Enabled
    End Sub
End Class