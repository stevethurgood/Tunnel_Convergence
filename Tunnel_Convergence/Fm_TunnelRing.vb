Public Class Fm_TunnelRing

    Public Project As ProjectData = Fm_main.Config.Projects(Fm_main.Config.ActiveProject)

    Private _CH_BaseFont As Font
    Private _CH_BaseColor As Color

    Private Sub Fm_TunnelRing_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        _CH_BaseFont = L_OuterCH.Font
        _CH_BaseColor = L_OuterCH.ForeColor

        tb_NewName.Location = cbx_Name.Location 'New Point(160, 94)

        btn_Add.Image.Tag = "Add"
        btn_Remove.Image.Tag = "Remove"

        If Project.Tunnels.Count > 0 Then
            cbx_Name.DataSource = Project.Tunnels
            cbx_Name.DisplayMember = "Name"
            cbx_Name.Enabled = True
            For Each item As Tunnel In cbx_Name.Items
                ' Check if the key matches the stored string
                If item.Name.Equals(Project.Active, StringComparison.OrdinalIgnoreCase) Then
                    ' Set the selected item
                    cbx_Name.SelectedItem = item
                    Exit For
                End If
            Next
        Else
            cbx_Name.DataSource = Nothing
            cbx_Name.Enabled = False
            btn_Add.Enabled = True
        End If

        nud_CHstart.Enabled = (cbx_Name.Items.Count > 0)

    End Sub
    Private Sub rb_positive_CheckedChanged(sender As Object, e As EventArgs) Handles rb_positive.CheckedChanged

        Project.Tunnels(cbx_Name.SelectedIndex).directionPositive = rb_positive.Checked
        If rb_positive.Checked Then
            PB_Chainage.Image = My.Resources.CH_Positive

            L_InnerCH.Text = $"Tunnel CH (<{Project.Tunnels(cbx_Name.SelectedIndex).chainageStart}m)"
            L_InnerCH.ForeColor = _CH_BaseColor
            L_InnerCH.Font = _CH_BaseFont

            L_OuterCH.Text = $"Start CH ({Project.Tunnels(cbx_Name.SelectedIndex).chainageStart}m)"
            L_OuterCH.ForeColor = Color.FromArgb(0, 120, 215)
            L_OuterCH.Font = New Font(L_OuterCH.Font, FontStyle.Bold)
        End If
    End Sub

    Private Sub rb_Negative_CheckedChanged(sender As Object, e As EventArgs) Handles rb_Negative.CheckedChanged
        Project.Tunnels(cbx_Name.SelectedIndex).directionPositive = Not rb_Negative.Checked
        If rb_Negative.Checked Then
            PB_Chainage.Image = My.Resources.CH_Negative

            L_InnerCH.Text = $"Start CH ({Project.Tunnels(cbx_Name.SelectedIndex).chainageStart}m)"
            L_InnerCH.ForeColor = Color.FromArgb(0, 120, 215)
            L_InnerCH.Font = New Font(L_OuterCH.Font, FontStyle.Bold)

            L_OuterCH.Text = $"Tunnel CH (<{Project.Tunnels(cbx_Name.SelectedIndex).chainageStart}m)"
            L_OuterCH.ForeColor = _CH_BaseColor
            L_OuterCH.Font = _CH_BaseFont
        End If

    End Sub

    Private Sub nud_CHstart_ValueChanged(sender As Object, e As EventArgs) Handles nud_CHstart.ValueChanged
        Try
            Project.Tunnels(Project.Active).chainageStart = nud_CHstart.Value
            If Project.Tunnels(cbx_Name.SelectedIndex).directionPositive Then
                rb_positive_CheckedChanged(sender, e)
            Else
                rb_Negative_CheckedChanged(sender, e)
            End If
        Catch ex As Exception

        End Try
    End Sub

    Private Sub btn_Add_Click(sender As Object, e As EventArgs) Handles btn_Add.Click
        If btn_Add.Image.Tag = "Add" Then
            tb_NewName.Visible = True
            Dim i As Int16 = 1
            While Project.Tunnels.Any(Function(t) t.Name = "Tunnel" & Format(Project.Tunnels.Count + i, "00"))
                i += 1
            End While

            tb_NewName.Text = "Tunnel" & Format(Project.Tunnels.Count + i, "00")
            tb_NewName.Focus()
            Return
        End If

        Project.AddTunnel(tb_NewName.Text, nud_CHstart.Value, vbTrue)
        update_TunnelNameCBX()
        rb_positive.Checked = True

        cbx_Name.Enabled = True
        cbx_Name.SelectedIndex = Project.Tunnels.Count - 1

        tb_NewName.Visible = False
        nud_CHstart.Enabled = (cbx_Name.Items.Count > 0)
        btn_Remove.Enabled = (cbx_Name.Enabled And Project.Tunnels.Count > 1)
    End Sub
    Sub update_TunnelNameCBX()
        cbx_Name.DataSource = Project.Tunnels
        cbx_Name.DisplayMember = "Name"

    End Sub

    Private Sub btn_Remove_Click(sender As Object, e As EventArgs) Handles btn_Remove.Click
        If btn_Remove.Image.Tag = "Cancel" Then
            tb_NewName.Visible = False
            tb_NewName.Text = String.Empty
            Return
        End If

        'For Each cp As CANTpair In cbx_LineName.SelectedValue.CANTpairs
        '    Project.Prisms.Find(Function(x) x.Name = cp.Prism2.Name).Status = String.Empty
        '    Project.Prisms.Find(Function(x) x.Name = cp.Prism1.Name).Status = String.Empty
        'Next

        Project.Tunnels.Remove(cbx_Name.SelectedItem)
        'update_LineNameCBX()

        btn_Remove.Enabled = (Project.Tunnels.Count > 1)



    End Sub

    Private Sub cbx_LineName_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cbx_Name.SelectedIndexChanged
        rb_positive.Checked = Project.Tunnels(cbx_Name.SelectedIndex).directionPositive
        nud_CHstart.Value = Project.Tunnels(cbx_Name.SelectedIndex).chainageStart

        If Project.Tunnels(cbx_Name.SelectedIndex).directionPositive Then
            rb_positive.Checked = True
        Else
            rb_Negative.Checked = True
        End If
        Project.Active = cbx_Name.SelectedIndex
    End Sub

    Private Sub tb_NewName_TextChanged(sender As Object, e As EventArgs) Handles tb_NewName.TextChanged
        If tb_NewName.Text.Length > 0 Then
            btn_Add.Enabled = Not Project.Tunnels.Any(Function(t) t.Name = tb_NewName.Text)
        Else
            btn_Add.Enabled = False
        End If

        'btn_Add.Enabled = tb_NewName.Text.Length > 0 AndAlso
        'Not Project.Tunnels.Any(Function(t) t.Name = tb_NewName.Text)

        'If tb_NewName.Text.Length > 0 Then
        '    btn_Add.Enabled = Not Project.Tunnels.Any(Function(t) t.Name = tb_NewName.Text)
        'Else
        '    btn_Add.Enabled = False
        'End If
    End Sub

    Private Sub nud_CHstart_EnabledChanged(sender As Object, e As EventArgs) Handles nud_CHstart.EnabledChanged
        rb_Negative.Enabled = nud_CHstart.Enabled
        rb_positive.Enabled = nud_CHstart.Enabled

    End Sub

    Private Sub tb_NewName_VisibleChanged(sender As Object, e As EventArgs) Handles tb_NewName.VisibleChanged
        nud_CHstart.Enabled = Not tb_NewName.Visible

        For Each btn As Windows.Forms.Button In Fm_main.P_Title.Controls.OfType(Of Windows.Forms.Button)()
            btn.Enabled = Not tb_NewName.Visible
            Me.Refresh()
        Next
        For Each btn As Windows.Forms.Button In Fm_main.P_Menu.Controls.OfType(Of Windows.Forms.Button)()
            btn.Enabled = Not tb_NewName.Visible
            Me.Refresh()
        Next

        If tb_NewName.Visible Then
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
End Class