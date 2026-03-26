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
        Me.P_Title = New System.Windows.Forms.Panel()
        Me.l_Title = New System.Windows.Forms.Label()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.Btn_Export = New System.Windows.Forms.Button()
        Me.Btn_Vectors = New System.Windows.Forms.Button()
        Me.Btn_Points = New System.Windows.Forms.Button()
        Me.Btn_AddTunnel = New System.Windows.Forms.Button()
        Me.Btn_Exit = New System.Windows.Forms.Button()
        Me.P_Main = New System.Windows.Forms.Panel()
        Me.P_Title.SuspendLayout()
        Me.Panel1.SuspendLayout()
        Me.SuspendLayout()
        '
        'P_Title
        '
        Me.P_Title.BackColor = System.Drawing.Color.Coral
        Me.P_Title.Controls.Add(Me.l_Title)
        Me.P_Title.Dock = System.Windows.Forms.DockStyle.Top
        Me.P_Title.Location = New System.Drawing.Point(0, 0)
        Me.P_Title.Name = "P_Title"
        Me.P_Title.Size = New System.Drawing.Size(800, 50)
        Me.P_Title.TabIndex = 0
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
        'Panel1
        '
        Me.Panel1.BackColor = System.Drawing.SystemColors.ControlDark
        Me.Panel1.Controls.Add(Me.Btn_Export)
        Me.Panel1.Controls.Add(Me.Btn_Vectors)
        Me.Panel1.Controls.Add(Me.Btn_Points)
        Me.Panel1.Controls.Add(Me.Btn_AddTunnel)
        Me.Panel1.Controls.Add(Me.Btn_Exit)
        Me.Panel1.Dock = System.Windows.Forms.DockStyle.Left
        Me.Panel1.Location = New System.Drawing.Point(0, 50)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(200, 550)
        Me.Panel1.TabIndex = 1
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
        Me.Btn_Export.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.Btn_Export.Location = New System.Drawing.Point(0, 150)
        Me.Btn_Export.Name = "Btn_Export"
        Me.Btn_Export.Padding = New System.Windows.Forms.Padding(15, 0, 0, 0)
        Me.Btn_Export.Size = New System.Drawing.Size(200, 50)
        Me.Btn_Export.TabIndex = 10
        Me.Btn_Export.Text = "   Export to GeoMoS"
        Me.Btn_Export.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.Btn_Export.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText
        Me.Btn_Export.UseVisualStyleBackColor = False
        '
        'Btn_Vectors
        '
        Me.Btn_Vectors.BackColor = System.Drawing.Color.Transparent
        Me.Btn_Vectors.Dock = System.Windows.Forms.DockStyle.Top
        Me.Btn_Vectors.Enabled = False
        Me.Btn_Vectors.FlatAppearance.BorderSize = 0
        Me.Btn_Vectors.FlatAppearance.MouseOverBackColor = System.Drawing.Color.DimGray
        Me.Btn_Vectors.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.Btn_Vectors.Font = New System.Drawing.Font("Calibri", 12.0!)
        Me.Btn_Vectors.ForeColor = System.Drawing.Color.White
        Me.Btn_Vectors.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.Btn_Vectors.Location = New System.Drawing.Point(0, 100)
        Me.Btn_Vectors.Name = "Btn_Vectors"
        Me.Btn_Vectors.Padding = New System.Windows.Forms.Padding(15, 0, 0, 0)
        Me.Btn_Vectors.Size = New System.Drawing.Size(200, 50)
        Me.Btn_Vectors.TabIndex = 9
        Me.Btn_Vectors.Text = "   Vectors"
        Me.Btn_Vectors.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.Btn_Vectors.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText
        Me.Btn_Vectors.UseVisualStyleBackColor = False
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
        Me.Btn_Points.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.Btn_Points.Location = New System.Drawing.Point(0, 50)
        Me.Btn_Points.Name = "Btn_Points"
        Me.Btn_Points.Padding = New System.Windows.Forms.Padding(15, 0, 0, 0)
        Me.Btn_Points.Size = New System.Drawing.Size(200, 50)
        Me.Btn_Points.TabIndex = 8
        Me.Btn_Points.Text = "   Assign points"
        Me.Btn_Points.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.Btn_Points.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText
        Me.Btn_Points.UseVisualStyleBackColor = False
        '
        'Btn_AddTunnel
        '
        Me.Btn_AddTunnel.BackColor = System.Drawing.Color.Transparent
        Me.Btn_AddTunnel.Dock = System.Windows.Forms.DockStyle.Top
        Me.Btn_AddTunnel.Enabled = False
        Me.Btn_AddTunnel.FlatAppearance.BorderSize = 0
        Me.Btn_AddTunnel.FlatAppearance.MouseOverBackColor = System.Drawing.Color.DimGray
        Me.Btn_AddTunnel.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.Btn_AddTunnel.Font = New System.Drawing.Font("Calibri", 12.0!)
        Me.Btn_AddTunnel.ForeColor = System.Drawing.Color.White
        Me.Btn_AddTunnel.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.Btn_AddTunnel.Location = New System.Drawing.Point(0, 0)
        Me.Btn_AddTunnel.Name = "Btn_AddTunnel"
        Me.Btn_AddTunnel.Padding = New System.Windows.Forms.Padding(15, 0, 0, 0)
        Me.Btn_AddTunnel.Size = New System.Drawing.Size(200, 50)
        Me.Btn_AddTunnel.TabIndex = 7
        Me.Btn_AddTunnel.Text = "   Setup Tunnel / Ring"
        Me.Btn_AddTunnel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.Btn_AddTunnel.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText
        Me.Btn_AddTunnel.UseVisualStyleBackColor = False
        '
        'Btn_Exit
        '
        Me.Btn_Exit.BackColor = System.Drawing.Color.Black
        Me.Btn_Exit.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.Btn_Exit.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.Btn_Exit.Font = New System.Drawing.Font("Calibri", 12.0!)
        Me.Btn_Exit.ForeColor = System.Drawing.Color.White
        Me.Btn_Exit.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.Btn_Exit.Location = New System.Drawing.Point(0, 500)
        Me.Btn_Exit.Name = "Btn_Exit"
        Me.Btn_Exit.Padding = New System.Windows.Forms.Padding(15, 0, 0, 0)
        Me.Btn_Exit.Size = New System.Drawing.Size(200, 50)
        Me.Btn_Exit.TabIndex = 0
        Me.Btn_Exit.Text = "Exit"
        Me.Btn_Exit.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText
        Me.Btn_Exit.UseVisualStyleBackColor = False
        '
        'P_Main
        '
        Me.P_Main.Location = New System.Drawing.Point(413, 255)
        Me.P_Main.Name = "P_Main"
        Me.P_Main.Size = New System.Drawing.Size(200, 100)
        Me.P_Main.TabIndex = 0
        '
        'Fm_main
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(800, 600)
        Me.Controls.Add(Me.P_Main)
        Me.Controls.Add(Me.Panel1)
        Me.Controls.Add(Me.P_Title)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Name = "Fm_main"
        Me.Text = "Form1"
        Me.P_Title.ResumeLayout(False)
        Me.P_Title.PerformLayout()
        Me.Panel1.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents P_Title As Panel
    Friend WithEvents l_Title As Label
    Friend WithEvents Panel1 As Panel
    Friend WithEvents Btn_Exit As Button
    Friend WithEvents P_Main As Panel
    Friend WithEvents Btn_Points As Button
    Friend WithEvents Btn_AddTunnel As Button
    Friend WithEvents Btn_Export As Button
    Friend WithEvents Btn_Vectors As Button
End Class
