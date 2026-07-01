# =============================================================================
# DOCKERFILE — HotelManagement.Auth.Api
# =============================================================================
# Dockerfile la file chua cac chi dan de Docker BUILD ra mot IMAGE.
# Moi quan he:
#   Dockerfile (cong thuc) → docker build → Image (san pham)
#   Image (ban mau)        → docker run   → Container (dang chay that)
#
# File nay dung ky thuat MULTI-STAGE BUILD (nhieu FROM):
#   Muc dich: Image production chi chua Runtime (nhe), khong co SDK (nang).
#   Ket qua:  Image nho hon 3-4 lan, bao mat hon, deploy nhanh hon.
#
# 4 stage:
#   Stage 1 - base    : Chon image nen (chi co Runtime, nhe ~200MB)
#   Stage 2 - build   : Dung SDK (~700MB) de compile source code
#   Stage 3 - publish : Tao bo file toi gian (chi DLL) de chay ung dung
#   Stage 4 - final   : Copy DLL vao image nen → image cuoi rat nho
# =============================================================================

# ── STAGE 1: base ─────────────────────────────────────────────────────────────
# Image nen: chi co ASP.NET Runtime (~200MB), KHONG co SDK.
# Day la "nen" (base) cho image production cuoi cung.
# Se duoc dung lai o Stage 4 (final) — nen image cuoi rat nho.
FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS base

# WORKDIR: Dat thu muc lam viec ben trong container la /app
WORKDIR /app

# EXPOSE: Khai bao cac port ung dung lang nghe ben trong container
# (Day chi la thong bao, Docker Compose se map port nay ra may that qua "ports:")
EXPOSE 8080
EXPOSE 8081

# ── STAGE 2: build ────────────────────────────────────────────────────────────
# Image SDK day du (~700MB) — chi dung de COMPILE code, KHONG dua vao image cuoi.
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build

WORKDIR /src

# Buoc 1: Copy file .csproj TRUOC khi copy source code.
# Muc dich: Toi uu Docker LAYER CACHE.
#   → Docker build theo tung lop (layer). Neu .csproj khong thay doi,
#     Docker dung lai layer "dotnet restore" da cache → khong tai lai NuGet packages
#     → Build nhanh hon rat nhieu.
#   → Neu copy toan bo code truoc: bat ky thay doi nho nao trong code
#     cung khien Docker chay lai restore (rat cham).
COPY ["1. Core/HotelManagement.Domain/HotelManagement.Domain.csproj", "1. Core/HotelManagement.Domain/"]
COPY ["1. Core/HotelManagement.Application/HotelManagement.Application.csproj", "1. Core/HotelManagement.Application/"]
COPY ["2. Infrastructure/HotelManagement.Infrastructure/HotelManagement.Infrastructure.csproj", "2. Infrastructure/HotelManagement.Infrastructure/"]
COPY ["3. Presentation/HotelManagement.Auth.Api/HotelManagement.Auth.Api.csproj", "3. Presentation/HotelManagement.Auth.Api/"]

# Buoc 2: Restore NuGet packages (tuong duong "npm install" trong Node.js)
# Chi chay lai khi file .csproj thay doi → cache hieu qua
RUN dotnet restore "3. Presentation/HotelManagement.Auth.Api/HotelManagement.Auth.Api.csproj"

# Buoc 3: Copy toan bo source code vao container (sau khi da restore xong)
COPY . .

# Buoc 4: Chuyen den thu muc chua project can build
WORKDIR "/src/3. Presentation/HotelManagement.Auth.Api"

# Buoc 5: Build project o che do Release → tao ra file DLL
RUN dotnet build "HotelManagement.Auth.Api.csproj" -c Release -o /app/build

# ── STAGE 3: publish ──────────────────────────────────────────────────────────
# Tao ra bo file toi gian (chi cac DLL can thiet) de chay ung dung.
# /p:UseAppHost=false → Khong tao file .exe native (container chay Linux,
#   ung dung duoc chay bang lenh "dotnet <dll>", khong can .exe cua Windows).
FROM build AS publish
RUN dotnet publish "HotelManagement.Auth.Api.csproj" -c Release -o /app/publish /p:UseAppHost=false

# ── STAGE 4: final ────────────────────────────────────────────────────────────
# Su dung lai image nen tu Stage 1 (chi co Runtime ~200MB, KHONG co SDK).
# Chi copy DLL tu Stage 3 (publish) vao → image cuoi rat nho va bao mat
# (khong lo source code, khong co build tools, khong co SDK).
FROM base AS final

WORKDIR /app

# Copy ket qua tu stage "publish" vao thu muc hien tai cua image cuoi
COPY --from=publish /app/publish .

# ENTRYPOINT: Lenh chay khi container khoi dong
# "docker run" se tu dong thuc hien lenh nay
ENTRYPOINT ["dotnet", "HotelManagement.Auth.Api.dll"]

