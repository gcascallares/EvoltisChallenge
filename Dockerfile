FROM mcr.microsoft.com/dotnet/aspnet:6.0 AS base
WORKDIR /app
EXPOSE 80
EXPOSE 443

ENV DOTNET_ENVIRONMENT=""
ENV SERVER=""
ENV PORT=""
ENV DATABASE=""
ENV USERID=""
ENV PASSWORDDB=""

FROM mcr.microsoft.com/dotnet/sdk:6.0 AS build
WORKDIR /src
COPY ["Evoltis/WebUI/WebUI.csproj", "WebUI/"]
COPY ["Evoltis/Application/Application.csproj", "Application/"]
COPY ["Evoltis/Domain/Domain.csproj", "Domain/"]
COPY ["Evoltis/Infrastructure/Infrastructure.csproj", "Infrastructure/"]

RUN dotnet restore "WebUI/WebUI.csproj"
COPY . .
WORKDIR "/src/Evoltis/WebUI"
RUN dotnet build "WebUI.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "WebUI.csproj" -c Release -o /app/publish

FROM base AS final

WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "WebUI.dll"]