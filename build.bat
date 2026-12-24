cd /d "%~dp0"
color 02
dotnet restore

@timeout 3

dotnet build -f net48 -c Release -p:Platform=x64 -p:DebugType=None -p:DebugSymbols=false
dotnet build -f net48 -c Release -p:Platform=x86 -p:DebugType=None -p:DebugSymbols=false

dotnet build -f net8.0-windows -c Release -p:Platform=x64 -p:DebugType=None -p:DebugSymbols=false
dotnet build -f net8.0-windows -c Release -p:Platform=x86 -p:DebugType=None -p:DebugSymbols=false

dotnet build -f net10.0-windows -c Release -p:Platform=x64 -p:DebugType=None -p:DebugSymbols=false
dotnet build -f net10.0-windows -c Release -p:Platform=x86 -p:DebugType=None -p:DebugSymbols=false

for %%f in (*.md *.txt) do copy /Y "%%f" "bin\Release"

for %%v in (4.8 8.0 10.0) do (
    for %%a in (x64 x86) do (
        xcopy "Presets" "bin\Release\net%%v %%a\Presets" /E /I /H /Y
    )
)

@timeout 7