#!/usr/bin/env bash
# Flagsmith'te organizasyonu, projeyi, ortamı, flag'leri ve segmentleri API ile oluşturur.
# "Demo" organizasyonu varsa onu kullanır. Sonunda server-side anahtarı Secret Manager'a (ya da .env'e) yazar.
set -euo pipefail
cd "$(dirname "$0")"
set -a; . ./.env; set +a
API=http://localhost:8000/api/v1

TOKEN=$(curl -fs -X POST $API/auth/login/ -H 'Content-Type: application/json' \
  -d "{\"email\":\"$FLAGSMITH_ADMIN_EMAIL\",\"password\":\"$FLAGSMITH_ADMIN_PASSWORD\"}" | jq -r .key)
H=(-H "Authorization: Token $TOKEN" -H 'Content-Type: application/json')
post() { curl -fs -X POST "${H[@]}" "$API/$1" -d "$2"; }

ORG=$(curl -fs "${H[@]}" $API/organisations/ | jq -r '.results[] | select(.name=="Demo") | .id' | head -1)
[ -n "$ORG" ] || ORG=$(post organisations/ '{"name":"Demo"}' | jq -r .id)
PROJECT=$(post projects/ "{\"name\":\"Commerce\",\"organisation\":$ORG}" | jq -r .id)
ENV_KEY=$(post environments/ "{\"name\":\"Development\",\"project\":$PROJECT}" | jq -r .api_key)

# Flag'ler: service.feature isimlendirmesi, hepsi kapalı başlar
post projects/$PROJECT/features/ '{"name":"order.new-checkout","description":"OrderService: new checkout flow","default_enabled":false}' >/dev/null
post projects/$PROJECT/features/ '{"name":"order.use-billing-service","description":"OrderService: route payments to BillingService instead of PaymentService","default_enabled":false}' >/dev/null
post projects/$PROJECT/features/ '{"name":"payment.new-provider","description":"PaymentService: new payment provider","default_enabled":false}' >/dev/null
post projects/$PROJECT/features/ '{"name":"payment.commission-rate","description":"Remote config: commission rate (%)","default_enabled":true,"initial_value":"2.5"}' >/dev/null

# Segmentler: panelden flag'lere override olarak bağlanacak
post projects/$PROJECT/segments/ "{\"name\":\"rollout-20-percent\",\"project\":$PROJECT,\"rules\":[{\"type\":\"ALL\",\"rules\":[{\"type\":\"ANY\",\"rules\":[],\"conditions\":[{\"operator\":\"PERCENTAGE_SPLIT\",\"property\":null,\"value\":\"20\"}]}],\"conditions\":[]}]}" >/dev/null
post projects/$PROJECT/segments/ "{\"name\":\"pro-plan\",\"project\":$PROJECT,\"rules\":[{\"type\":\"ALL\",\"rules\":[{\"type\":\"ANY\",\"rules\":[],\"conditions\":[{\"operator\":\"EQUAL\",\"property\":\"plan\",\"value\":\"pro\"}]}],\"conditions\":[]}]}" >/dev/null

# Local evaluation için server-side anahtar
SERVER_KEY=$(post environments/$ENV_KEY/api-keys/ '{"name":"services"}' | jq -r .key)

# GOOGLE_CLOUD_PROJECT tanımlıysa anahtar Secret Manager'a yeni sürüm olarak yazılır, değilse .env'e.
if [ -n "${GOOGLE_CLOUD_PROJECT:-}" ]; then
  printf '%s' "$SERVER_KEY" | "$HOME/google-cloud-sdk/bin/gcloud" secrets versions add flagsmith-server-key \
    --project "$GOOGLE_CLOUD_PROJECT" --data-file=- >/dev/null
  TARGET="Secret Manager (flagsmith-server-key)"
else
  grep -v '^FLAGSMITH_SERVER_KEY=' .env > .env.tmp && mv .env.tmp .env
  echo "FLAGSMITH_SERVER_KEY=$SERVER_KEY" >> .env
  TARGET=".env"
fi

echo "Ready: project=$PROJECT environment=$ENV_KEY (server key written to $TARGET)"
