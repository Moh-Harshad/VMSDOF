Imports Microsoft.VisualBasic

Public Class EIDA
    Private Shared UNIFIED_NUMBER_PATTEREN As [String] = "[0-9]{12}$"

    Private Shared Function stripDashes(iIDN As [String]) As [String]
        If iIDN Is Nothing Then
            Return Nothing
        End If
        If iIDN.Length = 18 AndAlso iIDN(3) = "-"c AndAlso iIDN(8) = "-"c AndAlso iIDN(16) = "-"c Then
            Return (New StringBuilder()).Append(iIDN.Substring(0, 3)).Append(iIDN.Substring(4, 8)).Append(iIDN.Substring(9, 16)).Append(iIDN.Substring(17, 18)).ToString()
        Else
            Return iIDN
        End If
    End Function

    Public Shared Function isValidUAE_IDN(idn As [String]) As Boolean
        If isBlankOrNull(idn) Then
            Return False
        End If
        Dim result As Boolean = True
        If idn.Length <> 15 Then
            result = False
        ElseIf Not hasOnlyDigits(idn) Then
            result = False
        ElseIf Not idn.Substring(0, 3).Equals("784") Then
            result = False
        ElseIf Not checkSum(idn) Then
            result = False
        End If
        Return result
    End Function
    Private Shared Function addDashes(iIDN As [String]) As [String]
        If iIDN Is Nothing Then
            Return Nothing
        End If
        If iIDN.Length = 15 AndAlso iIDN.Replace(" "c, "X"c).Replace("0"c, " "c).Replace("1"c, " "c).Replace("2"c, " "c).Replace("3"c, " "c).Replace("4"c, " "c).Replace("5"c, " "c).Replace("6"c, " "c).Replace("7"c, " "c).Replace("8"c, " "c).Replace("9"c, " "c).Trim().Length = 0 Then
            Return (New StringBuilder()).Append(iIDN.Substring(0, 3)).Append("-").Append(iIDN.Substring(3, 7)).Append("-").Append(iIDN.Substring(7, 14)).Append("-").Append(iIDN.Substring(14, 15)).ToString()
        Else
            Return iIDN
        End If
    End Function

    Public Shared Function isValidUAE_PRAN(pran As [String]) As Boolean
        If isBlankOrNull(pran) Then
            Return False
        End If
        Dim result As Boolean = True
        If pran.Length <> 21 Then
            result = False
        ElseIf Not hasOnlyDigits(pran) Then
            result = False
        End If
        Return result
    End Function

    Private Shared Function isBlankOrNull(value As [String]) As Boolean
        Return ((value Is Nothing) OrElse (value.ToString().Trim().Length = 0))
    End Function
    Private Shared Function hasOnlyDigits(iString As [String]) As Boolean
        Dim result As Boolean = True
        Dim i As Integer = 0
        Do
            If i >= iString.Length Then
                Exit Do
            End If
            If Not Char.IsDigit(iString(i)) Then
                result = False
                Exit Do
            End If
            i += 1
        Loop While True
        Return result
    End Function

    Private Shared Function checkSum(vlaue As [String]) As Boolean
        Dim result As Boolean = True

        Dim checksum__1 As Integer = Convert.ToInt32(Char.GetNumericValue(vlaue(vlaue.Length - 1)))

        'int checksum = char.getNumericValue(vlaue.charAt(vlaue.length() - 1));
        Dim checksum1 As Integer = 0
        Dim checksum2 As Integer = 0
        For i As Integer = vlaue.Length - 2 To 0 Step -2
            Dim current As Integer = Convert.ToInt32(Char.GetNumericValue(vlaue(i)))
            current *= 2
            If current >= 10 Then
                current = reduce(current)
            End If
            checksum1 += current
        Next

        For i As Integer = vlaue.Length - 3 To 0 Step -2
            Dim current As Integer = Convert.ToInt32(Char.GetNumericValue(vlaue(i)))
            checksum2 += current
        Next

        Dim checksum3 As Integer = complete2Ten(checksum1 + checksum2)
        If checksum3 <> checksum__1 Then
            result = False
        End If
        Return result
    End Function

    Private Shared Function reduce(iNumber As Integer) As Integer
        Dim sNumber As [String] = Convert.ToString(iNumber)
        Dim digit As Integer = Convert.ToInt32(Char.GetNumericValue(sNumber(0)) + Char.GetNumericValue(sNumber(1)))
        Return digit
    End Function
    Private Shared Function complete2Ten(iNumber As Integer) As Integer
        Dim sNumber As [String] = Convert.ToString(iNumber)
        Dim digit As Integer = Convert.ToInt32(Char.GetNumericValue(sNumber(sNumber.Length - 1)))
        If digit <> 0 Then
            digit = 10 - digit
        End If
        Return digit
    End Function

    Public Shared Function isValidUAE_UN(un As [String]) As Boolean
        If isBlankOrNull(un) Then
            Return False
        End If
        Dim result As Boolean = True
        If "0".Equals(un) Then
            result = False
        ElseIf un.Length > 12 OrElse un.Length < 1 Then
            result = False
        ElseIf Not hasOnlyDigits(un) Then
            result = False
        End If

        Return result
    End Function

    Public Shared Function isValidUAEUN(un As [String]) As Boolean

        Dim regex As New Regex("[0-9]{12}$")
        Dim match As Match = regex.Match(un)
        If match.Success Then
            Return True
        Else
            Return False
        End If

    End Function
End Class
