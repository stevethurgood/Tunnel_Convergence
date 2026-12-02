<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Fm_main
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Fm_main))
        Me.P_Title = New System.Windows.Forms.Panel()
        Me.l_Project = New System.Windows.Forms.Label()
        Me.Btn_Project = New System.Windows.Forms.Button()
        Me.btn_info = New System.Windows.Forms.Button()
        Me.l_Title = New System.Windows.Forms.Label()
        Me.P_Menu = New System.Windows.Forms.Panel()
        Me.Btn_Export = New System.Windows.Forms.Button()
        Me.Btn_Calculations = New System.Windows.Forms.Button()
        Me.Btn_Points = New System.Windows.Forms.Button()
        Me.Btn_Exit = New System.Windows.Forms.Button()
        Me.Btn_Rings = New System.Windows.Forms.Button()
        Me.Btn_Tunnel = New System.Windows.Forms.Button()
        Me.P_Main = New System.Windows.Forms.Panel()
        Me.p_Overlay = New System.Windows.Forms.Panel()
        Me.l_Build = New System.Windows.Forms.Label()
        Me.l_appname = New System.Windows.Forms.Label()
        Me.PictureBox1 = New System.Windows.Forms.PictureBox()
        Me.P_Title.SuspendLayout()
        Me.P_Menu.SuspendLayout()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'P_Title
        '
        Me.P_Title.BackColor = System.Drawing.Color.SeaGreen
        Me.P_Title.Controls.Add(Me.l_Project)
        Me.P_Title.Controls.Add(Me.Btn_Project)
        Me.P_Title.Controls.Add(Me.btn_info)
        Me.P_Title.Controls.Add(Me.l_Title)
        Me.P_Title.Dock = System.Windows.Forms.DockStyle.Top
        Me.P_Title.Location = New System.Drawing.Point(0, 0)
        Me.P_Title.Name = "P_Title"
        Me.P_Title.Size = New System.Drawing.Size(800, 50)
        Me.P_Title.TabIndex = 0
        '
        'l_Project
        '
        Me.l_Project.AutoSize = True
        Me.l_Project.Font = New System.Drawing.Font("Calibri", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.l_Project.ForeColor = System.Drawing.Color.White
        Me.l_Project.Location = New System.Drawing.Point(400, 16)
        Me.l_Project.Name = "l_Project"
        Me.l_Project.RightToLeft = System.Windows.Forms.RightToLeft.Yes
        Me.l_Project.Size = New System.Drawing.Size(0, 19)
        Me.l_Project.TabIndex = 7
        Me.l_Project.TextAlign = System.Drawing.ContentAlignment.TopRight
        '
        'Btn_Project
        '
        Me.Btn_Project.Dock = System.Windows.Forms.DockStyle.Right
        Me.Btn_Project.Enabled = False
        Me.Btn_Project.FlatAppearance.BorderColor = System.Drawing.Color.RoyalBlue
        Me.Btn_Project.FlatAppearance.BorderSize = 0
        Me.Btn_Project.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Transparent
        Me.Btn_Project.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Transparent
        Me.Btn_Project.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.Btn_Project.Font = New System.Drawing.Font("Calibri", 12.0!)
        Me.Btn_Project.ForeColor = System.Drawing.Color.White
        Me.Btn_Project.Image = CType(resources.GetObject("Btn_Project.Image"), System.Drawing.Image)
        Me.Btn_Project.ImageAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.Btn_Project.Location = New System.Drawing.Point(687, 0)
        Me.Btn_Project.Name = "Btn_Project"
        Me.Btn_Project.Padding = New System.Windows.Forms.Padding(0, 0, 10, 0)
        Me.Btn_Project.Size = New System.Drawing.Size(53, 50)
        Me.Btn_Project.TabIndex = 5
        Me.Btn_Project.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.Btn_Project.UseVisualStyleBackColor = True
        '
        'btn_info
        '
        Me.btn_info.Dock = System.Windows.Forms.DockStyle.Right
        Me.btn_info.Enabled = False
        Me.btn_info.FlatAppearance.BorderColor = System.Drawing.Color.RoyalBlue
        Me.btn_info.FlatAppearance.BorderSize = 0
        Me.btn_info.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Transparent
        Me.btn_info.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Transparent
        Me.btn_info.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btn_info.Font = New System.Drawing.Font("Calibri", 12.0!)
        Me.btn_info.ForeColor = System.Drawing.Color.White
        Me.btn_info.Image = CType(resources.GetObject("btn_info.Image"), System.Drawing.Image)
        Me.btn_info.ImageAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.btn_info.Location = New System.Drawing.Point(740, 0)
        Me.btn_info.Name = "btn_info"
        Me.btn_info.Padding = New System.Windows.Forms.Padding(0, 0, 10, 0)
        Me.btn_info.Size = New System.Drawing.Size(60, 50)
        Me.btn_info.TabIndex = 6
        Me.btn_info.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btn_info.UseVisualStyleBackColor = True
        '
        'l_Title
        '
        Me.l_Title.AutoSize = True
        Me.l_Title.Font = New System.Drawing.Font("Calibri", 15.75!, System.Drawing.FontStyle.Bold)
        Me.l_Title.ForeColor = System.Drawing.Color.White
        Me.l_Title.Location = New System.Drawing.Point(12, 9)
        Me.l_Title.Name = "l_Title"
        Me.l_Title.Size = New System.Drawing.Size(301, 26)
        Me.l_Title.TabIndex = 3
        Me.l_Title.Text = "Tunnel Convergence Configurator"
        Me.l_Title.TextAlign = System.Drawing.ContentAlignment.TopRight
        '
        'P_Menu
        '
        Me.P_Menu.BackColor = System.Drawing.SystemColors.ControlDark
        Me.P_Menu.Controls.Add(Me.Btn_Export)
        Me.P_Menu.Controls.Add(Me.Btn_Calculations)
        Me.P_Menu.Controls.Add(Me.Btn_Points)
        Me.P_Menu.Controls.Add(Me.Btn_Exit)
        Me.P_Menu.Controls.Add(Me.Btn_Rings)
        Me.P_Menu.Controls.Add(Me.Btn_Tunnel)
        Me.P_Menu.Dock = System.Windows.Forms.DockStyle.Left
        Me.P_Menu.Location = New System.Drawing.Point(0, 50)
        Me.P_Menu.Name = "P_Menu"
        Me.P_Menu.Size = New System.Drawing.Size(200, 550)
        Me.P_Menu.TabIndex = 1
        '
        'Btn_Export
        '
        Me.Btn_Export.BackColor = System.Drawing.Color.Transparent
        Me.Btn_Export.Dock = System.Windows.Forms.DockStyle.Top
        Me.Btn_Export.Enabled = False
        Me.Btn_Export.FlatAppearance.BorderSize = 0
        Me.Btn_Export.FlatAppearance.MouseOverBackColor = System.Drawing.Color.DimGray
        Me.Btn_Export.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.Btn_Export.Font = New System.Drawing.Font("Calibri", 12.0!)
        Me.Btn_Export.ForeColor = System.Drawing.Color.White
        Me.Btn_Export.Image = Global.Tunnel_Convergence.My.Resources.Resources._function
        Me.Btn_Export.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.Btn_Export.Location = New System.Drawing.Point(0, 200)
        Me.Btn_Export.Name = "Btn_Export"
        Me.Btn_Export.Padding = New System.Windows.Forms.Padding(15, 0, 0, 0)
        Me.Btn_Export.Size = New System.Drawing.Size(200, 50)
        Me.Btn_Export.TabIndex = 10
        Me.Btn_Export.Text = "   Virtual Sensors"
        Me.Btn_Export.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.Btn_Export.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText
        Me.Btn_Export.UseVisualStyleBackColor = False
        '
        'Btn_Calculations
        '
        Me.Btn_Calculations.BackColor = System.Drawing.Color.Transparent
        Me.Btn_Calculations.Dock = System.Windows.Forms.DockStyle.Top
        Me.Btn_Calculations.Enabled = False
        Me.Btn_Calculations.FlatAppearance.BorderSize = 0
        Me.Btn_Calculations.FlatAppearance.MouseOverBackColor = System.Drawing.Color.DimGray
        Me.Btn_Calculations.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.Btn_Calculations.Font = New System.Drawing.Font("Calibri", 12.0!)
        Me.Btn_Calculations.ForeColor = System.Drawing.Color.White
        Me.Btn_Calculations.Image = Global.Tunnel_Convergence.My.Resources.Resources.CircleCalc2
        Me.Btn_Calculations.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.Btn_Calculations.Location = New System.Drawing.Point(0, 150)
        Me.Btn_Calculations.Name = "Btn_Calculations"
        Me.Btn_Calculations.Padding = New System.Windows.Forms.Padding(15, 0, 0, 0)
        Me.Btn_Calculations.Size = New System.Drawing.Size(200, 50)
        Me.Btn_Calculations.TabIndex = 9
        Me.Btn_Calculations.Text = "   Calculations"
        Me.Btn_Calculations.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.Btn_Calculations.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText
        Me.Btn_Calculations.UseVisualStyleBackColor = False
        '
        'Btn_Points
        '
        Me.Btn_Points.BackColor = System.Drawing.Color.Transparent
        Me.Btn_Points.Dock = System.Windows.Forms.DockStyle.Top
        Me.Btn_Points.Enabled = False
        Me.Btn_Points.FlatAppearance.BorderSize = 0
        Me.Btn_Points.FlatAppearance.MouseOverBackColor = System.Drawing.Color.DimGray
        Me.Btn_Points.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.Btn_Points.Font = New System.Drawing.Font("Calibri", 12.0!)
        Me.Btn_Points.ForeColor = System.Drawing.Color.White
        Me.Btn_Points.Image = Global.Tunnel_Convergence.My.Resources.Resources.ringPoints
        Me.Btn_Points.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.Btn_Points.Location = New System.Drawing.Point(0, 100)
        Me.Btn_Points.Name = "Btn_Points"
        Me.Btn_Points.Padding = New System.Windows.Forms.Padding(15, 0, 0, 0)
        Me.Btn_Points.Size = New System.Drawing.Size(200, 50)
        Me.Btn_Points.TabIndex = 8
        Me.Btn_Points.Text = "   Points"
        Me.Btn_Points.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.Btn_Points.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText
        Me.Btn_Points.UseVisualStyleBackColor = False
        '
        'Btn_Exit
        '
        Me.Btn_Exit.BackColor = System.Drawing.Color.Black
        Me.Btn_Exit.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.Btn_Exit.FlatAppearance.BorderSize = 0
        Me.Btn_Exit.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.Btn_Exit.Font = New System.Drawing.Font("Calibri", 12.0!)
        Me.Btn_Exit.ForeColor = System.Drawing.Color.White
        Me.Btn_Exit.Image = Global.Tunnel_Convergence.My.Resources.Resources._Exit
        Me.Btn_Exit.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.Btn_Exit.Location = New System.Drawing.Point(0, 500)
        Me.Btn_Exit.Name = "Btn_Exit"
        Me.Btn_Exit.Padding = New System.Windows.Forms.Padding(15, 0, 0, 0)
        Me.Btn_Exit.Size = New System.Drawing.Size(200, 50)
        Me.Btn_Exit.TabIndex = 0
        Me.Btn_Exit.Text = "   Exit"
        Me.Btn_Exit.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText
        Me.Btn_Exit.UseVisualStyleBackColor = False
        '
        'Btn_Rings
        '
        Me.Btn_Rings.BackColor = System.Drawing.Color.Transparent
        Me.Btn_Rings.Dock = System.Windows.Forms.DockStyle.Top
        Me.Btn_Rings.Enabled = False
        Me.Btn_Rings.FlatAppearance.BorderSize = 0
        Me.Btn_Rings.FlatAppearance.MouseOverBackColor = System.Drawing.Color.DimGray
        Me.Btn_Rings.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.Btn_Rings.Font = New System.Drawing.Font("Calibri", 12.0!)
        Me.Btn_Rings.ForeColor = System.Drawing.Color.White
        Me.Btn_Rings.Image = Global.Tunnel_Convergence.My.Resources.Resources.TunnelRing
        Me.Btn_Rings.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.Btn_Rings.Location = New System.Drawing.Point(0, 50)
        Me.Btn_Rings.Name = "Btn_Rings"
        Me.Btn_Rings.Padding = New System.Windows.Forms.Padding(15, 0, 0, 0)
        Me.Btn_Rings.Size = New System.Drawing.Size(200, 50)
        Me.Btn_Rings.TabIndex = 11
        Me.Btn_Rings.Text = "   Rings"
        Me.Btn_Rings.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.Btn_Rings.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText
        Me.Btn_Rings.UseVisualStyleBackColor = False
        '
        'Btn_Tunnel
        '
        Me.Btn_Tunnel.BackColor = System.Drawing.Color.Transparent
        Me.Btn_Tunnel.Dock = System.Windows.Forms.DockStyle.Top
        Me.Btn_Tunnel.Enabled = False
        Me.Btn_Tunnel.FlatAppearance.BorderSize = 0
        Me.Btn_Tunnel.FlatAppearance.MouseOverBackColor = System.Drawing.Color.DimGray
        Me.Btn_Tunnel.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.Btn_Tunnel.Font = New System.Drawing.Font("Calibri", 12.0!)
        Me.Btn_Tunnel.ForeColor = System.Drawing.Color.White
        Me.Btn_Tunnel.Image = Global.Tunnel_Convergence.My.Resources.Resources.Rings
        Me.Btn_Tunnel.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.Btn_Tunnel.Location = New System.Drawing.Point(0, 0)
        Me.Btn_Tunnel.Name = "Btn_Tunnel"
        Me.Btn_Tunnel.Padding = New System.Windows.Forms.Padding(15, 0, 0, 0)
        Me.Btn_Tunnel.Size = New System.Drawing.Size(200, 50)
        Me.Btn_Tunnel.TabIndex = 7
        Me.Btn_Tunnel.Text = "   Tunnels"
        Me.Btn_Tunnel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.Btn_Tunnel.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText
        Me.Btn_Tunnel.UseVisualStyleBackColor = False
        '
        'P_Main
        '
        Me.P_Main.Location = New System.Drawing.Point(200, 527)
        Me.P_Main.Name = "P_Main"
        Me.P_Main.Size = New System.Drawing.Size(600, 73)
        Me.P_Main.TabIndex = 2
        '
        'p_Overlay
        '
        Me.p_Overlay.Location = New System.Drawing.Point(206, 56)
        Me.p_Overlay.Name = "p_Overlay"
        Me.p_Overlay.Size = New System.Drawing.Size(18, 16)
        Me.p_Overlay.TabIndex = 13
        '
        'l_Build
        '
        Me.l_Build.AutoSize = True
        Me.l_Build.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.l_Build.Font = New System.Drawing.Font("Calibri", 21.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.l_Build.Location = New System.Drawing.Point(239, 131)
        Me.l_Build.Name = "l_Build"
        Me.l_Build.RightToLeft = System.Windows.Forms.RightToLeft.Yes
        Me.l_Build.Size = New System.Drawing.Size(75, 36)
        Me.l_Build.TabIndex = 13
        Me.l_Build.Text = "Build"
        '
        'l_appname
        '
        Me.l_appname.AutoSize = True
        Me.l_appname.Font = New System.Drawing.Font("Calibri", 21.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.l_appname.Location = New System.Drawing.Point(239, 78)
        Me.l_appname.Name = "l_appname"
        Me.l_appname.Size = New System.Drawing.Size(148, 36)
        Me.l_appname.TabIndex = 12
        Me.l_appname.Text = "Application"
        '
        'PictureBox1
        '
        Me.PictureBox1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.PictureBox1.Image = Global.Tunnel_Convergence.My.Resources.Resources.Tunnel_Reporter
        Me.PictureBox1.Location = New System.Drawing.Point(200, 50)
        Me.PictureBox1.Name = "PictureBox1"
        Me.PictureBox1.Size = New System.Drawing.Size(600, 550)
        Me.PictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.CenterImage
        Me.PictureBox1.TabIndex = 3
        Me.PictureBox1.TabStop = False
        '
        'Fm_main
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(800, 600)
        Me.Controls.Add(Me.p_Overlay)
        Me.Controls.Add(Me.P_Main)
        Me.Controls.Add(Me.l_Build)
        Me.Controls.Add(Me.l_appname)
        Me.Controls.Add(Me.PictureBox1)
        Me.Controls.Add(Me.P_Menu)
        Me.Controls.Add(Me.P_Title)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "Fm_main"
        Me.Text = "Form1"
        Me.P_Title.ResumeLayout(False)
        Me.P_Title.PerformLayout()
        Me.P_Menu.ResumeLayout(False)
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents P_Title As Panel
    Friend WithEvents l_Title As Label
    Friend WithEvents P_Menu As Panel
    Friend WithEvents Btn_Exit As Button
    Friend WithEvents Btn_Points As Button
    Friend WithEvents Btn_Tunnel As Button
    Friend WithEvents Btn_Export As Button
    Friend WithEvents Btn_Calculations As Button
    Public WithEvents Btn_Project As Button
    Friend WithEvents btn_info As Button
    Friend WithEvents P_Main As Panel
    Friend WithEvents l_Project As Label
    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents l_Build As Label
    Friend WithEvents l_appname As Label
    Friend WithEvents p_Overlay As Panel
    Friend WithEvents Btn_Rings As Button
End Class
