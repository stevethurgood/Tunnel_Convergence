Imports System.Data.SqlClient
Imports System.IO
Imports System.Net
Imports System.Runtime.Remoting.Messaging
Imports System.Text.RegularExpressions
Imports System.Windows
Imports System.Windows.Forms.VisualStyles.VisualStyleElement

Public Class Fm_GeoMoS_Connection

    Public Const dbUser = "geomos_admin2"
    Public Const dbPassword = "geomos_admin_2006"
    Public GeoMos_Projects As New List(Of String)

    Public Config As TunnelConvergence_Settings = Fm_main.Config
    Public Project As ProjectData = Fm_main.Project
    Public Property SQLquery As String
    Public Property MBresult As MsgBoxResult
    Public Property SQL_Conn As String
    Public Property dsTunnel As DataSet ' = Fm_main.dsRailway
    Public Property a As StreamWriter
    Dim InitialTime As Boolean = True


    Private Sub fm_GeoMoS_Connection_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Try
            Project = Fm_main.Config.Projects(Fm_main.Config.ActiveProject)
            update_ProjectsCBX()
        Catch ex As Exception
            Config.Projects = New Dictionary(Of String, ProjectData)
            Config.ActiveProject = Nothing
            cbx_Projects.Visible = False
            l_GeoMoS.Visible = False

            If Fm_main.l_Project.Text = "" Then MessageBox.Show("Please setup a new project", "Add a project", MessageBoxButtons.OK, MessageBoxIcon.Information)
            tb_Project.Enabled = True
            tb_Project.Focus()
        End Try

        'Select Case True
        '    Case Config.Projects Is Nothing, Config.Projects.Count = 0
        '        Config.Projects = New Dictionary(Of String, ProjectData)
        '        Config.ActiveProject = Nothing
        '        cbx_Projects.Visible = False
        '        l_GeoMoS.Visible = False

        '        If Fm_main.l_Project.Text = "" Then MessageBox.Show("Please setup a new project", "Add a project", MessageBoxButtons.OK, MessageBoxIcon.Information)
        '        tb_Project.Enabled = True
        '        tb_Project.Focus()


        '    Case Config.Projects.Count > 0
        '        update_ProjectsCBX()
        'End Select
    End Sub

    Sub Change_GeoMoS(ByVal GeoMoS_ID As Int16)
        '        If SNASI Is Nothing Then Exit Sub
        '        Try

        '            Dim GeoMoS As GeoMoS_Server = SNASI.GeoMoS_Server(GeoMoS_ID - 1)

        '            If GeoMoS.HostName = "127.0.0.1" Then GeoMoS.HostName = "(local)"

        '            Dim SQL_Conn As String = GeoMoS.SQL_Admin

        '            If GeoMoS.HostName = "(local)" Then
        '                rb_local.Checked = True
        '            ElseIf Not GeoMoS.HostName = String.Empty Then
        '                rb_Remote.Checked = True
        '                If Not GeoMoS.HostName = String.Empty Then
        '                    tb_IP.Text = GeoMoS.HostName
        '                    If Not SNASI_Project = String.Empty Then cbx_GeoMoS_Projects.Text = SNASI_Project
        '                End If
        '            End If
        '            If Not cbx_GeoMoS_Projects.Items.Contains(GeoMoS.ProjectName) Then cbx_GeoMoS_Projects.Items.Add(GeoMoS.ProjectName)
        '            cbx_GeoMoS_Projects.SelectedItem = GeoMoS.ProjectName

        '        Catch ex As Exception

        '        End Try
    End Sub

    Private Sub cbx_Projects_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cbx_Projects.SelectedIndexChanged
        If Config.Projects.Count > 0 Then
            btn_Add.Visible = True
            btn_Remove.Visible = True
            btn_Edit.Visible = True
            Fm_main.l_Project.Text = Config.ActiveProject

            If Not String.IsNullOrWhiteSpace(Config.ActiveProject) _
               AndAlso Config.Projects.ContainsKey(Config.ActiveProject) _
               AndAlso Not String.IsNullOrWhiteSpace(Config.Projects(Config.ActiveProject).GeoMoS_Project) Then

                Config.Projects(Config.ActiveProject).LoadPrisms()

            End If


        End If
    End Sub

    Private Sub btn_Save_click(sender As Object, e As EventArgs) Handles btn_Save.Click
        btn_Save.Enabled = False
        Config.ActiveProject = tb_Project.Text

        If Config.Projects.ContainsKey(Config.ActiveProject) Then
            Config.UpdateProject(Config.ActiveProject, cbx_GeoMoS_Projects.SelectedItem, tb_IP.Text)
        Else
            Config.AddProject(Config.ActiveProject, "", "")
        End If

        'cbx_Projects.DataSource = Nothing
        'cbx_Projects.DataSource = New BindingSource(Config.Projects, Nothing)
        'cbx_Projects.DisplayMember = "Key" ' What the user sees
        'cbx_Projects.ValueMember = "Value"

        If cbx_GeoMoS_Projects.Items.Count > 0 AndAlso Not String.IsNullOrWhiteSpace(Config.Projects(Config.ActiveProject).GeoMoS_Project) Then
            'cbx_GeoMoS_Projects.SelectedIndex = cbx_Projects.Items.Count - 1
            cbx_GeoMoS_Projects.SelectedItem = Project.GeoMoS_Project
        End If

        tb_Project.Enabled = False
        Refresh()

        gb_connection.Enabled = True
        l_GeoMoS.Enabled = True
        rb_local.Checked = True

        If Not cbx_Projects.Visible Then btn_Edit.Enabled = False
        Refresh()

    End Sub
    Private Sub cbx_GeoMoSProjects_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cbx_GeoMoS_Projects.SelectedIndexChanged

        If cbx_GeoMoS_Projects.ValueMember = "" Then Exit Sub
        Try
            btn_Accept.Enabled = Not (cbx_GeoMoS_Projects.SelectedValue = Config.Projects(Config.ActiveProject).GeoMoS_Project)
        Catch ex As Exception
            btn_Accept.Enabled = True
        End Try
    End Sub

    Private Sub btn_Test_Click(sender As Object, e As EventArgs) Handles btn_Test.Click
        If btn_Test.Text = "OK" Then Exit Sub
        Dim sqlVersion As New SqlServerVersion("Data Source=" & tb_IP.Text & ";Initial Catalog=GeoMoS Projects;User=geomos_reader;Password=#GMSnThWy2018!;Connection Timeout=10;")

        Try
            If Regex.Match(sqlVersion.VersionName, "^SQL Server (?:200[5-9]|201[0-5])$").Success Then
                MessageBox.Show("Database version: " & sqlVersion.VersionName & vbCrLf & vbCrLf & "Update to Server 2016 or newer" & vbCrLf & vbCrLf & "Database not compatible", "Warning incompatible database found", MessageBoxButtons.OK, MessageBoxIcon.Error)
                btn_Accept.Enabled = False

            Else
                Try
                    Call GeoMoS_List_db(tb_IP.Text)
                    If cbx_GeoMoS_Projects.Items.Count > 0 Then cbx_GeoMoS_Projects.Focus()
                Catch ex2 As Exception
                    MsgBox("No Connection, check parameters", vbExclamation, "Connection test failed")
                    Return
                End Try
            End If
        Catch ex1 As Exception

        End Try
        btn_Test.Image = My.Resources.ConnectionColour
        btn_Test.Text = "OK"

    End Sub

    Private Sub tb_IP_TextChanged(sender As Object, e As EventArgs) Handles tb_IP.TextChanged
        btn_Test.Enabled = (IsValidIPAddress(tb_IP.Text) And tb_IP.Enabled = True)
    End Sub
    Public Function IsValidIPAddress(ByVal strIPAddress As String) As Boolean
        'Return System.Net.IPAddress.TryParse(strIPAddress, Nothing)
        Dim ip As IPAddress = Nothing

        ' Check if the IP address is valid
        If IPAddress.TryParse(strIPAddress, ip) Then
            ' Exclude 0.0.0.0
            If ip.ToString() = "0.0.0.0" Then
                Return False
            End If
            Return True
        End If

        Return False
    End Function
    Sub update_ProjectsCBX()
        cbx_Projects.DataSource = New BindingSource(Config.Projects, Nothing)
        cbx_Projects.DisplayMember = "Key" ' What the user sees
        cbx_Projects.ValueMember = "Value"
    End Sub
    Private Sub btn_Accept_Click(sender As Object, e As EventArgs) Handles btn_Accept.Click

        Dim IP As String
        If rb_local.Checked And (tb_IP.Text = "") Then
            IP = "127.0.0.1"
            tb_IP.Text = IP
        Else
            IP = tb_IP.Text
        End If

        Dim GMMproj As String
        If cbx_GeoMoS_Projects.SelectedItem = Nothing Then
            GMMproj = cbx_GeoMoS_Projects.Text
        Else
            GMMproj = cbx_GeoMoS_Projects.SelectedItem
        End If

        If Config.Projects.ContainsKey(Config.ActiveProject) Then
            Config.UpdateProject(Config.ActiveProject, GMMproj, IP)
        Else
            Config.AddProject(Config.ActiveProject, "", "")
        End If
        update_ProjectsCBX()

        SQLquery = "ALTER DATABASE CURRENT" & vbCrLf _
                 & "Set COMPATIBILITY_LEVEL = 150;"
        SQLsend(Project.Connection, SQLquery)

        cbx_Projects.Visible = True
        gb_connection.Enabled = False

        If cbx_Projects.Visible And btn_Add.Enabled And btn_Remove.Enabled Then
            For Each btn As Windows.Forms.Button In Fm_main.P_Title.Controls.OfType(Of Windows.Forms.Button)()
                btn.Enabled = True
            Next

            ' Set button property
            Fm_main.Btn_Tunnel.Enabled = True
        End If
        Fm_main.Config = Config

        If btn_Edit.Tag = "Cancel" Then
            btn_Edit.Image = My.Resources.edit_text
            btn_Edit.Tag = "Edit"
        End If

        p_ProjectInfo.Visible = True
        Try
            cbx_Projects_SelectedIndexChanged(sender, e)
        Catch ex As Exception
            Stop
        End Try
        If cbx_GeoMoS_Projects.Items.Count > 0 Then Fm_main.Btn_AddTunnel_Click(sender, e)
        Checknames()
    End Sub
    Public Function Checknames() As Boolean




        Dim SQLquery As String = "Declare @Results TABLE (
    ID INT,
    OldName NVARCHAR(64),
    NewName NVARCHAR(64),
    Result NVARCHAR(100)
);
-- 1. UPDATE
WITH Cleaned AS (
    SELECT 
        p.ID,
        p.Name,
        CleanedName = REPLACE(
                           TRANSLATE(p.Name, '+-*/%=<>', '        '),
                           ' ',
                           ''
                       )
    FROM Points p
    WHERE PATINDEX('%[-+*/%=<>]%', p.Name) > 0
),
Checks AS (
    SELECT 
        c.*,
        ExistsAlready = CASE 
            WHEN EXISTS (
                SELECT 1 
                FROM Points p2
                WHERE p2.Name = c.CleanedName
                  AND p2.Name <> c.Name
            ) THEN 1 ELSE 0 END,
        DuplicateInBatch = CASE 
            WHEN COUNT(*) OVER (PARTITION BY c.CleanedName) > 1 
            THEN 1 ELSE 0 END
    FROM Cleaned c
)
UPDATE p
SET Name = c.CleanedName
OUTPUT 
    inserted.ID,
    deleted.Name,
    inserted.Name,
    'UPDATED'
