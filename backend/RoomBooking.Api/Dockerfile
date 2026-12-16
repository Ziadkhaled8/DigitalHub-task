FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY RoomBooking.Api.csproj ./
RUN dotnet restore RoomBooking.Api.csproj

COPY . ./
RUN dotnet publish RoomBooking.Api.csproj -c Release -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app

USER root
RUN mkdir -p /data && chown -R $APP_UID:$APP_UID /data
USER $APP_UID

COPY --from=build /app/publish ./

ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080

ENTRYPOINT ["dotnet", "RoomBooking.Api.dll"]
