# ─────────────────────────────────────────────────────────────────────────────
# Stage 1 – Restore & Build
# ─────────────────────────────────────────────────────────────────────────────
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# Copy solution-level project files first so Docker layer-caching kicks in
COPY OrderRouter.sln .
COPY src/OrderRouter.Api/OrderRouter.Api.csproj src/OrderRouter.Api/
COPY src/OrderRouter.Application/OrderRouter.Application.csproj src/OrderRouter.Application/
COPY src/OrderRouter.Domain/OrderRouter.Domain.csproj src/OrderRouter.Domain/
COPY src/OrderRouter.Infrastructure/OrderRouter.Infrastructure.csproj src/OrderRouter.Infrastructure/

# Restore all projects
RUN dotnet restore OrderRouter.sln

# Copy the rest of the source code
COPY src/ src/

# Publish the web-host project
RUN dotnet publish src/OrderRouter.Api/OrderRouter.Api.csproj \
    --configuration Release \
    --no-restore \
    --output /app/publish

# ─────────────────────────────────────────────────────────────────────────────
# Stage 2 – Runtime image
# ─────────────────────────────────────────────────────────────────────────────
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app

# Copy the published output from the build stage
COPY --from=build /app/publish .

# Copy the CSV data files
COPY data/ data/

# Environment overrides
ENV ASPNETCORE_ENVIRONMENT=Production
ENV ASPNETCORE_URLS=http://+:8080
ENV DataSource__SuppliersFilePath=data/suppliers.csv
ENV DataSource__ProductsFilePath=data/products.csv

EXPOSE 8080

ENTRYPOINT ["dotnet", "OrderRouter.Api.dll"]
