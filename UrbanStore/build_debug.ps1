$OutputEncoding = [System.Text.Encoding]::ASCII
dotnet build -clp:ErrorsOnly > build_ascii.log
Type build_ascii.log
