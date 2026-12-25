'--------------------------------------------------------------------------------------------------
' NetScan: libIP.vb: IP functions
'    © 2026 Remus Rigo
'       v1.0.20261224
'--------------------------------------------------------------------------------------------------

Imports System.IO
Imports System.Net
Imports System.Net.Http
Imports System.Net.Sockets
Imports System.Runtime.InteropServices
Imports System.Text
Imports NetScan.API

Module libIP

   Public Const INADDR_NONE As UInteger = &HFFFFFFFFUI
   Public ReadOnly INVALID_HANDLE_VALUE As IntPtr = New IntPtr(-1)

   Private ReadOnly httpClient As New HttpClient()
   Private ReadOnly ouiTable As New Dictionary(Of String, String)(StringComparer.OrdinalIgnoreCase)

   Public Structure ParsedRange
      Public BaseIP As String ' 192.168.0.
      Public MinIP As Integer ' from 1
      Public MaxIP As Integer ' to 255
      Public Total As Integer ' total IP's (from min to max)
   End Structure

   '-----------------------------------------------------------------------------------------------
   ' ParseRange
   ''' <summary>Parses a range string in the format "192.168.1.10-20"
   ''' this will return:
   ''' BaseIP = "192.168.1."
   ''' MinIP = 10
   ''' MaxIP = 20
   ''' Total = 11
   ''' </summary>
   Public Function ParseRangeStr(rangeStr As String, ByRef result As ParsedRange) As Boolean
      Dim dashIdx = rangeStr.IndexOf("-"c)
      If dashIdx = -1 Then Return False

      Dim maxStr = rangeStr.Substring(dashIdx + 1)
      Dim leftStr = rangeStr.Substring(0, dashIdx)

      Dim lastDotIdx = leftStr.LastIndexOf("."c)
      If lastDotIdx = -1 Then Return False

      Dim octets = leftStr.Substring(0, lastDotIdx).Split("."c)
      If octets.Length <> 3 Then Return False
      For i = 0 To 2
         Dim octet As Integer
         If Not TryParseOctet(octets(i), octet) Then Return False
         octets(i) = octet.ToString()
      Next
      result.BaseIP = String.Join(".", octets)
      Dim minStr = leftStr.Substring(lastDotIdx + 1)

      If Not TryParseOctet(minStr, result.MinIP) Then Return False
      If Not TryParseOctet(maxStr, result.MaxIP) Then Return False

      If result.MinIP > result.MaxIP Then Return False
      result.Total = (result.MaxIP - result.MinIP) + 1
      Return True
   End Function

   ''' <summary>One part of an IP address: digits only, 0 to 255.</summary>
   Private Function TryParseOctet(text As String, ByRef value As Integer) As Boolean
      Return Integer.TryParse(text.Trim(), Globalization.NumberStyles.None, Globalization.CultureInfo.InvariantCulture, value) AndAlso value <= 255
   End Function

   '-----------------------------------------------------------------------------------------------
   ' ParseMultipleRanges
   ''' <summary>Parses one range per line; empty lines are skipped.
   ''' When it returns False, badLine is the first line that is not valid (from 1), or 0 if there are no ranges.
   ''' </summary>
   Public Function ParseMultipleRanges(input As String, ByRef results As List(Of ParsedRange), Optional ByRef badLine As Integer = 0) As Boolean
      results = New List(Of ParsedRange)()
      badLine = 0
      Dim lineNo = 0

      'For Each part In input.Split(","c)
      For Each part In input.Split({vbCrLf, vbLf, vbCr}, StringSplitOptions.None) ' empty lines count for lineNo
         lineNo += 1
         Dim trimmed = part.Trim()
         If trimmed = "" Then Continue For

         Dim parsed As New ParsedRange()
         If Not ParseRangeStr(trimmed, parsed) Then
            badLine = lineNo
            Return False ' one bad range fails the whole batch
         End If
         results.Add(parsed)
      Next

      Return results.Count > 0
   End Function


   '-----------------------------------------------------------------------------------------------
   ' IP To DWORD
   ''' <summary>Converts an IP address to a DWORD value
   ''' this is the default data type used by the Windows API for IPv4 addresses, represented as a 32-bit unsigned integer in network byte order
   ''' </summary>
   Public Function IPToDWORD(ip As String) As UInteger
      Dim addr As IPAddress = Nothing
      If Not IPAddress.TryParse(ip, addr) OrElse addr.AddressFamily <> AddressFamily.InterNetwork Then
         Return INADDR_NONE
      End If
      Return BitConverter.ToUInt32(addr.GetAddressBytes(), 0)
   End Function

   '-----------------------------------------------------------------------------------------------
   ' IP To Range
   ''' <summary>Convert IP to Range: "192.168.1.13" -> "192.168.1.1-255".</summary>
   Public Function IPToRange(ip As String) As String
      Dim lastDot = ip.LastIndexOf("."c)
      If lastDot < 0 Then Return ip
      Return ip.Substring(0, lastDot + 1) & "1-255"
   End Function

   '-----------------------------------------------------------------------------------------------
   ' GetLocalIP
   ''' <summary>Returns the local IP address of the machine</summary>
   Public Function GetLocalIP() As String
      Try
         Dim hostName = Dns.GetHostName()
         Dim entry = Dns.GetHostEntry(hostName)
         Dim ipv4 = entry.AddressList.FirstOrDefault(Function(a) a.AddressFamily = AddressFamily.InterNetwork)
         Return If(ipv4?.ToString(), "Unknown")
      Catch
         Return "Unknown (Winsock is not responding)"
      End Try
   End Function

   '-----------------------------------------------------------------------------------------------
   ' PingIP
   ''' <summary>Pings an IP address using ICMP and returns True if the ping is successful, otherwise False</summary>
   Public Function PingIP(targetAddr As UInteger) As Boolean
      Dim icmpHandle As IntPtr = IcmpCreateFile()
      If icmpHandle = INVALID_HANDLE_VALUE Then Return False

      Try
         Dim replySize As Integer = Marshal.SizeOf(Of ICMP_ECHO_REPLY)() + 8
         Dim replyBuffer As IntPtr = Marshal.AllocHGlobal(replySize)
         Try
            Dim ret = IcmpSendEcho(icmpHandle, targetAddr, IntPtr.Zero, 0,
                                        IntPtr.Zero, replyBuffer, CUInt(replySize), 500)
            If ret = 0 Then Return False

            Dim reply = Marshal.PtrToStructure(Of ICMP_ECHO_REPLY)(replyBuffer)
            Return reply.Status = 0 ' IP_SUCCESS
         Finally
            Marshal.FreeHGlobal(replyBuffer)
         End Try
      Finally
         IcmpCloseHandle(icmpHandle)
      End Try
   End Function

   '-----------------------------------------------------------------------------------------------
   ' PingIPWithTTL
   Public Function PingIPWithTTL(ipAddress As String) As (Success As Boolean, RoundTripMs As UInteger, Ttl As Byte)
      Dim handle As IntPtr = IcmpCreateFile()
      If handle = IntPtr.Zero Then
         Return (False, 0, 0)
      End If

      Try
         Dim addr As UInteger = BitConverter.ToUInt32(Net.IPAddress.Parse(ipAddress).GetAddressBytes(), 0)
         Dim requestBytes As Byte() = Encoding.ASCII.GetBytes("abcdefgremusrig0hijklmnopqrstuvw") ' 32 bytes, typical Windows ping payload
         Dim requestPtr As IntPtr = Marshal.AllocHGlobal(requestBytes.Length)

         Dim replySize As Integer = Marshal.SizeOf(Of ICMP_ECHO_REPLY)() + requestBytes.Length + 8
         Dim replyBuffer As IntPtr = Marshal.AllocHGlobal(replySize)

         Try
            Marshal.Copy(requestBytes, 0, requestPtr, requestBytes.Length)

            Dim result As UInteger = IcmpSendEcho(
                   handle, addr, requestPtr, CUShort(requestBytes.Length),
                   IntPtr.Zero, replyBuffer, CUInt(replySize), 3000)

            If result <> 0 Then
               Dim reply = Marshal.PtrToStructure(Of ICMP_ECHO_REPLY)(replyBuffer)
               If reply.Status = 0 Then
                  Return (True, reply.RoundTripTime, reply.Options.Ttl)
               End If
            End If
            Return (False, 0, 0)
         Finally
            Marshal.FreeHGlobal(requestPtr)
            Marshal.FreeHGlobal(replyBuffer)
         End Try
      Finally
         IcmpCloseHandle(handle)
      End Try
   End Function

   '-----------------------------------------------------------------------------------------------
   ' DetectOSFromTTL
   ''' <summary>the TTL value for an IP packet is strictly determined by the operating system sending the packet</summary>
   Public Function DetectOSFromTTL(ttl As Integer) As String
      Select Case ttl
         Case 30 : Return "SunOS"
         Case 48 : Return "BSDI"
         Case 50 : Return "Windows 95/98/ME"
         Case 60 : Return "AIX"
         Case 64 : Return "Android/Linux/macOS/Unix/FreeBSD/"
         Case 100 : Return "IBM OS/2"
         Case 127, 128 : Return "Windows"
         Case 190 : Return "macOS"
         Case 200 : Return "HP-UX"
         Case 240 : Return "Novell"
         Case 254 : Return "Solaris/AIX"
         Case 255 : Return "iOS/Cisco"
         Case Else : Return "Not defined"
      End Select
   End Function

   '-----------------------------------------------------------------------------------------------
   ' GetHostNameFromIP
   ''' <summary>Returns the host name for a given IP address</summary>
   Public Function GetHostNameFromIP(targetAddr As UInteger) As String
      Try
         Dim ip As New IPAddress(BitConverter.GetBytes(targetAddr))
         Return Dns.GetHostEntry(ip).HostName
      Catch
         Return "Unknown"
      End Try
   End Function

   '-----------------------------------------------------------------------------------------------
   ' GetMACFromIP
   ''' <summary>Get MAC address from IP address using ARP request</summary>
   Public Function GetMACFromIP(targetAddr As UInteger) As String
      Dim macBytes(5) As Byte
      Dim macLen As UInteger = CUInt(macBytes.Length)

      ' ARP can't see beyond the local subnet or gateway
      If SendARP(targetAddr, 0, macBytes, macLen) = 0 Then
         Return String.Join("-", macBytes.Take(CInt(macLen)).Select(Function(b) b.ToString("X2")))
      End If
      Return "Unknown"
   End Function

   '-----------------------------------------------------------------------------------------------
   ' Parse one "OUI,Organization" csv line into the OUI table
   Private Sub AddOuiLine(line As String)
      Dim commaIdx = line.IndexOf(","c)
      If commaIdx <= 0 Then Exit Sub
      Dim assignment = line.Substring(0, commaIdx).Trim().ToUpperInvariant()
      If assignment = "ASSIGNMENT" Then Exit Sub ' skip header
      Dim orgName = line.Substring(commaIdx + 1).Trim().Trim(""""c) ' strip surrounding quotes, if present
      ouiTable(assignment) = orgName
   End Sub

   '-----------------------------------------------------------------------------------------------
   ' Load the OUI table from an external csv file
   Public Function LoadExternalOuiTable() As Integer
      Dim path = System.IO.Path.Combine(Application.StartupPath, "oui.csv")
      Try
         ouiTable.Clear()
         For Each line In File.ReadLines(path)
            AddOuiLine(line)
         Next
      Catch ex As FileNotFoundException
         Return -1
      Catch ex As Exception
         MessageBox.Show($"Could not load OUI table: {ex.Message}")
      End Try
      Return ouiTable.Count
   End Function

   '-----------------------------------------------------------------------------------------------
   ' Load the OUI table from an internal csv file
   Public Function LoadInternalOuiTable() As Integer
      Try
         Dim asm = System.Reflection.Assembly.GetExecutingAssembly()
         Dim resourceName = asm.GetManifestResourceNames().FirstOrDefault(Function(n) n.EndsWith("oui.csv", StringComparison.OrdinalIgnoreCase))

         If resourceName Is Nothing Then
            Return -1
         End If

         ouiTable.Clear()
         Using stream = asm.GetManifestResourceStream(resourceName)
            Using reader As New StreamReader(stream)
               Dim line = reader.ReadLine()
               While line IsNot Nothing
                  AddOuiLine(line)
                  line = reader.ReadLine()
               End While
            End Using
         End Using
      Catch ex As Exception
         MessageBox.Show($"Could not load OUI table: {ex.Message}")
      End Try
      Return ouiTable.Count
   End Function

   '-----------------------------------------------------------------------------------------------
   ' GetVendorFromMAC_Online
   ''' <summary>Get the vendor name from a MAC address using the IEEE OUI database (online).</summary>
   Public Async Function GetVendorFromMAC_Online(macAddr As String) As Task(Of String)
      If macAddr = "Unknown" OrElse String.IsNullOrEmpty(macAddr) Then Return "Unknown"

      Try
         Dim url = $"https://api.macvendors.com/{macAddr}"
         Dim response = Await httpClient.GetStringAsync(url)
         Return response
      Catch
         Return "Unknown"
      End Try
   End Function

   '-----------------------------------------------------------------------------------------------
   ' GetVendorFromMAC: Look up the vendor name from the OUI table (offline)
   Public Function GetVendorFromMAC(macAddr As String) As String
      If macAddr = "Unknown" OrElse String.IsNullOrEmpty(macAddr) Then Return "Unknown"

      Dim oui = macAddr.Replace("-", "").Replace(":", "").ToUpperInvariant()
      If oui.Length < 6 Then Return "Unknown"
      oui = oui.Substring(0, 6)
      Dim vendor As String = Nothing
      Return If(ouiTable.TryGetValue(oui, vendor), vendor, "Unknown")
   End Function

End Module
