# =============================================================================
# DOCKERFILE — HotelManagement.Gateway (API Gateway - YARP)
# =============================================================================
# Dockerfile (cong thuc) → docker build → Image (san pham / ban mau)
# Image (ban mau)        → docker run   → Container (dang chay that)
#
# Gateway la diem vao duy nhat cho tat ca API request:
#   Client → gateway:5109 → (auth-api | booking-api | report-api)
#
# Ky thuat MULTI-STAGE BUILD: dung 4 stage de image production nho, bao mat:
#   Stage 1 - base    : Image nen chi co Runtime (~200MB)
#   Stage 2 - build   : Dung SDK (~700MB) compile code
#   Stage 3 - publish : Tao bo DLL toi gian
#   Stage 4 - final   : Copy DLL vao image nen → image cuoi rat nho
#
# Luu y: Gateway chi can csproj cua chinh no (khong phu thuoc Domain/Application)
# =============================================================================

# ── STAGE 1: base ─────────────────────────────────────────────────────────────
# Image nen: chi co ASP.NET Runtime (~200MB), KHONG co SDK.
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
# Gateway chi co 1 project (khong co Domain/Application/Infrastructure)
# → chi can copy 1 file .csproj
COPY ["3. Presentation/HotelManagement.Gateway/HotelManagement.Gateway.csproj", "3. Presentation/HotelManagement.Gateway/"]

# Buoc 2: Restore NuGet packages (cai thu vien)
RUN dotnet restore "3. Presentation/HotelManagement.Gateway/HotelManagement.Gateway.csproj"

# Buoc 3: Copy toan bo source code, roi build
COPY . .
WORKDIR "/src/3. Presentation/HotelManagement.Gateway"
RUN dotnet build "HotelManagement.Gateway.csproj" -c Release -o /app/build

# ── STAGE 3: publish ──────────────────────────────────────────────────────────
# Tao bo file toi gian (chi DLL) de chay ung dung.
FROM build AS publish
RUN dotnet publish "HotelManagement.Gateway.csproj" -c Release -o /app/publish /p:UseAppHost=false

# ── STAGE 4: final ────────────────────────────────────────────────────────────
# Dung lai image nen Stage 1 (Runtime nhe ~200MB, khong co SDK).
FROM base AS final

WORKDIR /app
COPY --from=publish /app/publish .

# ENTRYPOINT: Lenh chay khi container khoi dong
ENTRYPOINT ["dotnet", "HotelManagement.Gateway.dll"]

