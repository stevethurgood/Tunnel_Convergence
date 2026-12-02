<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Fm_Tunnel
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container()
        Me.rb_Negative = New System.Windows.Forms.RadioButton()
        Me.rb_Positive = New System.Windows.Forms.RadioButton()
        Me.nud_TunnelCHstart = New System.Windows.Forms.NumericUpDown()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.cbx_Tunnel = New System.Windows.Forms.ComboBox()
        Me.Label14 = New System.Windows.Forms.Label()
        Me.tb_NewTunnel = New System.Windows.Forms.TextBox()
        Me.L_OuterCH = New System.Windows.Forms.Label()
        Me.L_InnerCH = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.PB_arrow = New System.Windows.Forms.PictureBox()
        Me.btn_Remove = New System.Windows.Forms.Button()
        Me.btn_Add = New System.Windows.Forms.Button()
        Me.PB_Chainage = New System.Windows.Forms.PictureBox()
        Me.Timer1 = New System.Windows.Forms.Timer(Me.components)
        CType(Me.nud_TunnelCHstart, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PB_arrow, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PB_Chainage, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'rb_Negative
        '
        Me.rb_Negative.AutoSize = True
        Me.rb_Negative.Enabled = False
        Me.rb_Negative.Location = New System.Drawing.Point(54, 254)
        Me.rb_Negative.Name = "rb_Negative"
        Me.rb_Negative.Size = New System.Drawing.Size(170, 23)
        Me.rb_Negative.TabIndex = 74
        Me.rb_Negative.TabStop = True
        Me.rb_Negative.Text = "Negative (decreasing)"
        Me.rb_Negative.UseVisualStyleBackColor = True
        '
        'rb_Positive
        '
        Me.rb_Positive.AutoSize = True
        Me.rb_Positive.Enabled = False
        Me.rb_Positive.Location = New System.Drawing.Point(54, 215)
        Me.rb_Positive.Name = "rb_Positive"
        Me.rb_Positive.Size = New System.Drawing.Size(155, 23)
        Me.rb_Positive.TabIndex = 75
        Me.rb_Positive.TabStop = True
        Me.rb_Positive.Text = "Positve (increasing)"
        Me.rb_Positive.UseVisualStyleBackColor = True
        '
        'nud_TunnelCHstart
        '
        Me.nud_TunnelCHstart.DecimalPlaces = 3
        Me.nud_TunnelCHstart.Enabled = False
        Me.nud_TunnelCHstart.Location = New System.Drawing.Point(160, 151)
        Me.nud_TunnelCHstart.Maximum = New Decimal(New Integer() {10000000, 0, 0, 0})
        Me.nud_TunnelCHstart.Name = "nud_TunnelCHstart"
        Me.nud_TunnelCHstart.Size = New System.Drawing.Size(120, 27)
        Me.nud_TunnelCHstart.TabIndex = 73
        Me.nud_TunnelCHstart.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.nud_TunnelCHstart.UpDownAlign = System.Windows.Forms.LeftRightAlignment.Left
        Me.nud_TunnelCHstart.Value = New Decimal(New Integer() {1000, 0, 0, 0})
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Calibri", 12.0!)
        Me.Label2.Location = New System.Drawing.Point(50, 153)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(104, 19)
        Me.Label2.TabIndex = 68
        Me.Label2.Text = "Chainage start"
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Calibri", 12.0!)
        Me.Label1.Location = New System.Drawing.Point(50, 97)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(94, 19)
        Me.Label1.TabIndex = 69
        Me.Label1.Text = "Tunnel Name"
        '
        'cbx_Tunnel
        '
        Me.cbx_Tunnel.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cbx_Tunnel.Enabled = False
        Me.cbx_Tunnel.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.cbx_Tunnel.Font = New System.Drawing.Font("Calibri", 12.0!)
        Me.cbx_Tunnel.FormattingEnabled = True
        Me.cbx_Tunnel.Location = New System.Drawing.Point(160, 94)
        Me.cbx_Tunnel.Name = "cbx_Tunnel"
        Me.cbx_Tunnel.Size = New System.Drawing.Size(255, 27)
        Me.cbx_Tunnel.TabIndex = 72
        '
        'Label14
        '
        Me.Label14.AutoSize = True
        Me.Label14.Font = New System.Drawing.Font("Calibri", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label14.Location = New System.Drawing.Point(16, 34)
        Me.Label14.Name = "Label14"
        Me.Label14.Size = New System.Drawing.Size(270, 19)
        Me.Label14.TabIndex = 65
        Me.Label14.Text = "Add tunnels to define calculation groups"
        '
        'tb_NewTunnel
        '
        Me.tb_NewTunnel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.tb_NewTunnel.Location = New System.Drawing.Point(160, 60)
        Me.tb_NewTunnel.Name = "tb_NewTunnel"
        Me.tb_NewTunnel.Size = New System.Drawing.Size(255, 27)
        Me.tb_NewTunnel.TabIndex = 79
        Me.tb_NewTunnel.Visible = False
        '
        'L_OuterCH
        '
        Me.L_OuterCH.Font = New System.Drawing.Font("Calibri", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.L_OuterCH.ForeColor = System.Drawing.Color.Green
        Me.L_OuterCH.Location = New System.Drawing.Point(377, 465)
        Me.L_OuterCH.Name = "L_OuterCH"
        Me.L_OuterCH.Size = New System.Drawing.Size(196, 19)
        Me.L_OuterCH.TabIndex = 80
        Me.L_OuterCH.Text = "Outer"
        Me.L_OuterCH.Visible = False
        '
        'L_InnerCH
        '
        Me.L_InnerCH.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.L_InnerCH.Font = New System.Drawing.Font("Calibri", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.L_InnerCH.ForeColor = System.Drawing.Color.Green
        Me.L_InnerCH.Location = New System.Drawing.Point(435, 285)
        Me.L_InnerCH.Name = "L_InnerCH"
        Me.L_InnerCH.Size = New System.Drawing.Size(138, 19)
        Me.L_InnerCH.TabIndex = 80
        Me.L_InnerCH.Text = "Inner"
        Me.L_InnerCH.TextAlign = System.Drawing.ContentAlignment.TopRight
        Me.L_InnerCH.Visible = False
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Calibri", 12.0!)
        Me.Label3.Location = New System.Drawing.Point(286, 153)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(21, 19)
        Me.Label3.TabIndex = 68
        Me.Label3.Text = "m"
        '
        'PB_arrow
        '
        Me.PB_arrow.Image = Global.Tunnel_Convergence.My.Resources.Resources.DirectionArrow
        Me.PB_arrow.Location = New System.Drawing.Point(435, 307)
        Me.PB_arrow.Name = "PB_arrow"
        Me.PB_arrow.Size = New System.Drawing.Size(137, 143)
        Me.PB_arrow.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.PB_arrow.TabIndex = 81
        Me.PB_arrow.TabStop = False
        Me.PB_arrow.Visible = False
        '
        'btn_Remove
        '
        Me.btn_Remove.Enabled = False
        Me.btn_Remove.FlatAppearance.BorderSize = 0
        Me.btn_Remove.FlatAppearance.CheckedBackColor = System.Drawing.Color.Transparent
        Me.btn_Remove.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Transparent
        Me.btn_Remove.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Transparent
        Me.btn_Remove.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btn_Remove.Font = New System.Drawing.Font("Calibri", 12.0!)
        Me.btn_Remove.Image = Global.Tunnel_Convergence.My.Resources.Resources.remove
        Me.btn_Remove.Location = New System.Drawing.Point(477, 91)
        Me.btn_Remove.Name = "btn_Remove"
        Me.btn_Remove.Size = New System.Drawing.Size(33, 33)
        Me.btn_Remove.TabIndex = 70
        Me.btn_Remove.Tag = ""
        Me.btn_Remove.UseVisualStyleBackColor = True
        '
        'btn_Add
        '
        Me.btn_Add.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center
        Me.btn_Add.FlatAppearance.BorderSize = 0
        Me.btn_Add.FlatAppearance.CheckedBackColor = System.Drawing.Color.Transparent
        Me.btn_Add.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Transparent
        Me.btn_Add.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Transparent
        Me.btn_Add.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btn_Add.Font = New System.Drawing.Font("Calibri", 12.0!)
        Me.btn_Add.Image = Global.Tunnel_Convergence.My.Resources.Resources.add
        Me.btn_Add.Location = New System.Drawing.Point(432, 91)
        Me.btn_Add.Name = "btn_Add"
        Me.btn_Add.Size = New System.Drawing.Size(33, 33)
        Me.btn_Add.TabIndex = 71
        Me.btn_Add.Tag = "Add"
        Me.btn_Add.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText
        Me.btn_Add.UseVisualStyleBackColor = True
        '
        'PB_Chainage
        '
        Me.PB_Chainage.Image = Global.Tunnel_Convergence.My.Resources.Resources.CH_Negative
        Me.PB_Chainage.Location = New System.Drawing.Point(130, 215)
        Me.PB_Chainage.Name = "PB_Chainage"
        Me.PB_Chainage.Size = New System.Drawing.Size(295, 283)
        Me.PB_Chainage.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.PB_Chainage.TabIndex = 78
        Me.PB_Chainage.TabStop = False
        '
        'Timer1
        '
        Me.Timer1.Interval = 500
        '
        'Fm_Tunnel
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 19.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(600, 550)
        Me.Controls.Add(Me.PB_arrow)
        Me.Controls.Add(Me.tb_NewTunnel)
        Me.Controls.Add(Me.rb_Negative)
        Me.Controls.Add(Me.rb_Positive)
        Me.Controls.Add(Me.nud_TunnelCHstart)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.btn_Remove)
        Me.Controls.Add(Me.btn_Add)
        Me.Controls.Add(Me.cbx_Tunnel)
        Me.Controls.Add(Me.Label14)
        Me.Controls.Add(Me.L_InnerCH)
        Me.Controls.Add(Me.L_OuterCH)
        Me.Controls.Add(Me.PB_Chainage)
        Me.Font = New System.Drawing.Font("Calibri", 12.0!)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Margin = New System.Windows.Forms.Padding(4)
        Me.Name = "Fm_Tunnel"
        CType(Me.nud_TunnelCHstart, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PB_arrow, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PB_Chainage, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents rb_Negative As RadioButton
    Friend WithEvents rb_Positive As RadioButton
    Friend WithEvents nud_TunnelCHstart As NumericUpDown
    Friend WithEvents Label2 As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents btn_Remove As Button
    Friend WithEvents btn_Add As Button
    Friend WithEvents cbx_Tunnel As ComboBox
    Friend WithEvents Label14 As Label
    Friend WithEvents PB_Chainage As PictureBox
    Friend WithEvents tb_NewTunnel As TextBox
    Friend WithEvents L_OuterCH As Label
    Friend WithEvents PB_arrow As PictureBox
    Friend WithEvents L_InnerCH As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Timer1 As Timer
End Class
