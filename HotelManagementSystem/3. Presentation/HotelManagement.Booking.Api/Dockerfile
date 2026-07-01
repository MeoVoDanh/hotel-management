# =============================================================================
# DOCKERFILE — HotelManagement.Booking.Api
# =============================================================================
# Dockerfile (cong thuc) → docker build → Image (san pham / ban mau)
# Image (ban mau)        → docker run   → Container (dang chay that)
#
# Ky thuat MULTI-STAGE BUILD: dung 4 stage de image production nho, bao mat:
#   Stage 1 - base    : Image nen chi co Runtime (~200MB)
#   Stage 2 - build   : Dung SDK (~700MB) compile code
#   Stage 3 - publish : Tao bo DLL toi gian
#   Stage 4 - final   : Copy DLL vao image nen → image cuoi rat nho
# =============================================================================

# ── STAGE 1: base ─────────────────────────────────────────────────────────────
# Image nen: chi co ASP.NET Runtime (~200MB), KHONG co SDK.
# Se duoc dung lai o Stage 4 → image cuoi khong chua SDK.
FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS base

# WORKDIR: Dat thu muc lam viec ben trong container
WORKDIR /app

# EXPOSE: Khai bao port ung dung lang nghe (Docker Compose se map ra may that)
EXPOSE 8080
EXPOSE 8081

# ── STAGE 2: build ────────────────────────────────────────────────────────────
# Image SDK day du (~700MB) — chi de compile, KHONG dua vao image cuoi.
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build

WORKDIR /src

# Buoc 1: Copy .csproj TRUOC — ky thuat toi uu Docker Layer Cache.
# Neu chi sua code (khong doi .csproj), Docker dung lai cache restore
# → khong tai lai NuGet packages → build nhanh hon rat nhieu.
COPY ["1. Core/HotelManagement.Domain/HotelManagement.Domain.csproj", "1. Core/HotelManagement.Domain/"]
COPY ["1. Core/HotelManagement.Application/HotelManagement.Application.csproj", "1. Core/HotelManagement.Application/"]
COPY ["2. Infrastructure/HotelManagement.Infrastructure/HotelManagement.Infrastructure.csproj", "2. Infrastructure/HotelManagement.Infrastructure/"]
COPY ["3. Presentation/HotelManagement.Booking.Api/HotelManagement.Booking.Api.csproj", "3. Presentation/HotelManagement.Booking.Api/"]

# Buoc 2: Restore NuGet packages (cai thu vien — tuong duong npm install)
RUN dotnet restore "3. Presentation/HotelManagement.Booking.Api/HotelManagement.Booking.Api.csproj"

# Buoc 3: Copy toan bo source code, roi build
COPY . .
WORKDIR "/src/3. Presentation/HotelManagement.Booking.Api"
RUN dotnet build "HotelManagement.Booking.Api.csproj" -c Release -o /app/build

# ── STAGE 3: publish ──────────────────────────────────────────────────────────
# Tao bo file toi gian (chi DLL) de chay ung dung.
# /p:UseAppHost=false → Khong tao .exe native (container Linux dung "dotnet <dll>")
FROM build AS publish
RUN dotnet publish "HotelManagement.Booking.Api.csproj" -c Release -o /app/publish /p:UseAppHost=false

# ── STAGE 4: final ────────────────────────────────────────────────────────────
# Dung lai image nen Stage 1 (Runtime nhe ~200MB, khong co SDK).
# Chi copy DLL tu Stage 3 vao → image cuoi rat nho, khong lo source code.
FROM base AS final

WORKDIR /app
COPY --from=publish /app/publish .

# ENTRYPOINT: Lenh chay khi container khoi dong (tuong duong "docker run")
ENTRYPOINT ["dotnet", "HotelManagement.Booking.Api.dll"]

