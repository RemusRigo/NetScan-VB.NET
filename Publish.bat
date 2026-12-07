color 02

dotnet publish NetScan/NetScan.vbproj -f net48 -c Release -p:Platform=x86 -p:DebugType=None -o "bin\Publish\net4.8 x86"
dotnet publish NetScan/NetScan.vbproj -f net48 -c Release -p:Platform=x64 -p:DebugType=None -o "bin\Publish\net4.8 x64"

dotnet publish NetScan/NetScan.vbproj -f net8.0-windows -c Release -r win-x86 -p:Platform=x86 --self-contained true -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true -p:DebugType=None -o "bin\Publish\net8.0 x86"
dotnet publish NetScan/NetScan.vbproj -f net8.0-windows -c Release -r win-x64 -p:Platform=x64 --self-contained true -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true -p:DebugType=None -o "bin\Publish\net8.0 x64"

dotnet publish NetScan/NetScan.vbproj -f net10.0-windows -c Release -r win-x86 -p:Platform=x86 --self-contained true -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true -p:DebugType=None -o "bin\Publish\net10.0 x86"
dotnet publish NetScan/NetScan.vbproj -f net10.0-windows -c Release -r win-x64 -p:Platform=x64 --self-contained true -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true -p:DebugType=None -o "bin\Publish\net10.0 x64"

timeout 7
