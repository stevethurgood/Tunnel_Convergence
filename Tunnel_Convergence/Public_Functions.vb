Imports System
Imports System.Data
Imports System.Data.SqlClient
Imports System.Drawing
Imports System.IO
Imports System.Math
Imports System.Net
Imports System.Reflection
Imports System.Text.RegularExpressions

Public Module Public_Functions
    Public Sub CreateRecursiveFolders(ByVal PathName As String)
        Dim FolderTree() As String = Split(PathName, "\")
        Dim FolderPath = FolderTree(0)
        For Tier = 1 To FolderTree.Count - 1
            FolderPath += "\" & FolderTree(Tier)

            If Not IO.Directory.Exists(FolderPath) Then IO.Directory.CreateDirectory(FolderPath)
        Next
    End Sub
    Function GetMatchingRegex(ByVal line As String) As Match
        Dim match As Match
        Dim strArray As String() = New String() {"(?<dir>[\-d])(?<permission>([\-r][\-w][\-xs]){3})\s+\d+\s+\w+\s+\w+\s+(?<size>\d+)\s+(?<timestamp>\w+\s+\d+\s+\d{4})\s+(?<name>.+)", "(?<dir>[\-d])(?<permission>([\-r][\-w][\-xs]){3})\s+\d+\s+\d+\s+(?<size>\d+)\s+(?<timestamp>\w+\s+\d+\s+\d{4})\s+(?<name>.+)", "(?<dir>[\-d])(?<permission>([\-r][\-w][\-xs]){3})\s+\d+\s+\d+\s+(?<size>\d+)\s+(?<timestamp>\w+\s+\d+\s+\d{1,2}:\d{2})\s+(?<name>.+)", "(?<dir>[\-d])(?<permission>([\-r][\-w][\-xs]){3})\s+\d+\s+\w+\s+\w+\s+(?<size>\d+)\s+(?<timestamp>\w+\s+\d+\s+\d{1,2}:\d{2})\s+(?<name>.+)", "(?<dir>[\-d])(?<permission>([\-r][\-w][\-xs]){3})(\s+)(?<size>(\d+))(\s+)(?<ctbit>(\w+\s\w+))(\s+)(?<size2>(\d+))\s+(?<timestamp>\w+\s+\d+\s+\d{2}:\d{2})\s+(?<name>.+)", "(?<timestamp>\d{2}\-\d{2}\-\d{2}\s+\d{2}:\d{2}[Aa|Pp][mM])\s+(?<dir>\<\w+\>){0,1}(?<size>\d+){0,1}\s+(?<name>.+)"}
        Dim num2 As Integer = (strArray.Length - 1)
        Dim i As Integer = 0
        Do While (i <= num2)
            Dim match2 As Match = New Regex(strArray(i)).Match(line)
            If match2.Success Then
                Return match2
            End If
            i += 1
        Loop
        Return match
    End Function

    Function KOhms2Celsius(ByVal KOhms As Decimal) As Decimal
        Const BatchFactor As Decimal = 0.96
        Const GageFactor As Decimal = 4.062

        'For GEKON 4000B-2
        'Batch factor
        '4000 B=096 G=4.062

        Const coefficient_A = 0.0014051
        Const coefficient_B = 0.0002369
        Const coefficient_C = 0.0000001019
        Dim Temperature As Decimal
        Dim Ln_KOhms As Decimal = Math.Log(Convert.ToDouble(Decimal.Multiply(KOhms, 1000)))
        Temperature = (1 / (coefficient_A + coefficient_B * Ln_KOhms + coefficient_C * Math.Pow(Ln_KOhms, 3))) - 273.2

        Return New Decimal((1 / (coefficient_A + (coefficient_B * Ln_KOhms) + (coefficient_C * Math.Pow(Ln_KOhms, 3)))) - 273.2)


    End Function
    Function IsEmail(ByVal email As String) As Boolean
        Static emailExpression As New Regex("^[_a-zA-Z0-9-]+(.[a-zA-Z0-9-]+)@[a-zA-Z0-9-]+(.[a-zA-Z0-9-]+)*(.[a-zA-Z]{2,4})$")

        Return emailExpression.IsMatch(email)
    End Function

    Public Function UnixToTime(ByVal strUnixTime As String) As Date
        UnixToTime = DateAdd(DateInterval.Second, Val(strUnixTime), #1/1/1970#)
        'If UnixToTime < CDate("2012-01-01") Then Stop
        'If UnixToTime.IsDaylightSavingTime = True Then
        'UnixToTime = DateAdd(DateInterval.Hour, 1, UnixToTime)
        'End If
    End Function

    Public Function TimeToUnix(ByVal dteDate As Date) As String
        If dteDate.IsDaylightSavingTime = True Then
            dteDate = DateAdd(DateInterval.Hour, -1, dteDate)
        End If
        TimeToUnix = DateDiff(DateInterval.Second, #1/1/1970#, dteDate)
    End Function
    'Public Sub AddElementToStringArray(ByVal stringToAdd As String)
    '    ReDim Preserve myStrings(myStringElements)
    '    myStrings(myStringElements) = stringToAdd
    '    myStringElements += 1
    'End Sub
    Public Function AppendArray(Of T)(ByVal thisArray() As T, ByVal itemToAppend As T) As T()

        If thisArray Is Nothing Then thisArray = New T() {}
        Dim tempList As List(Of T) = thisArray.ToList
        tempList.Add(itemToAppend)
        Return tempList.ToArray

    End Function
    Sub CleanUpArray(Arr As Object)
        Dim i As Integer
        For i = 0 To UBound(Arr) - 1
            If Arr(i) = "" Then
                DeleteItem(Arr, i)
            End If
        Next i
    End Sub
    Sub DeleteItem(Arr As Object, index As Long)
        Dim i As Long
        For i = index To UBound(Arr) - 1
            Arr(i) = Arr(i + 1)
        Next
        Arr(UBound(Arr)) = ""
    End Sub

    Function FindFiles(FilePath As String, FileExtension As String, Optional FileSearch As String = Nothing) As String
        Dim FileName As String = Nothing
        Dim FileEntries As String() = Directory.GetFiles(FilePath)
        FindFiles = String.Empty

        For Each FileName In FileEntries
            If InStr(LCase(FileName), "." & LCase(FileExtension)) > 0 Then
                If FindFiles = Nothing Then
                    FindFiles = FileName
                Else
                    FindFiles += "," & FileName
                End If
            End If
        Next FileName

    End Function
    Public Function ChrInStr(iString As String, iChr As String)
        ChrInStr = 1
        For pos = 1 To Len(iString)
            If Mid(iString, pos, 1) = iChr Then ChrInStr = ChrInStr + 1
        Next pos
    End Function

    Public Function MinValue(ParamArray varValues()) As Object
        Dim i As Integer 'loop controller

        Dim varMin As Object 'Smallest value found so far

        varMin = Nothing 'initialise to null

        For i = UBound(varValues) To LBound(varValues)
            If IsNumeric(varValues(i)) Then
                If varMin <= (varValues(i)) Then
                    'do nothing
                Else
                    varMin = varValues(i)
                End If
            End If
        Next
        MinValue = varMin
    End Function
    Public Function MaxValue(ParamArray varValues()) As Object
        Dim i As Integer 'loop controller

        Dim varMax As Object 'Largest value found so far

        varMax = Nothing 'initialise to null

        For i = LBound(varValues) To UBound(varValues)
            If IsNumeric(varValues(i)) Then
                If varMax >= (varValues(i)) Then
                    'do nothing
                Else
                    varMax = varValues(i)
                End If
            End If
        Next
        MaxValue = varMax
    End Function
    Public Function InStrRev(ByVal pStr As String, pItem As String) As Integer
        '*******************************************
        'Purpose:   Return location of last instance of a character or phrase.
        'Inputs:    ? InStrRev("the quick brown fox jumped the lazy dog", "the")
        'Output:    28 - Location of last occurence of "the"
        '*******************************************

        Dim i As Integer, n As Integer, tLen As Integer
        n = 0
        tLen = Len(pItem)
        For i = Len(RTrim(pStr)) To 1 Step -1
            If Mid(pStr, i, tLen) = pItem Then
                n = i
                Exit For
            End If
        Next i
        InStrRev = n
    End Function
    'Option Compare Text
    'Option Explicit

    Public Function CharPos(SearchString As String, Cha As String, Instance As Long)
        'Function purpose:  To return the position of the (first character of the )
        'nth occurance of a specific character set in a range
        CharPos = 0
        Dim x As Integer, n As Long

        'Loop through each letter in the search string
        For x = 1 To Len(SearchString)
            'Increment the number of characters search through
            CharPos += 1

            'check if the next character(s) match the text being search for
            'and increase n if so (to count how many matches have been found
            If Mid(SearchString, x, Len(Cha)) = Cha Then n = n + 1

            'Exit loop if instance matches number found
            If n = Instance Then Exit Function
        Next x



    End Function

    Public Function TruncTo(dblValue As Double, lngPlaces As Long) As Double
        TruncTo = Int(dblValue * 10 ^ lngPlaces) / 10 ^ lngPlaces
    End Function
    Public Function DEG(x) As Double
        'Truncates number to pre decimal part only
        DEG = Format(Fix(x), "000")
    End Function
    Public Function MINS(x)
        Dim DEG As Integer
        DEG = Fix(x)
        MINS = Fix((x - DEG) * 60)
        If MINS = -60 Then MINS = 0
        If Math.Round((x - DEG - (MINS / 60)) * 3600, 1) = 60 Then MINS = MINS + 1
    End Function
    Public Function SECS(x)
        Dim DEG, MINS As Integer
        DEG = Fix(x)
        MINS = Fix((x - DEG) * 60)
        SECS = Math.Round((x - DEG - (MINS / 60)) * 3600, 1)
        If SECS = 60 Then SECS = 0
    End Function
    Public Function DDeg(D, M, s)
        'Converts Sexagesimal values to decimal [Degrees Minutes Seconds > Decimal degrees]
        DDeg = D + M / 60 + s / 3600
    End Function
    Public Function PythagAB(a, b)
        'Simple Pytharus rule with A&B
        PythagAB = Math.Sqrt(a ^ 2 + b ^ 2)
    End Function
    Public Function PythagAC(a, C)
        'Simple Pytharus rule with A&C
        PythagAC = Math.Sqrt(C ^ 2 - a ^ 2)
    End Function
    Public Function BBrg(DDeg)
        'Compute a backbearing from a decimal degrees number [Bearing +/- 180 degrees = back bearing]
        If DDeg > 180 Then
            BBrg = DDeg - 180
        Else
            BBrg = DDeg + 180
        End If
        If BBrg = 360 Then
            BBrg = 0
        End If
    End Function
    Public Function dEast(Bearing, distance)
        'Compute a difference easting from a bearing and distance using basic trigonometry
        Dim Pi As Double

        Pi = 4 * Math.Atan(1)
        Select Case Bearing
            Case 0, 180
                dEast = 0
            Case 90
                dEast = distance
            Case 270
                dEast = -distance
            Case Else
                dEast = Math.Sin(Bearing * (Pi / 180)) * distance
        End Select
    End Function
    Public Function dNorth(Bearing, distance)
        'Compute a difference northing from a bearing and distance using basic trigonometry
        Dim Pi As Double

        Pi = 4 * Math.Atan(1)
        Select Case Bearing
            Case 90, 270
                dNorth = 0
            Case 0
                dNorth = distance
            Case 180
                dNorth = -distance
            Case Else
                dNorth = Math.Cos(Bearing * (Pi / 180)) * distance
        End Select
    End Function
    Public Function Bearing(E1, N1, E2, N2)
        'Compute a bearing from two co-ordinate pairs using basic trigonometry

        Dim DiffEast As Double
        Dim DiffNorth As Double
        Dim distance As Double
        Dim Pi As Double

        Pi = 4 * Math.Atan(1)
        DiffEast = E2 - E1
        DiffNorth = N2 - N1
        distance = PythagAB(DiffEast, DiffNorth)
        Bearing = (Math.Atan(DiffEast / DiffNorth)) * (180 / Pi)
        If Bearing < 0 Then Bearing = Bearing + 360
    End Function
    Public Function Deg2Radians(ByVal Degrees As Double) As Double
        Deg2Radians = Degrees * (Math.PI / 180)
    End Function
    Public Function Rad2Deg(ByVal Radians As Double) As Double
        Rad2Deg = Radians * (180 / Math.PI)
    End Function
    Public Function Rad2GON(ByVal Radians As Double) As Double
        Rad2GON = ((Radians * (180 / Math.PI)) / 360) * 400
    End Function


    Public Function SinD(x)
        'Sine function in degrees
        Dim Pi As Double

        Pi = 4 * Math.Atan(1)
        SinD = Math.Sin(x * (Math.PI / 180))
    End Function
    Public Function CosD(x)
        'Cosine function in degrees
        Dim Pi As Double

        Pi = 4 * Math.Atan(1)
        CosD = Math.Cos(x * (Pi / 180))
    End Function
    Public Function TanD(x)
        'Tan function in degrees
        Dim Pi As Double

        Pi = 4 * Math.Atan(1)
        TanD = Math.Tan(x * (Pi / 180))
    End Function

    Public Function Arccos(x) As Double
        Arccos = Atan(-x / Sqrt(-x * x + 1)) + 2 * Atan(1)
    End Function
    'Public Function Arcsin(X As Double) As Double
    '    If (Sqr(1 - X * X) <= 0.000000000001) And (Sqr(1 - X * X) >= -0.000000000001) Then
    '        Arcsin = pi / 2
    '    Else
    '        Arcsin = atan(X / Sqr(-X * X + 1))
    '    End If
    'End Function
    Public Function ACosD(x)
        'Inverse Cosine function in degrees

        Dim Pi As Double

        Pi = 4 * Atan(1)
        ACosD = Arccos(x) * (180 / Pi)
    End Function
    Public Function ATanD(x)
        'Inverse Tan function in degrees

        Dim Pi As Double

        Pi = 4 * Atan(1)
        ATanD = Atan(x) * (180 / Pi)
    End Function


    Public Function LeadingDigits(ValueX As Integer, LengthX As Integer, FillChr As String)
        'Returns the cell value with leading digits filled as specified chr
        Dim iPOS As Integer

        LeadingDigits = ValueX
        iPOS = 1
        While Len(LeadingDigits) < LengthX
            If Len(LeadingDigits) > LengthX Then
                MsgBox("bad input", vbCritical)
                Exit Function
            End If
            If Len(ValueX) < LengthX Then LeadingDigits = FillChr & LeadingDigits
        End While
    End Function
    Public Function TrailingDigits(ValueX As Integer, LengthX As Integer, FillChr As Integer)
        'Returns the cell value with leading digits filled as specified chr
        Dim iPOS As Integer
        Dim postDP As Double
        Dim Negative As Boolean
        Dim textDP As String

        textDP = ""
        If ValueX < 0 Then
            'fix for neg
            postDP = Round(Abs(ValueX) - Fix(Abs(ValueX)), LengthX)
            If postDP = 0 Then
                TrailingDigits = postDP
                While Len(textDP) < LengthX
                    textDP = textDP & FillChr
                End While
                TrailingDigits = "-" & Fix(Abs(ValueX)) & "." & textDP
                Exit Function
            End If
            Negative = True
        Else
            postDP = Math.Round(ValueX - Fix(ValueX), LengthX)
            If postDP = 0 Then
                'TrailingDigits = postDP
                While Len(textDP) < LengthX
                    textDP = textDP & FillChr
                End While
                TrailingDigits = Fix(Abs(ValueX)) & "." & textDP
                Exit Function
            End If
            Negative = False
        End If
        TrailingDigits = postDP
        iPOS = 1
        While Len(TrailingDigits) < (LengthX + 2)
            If Len(TrailingDigits) > LengthX + 2 Then
                MsgBox("bad input", vbCritical)
                Exit Function
            End If
            If Len(TrailingDigits) < LengthX + 2 Then TrailingDigits = TrailingDigits & FillChr
        End While
        If Negative = True Then
            TrailingDigits = "-" & Fix(Abs(ValueX)) & Right(TrailingDigits, LengthX + 1)
        Else
            TrailingDigits = Fix(Abs(ValueX)) & Right(TrailingDigits, LengthX + 1)
        End If
    End Function
    Function TransposeDim2(V As Object) As Object
        ' Custom Function to Transpose a 0-based array (v)

        Dim x As Long, y As Long, Xupper As Long, Yupper As Long
        Dim tempArray As Object

        Xupper = UBound(V, 2)
        Yupper = UBound(V, 1)

        ReDim tempArray(Xupper, Yupper)
        For x = 0 To Xupper
            For y = 0 To Yupper
                tempArray(x, y) = V(y, x)
            Next y
        Next x

        TransposeDim2 = tempArray

    End Function
    Function TransposeDim(V As Object) As Object
        ' Custom Function to Transpose a 0-based array (v)

        Dim x As Long, y As Long, Xupper As Long, Yupper As Long
        Dim tempArray As Object

        Xupper = UBound(V, 2)
        Yupper = UBound(V, 1)

        ReDim tempArray(Xupper, Yupper)
        For x = 0 To Xupper
            For y = 0 To Yupper
                tempArray(x, y) = V(y, x)
            Next y
        Next x

        TransposeDim = tempArray
    End Function

    Function FileList(fldr As String, Optional fltr As String = "*.*") As Object
        Dim sTemp As String, sHldr As String

        If Right$(fldr, 1) <> "\" Then fldr = fldr & "\"
        sTemp = Dir(fldr & fltr)
        If sTemp = "" Then
            FileList = False
            Exit Function
        End If
        Do
            sHldr = Dir()
            If sHldr = "" Then Exit Do
            sTemp = sTemp & "|" & sHldr
        Loop
        FileList = Split(sTemp, "|")
    End Function
    Public Function SQLSelectRows(
    dataSet As DataSet,
    dataSetName As String,
    connection As String,
    query As String
) As DataSet

        Using SQLConn As New SqlConnection(connection),
          adapter As New SqlDataAdapter(query, SQLConn)

            Try
                Dim rowsAdded As Integer = adapter.Fill(dataSet, dataSetName)

                ' ✅ Ensure table exists even if zero rows returned
                If Not dataSet.Tables.Contains(dataSetName) Then
                    dataSet.Tables.Add(dataSetName)
                End If

                ' ✅ Optional: you can react to zero rows here
                ' If rowsAdded = 0 Then
                '     ' Handle no results
                ' End If

            Catch ex As Exception

            End Try

        End Using

        Return dataSet

    End Function


    Public Function SQLvalue(connection As String, SQLquery As String)
        Dim SQLConn As New SqlConnection(connection)
        Dim cmd As New SqlCommand

        cmd.CommandText = SQLquery
        cmd.CommandType = CommandType.Text
        cmd.Connection = SQLConn

        SQLConn.Open()

        SQLvalue = cmd.ExecuteScalar()
        If SQLvalue Is DBNull.Value Then SQLvalue = "null"
        SQLConn.Close()
    End Function
    Public Function SQLListString(connection As String, SQLquery As String) As List(Of String)

        Dim results As New List(Of String)

        Using SQLConn As New SqlConnection(connection)
            Using cmd As New SqlCommand(SQLquery, SQLConn)
                SQLConn.Open()

                Using reader As SqlDataReader = cmd.ExecuteReader()
                    While reader.Read()
                        results.Add(reader(0).ToString())
                    End While
                End Using
            End Using
        End Using

        Return results
    End Function
    Public Function SQLarray(connection As String, SQLquery As String) As List(Of String)
        Dim SQLConn As New SqlConnection(connection)
        Dim cmd As New SqlCommand
        Dim ResultArray As New List(Of String)

        cmd.CommandText = SQLquery
        cmd.CommandType = CommandType.Text
        cmd.Connection = SQLConn

        SQLConn.Open()

        Dim SQLreader As SqlDataReader = cmd.ExecuteReader()

        While (SQLreader.Read())
                Dim str As String = SQLreader.Item(0)
                For i As Integer = 0 To SQLreader.FieldCount - 1
                    ResultArray.Add(SQLreader.Item(i))
                Next
        End While

        Return ResultArray

        SQLConn.Close()
    End Function


    Public Sub SQLsend(connection As String, SQLquery As String)
        Dim SQLConn As New SqlConnection(connection)
        Dim SQLCmd As New SqlCommand()

        SQLConn.ConnectionString = connection 'Set the Connection String

        Try
            SQLConn.Open() 'Open the connection 
            SQLCmd.Connection = SQLConn 'Sets the Connection to use with the SQL Command
            SQLCmd.CommandText = SQLquery 'Sets the SQL String
            SQLCmd.ExecuteNonQuery() 'Executes SQL Commands Non-Querys only
            SQLConn.Close()
        Catch

        Finally
            If (SQLConn.State = ConnectionState.Open) Then
                SQLConn.Close()
            End If
        End Try
    End Sub

    ' Return the error squared.
    Public Function ErrorSquared(ByVal points As List(Of PointF), ByVal m As Double, ByVal b As Double) As Double
        Dim total As Double = 0
        For Each pt As PointF In points
            Dim dy As Double = pt.Y - (m * pt.X + b)
            total += dy * dy
        Next pt
        Return total
    End Function

    ' Find the least squares linear fit.
    ' Return the total error.
    Public Function FindLinearLeastSquaresFit(ByVal points As List(Of PointF), ByRef m As Double, ByRef b As Double) As Double
        ' Perform the calculation.
        ' Find the values S1, Sx, Sy, Sxx, and Sxy.
        Dim S1 As Double = points.Count
        Dim Sx As Double = 0
        Dim Sy As Double = 0
        Dim Sxx As Double = 0
        Dim Sxy As Double = 0
        For Each pt As PointF In points
            Sx += pt.X
            Sy += pt.Y
            Sxx += pt.X * pt.X
            Sxy += pt.X * pt.Y
        Next pt

        ' Solve for m and b.
        m = (Sxy * S1 - Sx * Sy) / (Sxx * S1 - Sx * Sx)
        b = (Sxy * Sx - Sy * Sxx) / (Sx * Sx - S1 * Sxx)

        Return Math.Sqrt(ErrorSquared(points, m, b))
    End Function

    '    Public Function RegressionXY(ByRef DataArrayXY As Array)
    '        '  Linear Regression, Y. vs. X  (X is considered the indepent variable) 
    '        '  Assume X and Y are arrays from 1 to N 
    '        Dim SX As Double, SY As Double, SX2 As Double, SXY As Double, SY As Double
    '        SX = 0
    '        SY = 0
    '        For I = 1 To N
    '            SX = SX + X(I)
    '            SX2 = SX2 + X(I) ^ 2
    '            SY = SY + Y(I)
    '            SY2 = SY2 + Y(I) ^ 2
    '            SXY = SXY + X(I) * Y(I)
    '        Next I
    '        NUM = N * SXY - SX * SY
    '        DEN = (N * SX2 - SX ^ 2) * (N * SY2 - SY ^ 2)
    '        R = NUM / Sqr(DEN)   ' Correlation Coefficient 
    '        b = R * StdY / StdX
    '        a = My - B * MX
    '        StdErr0 = StdY * Sqr(1 - R ^ 2)  ' Simple Standard Error (large N) 
    '        StdErr = Sqr((SY2 - SY ^ 2 / N - B * (SXY - SX * SY / N)) / (N - 2)) ' 
    'Corrected Std Error 
    '        ' Then equation is 
    '        Y = a + b * X
    '    End Function

    Sub DataTable2CSV(ByVal table As DataTable, ByVal filename As String, Optional ByVal sepChar As String = ",")
        Dim writer As System.IO.StreamWriter
        Try
            writer = New System.IO.StreamWriter(filename)

            ' first write a line with the columns name
            Dim sep As String = ""
            Dim builder As New System.Text.StringBuilder
            For Each col As DataColumn In table.Columns
                builder.Append(sep).Append(col.ColumnName)
                sep = sepChar
            Next
            writer.WriteLine(builder.ToString())

            ' then write all the rows
            For Each row As DataRow In table.Rows
                sep = ""
                builder = New System.Text.StringBuilder

                For Each col As DataColumn In table.Columns
                    builder.Append(sep).Append(row(col.ColumnName))
                    sep = sepChar
                Next
                writer.WriteLine(builder.ToString())
            Next
        Finally
            If Not writer Is Nothing Then writer.Close()
        End Try
    End Sub
    Function ConvertHex(ByVal hexVal As String) As Integer
        If hexVal(0) >= "8"c Then 'We have a negative value in the 2's complement
            Dim sb As New System.Text.StringBuilder(hexVal.Length)
            For i As Integer = 0 To hexVal.Length - 1
                'Convert one hex digit into an Integer
                Dim hexDigit As Integer = Convert.ToInt32(hexVal(i), 16)

                'Invert and append it as hex digit
                sb.Append((15 - hexDigit).ToString("X"))
            Next i

            'Get the inverted hex number as Integer again
            Dim inverted As Integer = Convert.ToInt32(sb.ToString(), 16)

            'Add 1 to the inverted number in order to get the 2's complement
            Return -(inverted + 1)
        Else
            Return Convert.ToInt32(hexVal, 16)
        End If
    End Function
    Public Function CheckForInternetConnection() As Boolean
        Try
            Using client = New WebClient()
                Using stream = client.OpenRead("http://www.google.com")
                    Return True
                End Using
            End Using
        Catch
            Return False
        End Try
    End Function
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
    'Function ClosestPtToPtList(ByRef testPt As On3dPoint, ByRef PtList As List(Of On3dPoint)) As Integer
    '    Dim minDistIDX As Integer = 0 'set to first index
    '    Dim minDist As Double = Dist_NoSquare(testPt, PtList(0))
    '    Dim currDist As Double

    '    For i As Integer = 1 To PtList.Count - 1
    '        currDist = Dist_NoSquare(testPt, PtList(i))

    '        If minDist > currDist Then
    '            minDist = currDist
    '            minDistIDX = i
    '        End If
    '    Next

    '    Return minDistIDX
    'End Function

    'Function Dist_NoSquare(ByRef pt1 As On3dpoint, ByRef pt2 As On3dpoint) As Double
    '    'This is basically the Pythagorean theorem with an extra dimension
    '    Dim dX, dY, dZ As Double
    '    dX = pt2.x - pt1.x
    '    dY = pt2.y - pt1.y
    '    dZ = pt2.z - pt1.z

    '    Return dX ^ 2 + dY ^ 2 + dZ ^ 2
    'End Function

    Public Function GetData(Of T As New)(connectionString As String, query As String) As List(Of T)
        Dim resultList As New List(Of T)

        Try
            ' Create and open the connection
            Using connection As New SqlConnection(connectionString)
                connection.Open()

                ' Create the command
                Using command As New SqlCommand(query, connection)
                    ' Execute the query
                    Using reader As SqlDataReader = command.ExecuteReader()
                        ' Read the data
                        While reader.Read()
                            ' Create a new instance of the class
                            Dim obj As New T()

                            ' Map the properties of the class, including nested ones
                            MapProperties(obj, reader)

                            ' Add the object to the list
                            resultList.Add(obj)
                        End While
                    End Using
                End Using
            End Using

        Catch ex As Exception
            If Debugger.IsAttached Then Stop
            Console.WriteLine($"An error occurred: {ex.Message}")
        End Try

        Return resultList
    End Function

    ' Recursive function to map properties, including nested ones
    Private Sub MapProperties(obj As Object, reader As SqlDataReader)
        For Each prop As PropertyInfo In obj.GetType().GetProperties()
            If prop.PropertyType.IsClass AndAlso prop.PropertyType <> GetType(String) Then
                ' If the property is a nested class, create an instance and map its properties
                Dim nestedObj As Object = Activator.CreateInstance(prop.PropertyType)
                MapProperties(nestedObj, reader)
                prop.SetValue(obj, nestedObj)
            Else
                ' If the property matches a column in the reader, set its value
                If reader.HasColumn(prop.Name) AndAlso Not IsDBNull(reader(prop.Name)) Then
                    prop.SetValue(obj, Convert.ChangeType(reader(prop.Name), prop.PropertyType))
                End If
                ' If the property doesn't match a column, skip it
            End If
        Next
    End Sub

    ' Extension method to check if a column exists in the data reader
    <System.Runtime.CompilerServices.Extension>
    Public Function HasColumn(reader As SqlDataReader, columnName As String) As Boolean
        For i As Integer = 0 To reader.FieldCount - 1
            If reader.GetName(i).Equals(columnName, StringComparison.OrdinalIgnoreCase) Then
                Return True
            End If
        Next
        Return False
    End Function
End Module


