# Non-interactive default entrypoint for the autonomous backlog loop (Claude, headless).
#
# Existing usage still works:
#   powershell -ExecutionPolicy Bypass -File .agents/scripts/run-backlog-loop.ps1
#
# For Codex/Gemini or an interactive provider menu, use run-backlog-loop.bat.

[CmdletBinding()]
param(
    [int]$MaxIterations = 100,
    [string]$LogDir = "logs/backlog-loop",
    [AllowEmptyString()]
    [string]$Model = "opus",
    [switch]$NoSkipPermissions
)

$coreArgs = @{
    Provider = "claude"
    MaxIterations = $MaxIterations
    LogDir = $LogDir
    Model = $Model
}

if ($NoSkipPermissions) {
    $coreArgs.NoSkipPermissions = $true
}

& "$PSScriptRoot\run-backlog-loop-core.ps1" @coreArgs
exit $LASTEXITCODE
