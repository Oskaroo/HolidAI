set -e
ROOT="$(cd "$(dirname "${BASH_SOURCE[0]}")/.." && pwd)"
cd "$ROOT"

SECRET="${1:-$JWT_SECRET}"
if [ -z "$SECRET" ]; then
  echo "Podaj secret jako argument lub ustaw JWT_SECRET"
  echo "  ./scripts/setup-jwt-secret.sh \"+yJu1hm4n/fpNJdfedsBF9S5m0R0oZjSMsoeV44dBE0=\""
  exit 1
fi

echo "Ustawiam Jwt:Secret w Identity.API..."
dotnet user-secrets set "Jwt:Secret" "$SECRET" --project src/Services/Identity/Identity.API

echo "Ustawiam Jwt:Secret w ApiGateway..."
dotnet user-secrets set "Jwt:Secret" "$SECRET" --project src/ApiGateways/HolidAI.ApiGateway

echo "Ustawiam Jwt:Secret w Offers.API..."
dotnet user-secrets set "Jwt:Secret" "$SECRET" --project src/Services/Offers/Offers.API

echo "Gotowe. Secret ustawiony we wszystkich projektach."