INTO @Results
FROM Points p
INNER JOIN Checks c ON p.ID = c.ID
WHERE c.ExistsAlready = 0
  AND c.DuplicateInBatch = 0;


-- 2. FAILED rows (repeat CTE)
WITH Cleaned AS (
    SELECT 
        p.ID,
        p.Name,
        CleanedName = REPLACE(
                           TRANSLATE(p.Name, '+-*/%=<>', '        '),
                           ' ',
                           ''
                       )
    FROM Points p
    WHERE PATINDEX('%[-+*/%=<>]%', p.Name) > 0
),
Checks AS (
    SELECT 
        c.*,
        ExistsAlready = CASE 
            WHEN EXISTS (
                SELECT 1 
                FROM Points p2
                WHERE p2.Name = c.CleanedName
                  AND p2.Name <> c.Name
            ) THEN 1 ELSE 0 END,
        DuplicateInBatch = CASE 
            WHEN COUNT(*) OVER (PARTITION BY c.CleanedName) > 1 
            THEN 1 ELSE 0 END
    FROM Cleaned c
)
INSERT INTO @Results (ID, OldName, NewName, Result)
SELECT 
    c.ID,
    c.Name,
    c.CleanedName,
    'FAILED: ' +
    CONCAT(
        CASE WHEN c.ExistsAlready = 1 THEN 'Name exists; ' ELSE '' END,
        CASE WHEN c.DuplicateInBatch = 1 THEN 'Duplicate in batch; ' ELSE '' END
    )
