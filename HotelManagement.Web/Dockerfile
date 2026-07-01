# =============================================================================
# DOCKERFILE — HotelManagement.Web (Giao dien MVC)
# =============================================================================
# Dockerfile (cong thuc) → docker build → Image (san pham / ban mau)
# Image (ban mau)        → docker run   → Container (dang chay that)
#
# Web App la giao dien quan tri dung ASP.NET MVC (Razor Views).
# Day la project don gian hon (khong co kien truc phan tang Domain/Infrastructure)
# nen chi can copy 1 file .csproj.
#
# Ky thuat MULTI-STAGE BUILD: 4 stage de image nho, bao mat:
#   Stage 1 - base    : Image nen chi co Runtime (~200MB)
#   Stage 2 - build   : Dung SDK (~700MB) compile code
#   Stage 3 - publish : Tao bo DLL toi gian
#   Stage 4 - final   : Copy DLL vao image nen → image cuoi rat nho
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
# Neu chi sua code (Views, Controllers...) ma khong doi .csproj,
# Docker dung lai cache "dotnet restore" → khong tai lai NuGet → build nhanh.
COPY ["HotelManagement.Web.csproj", "."]

# Buoc 2: Restore NuGet packages (cai thu vien)
RUN dotnet restore "HotelManagement.Web.csproj"

# Buoc 3: Copy toan bo source code (Views, Controllers, Models, wwwroot...)
COPY . .

# Buoc 4: Build project o che do Release
RUN dotnet build "HotelManagement.Web.csproj" -c Release -o /app/build

# ── STAGE 3: publish ──────────────────────────────────────────────────────────
# Tao bo file toi gian (DLL + static files: CSS, JS, images) de chay ung dung.
FROM build AS publish
RUN dotnet publish "HotelManagement.Web.csproj" -c Release -o /app/publish /p:UseAppHost=false

# ── STAGE 4: final ────────────────────────────────────────────────────────────
# Dung lai image nen Stage 1 (Runtime nhe ~200MB, khong co SDK).
# Chi copy DLL va static files tu Stage 3 vao → image cuoi rat nho.
FROM base AS final

WORKDIR /app
COPY --from=publish /app/publish .

# ENTRYPOINT: Lenh chay khi container khoi dong
ENTRYPOINT ["dotnet", "HotelManagement.Web.dll"]

