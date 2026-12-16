# Build guide
Open src/PhaseRelay.sln and build/run using Visual Studio. Restore the MonoGame MGCB local tool from src if necessary using dotnet tool restore. If the content pipeline reports a missing runtime, install the required supported .NET runtime or use the MonoGame version already configured by your course.

To publish a Windows release from the repository root:

    dotnet publish src/PhaseRelay/PhaseRelay.csproj -c Release -r win-x64 --self-contained true -o PublishTemp

Zip the contents of PublishTemp, test from an extracted copy, and place the ZIP under build/1POC or build/2VS as appropriate. Keep any actual POC build and release notes when moving to the vertical slice.
