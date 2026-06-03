<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Fm_Export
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
        Me.Label11 = New System.Windows.Forms.Label()
        Me.BTN_RingCentre = New System.Windows.Forms.Button()
        Me.CB_Align2Axis = New System.Windows.Forms.CheckBox()
        Me.CB_CentroidDeparture = New System.Windows.Forms.CheckBox()
        Me.CB_CentroidLong = New System.Windows.Forms.CheckBox()
        Me.CLB_TunnelName = New System.Windows.Forms.CheckedListBox()
        Me.CLB_RingName = New System.Windows.Forms.CheckedListBox()
        Me.BTN_CreateVS = New System.Windows.Forms.Button()
        Me.GroupBox2 = New System.Windows.Forms.GroupBox()
        Me.tb_Age = New System.Windows.Forms.TextBox()
        Me.Label8 = New System.Windows.Forms.Label()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.nud_D = New System.Windows.Forms.NumericUpDown()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.nud_S = New System.Windows.Forms.NumericUpDown()
        Me.nud_M = New System.Windows.Forms.NumericUpDown()
        Me.nud_H = New System.Windows.Forms.NumericUpDown()
        Me.cb_Overwrite = New System.Windows.Forms.CheckBox()
        Me.ll_refresh = New System.Windows.Forms.LinkLabel()
        Me.tb_GeoMoS_Status = New System.Windows.Forms.TextBox()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label9 = New System.Windows.Forms.Label()
        Me.GroupBox2.SuspendLayout()
        CType(Me.nud_D, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.nud_S, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.nud_M, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.nud_H, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'Label11
        '
        Me.Label11.AutoSize = True
        Me.Label11.Location = New System.Drawing.Point(16, 34)
        Me.Label11.Name = "Label11"
        Me.Label11.Size = New System.Drawing.Size(174, 19)
        Me.Label11.TabIndex = 28
        Me.Label11.Text = "Configure the data export"
        '
        'BTN_RingCentre
        '
        Me.BTN_RingCentre.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.BTN_RingCentre.Location = New System.Drawing.Point(311, 223)
        Me.BTN_RingCentre.Name = "BTN_RingCentre"
        Me.BTN_RingCentre.Size = New System.Drawing.Size(230, 38)
        Me.BTN_RingCentre.TabIndex = 32
        Me.BTN_RingCentre.Text = "Write CSV of Ring Centres"
        Me.BTN_RingCentre.UseVisualStyleBackColor = True
        '
        'CB_Align2Axis
        '
        Me.CB_Align2Axis.AutoSize = True
        Me.CB_Align2Axis.Location = New System.Drawing.Point(62, 322)
        Me.CB_Align2Axis.Name = "CB_Align2Axis"
        Me.CB_Align2Axis.Size = New System.Drawing.Size(181, 23)
        Me.CB_Align2Axis.TabIndex = 31
        Me.CB_Align2Axis.Text = "Align points to ring axis"
        Me.CB_Align2Axis.UseVisualStyleBackColor = True
        '
        'CB_CentroidDeparture
        '
        Me.CB_CentroidDeparture.AutoSize = True
        Me.CB_CentroidDeparture.Location = New System.Drawing.Point(62, 351)
        Me.CB_CentroidDeparture.Name = "CB_CentroidDeparture"
        Me.CB_CentroidDeparture.Size = New System.Drawing.Size(157, 23)
        Me.CB_CentroidDeparture.TabIndex = 31
        Me.CB_CentroidDeparture.Text = "Centriod departures"
        Me.CB_CentroidDeparture.UseVisualStyleBackColor = True
        '
        'CB_CentroidLong
        '
        Me.CB_CentroidLong.AutoSize = True
        Me.CB_CentroidLong.Location = New System.Drawing.Point(62, 380)
        Me.CB_CentroidLong.Name = "CB_CentroidLong"
        Me.CB_CentroidLong.Size = New System.Drawing.Size(189, 23)
        Me.CB_CentroidLong.TabIndex = 31
        Me.CB_CentroidLong.Text = "Centriod long settlement"
        Me.CB_CentroidLong.UseVisualStyleBackColor = True
        '
        'CLB_TunnelName
        '
        Me.CLB_TunnelName.FormattingEnabled = True
        Me.CLB_TunnelName.Location = New System.Drawing.Point(62, 93)
        Me.CLB_TunnelName.Name = "CLB_TunnelName"
        Me.CLB_TunnelName.Size = New System.Drawing.Size(230, 114)
        Me.CLB_TunnelName.TabIndex = 33
        '
        'CLB_RingName
        '
        Me.CLB_RingName.FormattingEnabled = True
        Me.CLB_RingName.Location = New System.Drawing.Point(311, 93)
        Me.CLB_RingName.Name = "CLB_RingName"
        Me.CLB_RingName.Size = New System.Drawing.Size(230, 114)
        Me.CLB_RingName.TabIndex = 33
        '
        'BTN_CreateVS
        '
        Me.BTN_CreateVS.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.BTN_CreateVS.Location = New System.Drawing.Point(311, 321)
        Me.BTN_CreateVS.Name = "BTN_CreateVS"
        Me.BTN_CreateVS.Size = New System.Drawing.Size(230, 81)
        Me.BTN_CreateVS.TabIndex = 32
        Me.BTN_CreateVS.Text = "Create Virtual Sensor(s)"
        Me.BTN_CreateVS.UseVisualStyleBackColor = True
        '
        'GroupBox2
        '
        Me.GroupBox2.Controls.Add(Me.tb_Age)
        Me.GroupBox2.Controls.Add(Me.Label8)
        Me.GroupBox2.Controls.Add(Me.Label7)
        Me.GroupBox2.Controls.Add(Me.Label3)
        Me.GroupBox2.Controls.Add(Me.Label6)
        Me.GroupBox2.Controls.Add(Me.Label1)
        Me.GroupBox2.Controls.Add(Me.nud_D)
        Me.GroupBox2.Controls.Add(Me.Label5)
        Me.GroupBox2.Controls.Add(Me.nud_S)
        Me.GroupBox2.Controls.Add(Me.nud_M)
        Me.GroupBox2.Controls.Add(Me.nud_H)
        Me.GroupBox2.Controls.Add(Me.cb_Overwrite)
        Me.GroupBox2.Location = New System.Drawing.Point(38, 418)
        Me.GroupBox2.Name = "GroupBox2"
        Me.GroupBox2.Size = New System.Drawing.Size(503, 98)
        Me.GroupBox2.TabIndex = 67
        Me.GroupBox2.TabStop = False
        Me.GroupBox2.Text = "Virtual Sensor Parameters"
        '
        'tb_Age
        '
        Me.tb_Age.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.tb_Age.Cursor = System.Windows.Forms.Cursors.Arrow
        Me.tb_Age.Location = New System.Drawing.Point(385, 35)
        Me.tb_Age.Name = "tb_Age"
        Me.tb_Age.ReadOnly = True
        Me.tb_Age.Size = New System.Drawing.Size(85, 27)
        Me.tb_Age.TabIndex = 72
        Me.tb_Age.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Label8
        '
        Me.Label8.AutoSize = True
        Me.Label8.Font = New System.Drawing.Font("Calibri", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label8.Location = New System.Drawing.Point(337, 19)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(41, 13)
        Me.Label8.TabIndex = 71
        Me.Label8.Text = "Second"
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Font = New System.Drawing.Font("Calibri", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label7.Location = New System.Drawing.Point(283, 19)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(41, 13)
        Me.Label7.TabIndex = 71
        Me.Label7.Text = "Minute"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Calibri", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.Location = New System.Drawing.Point(472, 49)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(25, 13)
        Me.Label3.TabIndex = 71
        Me.Label3.Text = "HRS"
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Font = New System.Drawing.Font("Calibri", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label6.Location = New System.Drawing.Point(240, 19)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(30, 13)
        Me.Label6.TabIndex = 71
        Me.Label6.Text = "Hour"
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(28, 37)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(134, 19)
        Me.Label1.TabIndex = 58
        Me.Label1.Text = "Allowable data age"
        '
        'nud_D
        '
        Me.nud_D.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.nud_D.Location = New System.Drawing.Point(168, 35)
        Me.nud_D.Maximum = New Decimal(New Integer() {7, 0, 0, 0})
        Me.nud_D.Name = "nud_D"
        Me.nud_D.ReadOnly = True
        Me.nud_D.Size = New System.Drawing.Size(48, 27)
        Me.nud_D.TabIndex = 57
        Me.nud_D.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.nud_D.UpDownAlign = System.Windows.Forms.LeftRightAlignment.Left
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Font = New System.Drawing.Font("Calibri", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label5.Location = New System.Drawing.Point(191, 19)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(25, 13)
        Me.Label5.TabIndex = 58
        Me.Label5.Text = "Day"
        '
        'nud_S
        '
        Me.nud_S.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.nud_S.Location = New System.Drawing.Point(330, 35)
        Me.nud_S.Maximum = New Decimal(New Integer() {59, 0, 0, 0})
        Me.nud_S.Name = "nud_S"
        Me.nud_S.ReadOnly = True
        Me.nud_S.Size = New System.Drawing.Size(48, 27)
        Me.nud_S.TabIndex = 57
        Me.nud_S.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.nud_S.UpDownAlign = System.Windows.Forms.LeftRightAlignment.Left
        '
        'nud_M
        '
        Me.nud_M.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.nud_M.Location = New System.Drawing.Point(276, 35)
        Me.nud_M.Maximum = New Decimal(New Integer() {59, 0, 0, 0})
        Me.nud_M.Name = "nud_M"
        Me.nud_M.ReadOnly = True
        Me.nud_M.Size = New System.Drawing.Size(48, 27)
        Me.nud_M.TabIndex = 57
        Me.nud_M.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.nud_M.UpDownAlign = System.Windows.Forms.LeftRightAlignment.Left
        '
        'nud_H
        '
        Me.nud_H.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.nud_H.Location = New System.Drawing.Point(222, 35)
        Me.nud_H.Maximum = New Decimal(New Integer() {23, 0, 0, 0})
        Me.nud_H.Name = "nud_H"
        Me.nud_H.ReadOnly = True
        Me.nud_H.Size = New System.Drawing.Size(48, 27)
        Me.nud_H.TabIndex = 57
        Me.nud_H.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.nud_H.UpDownAlign = System.Windows.Forms.LeftRightAlignment.Left
        Me.nud_H.Value = New Decimal(New Integer() {6, 0, 0, 0})
        '
        'cb_Overwrite
        '
        Me.cb_Overwrite.AutoSize = True
        Me.cb_Overwrite.Location = New System.Drawing.Point(32, 68)
        Me.cb_Overwrite.Name = "cb_Overwrite"
        Me.cb_Overwrite.Size = New System.Drawing.Size(273, 23)
        Me.cb_Overwrite.TabIndex = 59
        Me.cb_Overwrite.Text = "Overwrite any existing virtual sensors"
        Me.cb_Overwrite.UseVisualStyleBackColor = True
        '
        'll_refresh
        '
        Me.ll_refresh.AutoSize = True
        Me.ll_refresh.Location = New System.Drawing.Point(477, 278)
        Me.ll_refresh.Name = "ll_refresh"
        Me.ll_refresh.Size = New System.Drawing.Size(64, 19)
        Me.ll_refresh.TabIndex = 70
        Me.ll_refresh.TabStop = True
        Me.ll_refresh.Text = "re-check"
        Me.ll_refresh.Visible = False
        '
        'tb_GeoMoS_Status
        '
        Me.tb_GeoMoS_Status.BackColor = System.Drawing.Color.Green
        Me.tb_GeoMoS_Status.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.tb_GeoMoS_Status.ForeColor = System.Drawing.Color.White
        Me.tb_GeoMoS_Status.Location = New System.Drawing.Point(157, 276)
        Me.tb_GeoMoS_Status.Margin = New System.Windows.Forms.Padding(8)
        Me.tb_GeoMoS_Status.Name = "tb_GeoMoS_Status"
        Me.tb_GeoMoS_Status.ReadOnly = True
        Me.tb_GeoMoS_Status.Size = New System.Drawing.Size(309, 27)
        Me.tb_GeoMoS_Status.TabIndex = 69
        Me.tb_GeoMoS_Status.Text = "?"
        Me.tb_GeoMoS_Status.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Location = New System.Drawing.Point(34, 278)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(112, 19)
        Me.Label4.TabIndex = 68
        Me.Label4.Text = "GeoMoS Project"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(311, 74)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(107, 19)
        Me.Label2.TabIndex = 71
        Me.Label2.Text = "Rings to export"
        '
        'Label9
        '
        Me.Label9.AutoSize = True
        Me.Label9.Location = New System.Drawing.Point(58, 71)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(121, 19)
        Me.Label9.TabIndex = 71
        Me.Label9.Text = "Tunnels to export"
        '
        'Fm_Export
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 19.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(600, 550)
        Me.Controls.Add(Me.Label9)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.ll_refresh)
        Me.Controls.Add(Me.tb_GeoMoS_Status)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.GroupBox2)
        Me.Controls.Add(Me.CLB_RingName)
        Me.Controls.Add(Me.CLB_TunnelName)
        Me.Controls.Add(Me.BTN_CreateVS)
        Me.Controls.Add(Me.BTN_RingCentre)
        Me.Controls.Add(Me.CB_Align2Axis)
        Me.Controls.Add(Me.CB_CentroidLong)
        Me.Controls.Add(Me.CB_CentroidDeparture)
        Me.Controls.Add(Me.Label11)
        Me.Font = New System.Drawing.Font("Calibri", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Margin = New System.Windows.Forms.Padding(4)
        Me.Name = "Fm_Export"
        Me.Text = "Fm_Export"
        Me.GroupBox2.ResumeLayout(False)
        Me.GroupBox2.PerformLayout()
        CType(Me.nud_D, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.nud_S, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.nud_M, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.nud_H, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents Label11 As Label
    Friend WithEvents BTN_RingCentre As Button
    Friend WithEvents CB_Align2Axis As CheckBox
    Friend WithEvents CB_CentroidDeparture As CheckBox
    Friend WithEvents CB_CentroidLong As CheckBox
    Friend WithEvents CLB_TunnelName As CheckedListBox
    Friend WithEvents CLB_RingName As CheckedListBox
    Friend WithEvents BTN_CreateVS As Button
    Friend WithEvents GroupBox2 As GroupBox
    Friend WithEvents tb_Age As TextBox
    Friend WithEvents Label8 As Label
    Friend WithEvents Label7 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label6 As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents nud_D As NumericUpDown
    Friend WithEvents Label5 As Label
    Friend WithEvents nud_S As NumericUpDown
    Friend WithEvents nud_M As NumericUpDown
    Friend WithEvents nud_H As NumericUpDown
    Friend WithEvents cb_Overwrite As CheckBox
    Friend WithEvents ll_refresh As LinkLabel
    Friend WithEvents tb_GeoMoS_Status As TextBox
    Friend WithEvents Label4 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label9 As Label
End Class
