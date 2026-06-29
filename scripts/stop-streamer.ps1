param(
    [int]$ApiPort = 5088,
    [int]$FrontendPort = 5090
)

$ErrorActionPreference = "Stop"

$repoRoot = Resolve-Path (Join-Path $PSScriptRoot "..")
Set-Location $repoRoot

function Stop-PidFile {
    param([string]$Path)

    if (-not (Test-Path $Path)) {
        return
    }

    $processId = Get-Content $Path -ErrorAction SilentlyContinue
    if ($processId) {
        $process = Get-Process -Id $processId -ErrorAction SilentlyContinue
        if ($process) {
            Write-Host "Parando processo $processId registrado em $Path..."
            Stop-Process -Id $processId -Force -ErrorAction SilentlyContinue
        }
    }

    Remove-Item -LiteralPath $Path -Force -ErrorAction SilentlyContinue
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

Stop-PidFile -Path ".api.pid"
Stop-PidFile -Path ".frontend.pid"

Stop-PortProcess -Port $ApiPort
Stop-PortProcess -Port $FrontendPort

Write-Host "Servicos parados."
