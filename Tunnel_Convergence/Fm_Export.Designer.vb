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
        Me.CB_CentroidDeparture = New System.Windows.Forms.CheckBox()
        Me.CLB_TunnelName = New System.Windows.Forms.CheckedListBox()
        Me.CLB_RingName = New System.Windows.Forms.CheckedListBox()
        Me.BTN_CreateVS = New System.Windows.Forms.Button()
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
        Me.tb_GeoMoS_Project = New System.Windows.Forms.TextBox()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label9 = New System.Windows.Forms.Label()
        Me.CB_Vectors = New System.Windows.Forms.CheckBox()
        Me.GB_VirtualSensor = New System.Windows.Forms.GroupBox()
        Me.TB_Messages = New System.Windows.Forms.TextBox()
        CType(Me.nud_D, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.nud_S, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.nud_M, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.nud_H, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GB_VirtualSensor.SuspendLayout()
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
        'CB_CentroidDeparture
        '
        Me.CB_CentroidDeparture.AutoSize = True
        Me.CB_CentroidDeparture.Location = New System.Drawing.Point(278, 43)
        Me.CB_CentroidDeparture.Name = "CB_CentroidDeparture"
        Me.CB_CentroidDeparture.Size = New System.Drawing.Size(150, 23)
        Me.CB_CentroidDeparture.TabIndex = 31
        Me.CB_CentroidDeparture.Text = "Centriod departure"
        Me.CB_CentroidDeparture.UseVisualStyleBackColor = True
        '
        'CLB_TunnelName
        '
        Me.CLB_TunnelName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.CLB_TunnelName.CheckOnClick = True
        Me.CLB_TunnelName.FormattingEnabled = True
        Me.CLB_TunnelName.Location = New System.Drawing.Point(62, 93)
        Me.CLB_TunnelName.Name = "CLB_TunnelName"
        Me.CLB_TunnelName.Size = New System.Drawing.Size(230, 112)
        Me.CLB_TunnelName.TabIndex = 33
        '
        'CLB_RingName
        '
        Me.CLB_RingName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.CLB_RingName.CheckOnClick = True
        Me.CLB_RingName.FormattingEnabled = True
        Me.CLB_RingName.Location = New System.Drawing.Point(311, 93)
        Me.CLB_RingName.Name = "CLB_RingName"
        Me.CLB_RingName.Size = New System.Drawing.Size(230, 112)
        Me.CLB_RingName.TabIndex = 33
        '
        'BTN_CreateVS
        '
        Me.BTN_CreateVS.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.BTN_CreateVS.Enabled = False
        Me.BTN_CreateVS.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.BTN_CreateVS.Location = New System.Drawing.Point(3, 150)
        Me.BTN_CreateVS.Name = "BTN_CreateVS"
        Me.BTN_CreateVS.Size = New System.Drawing.Size(497, 42)
        Me.BTN_CreateVS.TabIndex = 32
        Me.BTN_CreateVS.Text = "Create Virtual Sensor(s)"
        Me.BTN_CreateVS.UseVisualStyleBackColor = True
        '
        'tb_Age
        '
        Me.tb_Age.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.tb_Age.Cursor = System.Windows.Forms.Cursors.Arrow
        Me.tb_Age.Location = New System.Drawing.Point(377, 101)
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
        Me.Label8.Location = New System.Drawing.Point(329, 85)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(41, 13)
        Me.Label8.TabIndex = 71
        Me.Label8.Text = "Second"
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Font = New System.Drawing.Font("Calibri", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label7.Location = New System.Drawing.Point(275, 85)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(41, 13)
        Me.Label7.TabIndex = 71
        Me.Label7.Text = "Minute"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Calibri", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.Location = New System.Drawing.Point(464, 115)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(25, 13)
        Me.Label3.TabIndex = 71
        Me.Label3.Text = "HRS"
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Font = New System.Drawing.Font("Calibri", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label6.Location = New System.Drawing.Point(232, 85)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(30, 13)
        Me.Label6.TabIndex = 71
        Me.Label6.Text = "Hour"
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(20, 103)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(134, 19)
        Me.Label1.TabIndex = 58
        Me.Label1.Text = "Allowable data age"
        '
        'nud_D
        '
        Me.nud_D.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.nud_D.Location = New System.Drawing.Point(160, 101)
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
        Me.Label5.Location = New System.Drawing.Point(183, 85)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(25, 13)
        Me.Label5.TabIndex = 58
        Me.Label5.Text = "Day"
        '
        'nud_S
        '
        Me.nud_S.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.nud_S.Location = New System.Drawing.Point(322, 101)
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
        Me.nud_M.Location = New System.Drawing.Point(268, 101)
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
        Me.nud_H.Location = New System.Drawing.Point(214, 101)
        Me.nud_H.Maximum = New Decimal(New Integer() {23, 0, 0, 0})
        Me.nud_H.Name = "nud_H"
        Me.nud_H.ReadOnly = True
        Me.nud_H.Size = New System.Drawing.Size(48, 27)
        Me.nud_H.TabIndex = 57
        Me.nud_H.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.nud_H.UpDownAlign = System.Windows.Forms.LeftRightAlignment.Left
        Me.nud_H.Value = New Decimal(New Integer() {6, 0, 0, 0})
        '
        'tb_GeoMoS_Project
        '
        Me.tb_GeoMoS_Project.BackColor = System.Drawing.SystemColors.Control
        Me.tb_GeoMoS_Project.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.tb_GeoMoS_Project.Font = New System.Drawing.Font("Calibri", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.tb_GeoMoS_Project.ForeColor = System.Drawing.Color.Red
        Me.tb_GeoMoS_Project.Location = New System.Drawing.Point(181, 220)
        Me.tb_GeoMoS_Project.Margin = New System.Windows.Forms.Padding(8)
        Me.tb_GeoMoS_Project.Name = "tb_GeoMoS_Project"
        Me.tb_GeoMoS_Project.ReadOnly = True
        Me.tb_GeoMoS_Project.Size = New System.Drawing.Size(360, 20)
        Me.tb_GeoMoS_Project.TabIndex = 69
        Me.tb_GeoMoS_Project.Text = "?"
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Location = New System.Drawing.Point(58, 220)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(116, 19)
        Me.Label4.TabIndex = 68
        Me.Label4.Text = "GeoMoS Project:"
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
        'CB_Vectors
        '
        Me.CB_Vectors.AutoSize = True
        Me.CB_Vectors.Location = New System.Drawing.Point(50, 43)
        Me.CB_Vectors.Name = "CB_Vectors"
        Me.CB_Vectors.Size = New System.Drawing.Size(177, 23)
        Me.CB_Vectors.TabIndex = 31
        Me.CB_Vectors.Text = "Vectors (point to point)"
        Me.CB_Vectors.UseVisualStyleBackColor = True
        '
        'GB_VirtualSensor
        '
        Me.GB_VirtualSensor.Controls.Add(Me.BTN_CreateVS)
        Me.GB_VirtualSensor.Controls.Add(Me.TB_Messages)
        Me.GB_VirtualSensor.Controls.Add(Me.tb_Age)
        Me.GB_VirtualSensor.Controls.Add(Me.CB_CentroidDeparture)
        Me.GB_VirtualSensor.Controls.Add(Me.Label8)
        Me.GB_VirtualSensor.Controls.Add(Me.CB_Vectors)
        Me.GB_VirtualSensor.Controls.Add(Me.Label7)
        Me.GB_VirtualSensor.Controls.Add(Me.Label1)
        Me.GB_VirtualSensor.Controls.Add(Me.Label3)
        Me.GB_VirtualSensor.Controls.Add(Me.nud_H)
        Me.GB_VirtualSensor.Controls.Add(Me.Label6)
        Me.GB_VirtualSensor.Controls.Add(Me.nud_M)
        Me.GB_VirtualSensor.Controls.Add(Me.nud_S)
        Me.GB_VirtualSensor.Controls.Add(Me.nud_D)
        Me.GB_VirtualSensor.Controls.Add(Me.Label5)
        Me.GB_VirtualSensor.Location = New System.Drawing.Point(38, 251)
        Me.GB_VirtualSensor.Name = "GB_VirtualSensor"
        Me.GB_VirtualSensor.Size = New System.Drawing.Size(503, 287)
        Me.GB_VirtualSensor.TabIndex = 72
        Me.GB_VirtualSensor.TabStop = False
        Me.GB_VirtualSensor.Text = "Add Virtual Sensor calculations"
        '
        'TB_Messages
        '
        Me.TB_Messages.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.TB_Messages.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.TB_Messages.Font = New System.Drawing.Font("Calibri", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TB_Messages.Location = New System.Drawing.Point(3, 192)
        Me.TB_Messages.Multiline = True
        Me.TB_Messages.Name = "TB_Messages"
        Me.TB_Messages.ReadOnly = True
        Me.TB_Messages.ScrollBars = System.Windows.Forms.ScrollBars.Vertical
        Me.TB_Messages.Size = New System.Drawing.Size(497, 92)
        Me.TB_Messages.TabIndex = 73
        Me.TB_Messages.Text = "Messages:"
        '
        'Fm_Export
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 19.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(600, 550)
        Me.Controls.Add(Me.Label9)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.tb_GeoMoS_Project)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.CLB_RingName)
        Me.Controls.Add(Me.CLB_TunnelName)
        Me.Controls.Add(Me.Label11)
        Me.Controls.Add(Me.GB_VirtualSensor)
        Me.Font = New System.Drawing.Font("Calibri", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Margin = New System.Windows.Forms.Padding(4)
        Me.Name = "Fm_Export"
        Me.Text = "Fm_Export"
        CType(Me.nud_D, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.nud_S, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.nud_M, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.nud_H, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GB_VirtualSensor.ResumeLayout(False)
        Me.GB_VirtualSensor.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents Label11 As Label
    Friend WithEvents CB_CentroidDeparture As CheckBox
    Friend WithEvents CLB_TunnelName As CheckedListBox
    Friend WithEvents CLB_RingName As CheckedListBox
    Friend WithEvents BTN_CreateVS As Button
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
    Friend WithEvents tb_GeoMoS_Project As TextBox
    Friend WithEvents Label4 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label9 As Label
    Friend WithEvents CB_Vectors As CheckBox
    Friend WithEvents GB_VirtualSensor As GroupBox
    Friend WithEvents TB_Messages As TextBox
End Class
