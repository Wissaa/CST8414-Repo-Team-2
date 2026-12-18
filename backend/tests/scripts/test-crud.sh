#!/usr/bin/env bash
set -euo pipefail
[[ "${1:-}" == "--dev" ]] || { echo "Use --dev only against a development database."; exit 2; }
BASE="${BASE_URL:-http://localhost:5209/api}"
BASE="${BASE%/}"
SUITE="crud-$(date +%s)-$RANDOM"
TMP=$(mktemp)
cleanup() {
  curl -sS --max-time 5 -X DELETE "$BASE/suites/$SUITE" >/dev/null 2>&1 || true
  rm -f "$TMP"
}
trap cleanup EXIT
request() {
  local expected=$1 method=$2 path=$3 data=${4:-}
  local args=(-sS --max-time 15 -o "$TMP" -w '%{http_code}' -X "$method")
  if [[ -n "$data" ]]; then args+=(-H 'Content-Type: application/json' -d "$data"); fi
  local status
  status=$(curl "${args[@]}" "$BASE/$path")
  if [[ "$status" != "$expected" ]]; then
    echo "FAIL $method $path: expected $expected, got $status"; cat "$TMP"; exit 1
  fi
  printf 'PASS %s %s (%s)\n' "$method" "$path" "$status"
}
lifecycle() {
  local resource=$1 key=$2 create=$3 update=$4 field=$5 value=$6
  request 200 GET "$resource"
  request 201 POST "$resource" "$create"
  request 200 GET "$resource/$key"
  request 204 PUT "$resource/$key" "$update"
  request 200 GET "$resource/$key"
  jq -e --arg field "$field" --arg value "$value" '.[$field] | tostring == $value' "$TMP" >/dev/null
  request 204 DELETE "$resource/$key"
  request 404 GET "$resource/$key"
}
suite=$(jq -nc --arg id "$SUITE" '{id:$id,name:"CRUD Test",address:"Test",priority:"NORMAL",isCompleted:false,isApproved:false,assignedTo:"",managerNote:"",housekeeperNote:"",scheduledDate:null}')
# Exercise the suite lifecycle first, then recreate for child CRUD.
lifecycle suites "$SUITE" "$suite" "$(jq '.name="Updated suite"' <<<"$suite")" name 'Updated suite'
request 201 POST suites "$suite"
task=$(jq -nc --arg suiteId "$SUITE" '{suiteId:$suiteId,id:"task-1",title:"Test task",isCompleted:false,photoUri:null,position:0}')
lifecycle tasks "$SUITE/task-1" "$task" "$(jq '.isCompleted=true' <<<"$task")" isCompleted true
issue=$(jq -nc --arg suiteId "$SUITE" '{suiteId:$suiteId,id:"issue-1",category:"Test",severity:"LOW",description:"Test",createdAt:123456789,isResolved:false}')
lifecycle issues "$SUITE/issue-1" "$issue" "$(jq '.isResolved=true' <<<"$issue")" isResolved true
item=$(jq -nc --arg suiteId "$SUITE" '{suiteId:$suiteId,name:"TestSoap",expected:3,counted:2,position:0}')
lifecycle inventory "$SUITE/TestSoap" "$item" "$(jq '.counted=3' <<<"$item")" counted 3
request 204 DELETE "suites/$SUITE"
echo 'All four CRUD lifecycles passed.'
