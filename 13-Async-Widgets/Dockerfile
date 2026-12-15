# Build the front end (JavaScript, CSS, Bootstrap, Font Awesome)
FROM node:22 AS assets
WORKDIR /assets
COPY package.json package-lock.json build.mjs ./
RUN npm ci
COPY wwwroot ./wwwroot
RUN npm run build

# Build the .NET app
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build-env
WORKDIR /App

# Copy everything
COPY . ./
# Use the freshly built front end
COPY --from=assets /assets/wwwroot ./wwwroot
# Restore as distinct layers
RUN dotnet restore
# Build and publish a release
RUN dotnet publish -c Release -o out

# Build runtime image
FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /App
COPY --from=build-env /App/out .
ENTRYPOINT ["dotnet", "13-Async-Widgets.dll"]
