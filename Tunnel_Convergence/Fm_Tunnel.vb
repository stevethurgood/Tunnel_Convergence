Imports System.Windows.Forms.VisualStyles.VisualStyleElement

Public Class Fm_Tunnel

    Public Project As ProjectData = Fm_main.Config.Projects(Fm_main.Config.ActiveProject)

    Private _CH_BaseFont As Font
    Private _CH_BaseColor As Color
    Private originalImage As Image
    Private flashCount As Integer = 0
    Private flashState As Boolean = False


    Private Sub Timer1_Tick(sender As Object, e As EventArgs) Handles Timer1.Tick

        flashState = Not flashState
        flashCount += 1

        btn_Add.Image = If(flashState, My.Resources.AddGreen, My.Resources.add)
        btn_Add.Image.Tag = "Add"
        'If flashCount > 10 Then ' ~5 seconds
        '    Timer1.Stop()
        '    btn_Add.Image = My.Resources.add
        '    flashCount = 0
        'End If
    End Sub

    Private Sub UpdateImageState()

        Dim hasData As Boolean =
        cbx_Tunnel.DataSource IsNot Nothing OrElse cbx_Tunnel.Items.Count > 0

        If hasData Then
            Timer1.Stop()
            btn_Add.Image = My.Resources.AddGreen
            btn_Add.Image.Tag = "Add"
        Else
            Timer1.Start() ' flash if missing data
        End If

    End Sub



    Private Sub Fm_TunnelRing_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        originalImage = PB_arrow.Image
        _CH_BaseFont = L_OuterCH.Font
        _CH_BaseColor = L_OuterCH.ForeColor

        tb_NewTunnel.Location = cbx_Tunnel.Location 'New Point(160, 94)

        btn_Add.Image.Tag = "Add"
        btn_Remove.Image.Tag = "Remove"

        If Project.Tunnels.Count > 0 Then
            cbx_Tunnel.DataSource = Project.Tunnels
            cbx_Tunnel.DisplayMember = "Name"
            cbx_Tunnel.Enabled = True
            For Each item As Tunnel In cbx_Tunnel.Items
                ' Check if the key matches the stored string
                If item.Name.Equals(Project.ActiveTunnelID, StringComparison.OrdinalIgnoreCase) Then
                    ' Set the selected item
                    cbx_Tunnel.SelectedItem = item
                    tb_NewTunnel.Text = item.Name
                    Exit For
                End If
            Next
        Else
            cbx_Tunnel.DataSource = Nothing
            cbx_Tunnel.Enabled = False

        End If
        update_TunnelNameCBX()
        nud_TunnelCHstart.Enabled = (cbx_Tunnel.Items.Count > 0)
        'btn_Add.Enabled = (Project.Tunnels.Count > 0)
        btn_Remove.Enabled = (Project.Tunnels.Count > 1)
        Timer1.Start()
    End Sub
    Public Sub OnDisplayed()

        If cbx_Tunnel.DataSource Is Nothing OrElse cbx_Tunnel.Items.Count = 0 Then Exit Sub

        Dim tunnelID = Project.ActiveTunnelID

        If tunnelID >= 0 AndAlso tunnelID < cbx_Tunnel.Items.Count Then
            cbx_Tunnel.SelectedIndex = tunnelID
        Else
            cbx_Tunnel.SelectedIndex = -1
        End If
    End Sub
    Private Sub rb_positive_CheckedChanged(sender As Object, e As EventArgs) Handles rb_Positive.CheckedChanged
        Try
            Project.Tunnels(cbx_Tunnel.SelectedIndex).directionPositive = rb_Positive.Checked
            If rb_Positive.Checked Then
                PB_Chainage.Image = My.Resources.CH_Positive
                nud_TunnelCHstart_ValueChanged(sender, e)
            End If
            L_InnerCH.Visible = True
            L_OuterCH.Visible = True
            PB_arrow.Visible = True
        Catch ex As Exception

        End Try

    End Sub

    Private Sub rb_Negative_CheckedChanged(sender As Object, e As EventArgs) Handles rb_Negative.CheckedChanged
        Project.Tunnels(cbx_Tunnel.SelectedIndex).directionPositive = Not rb_Negative.Checked
        Dim imgCopy As Image = CType(originalImage.Clone(), Image)

        If rb_Negative.Checked Then

            PB_Chainage.Image = My.Resources.CH_Negative
            imgCopy.RotateFlip(RotateFlipType.Rotate180FlipNone)
            nud_TunnelCHstart_ValueChanged(sender, e)
            L_InnerCH.Visible = True
            L_OuterCH.Visible = True
            PB_arrow.Visible = True
        End If
        PB_arrow.Image = imgCopy
        Me.Refresh()

    End Sub

    Private Sub nud_TunnelCHstart_ValueChanged(sender As Object, e As EventArgs) Handles nud_TunnelCHstart.ValueChanged
        nud_TunnelCHstart_TextChanged(sender, e)
    End Sub
    Private Sub nud_TunnelCHstart_TextChanged(sender As Object, e As EventArgs) Handles nud_TunnelCHstart.TextChanged
        Try
            Project.Tunnels(cbx_Tunnel.SelectedIndex).ChainageStart = nud_TunnelCHstart.Value
            If rb_Negative.Checked Then
                L_InnerCH.Text = $"Start ({Project.Tunnels(cbx_Tunnel.SelectedIndex).ChainageStart}m)"
                L_OuterCH.Text = ""
            Else
                L_InnerCH.Text = ""
                L_OuterCH.Text = $"Start ({Project.Tunnels(cbx_Tunnel.SelectedIndex).ChainageStart}m)"
            End If

        Catch ex As Exception

        End Try
    End Sub

    Private Sub btn_Add_Click(sender As Object, e As EventArgs) Handles btn_Add.Click
        Timer1.Stop()

        If btn_Add.Image.Tag = "Add" Then
            tb_NewTunnel.Visible = True
            Dim i As Int16 = 1
            While Project.Tunnels.Any(Function(t) t.Name = "Tunnel" & Format(Project.Tunnels.Count + i, "00"))
                i += 1
            End While

            tb_NewTunnel.Text = "Tunnel" & Format(Project.Tunnels.Count + i, "00")
            tb_NewTunnel.Focus()
            Return
        End If

        Dim NewTunnel = Project.AddTunnel(tb_NewTunnel.Text, nud_TunnelCHstart.Value, vbTrue)
        update_TunnelNameCBX()
        rb_Positive.Checked = True

        cbx_Tunnel.Enabled = True
        cbx_Tunnel.SelectedItem = NewTunnel 'Project.Tunnels.Count - 1

        tb_NewTunnel.Visible = False
        nud_TunnelCHstart.Enabled = (cbx_Tunnel.Items.Count > 0)
        btn_Remove.Enabled = (cbx_Tunnel.Enabled And Project.Tunnels.Count > 1)
        Project.ActiveTunnelID = cbx_Tunnel.SelectedIndex
    End Sub
    Sub update_TunnelNameCBX()
        If cbx_Tunnel.DataSource Is Nothing Then
            cbx_Tunnel.DataSource = Project.Tunnels
            cbx_Tunnel.DisplayMember = "Name"
        End If
    End Sub

    Private Sub btn_Remove_Click(sender As Object, e As EventArgs) Handles btn_Remove.Click
        If btn_Remove.Image.Tag = "Cancel" Then
            tb_NewTunnel.Visible = False
            tb_NewTunnel.Text = String.Empty
            Return
        End If

        Project.Tunnels.Remove(cbx_Tunnel.SelectedItem)
        update_TunnelNameCBX()

        btn_Remove.Enabled = (Project.Tunnels.Count > 1)
    End Sub

    Private Sub cbx_LineName_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cbx_Tunnel.SelectedIndexChanged
        nud_TunnelCHstart.Value = Project.Tunnels(cbx_Tunnel.SelectedIndex).ChainageStart
        If Project.Tunnels(cbx_Tunnel.SelectedIndex).directionPositive Then
            rb_Positive.Checked = True
        Else
            rb_Negative.Checked = True
        End If
        Project.ActiveTunnelID = cbx_Tunnel.SelectedIndex
    End Sub

    Private Sub tb_NewTunnel_TextChanged(sender As Object, e As EventArgs) Handles tb_NewTunnel.TextChanged
        If tb_NewTunnel.Text.Length > 0 Then
            btn_Add.Enabled = Not Project.Tunnels.Any(Function(t) t.Name = tb_NewTunnel.Text)
        Else
            btn_Add.Enabled = False
        End If
    End Sub

    Private Sub nud_TunnelCHstart_EnabledChanged(sender As Object, e As EventArgs) Handles nud_TunnelCHstart.EnabledChanged
        rb_Negative.Enabled = nud_TunnelCHstart.Enabled
        rb_Positive.Enabled = nud_TunnelCHstart.Enabled

    End Sub

    Private Sub tb_NewTunnel_VisibleChanged(sender As Object, e As EventArgs) Handles tb_NewTunnel.VisibleChanged
        nud_TunnelCHstart.Enabled = Not tb_NewTunnel.Visible

        For Each btn As Windows.Forms.Button In Fm_main.P_Title.Controls.OfType(Of Windows.Forms.Button)()
            btn.Enabled = Not tb_NewTunnel.Visible
            Me.Refresh()
        Next
        For Each btn As Windows.Forms.Button In Fm_main.P_Menu.Controls.OfType(Of Windows.Forms.Button)()
            btn.Enabled = Not tb_NewTunnel.Visible
            Me.Refresh()
        Next

        If tb_NewTunnel.Visible Then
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