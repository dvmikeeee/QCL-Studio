# Build ModelViewerNative.exe
$ErrorActionPreference = "Stop"
$csc = "C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe"
if (!(Test-Path $csc)) { throw "C# compiler not found: $csc" }
& $csc /nologo /target:winexe /optimize+ `
  /out:ModelViewerNative.exe `
  /r:System.dll /r:System.Drawing.dll /r:System.Windows.Forms.dll `
  /win32icon:ModelViewerNative.ico src\ModelViewerNative.cs
if ($LASTEXITCODE -ne 0) { throw "Build failed ($LASTEXITCODE)" }
$v = (Get-Item ModelViewerNative.exe).VersionInfo
Write-Host ("Built {0} v{1} ({2})" -f $v.ProductName, $v.ProductVersion, $v.LegalCopyright)
