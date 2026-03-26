<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Fm_GeoMoS_Connection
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Fm_GeoMoS_Connection))
        Me.tb_Project = New System.Windows.Forms.TextBox()
        Me.gb_connection = New System.Windows.Forms.GroupBox()
        Me.cbx_GeoMoS_Projects = New System.Windows.Forms.ComboBox()
        Me.tb_IP = New System.Windows.Forms.TextBox()
        Me.rb_local = New System.Windows.Forms.RadioButton()
        Me.l_IP = New System.Windows.Forms.Label()
        Me.btn_Test = New System.Windows.Forms.Button()
        Me.btn_Accept = New System.Windows.Forms.Button()
        Me.rb_Remote = New System.Windows.Forms.RadioButton()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label11 = New System.Windows.Forms.Label()
        Me.p_ProjectInfo = New System.Windows.Forms.Panel()
        Me.btn_Remove = New System.Windows.Forms.Button()
        Me.l_GeoMoS = New System.Windows.Forms.Label()
        Me.btn_Add = New System.Windows.Forms.Button()
        Me.cbx_Projects = New System.Windows.Forms.ComboBox()
        Me.btn_Edit = New System.Windows.Forms.Button()
        Me.btn_Save = New System.Windows.Forms.Button()
        Me.gb_connection.SuspendLayout()
        Me.p_ProjectInfo.SuspendLayout()
        Me.SuspendLayout()
        '
        'tb_Project
        '
        Me.tb_Project.Font = New System.Drawing.Font("Calibri", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.tb_Project.Location = New System.Drawing.Point(229, 185)
        Me.tb_Project.MaxLength = 25
        Me.tb_Project.Name = "tb_Project"
        Me.tb_Project.Size = New System.Drawing.Size(195, 27)
        Me.tb_Project.TabIndex = 61
        '
        'gb_connection
        '
        Me.gb_connection.Controls.Add(Me.cbx_GeoMoS_Projects)
        Me.gb_connection.Controls.Add(Me.tb_IP)
        Me.gb_connection.Controls.Add(Me.rb_local)
        Me.gb_connection.Controls.Add(Me.l_IP)
        Me.gb_connection.Controls.Add(Me.btn_Test)
        Me.gb_connection.Controls.Add(Me.btn_Accept)
        Me.gb_connection.Controls.Add(Me.rb_Remote)
        Me.gb_connection.Controls.Add(Me.Label1)
        Me.gb_connection.Enabled = False
        Me.gb_connection.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.gb_connection.Font = New System.Drawing.Font("Calibri", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.gb_connection.Location = New System.Drawing.Point(12, 232)
        Me.gb_connection.Name = "gb_connection"
        Me.gb_connection.Size = New System.Drawing.Size(576, 299)
        Me.gb_connection.TabIndex = 62
        Me.gb_connection.TabStop = False
        Me.gb_connection.Text = "GeoMoS Connection"
        '
        'cbx_GeoMoS_Projects
        '
        Me.cbx_GeoMoS_Projects.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cbx_GeoMoS_Projects.Enabled = False
        Me.cbx_GeoMoS_Projects.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.cbx_GeoMoS_Projects.Font = New System.Drawing.Font("Calibri", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cbx_GeoMoS_Projects.FormattingEnabled = True
        Me.cbx_GeoMoS_Projects.Location = New System.Drawing.Point(149, 230)
        Me.cbx_GeoMoS_Projects.Name = "cbx_GeoMoS_Projects"
        Me.cbx_GeoMoS_Projects.Size = New System.Drawing.Size(280, 27)
        Me.cbx_GeoMoS_Projects.TabIndex = 1
        '
        'tb_IP
        '
        Me.tb_IP.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.tb_IP.Enabled = False
        Me.tb_IP.Font = New System.Drawing.Font("Calibri", 12.0!)
        Me.tb_IP.Location = New System.Drawing.Point(149, 150)
        Me.tb_IP.Name = "tb_IP"
        Me.tb_IP.Size = New System.Drawing.Size(280, 27)
        Me.tb_IP.TabIndex = 5
        '
        'rb_local
        '
        Me.rb_local.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.rb_local.Font = New System.Drawing.Font("Calibri", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.rb_local.Image = Global.Tunnel_Convergence.My.Resources.Resources.Computer
        Me.rb_local.Location = New System.Drawing.Point(83, 36)
        Me.rb_local.Name = "rb_local"
        Me.rb_local.Size = New System.Drawing.Size(157, 35)
        Me.rb_local.TabIndex = 3
        Me.rb_local.Text = "Local computer"
        Me.rb_local.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.rb_local.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText
        Me.rb_local.UseVisualStyleBackColor = True
        '
        'l_IP
        '
        Me.l_IP.AutoSize = True
        Me.l_IP.Enabled = False
        Me.l_IP.Font = New System.Drawing.Font("Calibri", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.l_IP.Location = New System.Drawing.Point(91, 128)
        Me.l_IP.Name = "l_IP"
        Me.l_IP.Size = New System.Drawing.Size(281, 19)
        Me.l_IP.TabIndex = 0
        Me.l_IP.Text = "IP Address / Hostname of GeoMoS Project"
        '
        'btn_Test
        '
        Me.btn_Test.Enabled = False
        Me.btn_Test.FlatAppearance.BorderSize = 0
        Me.btn_Test.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Transparent
        Me.btn_Test.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Transparent
        Me.btn_Test.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btn_Test.Font = New System.Drawing.Font("Calibri", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btn_Test.Image = Global.Tunnel_Convergence.My.Resources.Resources.connection
        Me.btn_Test.Location = New System.Drawing.Point(455, 137)
        Me.btn_Test.Name = "btn_Test"
        Me.btn_Test.Size = New System.Drawing.Size(94, 39)
        Me.btn_Test.TabIndex = 6
        Me.btn_Test.Tag = "Black"
        Me.btn_Test.Text = "   Test"
        Me.btn_Test.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText
        Me.btn_Test.UseVisualStyleBackColor = True
        '
        'btn_Accept
        '
        Me.btn_Accept.Enabled = False
        Me.btn_Accept.FlatAppearance.BorderSize = 0
        Me.btn_Accept.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Transparent
        Me.btn_Accept.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Transparent
        Me.btn_Accept.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btn_Accept.Font = New System.Drawing.Font("Calibri", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btn_Accept.Image = Global.Tunnel_Convergence.My.Resources.Resources.CheckBlack
        Me.btn_Accept.Location = New System.Drawing.Point(455, 227)
        Me.btn_Accept.Name = "btn_Accept"
        Me.btn_Accept.Size = New System.Drawing.Size(105, 39)
        Me.btn_Accept.TabIndex = 2
        Me.btn_Accept.Tag = "Black"
        Me.btn_Accept.Text = "   Accept"
        Me.btn_Accept.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText
        Me.btn_Accept.UseVisualStyleBackColor = True
        '
        'rb_Remote
        '
        Me.rb_Remote.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.rb_Remote.Font = New System.Drawing.Font("Calibri", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.rb_Remote.Image = Global.Tunnel_Convergence.My.Resources.Resources.Globe
        Me.rb_Remote.Location = New System.Drawing.Point(323, 36)
        Me.rb_Remote.Name = "rb_Remote"
        Me.rb_Remote.Padding = New System.Windows.Forms.Padding(5, 0, 0, 0)
        Me.rb_Remote.Size = New System.Drawing.Size(180, 35)
        Me.rb_Remote.TabIndex = 3
        Me.rb_Remote.Text = "Remote computer"
        Me.rb_Remote.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.rb_Remote.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText
        Me.rb_Remote.UseVisualStyleBackColor = True
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Calibri", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(91, 208)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(139, 19)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "GeoMoS Project List"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Calibri", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.Location = New System.Drawing.Point(103, 188)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(94, 19)
        Me.Label2.TabIndex = 60
        Me.Label2.Text = "Project name"
        '
        'Label11
        '
        Me.Label11.AutoSize = True
        Me.Label11.Location = New System.Drawing.Point(20, 19)
        Me.Label11.Name = "Label11"
        Me.Label11.Size = New System.Drawing.Size(542, 76)
        Me.Label11.TabIndex = 63
        Me.Label11.Text = resources.GetString("Label11.Text")
        '
        'p_ProjectInfo
        '
        Me.p_ProjectInfo.Controls.Add(Me.btn_Remove)
        Me.p_ProjectInfo.Controls.Add(Me.l_GeoMoS)
        Me.p_ProjectInfo.Controls.Add(Me.btn_Add)
        Me.p_ProjectInfo.Controls.Add(Me.cbx_Projects)
        Me.p_ProjectInfo.Location = New System.Drawing.Point(78, 113)
        Me.p_ProjectInfo.Name = "p_ProjectInfo"
        Me.p_ProjectInfo.Size = New System.Drawing.Size(484, 55)
        Me.p_ProjectInfo.TabIndex = 64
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
        Me.btn_Remove.Location = New System.Drawing.Point(399, 12)
        Me.btn_Remove.Name = "btn_Remove"
        Me.btn_Remove.Size = New System.Drawing.Size(33, 33)
        Me.btn_Remove.TabIndex = 55
        Me.btn_Remove.Tag = ""
        Me.btn_Remove.UseVisualStyleBackColor = True
        '
        'l_GeoMoS
        '
        Me.l_GeoMoS.AutoSize = True
        Me.l_GeoMoS.Font = New System.Drawing.Font("Calibri", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.l_GeoMoS.Location = New System.Drawing.Point(25, 19)
        Me.l_GeoMoS.Name = "l_GeoMoS"
        Me.l_GeoMoS.Size = New System.Drawing.Size(61, 19)
        Me.l_GeoMoS.TabIndex = 21
        Me.l_GeoMoS.Text = "Projects"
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
        Me.btn_Add.Location = New System.Drawing.Point(354, 12)
        Me.btn_Add.Name = "btn_Add"
        Me.btn_Add.Size = New System.Drawing.Size(33, 33)
        Me.btn_Add.TabIndex = 56
        Me.btn_Add.Tag = ""
        Me.btn_Add.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText
        Me.btn_Add.UseVisualStyleBackColor = True
        '
        'cbx_Projects
        '
        Me.cbx_Projects.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cbx_Projects.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.cbx_Projects.Font = New System.Drawing.Font("Calibri", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cbx_Projects.FormattingEnabled = True
        Me.cbx_Projects.Location = New System.Drawing.Point(151, 16)
        Me.cbx_Projects.Name = "cbx_Projects"
        Me.cbx_Projects.Size = New System.Drawing.Size(195, 27)
        Me.cbx_Projects.TabIndex = 23
        '
        'btn_Edit
        '
        Me.btn_Edit.BackColor = System.Drawing.SystemColors.Control
        Me.btn_Edit.FlatAppearance.BorderSize = 0
        Me.btn_Edit.FlatAppearance.CheckedBackColor = System.Drawing.Color.Transparent
        Me.btn_Edit.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Transparent
        Me.btn_Edit.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Transparent
        Me.btn_Edit.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btn_Edit.Font = New System.Drawing.Font("Calibri", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btn_Edit.Image = Global.Tunnel_Convergence.My.Resources.Resources.edit_text
        Me.btn_Edit.Location = New System.Drawing.Point(477, 181)
        Me.btn_Edit.Name = "btn_Edit"
        Me.btn_Edit.Size = New System.Drawing.Size(33, 33)
        Me.btn_Edit.TabIndex = 58
        Me.btn_Edit.Tag = "Edit"
        Me.btn_Edit.UseVisualStyleBackColor = False
        Me.btn_Edit.Visible = False
        '
        'btn_Save
        '
        Me.btn_Save.BackColor = System.Drawing.SystemColors.Control
        Me.btn_Save.Enabled = False
        Me.btn_Save.FlatAppearance.BorderSize = 0
        Me.btn_Save.FlatAppearance.CheckedBackColor = System.Drawing.Color.Transparent
        Me.btn_Save.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Transparent
        Me.btn_Save.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Transparent
        Me.btn_Save.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btn_Save.Font = New System.Drawing.Font("Calibri", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btn_Save.Image = Global.Tunnel_Convergence.My.Resources.Resources.save
        Me.btn_Save.Location = New System.Drawing.Point(432, 181)
        Me.btn_Save.Name = "btn_Save"
        Me.btn_Save.Size = New System.Drawing.Size(33, 33)
        Me.btn_Save.TabIndex = 59
        Me.btn_Save.UseVisualStyleBackColor = False
        '
        'Fm_GeoMoS_Connection
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 19.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(600, 550)
        Me.Controls.Add(Me.tb_Project)
        Me.Controls.Add(Me.gb_connection)
        Me.Controls.Add(Me.btn_Edit)
        Me.Controls.Add(Me.btn_Save)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.Label11)
        Me.Controls.Add(Me.p_ProjectInfo)
        Me.Font = New System.Drawing.Font("Calibri", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Margin = New System.Windows.Forms.Padding(4)
        Me.Name = "Fm_GeoMoS_Connection"
        Me.gb_connection.ResumeLayout(False)
        Me.gb_connection.PerformLayout()
        Me.p_ProjectInfo.ResumeLayout(False)
        Me.p_ProjectInfo.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents tb_Project As TextBox
    Friend WithEvents gb_connection As GroupBox
    Friend WithEvents cbx_GeoMoS_Projects As ComboBox
    Friend WithEvents tb_IP As TextBox
    Friend WithEvents rb_local As RadioButton
    Friend WithEvents l_IP As Label
    Friend WithEvents btn_Test As Button
    Friend WithEvents btn_Accept As Button
    Friend WithEvents rb_Remote As RadioButton
    Friend WithEvents Label1 As Label
    Friend WithEvents btn_Edit As Button
    Friend WithEvents btn_Save As Button
    Friend WithEvents Label2 As Label
    Friend WithEvents Label11 As Label
    Friend WithEvents p_ProjectInfo As Panel
    Friend WithEvents btn_Remove As Button
    Friend WithEvents l_GeoMoS As Label
    Friend WithEvents btn_Add As Button
    Friend WithEvents cbx_Projects As ComboBox
End Class
