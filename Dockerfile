FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY ["Task3.LeastCommonMultiple/Task3.LeastCommonMultiple.csproj", "Task3.LeastCommonMultiple/"]
RUN dotnet restore "Task3.LeastCommonMultiple/Task3.LeastCommonMultiple.csproj"

COPY . .
WORKDIR "/src/Task3.LeastCommonMultiple"
RUN dotnet publish "Task3.LeastCommonMultiple.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app

COPY --from=build /app/publish .

ENV ASPNETCORE_URLS=http://+:3000
EXPOSE 3000

ENTRYPOINT ["dotnet", "Task3.LeastCommonMultiple.dll"]