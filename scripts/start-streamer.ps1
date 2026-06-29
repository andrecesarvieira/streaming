param(
    [int]$ApiPort = 5088,
    [int]$FrontendPort = 5090,
    [switch]$SkipTests
)

$ErrorActionPreference = "Stop"

$repoRoot = Resolve-Path (Join-Path $PSScriptRoot "..")
Set-Location $repoRoot

function Test-CommandExists {
    param([string]$Command)

    $null -ne (Get-Command $Command -ErrorAction SilentlyContinue)
}

function Stop-PortProcess {
    param([int]$Port)

    $connections = Get-NetTCPConnection -LocalPort $Port -State Listen -ErrorAction SilentlyContinue
    foreach ($connection in $connections) {
        $processId = $connection.OwningProcess
        if ($processId) {
            Write-Host "Parando processo na porta $Port (PID $processId)..."
            Stop-Process -Id $processId -Force -ErrorAction SilentlyContinue
        }
    }
}

if (-not (Test-CommandExists "dotnet")) {
    throw "O .NET SDK nao foi encontrado. Instale o .NET SDK antes de executar o projeto."
}

Write-Host "Restaurando dependencias..."
dotnet restore ".\Streamer.slnx"

if (Test-Path ".\dotnet-tools.json") {
    Write-Host "Restaurando ferramentas locais..."
    dotnet tool restore
}

if (-not $SkipTests) {
    Write-Host "Executando testes..."
    dotnet test ".\Streamer.slnx" --nologo
}

Stop-PortProcess -Port $ApiPort
Stop-PortProcess -Port $FrontendPort

Write-Host "Subindo API em http://localhost:$ApiPort ..."
$apiProcess = Start-Process `
    -FilePath "dotnet" `
    -ArgumentList @("run", "--project", "src/Streamer.Api/Streamer.Api.csproj", "--urls", "http://localhost:$ApiPort") `
    -WorkingDirectory $repoRoot `
    -RedirectStandardOutput ".api.log" `
    -RedirectStandardError ".api.err.log" `
    -PassThru `
    -WindowStyle Hidden

$apiProcess.Id | Set-Content ".api.pid"
Start-Sleep -Seconds 8

Write-Host "Subindo Frontend em http://localhost:$FrontendPort ..."
$frontendProcess = Start-Process `
    -FilePath "dotnet" `
    -ArgumentList @("run", "--project", "src/Streamer.Frontend/Streamer.Frontend.csproj", "--urls", "http://localhost:$FrontendPort") `
    -WorkingDirectory $repoRoot `
    -RedirectStandardOutput ".frontend.log" `
    -RedirectStandardError ".frontend.err.log" `
    -PassThru `
    -WindowStyle Hidden

$frontendProcess.Id | Set-Content ".frontend.pid"
Start-Sleep -Seconds 5

Write-Host ""
Write-Host "Servidores iniciados:"
Write-Host "API:      http://localhost:$ApiPort"
Write-Host "Frontend: http://localhost:$FrontendPort"
Write-Host ""
Write-Host "Usuario demo: aluno@demo.com"
Write-Host "Senha demo:   123456"
Write-Host ""
Write-Host "Logs:"
Write-Host ".api.log / .api.err.log"
Write-Host ".frontend.log / .frontend.err.log"
