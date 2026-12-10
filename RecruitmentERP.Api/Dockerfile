FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 8080

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY ["RecruitmentERP.Api/RecruitmentERP.Api.csproj", "RecruitmentERP.Api/"]
COPY ["RecruitmentERP.Application/RecruitmentERP.Application.csproj", "RecruitmentERP.Application/"]
COPY ["RecruitmentERP.Domain/RecruitmentERP.Domain.csproj", "RecruitmentERP.Domain/"]
COPY ["RecruitmentERP.Infrastructure/RecruitmentERP.Infrastructure.csproj", "RecruitmentERP.Infrastructure/"]
RUN dotnet restore "RecruitmentERP.Api/RecruitmentERP.Api.csproj"
COPY . .
WORKDIR "/src/RecruitmentERP.Api"
RUN dotnet build "RecruitmentERP.Api.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "RecruitmentERP.Api.csproj" -c Release -o /app/publish

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "RecruitmentERP.Api.dll"]
