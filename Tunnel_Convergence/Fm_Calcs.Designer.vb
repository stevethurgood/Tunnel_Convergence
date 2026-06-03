<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Fm_Calcs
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
        Me.Label14 = New System.Windows.Forms.Label()
        Me.RB_Computed = New System.Windows.Forms.RadioButton()
        Me.RB_Defined = New System.Windows.Forms.RadioButton()
        Me.NUD_East = New System.Windows.Forms.NumericUpDown()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.NUD_North = New System.Windows.Forms.NumericUpDown()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.NUD_Height = New System.Windows.Forms.NumericUpDown()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.NUD_Radius = New System.Windows.Forms.NumericUpDown()
        Me.Label8 = New System.Windows.Forms.Label()
        Me.GB_Coordinate = New System.Windows.Forms.GroupBox()
        Me.GB_StdDev = New System.Windows.Forms.GroupBox()
        Me.TB_Radius = New System.Windows.Forms.TextBox()
        Me.Label13 = New System.Windows.Forms.Label()
        Me.Label18 = New System.Windows.Forms.Label()
        Me.Label9 = New System.Windows.Forms.Label()
        Me.cbx_TunnelName = New System.Windows.Forms.ComboBox()
        Me.cbx_RingName = New System.Windows.Forms.ComboBox()
        Me.Label10 = New System.Windows.Forms.Label()
        Me.Label11 = New System.Windows.Forms.Label()
        Me.Label12 = New System.Windows.Forms.Label()
        Me.TB_CentreName = New System.Windows.Forms.TextBox()
        CType(Me.NUD_East, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.NUD_North, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.NUD_Height, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.NUD_Radius, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GB_Coordinate.SuspendLayout()
        Me.GB_StdDev.SuspendLayout()
        Me.SuspendLayout()
        '
        'Label14
        '
        Me.Label14.AutoSize = True
        Me.Label14.Font = New System.Drawing.Font("Calibri", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label14.Location = New System.Drawing.Point(16, 34)
        Me.Label14.Name = "Label14"
        Me.Label14.Size = New System.Drawing.Size(270, 19)
        Me.Label14.TabIndex = 66
        Me.Label14.Text = "Add tunnels to define calculation groups"
        '
        'RB_Computed
        '
        Me.RB_Computed.AutoSize = True
        Me.RB_Computed.Location = New System.Drawing.Point(128, 170)
        Me.RB_Computed.Name = "RB_Computed"
        Me.RB_Computed.Size = New System.Drawing.Size(324, 23)
        Me.RB_Computed.TabIndex = 67
        Me.RB_Computed.TabStop = True
        Me.RB_Computed.Text = "Computed position (best fit centre from array)"
        Me.RB_Computed.UseVisualStyleBackColor = True
        '
        'RB_Defined
        '
        Me.RB_Defined.AutoSize = True
        Me.RB_Defined.Location = New System.Drawing.Point(128, 208)
        Me.RB_Defined.Name = "RB_Defined"
        Me.RB_Defined.Size = New System.Drawing.Size(133, 23)
        Me.RB_Defined.TabIndex = 67
        Me.RB_Defined.TabStop = True
        Me.RB_Defined.Text = "Defined position"
        Me.RB_Defined.UseVisualStyleBackColor = True
        '
        'NUD_East
        '
        Me.NUD_East.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.NUD_East.DecimalPlaces = 3
        Me.NUD_East.Location = New System.Drawing.Point(107, 39)
        Me.NUD_East.Maximum = New Decimal(New Integer() {100000000, 0, 0, 0})
        Me.NUD_East.Minimum = New Decimal(New Integer() {100000000, 0, 0, -2147483648})
        Me.NUD_East.Name = "NUD_East"
        Me.NUD_East.Size = New System.Drawing.Size(120, 23)
        Me.NUD_East.TabIndex = 68
        Me.NUD_East.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(233, 41)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(21, 19)
        Me.Label1.TabIndex = 69
        Me.Label1.Text = "m"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(35, 38)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(57, 19)
        Me.Label2.TabIndex = 69
        Me.Label2.Text = "Easting"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(35, 89)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(65, 19)
        Me.Label3.TabIndex = 69
        Me.Label3.Text = "Northing"
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Location = New System.Drawing.Point(35, 140)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(52, 19)
        Me.Label4.TabIndex = 69
        Me.Label4.Text = "Height"
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Location = New System.Drawing.Point(35, 193)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(53, 19)
        Me.Label5.TabIndex = 69
        Me.Label5.Text = "Radius"
        '
        'NUD_North
        '
        Me.NUD_North.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.NUD_North.DecimalPlaces = 3
        Me.NUD_North.Location = New System.Drawing.Point(107, 89)
        Me.NUD_North.Maximum = New Decimal(New Integer() {100000000, 0, 0, 0})
        Me.NUD_North.Minimum = New Decimal(New Integer() {100000000, 0, 0, -2147483648})
        Me.NUD_North.Name = "NUD_North"
        Me.NUD_North.Size = New System.Drawing.Size(120, 23)
        Me.NUD_North.TabIndex = 68
        Me.NUD_North.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Location = New System.Drawing.Point(233, 91)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(21, 19)
        Me.Label6.TabIndex = 69
        Me.Label6.Text = "m"
        '
        'NUD_Height
        '
        Me.NUD_Height.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.NUD_Height.DecimalPlaces = 3
        Me.NUD_Height.Location = New System.Drawing.Point(107, 139)
        Me.NUD_Height.Maximum = New Decimal(New Integer() {100000000, 0, 0, 0})
        Me.NUD_Height.Minimum = New Decimal(New Integer() {100000000, 0, 0, -2147483648})
        Me.NUD_Height.Name = "NUD_Height"
        Me.NUD_Height.Size = New System.Drawing.Size(120, 23)
        Me.NUD_Height.TabIndex = 68
        Me.NUD_Height.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Location = New System.Drawing.Point(233, 141)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(21, 19)
        Me.Label7.TabIndex = 69
        Me.Label7.Text = "m"
        '
        'NUD_Radius
        '
        Me.NUD_Radius.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.NUD_Radius.DecimalPlaces = 3
        Me.NUD_Radius.Location = New System.Drawing.Point(107, 189)
        Me.NUD_Radius.Maximum = New Decimal(New Integer() {100000000, 0, 0, 0})
        Me.NUD_Radius.Minimum = New Decimal(New Integer() {100000000, 0, 0, -2147483648})
        Me.NUD_Radius.Name = "NUD_Radius"
        Me.NUD_Radius.Size = New System.Drawing.Size(120, 23)
        Me.NUD_Radius.TabIndex = 68
        Me.NUD_Radius.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Label8
        '
        Me.Label8.AutoSize = True
        Me.Label8.Location = New System.Drawing.Point(233, 191)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(21, 19)
        Me.Label8.TabIndex = 69
        Me.Label8.Text = "m"
        '
        'GB_Coordinate
        '
        Me.GB_Coordinate.Controls.Add(Me.Label2)
        Me.GB_Coordinate.Controls.Add(Me.Label5)
        Me.GB_Coordinate.Controls.Add(Me.NUD_East)
        Me.GB_Coordinate.Controls.Add(Me.Label4)
        Me.GB_Coordinate.Controls.Add(Me.NUD_North)
        Me.GB_Coordinate.Controls.Add(Me.Label3)
        Me.GB_Coordinate.Controls.Add(Me.NUD_Height)
        Me.GB_Coordinate.Controls.Add(Me.NUD_Radius)
        Me.GB_Coordinate.Controls.Add(Me.Label8)
        Me.GB_Coordinate.Controls.Add(Me.Label1)
        Me.GB_Coordinate.Controls.Add(Me.Label7)
        Me.GB_Coordinate.Controls.Add(Me.Label6)
        Me.GB_Coordinate.Location = New System.Drawing.Point(32, 248)
        Me.GB_Coordinate.Name = "GB_Coordinate"
        Me.GB_Coordinate.Size = New System.Drawing.Size(265, 232)
        Me.GB_Coordinate.TabIndex = 70
        Me.GB_Coordinate.TabStop = False
        Me.GB_Coordinate.Text = "Coordinate"
        '
        'GB_StdDev
        '
        Me.GB_StdDev.Controls.Add(Me.TB_Radius)
        Me.GB_StdDev.Controls.Add(Me.Label13)
        Me.GB_StdDev.Controls.Add(Me.Label18)
        Me.GB_StdDev.Location = New System.Drawing.Point(329, 248)
        Me.GB_StdDev.Name = "GB_StdDev"
        Me.GB_StdDev.Size = New System.Drawing.Size(227, 82)
        Me.GB_StdDev.TabIndex = 70
        Me.GB_StdDev.TabStop = False
        Me.GB_StdDev.Text = "Standard Deviation"
        '
        'TB_Radius
        '
        Me.TB_Radius.BackColor = System.Drawing.SystemColors.Window
        Me.TB_Radius.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.TB_Radius.Enabled = False
        Me.TB_Radius.Location = New System.Drawing.Point(100, 37)
        Me.TB_Radius.Name = "TB_Radius"
        Me.TB_Radius.ReadOnly = True
        Me.TB_Radius.Size = New System.Drawing.Size(74, 20)
        Me.TB_Radius.TabIndex = 70
        '
        'Label13
        '
        Me.Label13.AutoSize = True
        Me.Label13.Location = New System.Drawing.Point(24, 38)
        Me.Label13.Name = "Label13"
        Me.Label13.Size = New System.Drawing.Size(53, 19)
        Me.Label13.TabIndex = 69
        Me.Label13.Text = "Radius"
        '
        'Label18
        '
        Me.Label18.AutoSize = True
        Me.Label18.Location = New System.Drawing.Point(180, 36)
        Me.Label18.Name = "Label18"
        Me.Label18.Size = New System.Drawing.Size(21, 19)
        Me.Label18.TabIndex = 69
        Me.Label18.Text = "m"
        '
        'Label9
        '
        Me.Label9.AutoSize = True
        Me.Label9.Font = New System.Drawing.Font("Calibri", 12.0!)
        Me.Label9.Location = New System.Drawing.Point(124, 87)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(94, 19)
        Me.Label9.TabIndex = 73
        Me.Label9.Text = "Tunnel Name"
        '
        'cbx_TunnelName
        '
        Me.cbx_TunnelName.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cbx_TunnelName.Enabled = False
        Me.cbx_TunnelName.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.cbx_TunnelName.Font = New System.Drawing.Font("Calibri", 12.0!)
        Me.cbx_TunnelName.FormattingEnabled = True
        Me.cbx_TunnelName.Location = New System.Drawing.Point(234, 84)
        Me.cbx_TunnelName.Name = "cbx_TunnelName"
        Me.cbx_TunnelName.Size = New System.Drawing.Size(255, 27)
        Me.cbx_TunnelName.TabIndex = 74
        '
        'cbx_RingName
        '
        Me.cbx_RingName.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cbx_RingName.Enabled = False
        Me.cbx_RingName.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.cbx_RingName.Font = New System.Drawing.Font("Calibri", 12.0!)
        Me.cbx_RingName.FormattingEnabled = True
        Me.cbx_RingName.Location = New System.Drawing.Point(234, 125)
        Me.cbx_RingName.Name = "cbx_RingName"
        Me.cbx_RingName.Size = New System.Drawing.Size(255, 27)
        Me.cbx_RingName.TabIndex = 74
        '
        'Label10
        '
        Me.Label10.AutoSize = True
        Me.Label10.Font = New System.Drawing.Font("Calibri", 12.0!)
        Me.Label10.Location = New System.Drawing.Point(124, 124)
        Me.Label10.Name = "Label10"
        Me.Label10.Size = New System.Drawing.Size(80, 19)
        Me.Label10.TabIndex = 73
        Me.Label10.Text = "Ring Name"
        '
        'Label11
        '
        Me.Label11.AutoSize = True
        Me.Label11.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.Label11.Font = New System.Drawing.Font("Calibri", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label11.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label11.Location = New System.Drawing.Point(329, 346)
        Me.Label11.Name = "Label11"
        Me.Label11.Size = New System.Drawing.Size(47, 19)
        Me.Label11.TabIndex = 77
        Me.Label11.Text = "Note:"
        '
        'Label12
        '
        Me.Label12.AutoSize = True
        Me.Label12.Location = New System.Drawing.Point(333, 369)
        Me.Label12.Name = "Label12"
        Me.Label12.Size = New System.Drawing.Size(231, 57)
        Me.Label12.TabIndex = 78
        Me.Label12.Text = "This will update/create a point in" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "GeoMoS Monitor project when the" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "virtual sens" &
    "ors are created" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10)
        '
        'TB_CentreName
        '
        Me.TB_CentreName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.TB_CentreName.Location = New System.Drawing.Point(329, 453)
        Me.TB_CentreName.Name = "TB_CentreName"
        Me.TB_CentreName.ReadOnly = True
        Me.TB_CentreName.Size = New System.Drawing.Size(227, 27)
        Me.TB_CentreName.TabIndex = 76
        '
        'Fm_Calcs
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 19.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(600, 550)
        Me.Controls.Add(Me.Label12)
        Me.Controls.Add(Me.Label11)
        Me.Controls.Add(Me.TB_CentreName)
        Me.Controls.Add(Me.Label10)
        Me.Controls.Add(Me.Label9)
        Me.Controls.Add(Me.cbx_RingName)
        Me.Controls.Add(Me.cbx_TunnelName)
        Me.Controls.Add(Me.GB_StdDev)
        Me.Controls.Add(Me.GB_Coordinate)
        Me.Controls.Add(Me.RB_Defined)
        Me.Controls.Add(Me.RB_Computed)
        Me.Controls.Add(Me.Label14)
        Me.Font = New System.Drawing.Font("Calibri", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Margin = New System.Windows.Forms.Padding(4)
        Me.Name = "Fm_Calcs"
        Me.Text = "Fm_Calcs"
        CType(Me.NUD_East, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.NUD_North, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.NUD_Height, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.NUD_Radius, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GB_Coordinate.ResumeLayout(False)
        Me.GB_Coordinate.PerformLayout()
        Me.GB_StdDev.ResumeLayout(False)
        Me.GB_StdDev.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents Label14 As Label
    Friend WithEvents RB_Computed As RadioButton
    Friend WithEvents RB_Defined As RadioButton
    Friend WithEvents NUD_East As NumericUpDown
    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents NUD_North As NumericUpDown
    Friend WithEvents Label6 As Label
    Friend WithEvents NUD_Height As NumericUpDown
    Friend WithEvents Label7 As Label
    Friend WithEvents NUD_Radius As NumericUpDown
    Friend WithEvents Label8 As Label
    Friend WithEvents GB_Coordinate As GroupBox
    Friend WithEvents Label13 As Label
    Friend WithEvents Label18 As Label
    Friend WithEvents TB_Radius As TextBox
    Friend WithEvents Label9 As Label
    Friend WithEvents cbx_TunnelName As ComboBox
    Friend WithEvents cbx_RingName As ComboBox
    Friend WithEvents Label10 As Label
    Friend WithEvents GB_StdDev As GroupBox
    Friend WithEvents Label11 As Label
    Friend WithEvents Label12 As Label
    Friend WithEvents TB_CentreName As TextBox
End Class
