<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Fm_TunnelRing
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
        Me.rb_Negative = New System.Windows.Forms.RadioButton()
        Me.rb_positive = New System.Windows.Forms.RadioButton()
        Me.nud_CHstart = New System.Windows.Forms.NumericUpDown()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.cbx_Name = New System.Windows.Forms.ComboBox()
        Me.Label14 = New System.Windows.Forms.Label()
        Me.tb_NewName = New System.Windows.Forms.TextBox()
        Me.PB_Chainage = New System.Windows.Forms.PictureBox()
        Me.btn_Remove = New System.Windows.Forms.Button()
        Me.btn_Add = New System.Windows.Forms.Button()
        Me.L_OuterCH = New System.Windows.Forms.Label()
        Me.L_InnerCH = New System.Windows.Forms.Label()
        CType(Me.nud_CHstart, System.ComponentModel.ISupportInitialize).BeginInit()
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
        'rb_positive
        '
        Me.rb_positive.AutoSize = True
        Me.rb_positive.Enabled = False
        Me.rb_positive.Location = New System.Drawing.Point(54, 215)
        Me.rb_positive.Name = "rb_positive"
        Me.rb_positive.Size = New System.Drawing.Size(155, 23)
        Me.rb_positive.TabIndex = 75
        Me.rb_positive.TabStop = True
        Me.rb_positive.Text = "Positve (increasing)"
        Me.rb_positive.UseVisualStyleBackColor = True
        '
        'nud_CHstart
        '
        Me.nud_CHstart.DecimalPlaces = 3
        Me.nud_CHstart.Enabled = False
        Me.nud_CHstart.Location = New System.Drawing.Point(160, 151)
        Me.nud_CHstart.Maximum = New Decimal(New Integer() {10000000, 0, 0, 0})
        Me.nud_CHstart.Name = "nud_CHstart"
        Me.nud_CHstart.Size = New System.Drawing.Size(120, 27)
        Me.nud_CHstart.TabIndex = 73
        Me.nud_CHstart.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.nud_CHstart.UpDownAlign = System.Windows.Forms.LeftRightAlignment.Left
        Me.nud_CHstart.Value = New Decimal(New Integer() {1000, 0, 0, 0})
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
        'cbx_Name
        '
        Me.cbx_Name.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cbx_Name.Enabled = False
        Me.cbx_Name.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.cbx_Name.Font = New System.Drawing.Font("Calibri", 12.0!)
        Me.cbx_Name.FormattingEnabled = True
        Me.cbx_Name.Location = New System.Drawing.Point(160, 94)
        Me.cbx_Name.Name = "cbx_Name"
        Me.cbx_Name.Size = New System.Drawing.Size(255, 27)
        Me.cbx_Name.TabIndex = 72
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
        'tb_NewName
        '
        Me.tb_NewName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.tb_NewName.Location = New System.Drawing.Point(160, 60)
        Me.tb_NewName.Name = "tb_NewName"
        Me.tb_NewName.Size = New System.Drawing.Size(255, 27)
        Me.tb_NewName.TabIndex = 79
        Me.tb_NewName.Visible = False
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
        Me.btn_Add.Enabled = False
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
        Me.btn_Add.Tag = ""
        Me.btn_Add.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText
        Me.btn_Add.UseVisualStyleBackColor = True
        '
        'L_OuterCH
        '
        Me.L_OuterCH.AutoSize = True
        Me.L_OuterCH.Location = New System.Drawing.Point(377, 465)
        Me.L_OuterCH.Name = "L_OuterCH"
        Me.L_OuterCH.Size = New System.Drawing.Size(0, 19)
        Me.L_OuterCH.TabIndex = 80
        '
        'L_InnerCH
        '
        Me.L_InnerCH.AutoSize = True
        Me.L_InnerCH.Location = New System.Drawing.Point(420, 326)
        Me.L_InnerCH.Name = "L_InnerCH"
        Me.L_InnerCH.Size = New System.Drawing.Size(0, 19)
        Me.L_InnerCH.TabIndex = 80
        '
        'Fm_TunnelRing
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 19.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(600, 550)
        Me.Controls.Add(Me.tb_NewName)
        Me.Controls.Add(Me.rb_Negative)
        Me.Controls.Add(Me.rb_positive)
        Me.Controls.Add(Me.nud_CHstart)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.btn_Remove)
        Me.Controls.Add(Me.btn_Add)
        Me.Controls.Add(Me.cbx_Name)
        Me.Controls.Add(Me.Label14)
        Me.Controls.Add(Me.L_InnerCH)
        Me.Controls.Add(Me.L_OuterCH)
        Me.Controls.Add(Me.PB_Chainage)
        Me.Font = New System.Drawing.Font("Calibri", 12.0!)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Margin = New System.Windows.Forms.Padding(4)
        Me.Name = "Fm_TunnelRing"
        CType(Me.nud_CHstart, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PB_Chainage, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents rb_Negative As RadioButton
    Friend WithEvents rb_positive As RadioButton
    Friend WithEvents nud_CHstart As NumericUpDown
    Friend WithEvents Label2 As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents btn_Remove As Button
    Friend WithEvents btn_Add As Button
    Friend WithEvents cbx_Name As ComboBox
    Friend WithEvents Label14 As Label
    Friend WithEvents PB_Chainage As PictureBox
    Friend WithEvents tb_NewName As TextBox
    Friend WithEvents L_OuterCH As Label
    Friend WithEvents L_InnerCH As Label
End Class
