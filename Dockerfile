FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY SkillSlot.csproj ./
RUN dotnet restore SkillSlot.csproj

COPY . ./
RUN dotnet publish SkillSlot.csproj -c Release -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app

COPY --from=build /app/publish ./

ENV ASPNETCORE_ENVIRONMENT=Production
ENV ASPNETCORE_FORWARDEDHEADERS_ENABLED=true

EXPOSE 10000
ENTRYPOINT ["sh", "-c", "exec dotnet SkillSlot.dll --urls http://0.0.0.0:${PORT:-10000}"]
