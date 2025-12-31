# 1. Aşama: Build (Derleme)
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /app

# Proje dosyasını kopyala ve paketleri indir
COPY *.csproj ./
RUN dotnet restore

# Kalan dosyaları kopyala ve yayınla (Publish)
COPY . ./
RUN dotnet publish -c Release -o out

# 2. Aşama: Runtime (Çalıştırma - Daha küçük imaj)
FROM mcr.microsoft.com/dotnet/aspnet:8.0
WORKDIR /app
COPY --from=build /app/out .

# Uygulamayı başlat
ENTRYPOINT ["dotnet", "Proje3.dll"]
