param(
    [Parameter(Mandatory)]
    [string] $Sender
)

$ErrorActionPreference = 'Stop'
$project = Join-Path $PSScriptRoot 'TitanFitnessApi\TitanFitnessApi.csproj'
$address = [System.Net.Mail.MailAddress]::new($Sender)
$secret = Read-Host 'Gmail app password for sending Titan Fitness codes' -AsSecureString
try {
    $password = [System.Net.NetworkCredential]::new('', $secret).Password.Replace(' ', '')
    if ($password.Length -ne 16) { throw 'Use the 16-character Google app password.' }

    $settings = @{
        'Mail:Host' = 'smtp.gmail.com'
        'Mail:Port' = '587'
        'Mail:From' = $address.Address
        'Mail:User' = $address.Address
        'Mail:Password' = $password
    }
    $settings | ConvertTo-Json -Compress | dotnet user-secrets set --project $project
    if ($LASTEXITCODE -ne 0) { throw 'Saving mail settings failed.' }
}
finally {
    $secret.Dispose()
    Remove-Variable password, settings -ErrorAction SilentlyContinue
}
