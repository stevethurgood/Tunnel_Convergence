<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Fm_Rings
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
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
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Me.Label11 = New System.Windows.Forms.Label()
        Me.Cbx_NumberOfPoints = New System.Windows.Forms.ComboBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.CB_default = New System.Windows.Forms.CheckBox()
        Me.Lbx_Rings = New System.Windows.Forms.ListBox()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.cbx_RingName = New System.Windows.Forms.ComboBox()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.cbx_TunnelName = New System.Windows.Forms.ComboBox()
        Me.tb_NewRingName = New System.Windows.Forms.TextBox()
        Me.L_Info = New System.Windows.Forms.Label()
        Me.btn_Remove = New System.Windows.Forms.Button()
        Me.btn_Add = New System.Windows.Forms.Button()
        Me.PB_TunnelArray = New System.Windows.Forms.PictureBox()
        Me.NUD_Interval = New System.Windows.Forms.NumericUpDown()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.Label5 = New System.Windows.Forms.Label()
        CType(Me.PB_TunnelArray, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.NUD_Interval, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'Label11
        '
        Me.Label11.AutoSize = True
        Me.Label11.Location = New System.Drawing.Point(16, 34)
        Me.Label11.Name = "Label11"
        Me.Label11.Size = New System.Drawing.Size(393, 19)
        Me.Label11.TabIndex = 27
        Me.Label11.Text = "Define the number of positions to be included in each array"
        '
        'Cbx_NumberOfPoints
        '
        Me.Cbx_NumberOfPoints.BackColor = System.Drawing.SystemColors.Window
        Me.Cbx_NumberOfPoints.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.Cbx_NumberOfPoints.Enabled = False
        Me.Cbx_NumberOfPoints.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.Cbx_NumberOfPoints.FormattingEnabled = True
        Me.Cbx_NumberOfPoints.Location = New System.Drawing.Point(509, 214)
        Me.Cbx_NumberOfPoints.Name = "Cbx_NumberOfPoints"
        Me.Cbx_NumberOfPoints.Size = New System.Drawing.Size(67, 27)
        Me.Cbx_NumberOfPoints.TabIndex = 29
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(382, 217)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(121, 19)
        Me.Label1.TabIndex = 30
        Me.Label1.Text = "Number of points"
        '
        'CB_default
        '
        Me.CB_default.AutoSize = True
        Me.CB_default.CheckAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.CB_default.Enabled = False
        Me.CB_default.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.CB_default.Location = New System.Drawing.Point(381, 185)
        Me.CB_default.Name = "CB_default"
        Me.CB_default.Size = New System.Drawing.Size(151, 23)
        Me.CB_default.TabIndex = 34
        Me.CB_default.Text = "Default for all rings"
        Me.CB_default.UseVisualStyleBackColor = True
        '
        'Lbx_Rings
        '
        Me.Lbx_Rings.Enabled = False
        Me.Lbx_Rings.FormattingEnabled = True
        Me.Lbx_Rings.ItemHeight = 19
        Me.Lbx_Rings.Location = New System.Drawing.Point(386, 253)
        Me.Lbx_Rings.Name = "Lbx_Rings"
        Me.Lbx_Rings.SelectionMode = System.Windows.Forms.SelectionMode.None
        Me.Lbx_Rings.Size = New System.Drawing.Size(190, 270)
        Me.Lbx_Rings.Sorted = True
        Me.Lbx_Rings.TabIndex = 35
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Calibri", 12.0!)
        Me.Label2.Location = New System.Drawing.Point(54, 117)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(86, 19)
        Me.Label2.TabIndex = 73
        Me.Label2.Text = "Array Group"
        '
        'cbx_RingName
        '
        Me.cbx_RingName.BackColor = System.Drawing.SystemColors.Window
        Me.cbx_RingName.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cbx_RingName.Enabled = False
        Me.cbx_RingName.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.cbx_RingName.Font = New System.Drawing.Font("Calibri", 12.0!)
        Me.cbx_RingName.FormattingEnabled = True
        Me.cbx_RingName.Location = New System.Drawing.Point(164, 114)
        Me.cbx_RingName.Name = "cbx_RingName"
        Me.cbx_RingName.Size = New System.Drawing.Size(255, 27)
        Me.cbx_RingName.TabIndex = 76
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Calibri", 12.0!)
        Me.Label3.Location = New System.Drawing.Point(54, 79)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(94, 19)
        Me.Label3.TabIndex = 77
        Me.Label3.Text = "Tunnel Name"
        '
        'cbx_TunnelName
        '
        Me.cbx_TunnelName.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cbx_TunnelName.Enabled = False
        Me.cbx_TunnelName.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.cbx_TunnelName.Font = New System.Drawing.Font("Calibri", 12.0!)
        Me.cbx_TunnelName.FormattingEnabled = True
        Me.cbx_TunnelName.Location = New System.Drawing.Point(164, 76)
        Me.cbx_TunnelName.Name = "cbx_TunnelName"
        Me.cbx_TunnelName.Size = New System.Drawing.Size(255, 27)
        Me.cbx_TunnelName.TabIndex = 78
        '
        'tb_NewRingName
        '
        Me.tb_NewRingName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.tb_NewRingName.Location = New System.Drawing.Point(333, 11)
        Me.tb_NewRingName.MinimumSize = New System.Drawing.Size(0, 27)
        Me.tb_NewRingName.Name = "tb_NewRingName"
        Me.tb_NewRingName.Size = New System.Drawing.Size(255, 27)
        Me.tb_NewRingName.TabIndex = 80
        Me.tb_NewRingName.Visible = False
        '
        'L_Info
        '
        Me.L_Info.AutoSize = True
        Me.L_Info.Location = New System.Drawing.Point(107, 498)
        Me.L_Info.Name = "L_Info"
        Me.L_Info.Size = New System.Drawing.Size(160, 19)
        Me.L_Info.TabIndex = 81
        Me.L_Info.Text = "(Schematic layout only)"
        Me.L_Info.Visible = False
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
        Me.btn_Remove.Location = New System.Drawing.Point(481, 111)
        Me.btn_Remove.Name = "btn_Remove"
        Me.btn_Remove.Size = New System.Drawing.Size(33, 33)
        Me.btn_Remove.TabIndex = 74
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
        Me.btn_Add.Location = New System.Drawing.Point(436, 111)
        Me.btn_Add.Name = "btn_Add"
        Me.btn_Add.Size = New System.Drawing.Size(33, 33)
        Me.btn_Add.TabIndex = 75
        Me.btn_Add.Tag = ""
        Me.btn_Add.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText
        Me.btn_Add.UseVisualStyleBackColor = True
        '
        'PB_TunnelArray
        '
        Me.PB_TunnelArray.BackColor = System.Drawing.SystemColors.Control
        Me.PB_TunnelArray.Image = Global.Tunnel_Convergence.My.Resources.Resources.Tunnel_Array
        Me.PB_TunnelArray.Location = New System.Drawing.Point(12, 194)
        Me.PB_TunnelArray.Name = "PB_TunnelArray"
        Me.PB_TunnelArray.Size = New System.Drawing.Size(350, 287)
        Me.PB_TunnelArray.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.PB_TunnelArray.TabIndex = 28
        Me.PB_TunnelArray.TabStop = False
        '
        'NUD_Interval
        '
        Me.NUD_Interval.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.NUD_Interval.DecimalPlaces = 3
        Me.NUD_Interval.Location = New System.Drawing.Point(164, 148)
        Me.NUD_Interval.Maximum = New Decimal(New Integer() {1000, 0, 0, 0})
        Me.NUD_Interval.Name = "NUD_Interval"
        Me.NUD_Interval.Size = New System.Drawing.Size(120, 23)
        Me.NUD_Interval.TabIndex = 82
        Me.NUD_Interval.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.NUD_Interval.Value = New Decimal(New Integer() {10, 0, 0, 0})
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Font = New System.Drawing.Font("Calibri", 12.0!)
        Me.Label4.Location = New System.Drawing.Point(54, 150)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(58, 19)
        Me.Label4.TabIndex = 73
        Me.Label4.Text = "Interval"
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Font = New System.Drawing.Font("Calibri", 12.0!)
        Me.Label5.Location = New System.Drawing.Point(290, 150)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(21, 19)
        Me.Label5.TabIndex = 83
        Me.Label5.Text = "m"
        '
        'Fm_Rings
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 19.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(600, 550)
        Me.Controls.Add(Me.Label5)
        Me.Controls.Add(Me.NUD_Interval)
        Me.Controls.Add(Me.L_Info)
        Me.Controls.Add(Me.tb_NewRingName)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.cbx_TunnelName)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.btn_Remove)
        Me.Controls.Add(Me.btn_Add)
        Me.Controls.Add(Me.cbx_RingName)
        Me.Controls.Add(Me.Lbx_Rings)
        Me.Controls.Add(Me.CB_default)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.Cbx_NumberOfPoints)
        Me.Controls.Add(Me.PB_TunnelArray)
        Me.Controls.Add(Me.Label11)
        Me.Font = New System.Drawing.Font("Calibri", 12.0!)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Margin = New System.Windows.Forms.Padding(4)
        Me.Name = "Fm_Rings"
        CType(Me.PB_TunnelArray, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.NUD_Interval, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents PB_TunnelArray As PictureBox
    Friend WithEvents Label11 As Label
    Friend WithEvents Cbx_NumberOfPoints As ComboBox
    Friend WithEvents Label1 As Label
    Friend WithEvents CB_default As CheckBox
    Friend WithEvents Lbx_Rings As ListBox
    Friend WithEvents Label2 As Label
    Friend WithEvents btn_Remove As Button
    Friend WithEvents btn_Add As Button
    Friend WithEvents cbx_RingName As ComboBox
    Friend WithEvents Label3 As Label
    Friend WithEvents cbx_TunnelName As ComboBox
    Friend WithEvents tb_NewRingName As TextBox
    Friend WithEvents L_Info As Label
    Friend WithEvents NUD_Interval As NumericUpDown
    Friend WithEvents Label4 As Label
    Friend WithEvents Label5 As Label
End Class
