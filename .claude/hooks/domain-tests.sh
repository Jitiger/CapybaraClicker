#!/usr/bin/env bash
# 4.Domain이나 명세 코드를 고친 뒤 EditMode 테스트가 모두 통과하는지 확인하는 Stop 훅.
# jq 없이 돌도록 grep과 awk만 쓴다.
set -u

RULE="테스트를 고치지 말고 어떤 테스트가 왜 실패했는지 알린다."

# 훅 입력(JSON)을 stdin에서 통째로 읽는다.
input="$(cat)"

# stop_hook_active가 true면 같은 실패로 계속 막히지 않게 테스트를 돌리지 않고 끝낸다.
if printf '%s' "$input" | grep -Eq '"stop_hook_active"[[:space:]]*:[[:space:]]*true'; then
    exit 0
fi

# git 저장소가 아니면 할 일이 없다.
repo_root="$(git rev-parse --show-toplevel 2>/dev/null)" || exit 0
[ -n "$repo_root" ] || exit 0
cd "$repo_root" || exit 0

# 커밋하지 않은 변경에 Assets/01_Script 아래 4.Domain 파일이 있는지 본다. 새 파일도 하나씩 본다.
changed="$(git status --porcelain --untracked-files=all 2>/dev/null | grep -E 'Assets/01_Script/.*4\.Domain/' || true)"

# 없으면 아무것도 하지 않고 끝낸다.
if [ -z "$changed" ]; then
    exit 0
fi

# unity CLI가 없으면 막지 않고 알리기만 한다.
if ! command -v unity >/dev/null 2>&1; then
    echo "unity CLI를 찾지 못해 EditMode 테스트를 건너뜁니다." >&2
    exit 0
fi

# 먼저 컴파일한다.
compile_out="$(unity recompile --format tsv --no-banner 2>&1)"
compile_status=$?

# 첫 줄은 머리글이므로 건너뛰고 severity가 error인 줄만 고른다.
compile_errors="$(printf '%s\n' "$compile_out" | awk -F'\t' 'NR > 1 && $1 == "error"')"

# 컴파일 오류가 있으면 테스트까지 가지 않고 막는다.
if [ -n "$compile_errors" ]; then
    {
        echo "컴파일 오류가 있어 EditMode 테스트를 돌리지 못했습니다."
        printf '%s\n' "$compile_errors" | awk -F'\t' '{ printf "- %s(%s,%s): %s\n", $3, $4, $5, $6 }'
        echo
        echo "$RULE"
    } >&2
    exit 2
fi

# 컴파일 자체가 되지 않았으면(에디터 연결 실패 등) 막지 않고 알리기만 한다.
if [ "$compile_status" -ne 0 ]; then
    echo "unity recompile이 끝나지 않아 EditMode 테스트를 건너뜁니다." >&2
    exit 0
fi

# EditMode 테스트를 돌린다.
test_out="$(unity command test run --mode editor --format tsv --no-banner 2>&1)"
test_status=$?

# 상태 칸이 Failed인 줄만 고른다.
failed="$(printf '%s\n' "$test_out" | awk -F'\t' '$2 == "Failed"')"

# 실패한 테스트가 있으면 이름과 메시지를 적고 막는다.
if [ -n "$failed" ]; then
    {
        echo "EditMode 테스트가 실패했습니다."
        printf '%s\n' "$failed" | awk -F'\t' '{ printf "- %s\n  %s\n", $1, ($4 == "" ? "(메시지 없음)" : $4) }'
        echo
        echo "$RULE"
    } >&2
    exit 2
fi

# 테스트를 돌리지 못했으면 막지 않고 알리기만 한다.
if [ "$test_status" -ne 0 ]; then
    echo "unity command test run이 끝나지 않아 결과를 확인하지 못했습니다." >&2
    exit 0
fi

# 모두 통과했으면 조용히 끝낸다.
exit 0
