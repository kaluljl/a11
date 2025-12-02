
Set objShell = CreateObject("WScript.Shell")
Set objFSO = CreateObject("Scripting.FileSystemObject")

' 查找.NET Framework的csc.exe
cscPath = ""
dotnetPaths = Array( _
    "C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe", _
    "C:\Windows\Microsoft.NET\Framework\v4.0.30319\csc.exe", _
    "C:\Program Files\dotnet\sdk\*\Roslyn\bincore\csc.exe", _
    "C:\Program Files (x86)\Microsoft Visual Studio\*\*\MSBuild\*\Bin\Roslyn\csc.exe" _
)

For Each path In dotnetPaths
    If objFSO.FileExists(path) Then
        cscPath = path
        Exit For
    End If
Next

If cscPath = "" Then
    ' 尝试通过PATH环境变量找到csc
    Set objExec = objShell.Exec("where csc.exe")
    Do While Not objExec.StdOut.AtEndOfStream
        cscPath = Trim(objExec.StdOut.ReadLine())
        If objFSO.FileExists(cscPath) Then Exit Do
    Loop
End If

If cscPath <> "" Then
    ' 编译C#代码
    csFile = objFSO.GetParentFolderName(WScript.ScriptFullName) & "\HotkeyService.cs"
    exeFile = objFSO.GetParentFolderName(WScript.ScriptFullName) & "\HotkeyService.exe"
    
    cmd = """" & cscPath & """" & " /target:winexe /reference:System.Drawing.dll /reference:System.Windows.Forms.dll """" & csFile & """" /out:"""" & exeFile & """"
    
    Set objExec = objShell.Exec(cmd)
    objExec.StdIn.Close
    
    Do While objExec.Status = 0
        WScript.Sleep 100
    Loop
    
    If objFSO.FileExists(exeFile) Then
        WScript.Echo "Compilation successful: " & exeFile
    Else
        WScript.Echo "Compilation failed"
    End If
Else
    WScript.Echo "C# compiler not found"
End If