FROM Checks c
WHERE c.ExistsAlready = 1
   OR c.DuplicateInBatch = 1;


-- 3. Final output
SELECT * FROM @Results;
"
        Dim dsTemp As New DataSet
        SQLSelectRows(dsTemp, "BadNames", Project.Connection, SQLquery)
        Dim dt As DataTable = dsTemp.Tables("BadNames")
        If dt.Rows.Count > 0 Then
            Dim report As String = "The following points have invalid characters in their names and could not be automatically renamed:" & vbCrLf & vbCrLf
            For Each row As DataRow In dt.Rows
                report &= $"{row("OldName")}  >>   {row("NewName")}, Status: {row("Result")}" & vbCrLf
            Next
            MessageBox.Show(report, "Points with Invalid Characters", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End If

        Return dt.AsEnumerable().All(Function(r) r.Field(Of String)("Result") = "UPDATED")

    End Function

    'Private Sub rb_CheckedChanged(sender As Object, e As EventArgs) Handles rb_local.CheckedChanged, rb_Remote.CheckedChanged
    '    'If gb_connection.Enabled = False Then Exit Sub

    '    If dsTunnel.Tables.Contains("GeoMoS_Projects") Then dsTunnel.Tables.Remove("GeoMoS_Projects")
    '    If rb_local.Checked = True Then
    '        tb_IP.Enabled = False
    '        tb_IP.Text = "(local)"
    '        l_IP.Enabled = False
    '        btn_Test_Click(sender, e)
    '    Else
    '        tb_IP.Enabled = True
    '        tb_IP.Clear()
    '        cbx_GeoMoS_Projects.Enabled = False
    '        cbx_GeoMoS_Projects.SelectedIndex = -1
    '        tb_IP.Enabled = True
    '        l_IP.Enabled = True
    '        tb_IP.Focus()
    '    End If
    'End Sub
    Private Sub rb_local_CheckedChanged(sender As Object, e As EventArgs) Handles rb_local.CheckedChanged
        If gb_connection.Enabled = False Then Exit Sub

        If rb_local.Checked = True Then
            tb_IP.Enabled = False
            tb_IP.Text = "(local)"
            l_IP.Enabled = False
            btn_Test_Click(sender, e)
        End If

    End Sub
    Private Sub rb_Remote_CheckedChanged(sender As Object, e As EventArgs) Handles rb_Remote.CheckedChanged
        If gb_connection.Enabled = False Then Exit Sub

        If rb_Remote.Checked = True Then
            tb_IP.Enabled = True
            tb_IP.Clear()

            cbx_GeoMoS_Projects.DataSource = Nothing
            tb_IP.Enabled = True
            l_IP.Enabled = True
            tb_IP.Focus()
            btn_Test.Text = "   Test"
        End If
    End Sub

    Sub GeoMoS_List_db(ByVal DataSource As String)
        Me.Cursor = System.Windows.Forms.Cursors.WaitCursor
        'If dsTunnel.Tables.Contains("GeoMoS_Projects") Then dsTunnel.Tables.Remove("GeoMoS_Projects")
        SQLquery = "DECLARE @DatabaseName NVARCHAR(256), " & vbCrLf _
                 & "        @SQL NVARCHAR(MAX),  " & vbCrLf _
                 & "        @CombinedSQL NVARCHAR(MAX); " & vbCrLf _
                 & " " & vbCrLf _
                 & "-- Initialize the combined SQL variable " & vbCrLf _
                 & "SET @CombinedSQL = ''; " & vbCrLf _
                 & " " & vbCrLf _
                 & "-- Declare And open the cursor to fetch database names " & vbCrLf _
                 & "DECLARE cursor_results CURSOR FOR " & vbCrLf _
                 & "  SELECT [Name] " & vbCrLf _
                 & "  FROM [GeoMoS Projects].[dbo].[Projects]; " & vbCrLf _
                 & " " & vbCrLf _
                 & "OPEN cursor_results; " & vbCrLf _
                 & " " & vbCrLf _
                 & "-- Fetch the first database name " & vbCrLf _
                 & "FETCH NEXT FROM cursor_results INTO @DatabaseName; " & vbCrLf _
                 & " " & vbCrLf _
                 & "-- Loop through the database names " & vbCrLf _
                 & "WHILE @@FETCH_STATUS = 0 " & vbCrLf _
                 & "BEGIN  " & vbCrLf _
                 & "    -- Construct the SQL for the current database with a HAVING clause to filter counts > 0 " & vbCrLf _
                 & "    SET @SQL = N'SELECT ''' + @DatabaseName + ''' AS [GeoMoS_Project] " & vbCrLf _
                 & "                 FROM [' + @DatabaseName + '].[dbo].[Points] " & vbCrLf _
                 & "                 HAVING COUNT([ID]) > 0'; " & vbCrLf _
                 & " " & vbCrLf _
                 & "    -- Append the SQL to the combined SQL variable " & vbCrLf _
                 & "    IF @CombinedSQL = '' " & vbCrLf _
                 & "        SET @CombinedSQL = @SQL; " & vbCrLf _
                 & "    ELSE " & vbCrLf _
                 & "        SET @CombinedSQL = @CombinedSQL + ' UNION ALL ' + @SQL; " & vbCrLf _
                 & " " & vbCrLf _
                 & "    -- Fetch the next database name " & vbCrLf _
                 & "    FETCH NEXT FROM cursor_results INTO @DatabaseName; " & vbCrLf _
                 & "END; " & vbCrLf _
                 & "-- Clean up the cursor " & vbCrLf _
                 & "CLOSE cursor_results; " & vbCrLf _
                 & "DEALLOCATE cursor_results; " & vbCrLf _
                 & " " & vbCrLf _
                 & "-- Execute the combined SQL " & vbCrLf _
                 & "EXEC(@CombinedSQL);"
        Try
            GeoMos_Projects = SQLListString("Data Source=" & DataSource & ";Initial Catalog=GeoMoS Projects;User=geomos_reader;Password=#GMSnThWy2018!;Connection Timeout=10;", SQLquery)

            If GeoMos_Projects IsNot Nothing AndAlso GeoMos_Projects.Count > 0 Then

                With cbx_GeoMoS_Projects
                    .DataSource = Nothing
                    .DisplayMember = ""
                    .ValueMember = ""
                    .DataSource = GeoMos_Projects
                    .SelectedIndex = 0

                End With

            Else
                cbx_GeoMoS_Projects.Enabled = False
            End If

            btn_Accept.Enabled = GeoMos_Projects.Count > 0

        Catch ex As Exception
            MessageBox.Show("Unable to list GeoMoS Projects", "Connection failure", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
        Me.Cursor = Cursors.Default
        'SQLSelectRows(dsTunnel, "GeoMoS_Projects", "Data Source=" & DataSource & ";Initial Catalog=GeoMoS Projects;User=geomos_reader;Password=#GMSnThWy2018!;Connection Timeout=10;", SQLquery)
        ''geomos_reader / #GMSnThWy2018!
        ''geomos_admin2 / geomos_admin_2006
        'Try
        '    cbx_GeoMoS_Projects.DataSource = dsTunnel.Tables("GeoMoS_Projects")
        '    cbx_GeoMoS_Projects.DisplayMember = "GeoMoS_Project"
        '    cbx_GeoMoS_Projects.ValueMember = "GeoMoS_Project"

        'Catch ex As Exception
        '    MsgBox("Unable to list GeoMoS Projects", vbCritical, "Connection failure")
        'End Try
        'If cbx_GeoMoS_Projects.Items.Count > 0 Then
        '    cbx_GeoMoS_Projects.Enabled = True
        '    btn_Accept.Enabled = True
        'End If
        'Me.Cursor = System.Windows.Forms.Cursors.Default
    End Sub

    Private Sub tb_ProjectName_KeyDown(sender As Object, e As KeyEventArgs) Handles tb_Project.KeyDown
        If e.KeyCode = Keys.Enter Then
            e.Handled = True
            btn_Save_click(sender, e)
        End If
    End Sub

    Private Sub tb_ProjectName_KeyPress(sender As Object, e As KeyPressEventArgs) Handles tb_Project.KeyPress
        Try
            If Not Char.IsLetterOrDigit(e.KeyChar) AndAlso Not Char.IsControl(e.KeyChar) Then
                e.Handled = True ' Prevent the character from being entered into the control
            End If
        Catch ex As Exception
            ' Consider logging the exception or handling it appropriately
        End Try
    End Sub

    Private Sub tb_ProjectName_TextChanged(sender As Object, e As EventArgs) Handles tb_Project.TextChanged
        btn_Save.Enabled = (tb_Project.Text.Length > 0 AndAlso Not Config.Projects.ContainsKey(tb_Project.Text))
    End Sub

    Private Sub btn_Add_Click(sender As Object, e As EventArgs) Handles btn_Add.Click
        tb_Project.Enabled = True
    End Sub

    Private Sub btn_Remove_Click(sender As Object, e As EventArgs) Handles btn_Remove.Click
        Config.Projects.Remove(cbx_Projects.SelectedItem.key)
        update_ProjectsCBX()
    End Sub

    Private Sub btn_Edit_Click(sender As Object, e As EventArgs) Handles btn_Edit.Click
        Select Case btn_Edit.Tag
            Case "Edit"
                gb_connection.Enabled = True
                btn_Edit.Image = My.Resources.cancel
                btn_Edit.Tag = "Cancel"
                cbx_Projects.Enabled = False
                btn_Add.Enabled = False
                btn_Remove.Enabled = False
            Case "Cancel"
                cbx_GeoMoS_Projects.Enabled = False
                tb_Project.Enabled = False
                btn_Edit.Image = My.Resources.edit_text
                btn_Edit.Tag = "Edit"
                cbx_Projects.Enabled = True
                gb_connection.Enabled = False
                p_ProjectInfo.Visible = True
        End Select
    End Sub

    Private Sub tb_Project_EnabledChanged(sender As Object, e As EventArgs) Handles tb_Project.EnabledChanged
        tb_Project.Clear()
        Select Case True
            Case tb_Project.Enabled = True
                p_ProjectInfo.Visible = False
            Case tb_Project.Enabled = False And btn_Accept.Enabled = True
                p_ProjectInfo.Visible = True
        End Select

        If tb_Project.Enabled Then
            btn_Edit.Image = My.Resources.cancel
            btn_Edit.Tag = "Cancel"
        Else
            btn_Edit.Image = My.Resources.edit_text
            btn_Edit.Tag = "Edit"
        End If
        Refresh()

        If cbx_Projects.Visible Then
            btn_Add.Enabled = Not tb_Project.Enabled
            btn_Remove.Enabled = Not tb_Project.Enabled
            cbx_Projects.Enabled = Not tb_Project.Enabled
            Refresh()

            For Each btn As Windows.Forms.Button In Fm_main.P_Menu.Controls.OfType(Of Windows.Forms.Button)()
                btn.Enabled = (Not tb_Project.Enabled And Not gb_connection.Enabled)
            Next
            Fm_main.Btn_Exit.Enabled = True
            For Each btn As Windows.Forms.Button In Fm_main.P_Title.Controls.OfType(Of Windows.Forms.Button)()
                btn.Enabled = (Not tb_Project.Enabled And Not gb_connection.Enabled)
            Next
        End If
    End Sub

    Private Sub gb_connection_EnabledChanged(sender As Object, e As EventArgs) Handles gb_connection.EnabledChanged
        If cbx_Projects.Visible Then
            btn_Add.Enabled = Not gb_connection.Enabled
            btn_Remove.Enabled = Not gb_connection.Enabled
            cbx_Projects.Enabled = Not gb_connection.Enabled
            cbx_GeoMoS_Projects.Enabled = gb_connection.Enabled
        End If
        If Config.Projects.Count > 0 Then
            For Each btn As Windows.Forms.Button In Fm_main.P_Title.Controls.OfType(Of Windows.Forms.Button)()
                btn.Enabled = Not gb_connection.Enabled
            Next
            Fm_main.Btn_Tunnel.Enabled = Not gb_connection.Enabled
            Fm_main.Btn_Exit.Enabled = True
        End If

    End Sub
    Sub SelectComboBoxItemByKey(comboBox As Windows.Forms.ComboBox, key As String)
        Dim bindingSource As BindingSource = TryCast(comboBox.DataSource, BindingSource)
        If bindingSource IsNot Nothing Then
            For Each item As KeyValuePair(Of String, String) In bindingSource
                If item.Key = key Then
                    comboBox.SelectedItem = item
                    Exit For
                End If
            Next
        End If
    End Sub

    Private Sub cbx_Projects_VisibleChanged(sender As Object, e As EventArgs) Handles cbx_Projects.VisibleChanged
        btn_Add.Enabled = cbx_Projects.Visible
        btn_Remove.Enabled = cbx_Projects.Visible
    End Sub

    Private Sub cbx_Projects_SelectedValueChanged(sender As Object, e As EventArgs) Handles cbx_Projects.SelectedValueChanged
        If cbx_Projects.ValueMember = "" Then Exit Sub
        btn_Edit.Enabled = True
        Dim selectedItem As KeyValuePair(Of String, ProjectData) = CType(cbx_Projects.SelectedItem, KeyValuePair(Of String, ProjectData))
        If selectedItem.Key IsNot Nothing Then Config.ActiveProject = selectedItem.Key

        Try
            Project = Config.Projects(Config.ActiveProject)

            Fm_main.l_Project.Text = Config.ActiveProject
            gb_connection.Enabled = False
            tb_Project.Enabled = False
            tb_Project.Text = Config.ActiveProject
            tb_IP.Text = Project.Hostname
            Select Case Project.Hostname
                Case "(local)", "127.0.0.1"
                    rb_local.Checked = True
                    rb_local.PerformClick()

                Case Else
                    rb_Remote.Checked = True
                    rb_Remote.PerformClick()

            End Select
            Me.Refresh()
            btn_Test_Click(sender, e)
            cbx_GeoMoS_Projects.SelectedValue = Project.GeoMoS_Project
            Fm_Points.Close()
            Fm_Rings.Close()
            Fm_Tunnel.Close()
            Me.Refresh()

            'btn_Save.Enabled = True
        Catch ex As Exception

        End Try
        'Fm_main.AllPoints_Load()

    End Sub

    Private Sub btn_Remove_EnabledChanged(sender As Object, e As EventArgs) Handles btn_Remove.EnabledChanged
        If Not Config.Projects.Count > 1 Then btn_Remove.Enabled = False
    End Sub

    Private Sub Label11_Click(sender As Object, e As EventArgs) Handles Label11.Click

    End Sub

    Private Sub cbx_GeoMoS_Projects_DataSourceChanged(sender As Object, e As EventArgs) Handles cbx_GeoMoS_Projects.DataSourceChanged
        cbx_GeoMoS_Projects.Enabled = (cbx_GeoMoS_Projects.DataSource IsNot Nothing)
    End Sub

    Private Sub Fm_GeoMoS_Connection_Shown(sender As Object, e As EventArgs) Handles Me.Shown
        tb_Project.Focus()
    End Sub

    Private Sub btn_Add_EnabledChanged(sender As Object, e As EventArgs) Handles btn_Add.EnabledChanged

    End Sub
End Class
Public Class SqlServerVersion
    Private ConnectionString As String = String.Empty
    Public Property VersionNumber As String = String.Empty
    Public Property ServicePack As String = String.Empty
    Public Property Edition As String = String.Empty
    Public Property EngineEdition As String = String.Empty
    Public Property VersionName As String = String.Empty
    Public Property ServerName As String = String.Empty

    ' Constructor to initialize the connection string
    Public Sub New(connectionString As String)
        Me.ConnectionString = connectionString

        Dim query As String = "SELECT SERVERPROPERTY('ProductVersion') AS VersionNumber, " &
                              "SERVERPROPERTY('ProductLevel') AS ServicePack, " &
                              "SERVERPROPERTY('Edition') AS Edition, " &
                              "SERVERPROPERTY('EngineEdition') AS EngineEdition, " &
                              "@@SERVERNAME AS HostName"

        ' Create a SqlConnection
        Using connection As New SqlConnection(connectionString)
            Try
                ' Open the connection
                connection.Open()
                ' Create a SqlCommand
                Using command As New SqlCommand(query, connection)
                    ' Execute the command and read the results
                    Using reader As SqlDataReader = command.ExecuteReader()
                        If reader.Read() Then
                            ' Read the product version, level, edition, and engine edition
                            VersionNumber = reader("VersionNumber").ToString()
                            ServicePack = reader("ServicePack").ToString()
                            Edition = reader("Edition").ToString()
                            EngineEdition = reader("EngineEdition").ToString()
                            ServerName = reader("HostName").ToString()
                            VersionName = MapVersionToName(VersionNumber)
                        End If
                    End Using
                End Using
            Catch ex As Exception

            End Try
        End Using
    End Sub

    ' Helper function to map version number to a readable version name
    Private Function MapVersionToName(versionNumber As String) As String
        Select Case True
            Case versionNumber.StartsWith("16")
                Return "SQL Server 2022"
            Case versionNumber.StartsWith("15")
                Return "SQL Server 2019"
            Case versionNumber.StartsWith("14")
                Return "SQL Server 2017"
            Case versionNumber.StartsWith("13")
                Return "SQL Server 2016"
            Case versionNumber.StartsWith("12")
                Return "SQL Server 2014"
            Case versionNumber.StartsWith("11")
                Return "SQL Server 2012"
            Case versionNumber.StartsWith("10")
                Return "SQL Server 2008"
            Case versionNumber.StartsWith("9")
                Return "SQL Server 2005"
            Case Else
                Return "Unknown Version"
        End Select
    End Function
End Class