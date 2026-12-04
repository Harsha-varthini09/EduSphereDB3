$ErrorActionPreference='Stop'
Push-Location "$PSScriptRoot/.."
try { dotnet test EduSphereDB.Tests/EduSphereDB.Tests.csproj --logger 'trx;LogFileName=backend.trx'; if($LASTEXITCODE){throw 'Backend tests failed'}; Push-Location EduSphereDB.Web; try { npm.cmd run coverage; if($LASTEXITCODE){throw 'Frontend tests failed'} } finally { Pop-Location } } finally { Pop-Location }
