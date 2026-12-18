#!/usr/bin/env bash
# Run only against a disposable development database.
set -u
BASE=${BASE:-http://localhost:5209/api}
for cmd in curl jq; do command -v "$cmd" >/dev/null || { echo "Missing $cmd"; exit 1; }; done
[[ ${1:-} == --dev ]] || { echo "Usage: bash test-crud.sh --dev (development DB only)"; exit 2; }
TMP=$(mktemp -d)
trap 'rm -rf "$TMP"' EXIT
PASS=0; FAIL=0; TAG="CRUD-$(date +%s)-$$"
request() {
  local method=$1 url=$2
  shift 2
  HTTP=$(curl -sS --connect-timeout 5 --max-time 30 -o "$TMP/body" -w '%{http_code}' -X "$method" "$url" "$@") || HTTP=000
}
check() {
  local label=$1 expected=$2
  if [[ $HTTP == "$expected" ]]; then echo "  PASS $label ($HTTP)"; ((PASS+=1)); return 0; fi
  echo "  FAIL $label (expected $expected, got $HTTP)"; head -c 1200 "$TMP/body" 2>/dev/null; echo; ((FAIL+=1)); return 1
}
verify() {
  if jq -e --arg name "$1" --argjson id "$2" '.name == $name and .id == $id' "$TMP/body" >/dev/null; then echo '  PASS record contents'; ((PASS+=1)); else echo '  FAIL record contents'; ((FAIL+=1)); fi
}
test_resource() {
  local resource=$1 payload=$2 id name updated
  name="$TAG-$resource"; updated="$name-updated"
  payload=$(jq -c --arg name "$name" '.name=$name' <<<"$payload")
  echo "=== $resource ==="
  request GET "$BASE/$resource"; check LIST 200 || :
  request POST "$BASE/$resource" -H 'Content-Type: application/json' -d "$payload"
  check CREATE 201 || return 0
  id=$(jq -er '.id | select(type=="number" and .>0 and .==floor)' "$TMP/body") || { echo "  FAIL missing generated ID; inspect test record $name manually"; ((FAIL+=1)); return 0; }
  request GET "$BASE/$resource/$id"
  if check READ 200; then verify "$name" "$id"; fi
  # Never modify or delete a record unless its identity is confirmed.
  if [[ $HTTP != 200 ]] || ! jq -e --arg name "$name" --argjson id "$id" '.name==$name and .id==$id' "$TMP/body" >/dev/null; then echo "  Cleanup skipped: identity unconfirmed ($resource/$id)"; return 0; fi
  payload=$(jq -c --arg name "$updated" '.name=$name' <<<"$payload")
  request PUT "$BASE/$resource/$id" -H 'Content-Type: application/json' -d "$payload"; check UPDATE 204 || :
  request GET "$BASE/$resource/$id"; if check READ_AFTER_UPDATE 200; then verify "$updated" "$id"; fi
  if [[ $HTTP != 200 ]] || ! jq -e --arg a "$name" --arg b "$updated" --argjson id "$id" '.id==$id and (.name==$a or .name==$b)' "$TMP/body" >/dev/null; then echo "  Cleanup skipped: identity unconfirmed ($resource/$id)"; ((FAIL+=1)); return 0; fi
  request DELETE "$BASE/$resource/$id"; check DELETE 204 || :
  request GET "$BASE/$resource/$id"; check READ_AFTER_DELETE 404 || echo "  Inspect leftover record $resource/$id"
}
# Fixture IDs are placeholders; edit these payloads for your development data.
test_resource amenities '{"ownerId":1,"userId":1,"name":"Test","status":true,"type":1,"level":1,"agroup":"Test","sortOrder":1,"icon":"Test","frName":"Test","website":false,"sellSheet":false,"email":false,"filterable":false,"editOrder":1,"deprecated":false,"options":"Test"}'
test_resource inventory '{"ownerId":1,"userId":1,"name":"Test","status":true,"basePrice":1,"qboItemId":1,"productType":1,"regionId":1,"propertyId":1,"suiteId":1,"startDate":"2026-12-17T12:00:00","endDate":"2026-12-18T12:00:00","taxable":false,"description":"Test","cityId":1}'
test_resource suites '{"ownerId":1,"userId":1,"name":"Test","bedrooms":1,"bathrooms":1,"sqft":1,"superintendentId":1,"phone":"Test","wifi":"Test","accessCode":"Test","mailbox":"Test","parkingNotes":"Test","storageNotes":"Test","guestRegistration":false,"guestLink":"Test","code":"TEST","status":true,"statusId":1,"accountingNotes":"Test","alliance":false}'
test_resource assignments '{"ownerId":1,"userId":1,"status":true,"name":"Test","activityStatus":"Pending","dueDate":"2026-12-17T12:00:00","comments":"Test","housekeepingType":1,"suiteId":1,"reservationId":null,"housekeeperId":null}'
test_resource properties '{"ownerId":1,"userId":1,"name":"Test","status":true,"regionId":1,"cityId":1,"street":"Test","postalCode":"K1A 0B1","latitude":1,"longitude":1,"propertyCode":"TEST","webpublished":false,"webindexed":false,"weburl":"Test","assignedGsm":1,"assignedHousekeeper":1,"propertyManager":1,"assignedGem":1,"has0bed":false,"has1bed":false,"has2bed":false,"has3bed":false,"has4bed":false,"has5bed":false,"has6bed":false,"rate0bed":1,"rate1bed":1,"rate2bed":1,"rate3bed":1,"rate4bed":1,"rate5bed":1,"rate6bed":1,"bathcount":1,"minStayLength":1,"alliance":false,"contractrateexclude":false}'
test_resource cases '{"ownerId":1,"userId":1,"name":"Test","status":true,"regionId":1,"verifier":1,"caseStatusId":1,"casePriorityId":1,"subjectId":1,"caseDescription":"Test","blocking":false,"startBlock":"2026-12-17T12:00:00","endBlock":"2026-12-18T12:00:00","propertyId":1,"suiteId":1,"caseSourceId":1}'
test_resource lookups '{"type":"Test","name":"Test","sortOrder":1,"active":"true"}'
printf "\nPassed: %s | Failed: %s\n" "$PASS" "$FAIL"
(( FAIL == 0 ))
