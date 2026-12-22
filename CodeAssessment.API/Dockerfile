FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY CodeAssessment.slnx ./
COPY CodeAssessment.API/CodeAssessment.API.csproj CodeAssessment.API/
COPY CodeAssessment.Database/CodeAssessment.Database.csproj CodeAssessment.Database/
COPY CodeAssessment.Lib/CodeAssessment.Lib.csproj CodeAssessment.Lib/
RUN dotnet restore CodeAssessment.API/CodeAssessment.API.csproj
COPY CodeAssessment.API/ CodeAssessment.API/
COPY CodeAssessment.Database/ CodeAssessment.Database/
COPY CodeAssessment.Lib/ CodeAssessment.Lib/
RUN dotnet publish CodeAssessment.API/CodeAssessment.API.csproj -c Release -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app
ENV ASPNETCORE_URLS=http://+:5144
EXPOSE 5144
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "CodeAssessment.API.dll"]
