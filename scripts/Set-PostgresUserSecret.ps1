$projectPath = [System.IO.Path]::GetFullPath(
    (Join-Path $PSScriptRoot '..\src\NexoTurno.Web\NexoTurno.Web.csproj'))
$securePassword = Read-Host 'Contraseña local de PostgreSQL para admin' -AsSecureString
$passwordPointer = [IntPtr]::Zero

try {
    $passwordPointer = [Runtime.InteropServices.Marshal]::SecureStringToBSTR($securePassword)
    $password = [Runtime.InteropServices.Marshal]::PtrToStringBSTR($passwordPointer)
    $connectionString = "Host=127.0.0.1;Port=5432;Database=nexoturno;Username=admin;Password=$password"

    & dotnet user-secrets set --project $projectPath 'ConnectionStrings:Postgres' $connectionString
    if ($LASTEXITCODE -ne 0) {
        throw 'No se pudo guardar el secreto local de PostgreSQL.'
    }

    Write-Host 'Cadena de conexión guardada en User Secrets; no se escribió en el repositorio.'
}
finally {
    if ($passwordPointer -ne [IntPtr]::Zero) {
        [Runtime.InteropServices.Marshal]::ZeroFreeBSTR($passwordPointer)
    }

    if ($null -ne $securePassword) {
        $securePassword.Dispose()
    }

    $password = $null
    $connectionString = $null
}
