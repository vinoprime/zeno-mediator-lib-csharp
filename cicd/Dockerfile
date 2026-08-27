FROM mcr.microsoft.com/dotnet/sdk:10.0-jammy

RUN apt-get update \
    && apt-get install -y dotnet-sdk-8.0 dotnet-sdk-9.0 \
    && rm -rf /var/lib/apt/lists/*
