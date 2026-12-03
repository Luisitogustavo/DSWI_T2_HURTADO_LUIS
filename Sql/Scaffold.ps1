param([string]$Servidor = '.\SQLEXPRESS')
$ErrorActionPreference = 'Stop'
Push-Location (Split-Path $PSScriptRoot -Parent)
try {
    $n = 'DSWI_T2_HURTADO_LUIS'
    sqlcmd -S $Servidor -E -C -b -f 65001 -i Sql/Academica.sql
    if ($LASTEXITCODE) { throw 'No se pudo preparar la base.' }
    dotnet build "$n.csproj"
    if ($LASTEXITCODE) { throw 'No se pudo compilar.' }
    $paquetes = if ($env:NUGET_PACKAGES) { $env:NUGET_PACKAGES } else { Join-Path $env:USERPROFILE '.nuget\packages' }
    $ef = Join-Path $paquetes 'microsoft.entityframeworkcore.tools\10.0.0\tools\net10.0\any\ef.dll'
    $bin = "bin/Debug/net10.0/$n"
    $conexion = "Server=$Servidor;Database=$n;Integrated Security=True;TrustServerCertificate=True"
    dotnet exec --depsfile "$bin.deps.json" --runtimeconfig "$bin.runtimeconfig.json" --additionalprobingpath $paquetes $ef dbcontext scaffold $conexion Microsoft.EntityFrameworkCore.SqlServer --assembly "$bin.dll" --startup-assembly "$bin.dll" --project "$n.csproj" --startup-project "$n.csproj" --project-dir "$pwd" --root-namespace $n --output-dir Models --context-dir Data --context AcademicaContext --no-onconfiguring --nullable --force
    if ($LASTEXITCODE) { throw 'No se pudo extraer el modelo de SQL Server.' }
    dotnet build "$n.csproj"
    if ($LASTEXITCODE) { throw 'No se pudo compilar el modelo extraído.' }
} finally { Pop-Location }
