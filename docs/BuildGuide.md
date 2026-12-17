# Final build
Open src/PhaseRelay.sln in Visual Studio and test the final revision first.

If necessary, run these commands from src:

    Unblock-File -Path ".\.config\dotnet-tools.json"
    dotnet tool restore
    dotnet build

Then publish from src:

    dotnet publish PhaseRelay/PhaseRelay.csproj -c Release -r win-x64 --self-contained true -o ../build/3Final/PhaseRelay

Zip the entire published directory:

    Compress-Archive -Path "../build/3Final/PhaseRelay/*" -DestinationPath "../build/3Final/PhaseRelay_Final.zip" -Force

Extract the ZIP into a separate location and verify PhaseRelay.exe opens. Preserve the ZIP, release notes, updated source and documentation. Do not remove the earlier POC and VS builds in GitHub. Submit the final commit URL and build archive as required.
