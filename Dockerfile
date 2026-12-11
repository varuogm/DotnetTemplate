FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS base
WORKDIR /app
EXPOSE 8080
RUN groupadd -r nonroot && useradd -r -g nonroot nonroot

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src/samples/employee-learning-api
COPY samples/employee-learning-api/ ./
RUN dotnet restore EmployeeLearning.slnx
RUN dotnet publish src/EmployeeLearning.WebApi/EmployeeLearning.WebApi.csproj \
    -c Release -o /app

FROM base AS final
WORKDIR /app
COPY --from=build /app .
RUN chown -R nonroot:nonroot /app
USER nonroot
ENV ASPNETCORE_URLS=http://+:8080
ENTRYPOINT ["dotnet", "EmployeeLearning.WebApi.dll"]