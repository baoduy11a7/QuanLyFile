# Stage 1: Build
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY ["InvoiceManager/InvoiceManager.csproj", "InvoiceManager/"]
RUN dotnet restore "InvoiceManager/InvoiceManager.csproj"

COPY InvoiceManager/ InvoiceManager/
WORKDIR "/src/InvoiceManager"
RUN dotnet publish "InvoiceManager.csproj" -c Release -o /app/publish /p:UseAppHost=false

# Stage 2: Runtime
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app

# Cài đặt thư viện font cho QuestPDF/ClosedXML và Chromium cho render PDF/Headless Agent
RUN apt-get update && apt-get install -y --no-install-recommends \
    curl \
    ca-certificates \
    libfontconfig1 \
    fonts-dejavu-core \
    chromium \
    && rm -rf /var/lib/apt/lists/*

# Cài đặt Node.js 22 LTS cho gdt_agent.js (puppeteer-core)
RUN curl -fsSL https://deb.nodesource.com/setup_22.x | bash - \
    && apt-get install -y --no-install-recommends nodejs \
    && rm -rf /var/lib/apt/lists/*

ENV CHROME_PATH=/usr/bin/chromium
ENV PUPPETEER_SKIP_CHROMIUM_DOWNLOAD=true
ENV RENDER=true
ENV ASPNETCORE_ENVIRONMENT=Production

# Cài đặt dependencies cho tools/gdt_agent.js
RUN mkdir -p /app/tools /app/App_Data/RawFiles /app/App_Data/WatchFolder /app/logs
COPY InvoiceManager/tools/package.json /app/tools/
RUN cd /app/tools && npm install --omit=dev
COPY InvoiceManager/tools/gdt_agent.js /app/tools/
COPY InvoiceManager/tools/auto_captcha_solver.py /app/tools/

COPY --from=build /app/publish .

EXPOSE 10000
ENTRYPOINT ["sh", "-c", "exec dotnet InvoiceManager.dll --urls http://0.0.0.0:${PORT:-10000}"]
