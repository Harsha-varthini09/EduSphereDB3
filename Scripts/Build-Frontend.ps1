$ErrorActionPreference='Stop'
Push-Location "$PSScriptRoot/../EduSphereDB.Web"
try { npm.cmd install; if($LASTEXITCODE){throw 'npm install failed'}; npm.cmd run build; if($LASTEXITCODE){throw 'Frontend build failed'}; $target="$PSScriptRoot/../EduSphereDB.Api/wwwroot"; New-Item -ItemType Directory -Force $target | Out-Null; Copy-Item dist/* $target -Recurse -Force } finally { Pop-Location }
