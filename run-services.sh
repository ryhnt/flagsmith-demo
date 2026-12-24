#!/usr/bin/env bash
# Üç servisi başlatır:
#   OrderService   http://localhost:5001 (dashboard)
#   PaymentService http://localhost:5002 (mevcut ödeme servisi)
#   BillingService http://localhost:5003 (yeni ödeme servisi; order.use-billing-service ile devreye girer)
set -euo pipefail
cd "$(dirname "$0")"
set -a; . ./.env; set +a
export PATH="$HOME/.dotnet:$PATH" DOTNET_CLI_TELEMETRY_OPTOUT=1 DOTNET_NOLOGO=1

dotnet run --project src/PaymentService --urls http://localhost:5002 &
PAYMENT=$!
dotnet run --project src/BillingService --urls http://localhost:5003 &
BILLING=$!
trap 'kill $PAYMENT $BILLING 2>/dev/null' EXIT
dotnet run --project src/OrderService --urls http://localhost:5001
