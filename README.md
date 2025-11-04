# VideoCatalogue
A simple .NET 8 app to list, upload and play video files.

## Build and Run
- Open the project by clicking the .sln file which located in VideoCatelogue folder (ie. not under the root folder) and open the solution in Visual Studio. 
- Restore any required NuGet packages
- Run Application in Visual Studio or via command

## Accesses
Access application from https://localhost:7036

Access Swagger from https://localhost:7036/swagger/index.html


## API Endpoints
- GET /api/Media
    - list all the .mp4 file in /wwwroot/media folder
- POST /api/Media
    - Allow selecting files from PC then upload and save to /wwwroot/media folder

## Packages
- Moq
- Swashbuckle.AspNetCore
- xunit
- xunit.runner.visualstudio

## Unit Tests
Unit tests are in the *VideoCatalogue.Tests* project
