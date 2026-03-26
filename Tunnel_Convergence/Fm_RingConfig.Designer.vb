<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Fm_RingConfig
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
        Me.Cbx_Tunnel = New System.Windows.Forms.ComboBox()
        Me.Lbx_CH = New System.Windows.Forms.ListBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Cbx_NumberOfPoints = New System.Windows.Forms.ComboBox()
        Me.Label11 = New System.Windows.Forms.Label()
        Me.PictureBox1 = New System.Windows.Forms.PictureBox()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'Cbx_Tunnel
        '
        Me.Cbx_Tunnel.FormattingEnabled = True
        Me.Cbx_Tunnel.Location = New System.Drawing.Point(392, 265)
        Me.Cbx_Tunnel.Name = "Cbx_Tunnel"
        Me.Cbx_Tunnel.Size = New System.Drawing.Size(190, 27)
        Me.Cbx_Tunnel.TabIndex = 42
        '
        'Lbx_CH
        '
        Me.Lbx_CH.FormattingEnabled = True
        Me.Lbx_CH.ItemHeight = 19
        Me.Lbx_CH.Location = New System.Drawing.Point(392, 313)
        Me.Lbx_CH.Name = "Lbx_CH"
        Me.Lbx_CH.Size = New System.Drawing.Size(190, 194)
        Me.Lbx_CH.TabIndex = 41
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(392, 140)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(81, 19)
        Me.Label1.TabIndex = 40
        Me.Label1.Text = "Ring Group"
        '
        'Cbx_NumberOfPoints
        '
        Me.Cbx_NumberOfPoints.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.Cbx_NumberOfPoints.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.Cbx_NumberOfPoints.FormattingEnabled = True
        Me.Cbx_NumberOfPoints.Items.AddRange(New Object() {"3", "4", "5", "6", "7", "8"})
        Me.Cbx_NumberOfPoints.Location = New System.Drawing.Point(392, 162)
        Me.Cbx_NumberOfPoints.Name = "Cbx_NumberOfPoints"
        Me.Cbx_NumberOfPoints.Size = New System.Drawing.Size(121, 27)
        Me.Cbx_NumberOfPoints.TabIndex = 39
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
        'PictureBox1
        '
        Me.PictureBox1.BackColor = System.Drawing.SystemColors.Control
        Me.PictureBox1.Image = Global.Tunnel_Convergence.My.Resources.Resources.Tunnel_Convergence_5
        Me.PictureBox1.Location = New System.Drawing.Point(19, 140)
        Me.PictureBox1.Name = "PictureBox1"
        Me.PictureBox1.Size = New System.Drawing.Size(137, 131)
        Me.PictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.PictureBox1.TabIndex = 38
        Me.PictureBox1.TabStop = False
        '
        'Fm_RingConfig
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 19.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(600, 550)
        Me.Controls.Add(Me.Cbx_Tunnel)
        Me.Controls.Add(Me.Lbx_CH)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.Cbx_NumberOfPoints)
        Me.Controls.Add(Me.PictureBox1)
        Me.Controls.Add(Me.Label11)
        Me.Font = New System.Drawing.Font("Calibri", 12.0!)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Margin = New System.Windows.Forms.Padding(4)
        Me.Name = "Fm_RingConfig"
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents Cbx_Tunnel As ComboBox
    Friend WithEvents Lbx_CH As ListBox
    Friend WithEvents Label1 As Label
    Friend WithEvents Cbx_NumberOfPoints As ComboBox
    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents Label11 As Label
End Class
