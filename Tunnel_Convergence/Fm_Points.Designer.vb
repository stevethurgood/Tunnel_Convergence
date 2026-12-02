<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Fm_Points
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
        Me.Lbx_Points = New System.Windows.Forms.ListBox()
        Me.Label11 = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.cbx_TunnelName = New System.Windows.Forms.ComboBox()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.cbx_RingName = New System.Windows.Forms.ComboBox()
        Me.tb_AllPointsFilter = New System.Windows.Forms.TextBox()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.LL_Clear = New System.Windows.Forms.LinkLabel()
        Me.Btn_P1 = New System.Windows.Forms.Button()
        Me.Btn_P2 = New System.Windows.Forms.Button()
        Me.Btn_P3 = New System.Windows.Forms.Button()
        Me.Btn_P4 = New System.Windows.Forms.Button()
        Me.Btn_P5 = New System.Windows.Forms.Button()
        Me.Btn_P6 = New System.Windows.Forms.Button()
        Me.Btn_P7 = New System.Windows.Forms.Button()
        Me.Btn_P8 = New System.Windows.Forms.Button()
        Me.TB_Name1 = New System.Windows.Forms.TextBox()
        Me.TB_Name2 = New System.Windows.Forms.TextBox()
        Me.TB_Name3 = New System.Windows.Forms.TextBox()
        Me.TB_Name4 = New System.Windows.Forms.TextBox()
        Me.TB_Name5 = New System.Windows.Forms.TextBox()
        Me.TB_Name6 = New System.Windows.Forms.TextBox()
        Me.TB_Name7 = New System.Windows.Forms.TextBox()
        Me.TB_Name8 = New System.Windows.Forms.TextBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.PictureBox1 = New System.Windows.Forms.PictureBox()
        Me.PB_TunnelArray = New System.Windows.Forms.PictureBox()
        Me.PictureBox2 = New System.Windows.Forms.PictureBox()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.Label7 = New System.Windows.Forms.Label()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PB_TunnelArray, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PictureBox2, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'Lbx_Points
        '
        Me.Lbx_Points.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Lbx_Points.FormattingEnabled = True
        Me.Lbx_Points.HorizontalScrollbar = True
        Me.Lbx_Points.ItemHeight = 19
        Me.Lbx_Points.Location = New System.Drawing.Point(152, 224)
        Me.Lbx_Points.Name = "Lbx_Points"
        Me.Lbx_Points.Size = New System.Drawing.Size(190, 306)
        Me.Lbx_Points.Sorted = True
        Me.Lbx_Points.TabIndex = 41
        '
        'Label11
        '
        Me.Label11.AutoSize = True
        Me.Label11.Location = New System.Drawing.Point(16, 34)
        Me.Label11.Name = "Label11"
        Me.Label11.Size = New System.Drawing.Size(205, 19)
        Me.Label11.TabIndex = 37
        Me.Label11.Text = "Assign points to ring positions"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Calibri", 12.0!)
        Me.Label3.Location = New System.Drawing.Point(23, 87)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(94, 19)
        Me.Label3.TabIndex = 81
        Me.Label3.Text = "Tunnel Name"
        '
        'cbx_TunnelName
        '
        Me.cbx_TunnelName.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cbx_TunnelName.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.cbx_TunnelName.Font = New System.Drawing.Font("Calibri", 12.0!)
        Me.cbx_TunnelName.FormattingEnabled = True
        Me.cbx_TunnelName.Location = New System.Drawing.Point(127, 84)
        Me.cbx_TunnelName.Name = "cbx_TunnelName"
        Me.cbx_TunnelName.Size = New System.Drawing.Size(255, 27)
        Me.cbx_TunnelName.TabIndex = 82
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Calibri", 12.0!)
        Me.Label2.Location = New System.Drawing.Point(23, 125)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(86, 19)
        Me.Label2.TabIndex = 79
        Me.Label2.Text = "Array Group"
        '
        'cbx_RingName
        '
        Me.cbx_RingName.BackColor = System.Drawing.SystemColors.Window
        Me.cbx_RingName.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cbx_RingName.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.cbx_RingName.Font = New System.Drawing.Font("Calibri", 12.0!)
        Me.cbx_RingName.FormattingEnabled = True
        Me.cbx_RingName.Location = New System.Drawing.Point(127, 121)
        Me.cbx_RingName.Name = "cbx_RingName"
        Me.cbx_RingName.Size = New System.Drawing.Size(255, 27)
        Me.cbx_RingName.TabIndex = 80
        '
        'tb_AllPointsFilter
        '
        Me.tb_AllPointsFilter.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.tb_AllPointsFilter.Location = New System.Drawing.Point(152, 191)
        Me.tb_AllPointsFilter.Name = "tb_AllPointsFilter"
        Me.tb_AllPointsFilter.Size = New System.Drawing.Size(190, 27)
        Me.tb_AllPointsFilter.TabIndex = 84
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Location = New System.Drawing.Point(62, 193)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(84, 19)
        Me.Label4.TabIndex = 86
        Me.Label4.Text = "Name Filter"
        '
        'LL_Clear
        '
        Me.LL_Clear.AutoSize = True
        Me.LL_Clear.Location = New System.Drawing.Point(299, 169)
        Me.LL_Clear.Name = "LL_Clear"
        Me.LL_Clear.Size = New System.Drawing.Size(43, 19)
        Me.LL_Clear.TabIndex = 88
        Me.LL_Clear.TabStop = True
        Me.LL_Clear.Text = "Clear"
        '
        'Btn_P1
        '
        Me.Btn_P1.BackColor = System.Drawing.Color.Black
        Me.Btn_P1.FlatAppearance.BorderColor = System.Drawing.Color.Yellow
        Me.Btn_P1.FlatAppearance.BorderSize = 2
        Me.Btn_P1.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.Btn_P1.ForeColor = System.Drawing.Color.Yellow
        Me.Btn_P1.Location = New System.Drawing.Point(374, 224)
        Me.Btn_P1.Name = "Btn_P1"
        Me.Btn_P1.Size = New System.Drawing.Size(34, 31)
        Me.Btn_P1.TabIndex = 89
        Me.Btn_P1.Text = "1"
        Me.Btn_P1.UseVisualStyleBackColor = False
        '
        'Btn_P2
        '
        Me.Btn_P2.BackColor = System.Drawing.Color.Black
        Me.Btn_P2.FlatAppearance.BorderColor = System.Drawing.Color.Yellow
        Me.Btn_P2.FlatAppearance.BorderSize = 2
        Me.Btn_P2.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.Btn_P2.ForeColor = System.Drawing.Color.Yellow
        Me.Btn_P2.Location = New System.Drawing.Point(374, 263)
        Me.Btn_P2.Name = "Btn_P2"
        Me.Btn_P2.Size = New System.Drawing.Size(34, 31)
        Me.Btn_P2.TabIndex = 89
        Me.Btn_P2.Text = "2"
        Me.Btn_P2.UseVisualStyleBackColor = False
        '
        'Btn_P3
        '
        Me.Btn_P3.BackColor = System.Drawing.Color.Black
        Me.Btn_P3.FlatAppearance.BorderColor = System.Drawing.Color.Yellow
        Me.Btn_P3.FlatAppearance.BorderSize = 2
        Me.Btn_P3.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.Btn_P3.ForeColor = System.Drawing.Color.Yellow
        Me.Btn_P3.Location = New System.Drawing.Point(374, 302)
        Me.Btn_P3.Name = "Btn_P3"
        Me.Btn_P3.Size = New System.Drawing.Size(34, 31)
        Me.Btn_P3.TabIndex = 89
        Me.Btn_P3.Text = "3"
        Me.Btn_P3.UseVisualStyleBackColor = False
        '
        'Btn_P4
        '
        Me.Btn_P4.BackColor = System.Drawing.Color.Black
        Me.Btn_P4.FlatAppearance.BorderColor = System.Drawing.Color.Yellow
        Me.Btn_P4.FlatAppearance.BorderSize = 2
        Me.Btn_P4.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.Btn_P4.ForeColor = System.Drawing.Color.Yellow
        Me.Btn_P4.Location = New System.Drawing.Point(374, 341)
        Me.Btn_P4.Name = "Btn_P4"
        Me.Btn_P4.Size = New System.Drawing.Size(34, 31)
        Me.Btn_P4.TabIndex = 89
        Me.Btn_P4.Text = "4"
        Me.Btn_P4.UseVisualStyleBackColor = False
        '
        'Btn_P5
        '
        Me.Btn_P5.BackColor = System.Drawing.Color.Black
        Me.Btn_P5.FlatAppearance.BorderColor = System.Drawing.Color.Yellow
        Me.Btn_P5.FlatAppearance.BorderSize = 2
        Me.Btn_P5.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.Btn_P5.ForeColor = System.Drawing.Color.Yellow
        Me.Btn_P5.Location = New System.Drawing.Point(374, 380)
        Me.Btn_P5.Name = "Btn_P5"
        Me.Btn_P5.Size = New System.Drawing.Size(34, 31)
        Me.Btn_P5.TabIndex = 89
        Me.Btn_P5.Text = "5"
        Me.Btn_P5.UseVisualStyleBackColor = False
        '
        'Btn_P6
        '
        Me.Btn_P6.BackColor = System.Drawing.Color.Black
        Me.Btn_P6.FlatAppearance.BorderColor = System.Drawing.Color.Yellow
        Me.Btn_P6.FlatAppearance.BorderSize = 2
        Me.Btn_P6.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.Btn_P6.ForeColor = System.Drawing.Color.Yellow
        Me.Btn_P6.Location = New System.Drawing.Point(374, 419)
        Me.Btn_P6.Name = "Btn_P6"
        Me.Btn_P6.Size = New System.Drawing.Size(34, 31)
        Me.Btn_P6.TabIndex = 89
        Me.Btn_P6.Text = "6"
        Me.Btn_P6.UseVisualStyleBackColor = False
        '
        'Btn_P7
        '
        Me.Btn_P7.BackColor = System.Drawing.Color.Black
        Me.Btn_P7.FlatAppearance.BorderColor = System.Drawing.Color.Yellow
        Me.Btn_P7.FlatAppearance.BorderSize = 2
        Me.Btn_P7.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.Btn_P7.ForeColor = System.Drawing.Color.Yellow
        Me.Btn_P7.Location = New System.Drawing.Point(374, 458)
        Me.Btn_P7.Name = "Btn_P7"
        Me.Btn_P7.Size = New System.Drawing.Size(34, 31)
        Me.Btn_P7.TabIndex = 89
        Me.Btn_P7.Text = "7"
        Me.Btn_P7.UseVisualStyleBackColor = False
        '
        'Btn_P8
        '
        Me.Btn_P8.BackColor = System.Drawing.Color.Black
        Me.Btn_P8.FlatAppearance.BorderColor = System.Drawing.Color.Yellow
        Me.Btn_P8.FlatAppearance.BorderSize = 2
        Me.Btn_P8.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.Btn_P8.ForeColor = System.Drawing.Color.Yellow
        Me.Btn_P8.Location = New System.Drawing.Point(374, 497)
        Me.Btn_P8.Name = "Btn_P8"
        Me.Btn_P8.Size = New System.Drawing.Size(34, 31)
        Me.Btn_P8.TabIndex = 89
        Me.Btn_P8.Text = "8"
        Me.Btn_P8.UseVisualStyleBackColor = False
        '
        'TB_Name1
        '
        Me.TB_Name1.BackColor = System.Drawing.SystemColors.Control
        Me.TB_Name1.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.TB_Name1.Location = New System.Drawing.Point(419, 230)
        Me.TB_Name1.Name = "TB_Name1"
        Me.TB_Name1.ReadOnly = True
        Me.TB_Name1.Size = New System.Drawing.Size(163, 20)
        Me.TB_Name1.TabIndex = 90
        '
        'TB_Name2
        '
        Me.TB_Name2.BackColor = System.Drawing.SystemColors.Control
        Me.TB_Name2.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.TB_Name2.Location = New System.Drawing.Point(419, 269)
        Me.TB_Name2.Name = "TB_Name2"
        Me.TB_Name2.ReadOnly = True
        Me.TB_Name2.Size = New System.Drawing.Size(163, 20)
        Me.TB_Name2.TabIndex = 90
        '
        'TB_Name3
        '
        Me.TB_Name3.BackColor = System.Drawing.SystemColors.Control
        Me.TB_Name3.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.TB_Name3.Location = New System.Drawing.Point(419, 306)
        Me.TB_Name3.Name = "TB_Name3"
        Me.TB_Name3.ReadOnly = True
        Me.TB_Name3.Size = New System.Drawing.Size(163, 20)
        Me.TB_Name3.TabIndex = 90
        '
        'TB_Name4
        '
        Me.TB_Name4.BackColor = System.Drawing.SystemColors.Control
        Me.TB_Name4.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.TB_Name4.Location = New System.Drawing.Point(419, 345)
        Me.TB_Name4.Name = "TB_Name4"
        Me.TB_Name4.ReadOnly = True
        Me.TB_Name4.Size = New System.Drawing.Size(163, 20)
        Me.TB_Name4.TabIndex = 90
        '
        'TB_Name5
        '
        Me.TB_Name5.BackColor = System.Drawing.SystemColors.Control
        Me.TB_Name5.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.TB_Name5.Location = New System.Drawing.Point(419, 386)
        Me.TB_Name5.Name = "TB_Name5"
        Me.TB_Name5.ReadOnly = True
        Me.TB_Name5.Size = New System.Drawing.Size(163, 20)
        Me.TB_Name5.TabIndex = 90
        '
        'TB_Name6
        '
        Me.TB_Name6.BackColor = System.Drawing.SystemColors.Control
        Me.TB_Name6.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.TB_Name6.Location = New System.Drawing.Point(419, 425)
        Me.TB_Name6.Name = "TB_Name6"
        Me.TB_Name6.ReadOnly = True
        Me.TB_Name6.Size = New System.Drawing.Size(163, 20)
        Me.TB_Name6.TabIndex = 90
        '
        'TB_Name7
        '
        Me.TB_Name7.BackColor = System.Drawing.SystemColors.Control
        Me.TB_Name7.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.TB_Name7.Location = New System.Drawing.Point(419, 462)
        Me.TB_Name7.Name = "TB_Name7"
        Me.TB_Name7.ReadOnly = True
        Me.TB_Name7.Size = New System.Drawing.Size(163, 20)
        Me.TB_Name7.TabIndex = 90
        '
        'TB_Name8
        '
        Me.TB_Name8.BackColor = System.Drawing.SystemColors.Control
        Me.TB_Name8.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.TB_Name8.Location = New System.Drawing.Point(419, 501)
        Me.TB_Name8.Name = "TB_Name8"
        Me.TB_Name8.ReadOnly = True
        Me.TB_Name8.Size = New System.Drawing.Size(163, 20)
        Me.TB_Name8.TabIndex = 90
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(71, 394)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(34, 19)
        Me.Label1.TabIndex = 91
        Me.Label1.Text = "Add"
        '
        'PictureBox1
        '
        Me.PictureBox1.Image = Global.Tunnel_Convergence.My.Resources.Resources.right_click
        Me.PictureBox1.Location = New System.Drawing.Point(33, 425)
        Me.PictureBox1.Name = "PictureBox1"
        Me.PictureBox1.Size = New System.Drawing.Size(32, 32)
        Me.PictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize
        Me.PictureBox1.TabIndex = 92
        Me.PictureBox1.TabStop = False
        '
        'PB_TunnelArray
        '
        Me.PB_TunnelArray.BackColor = System.Drawing.SystemColors.Control
        Me.PB_TunnelArray.Image = Global.Tunnel_Convergence.My.Resources.Resources.Tunnel_Convergence_5
        Me.PB_TunnelArray.Location = New System.Drawing.Point(431, 34)
        Me.PB_TunnelArray.Name = "PB_TunnelArray"
        Me.PB_TunnelArray.Size = New System.Drawing.Size(137, 131)
        Me.PB_TunnelArray.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.PB_TunnelArray.TabIndex = 38
        Me.PB_TunnelArray.TabStop = False
        '
        'PictureBox2
        '
        Me.PictureBox2.Image = Global.Tunnel_Convergence.My.Resources.Resources.left_click
        Me.PictureBox2.Location = New System.Drawing.Point(29, 387)
        Me.PictureBox2.Name = "PictureBox2"
        Me.PictureBox2.Size = New System.Drawing.Size(32, 32)
        Me.PictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize
        Me.PictureBox2.TabIndex = 92
        Me.PictureBox2.TabStop = False
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Location = New System.Drawing.Point(71, 433)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(61, 19)
        Me.Label5.TabIndex = 91
        Me.Label5.Text = "Remove"
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Location = New System.Drawing.Point(22, 327)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(124, 38)
        Me.Label6.TabIndex = 93
        Me.Label6.Text = "1. Select point" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "2. Assign poistion"
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.Label7.Font = New System.Drawing.Font("Calibri", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label7.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label7.Location = New System.Drawing.Point(18, 302)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(47, 19)
        Me.Label7.TabIndex = 94
        Me.Label7.Text = "Note:"
        '
        'Fm_Points
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 19.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(600, 550)
        Me.Controls.Add(Me.Label7)
        Me.Controls.Add(Me.Label6)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.PictureBox1)
        Me.Controls.Add(Me.TB_Name8)
        Me.Controls.Add(Me.PictureBox2)
        Me.Controls.Add(Me.TB_Name4)
        Me.Controls.Add(Me.Label5)
        Me.Controls.Add(Me.TB_Name7)
        Me.Controls.Add(Me.TB_Name6)
        Me.Controls.Add(Me.TB_Name3)
        Me.Controls.Add(Me.TB_Name5)
        Me.Controls.Add(Me.TB_Name2)
        Me.Controls.Add(Me.TB_Name1)
        Me.Controls.Add(Me.Btn_P8)
        Me.Controls.Add(Me.Btn_P7)
        Me.Controls.Add(Me.Btn_P6)
        Me.Controls.Add(Me.Btn_P5)
        Me.Controls.Add(Me.Btn_P4)
        Me.Controls.Add(Me.Btn_P3)
        Me.Controls.Add(Me.Btn_P2)
        Me.Controls.Add(Me.Btn_P1)
        Me.Controls.Add(Me.LL_Clear)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.tb_AllPointsFilter)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.cbx_TunnelName)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.cbx_RingName)
        Me.Controls.Add(Me.Lbx_Points)
        Me.Controls.Add(Me.PB_TunnelArray)
        Me.Controls.Add(Me.Label11)
        Me.Font = New System.Drawing.Font("Calibri", 12.0!)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Margin = New System.Windows.Forms.Padding(4)
        Me.Name = "Fm_Points"
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PB_TunnelArray, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PictureBox2, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents Lbx_Points As ListBox
    Friend WithEvents PB_TunnelArray As PictureBox
    Friend WithEvents Label11 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents cbx_TunnelName As ComboBox
    Friend WithEvents Label2 As Label
    Friend WithEvents cbx_RingName As ComboBox
    Friend WithEvents tb_AllPointsFilter As TextBox
    Friend WithEvents Label4 As Label
    Friend WithEvents LL_Clear As LinkLabel
    Friend WithEvents Btn_P1 As Button
    Friend WithEvents Btn_P2 As Button
    Friend WithEvents Btn_P3 As Button
    Friend WithEvents Btn_P4 As Button
    Friend WithEvents Btn_P5 As Button
    Friend WithEvents Btn_P6 As Button
    Friend WithEvents Btn_P7 As Button
    Friend WithEvents Btn_P8 As Button
    Friend WithEvents TB_Name1 As TextBox
    Friend WithEvents TB_Name2 As TextBox
    Friend WithEvents TB_Name3 As TextBox
    Friend WithEvents TB_Name4 As TextBox
    Friend WithEvents TB_Name5 As TextBox
    Friend WithEvents TB_Name6 As TextBox
    Friend WithEvents TB_Name7 As TextBox
    Friend WithEvents TB_Name8 As TextBox
    Friend WithEvents Label1 As Label
    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents PictureBox2 As PictureBox
    Friend WithEvents Label5 As Label
    Friend WithEvents Label6 As Label
    Friend WithEvents Label7 As Label
End Class
