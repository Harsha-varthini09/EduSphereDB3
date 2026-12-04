param([Parameter(Mandatory=$true)][string]$ConnectionString)
$ErrorActionPreference='Stop'
Push-Location "$PSScriptRoot/../EduSphereDB.Api"
try { dotnet ef dbcontext scaffold $ConnectionString Microsoft.EntityFrameworkCore.SqlServer --context AppDb --output-dir Models --namespace EduSphereDB.Api.Models --context-namespace EduSphereDB.Api.Models --no-onconfiguring --force; if($LASTEXITCODE){throw 'Scaffolding failed'} } finally { Pop-Location }
