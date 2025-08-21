# Build stage
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /app

# Copy everything to the container
COPY . . 

# Restore dependencies and publish the app
RUN dotnet restore CallCentreApi.csproj
RUN dotnet publish CallCentreApi.csproj -c Release -o /app/out

# Runtime stage
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app

# Copy the published app to the runtime image
COPY --from=build /app/out .

# Open the port used by your API
EXPOSE 4000

# Command to run the application
CMD ["dotnet", "CallCentreApi.dll"]
