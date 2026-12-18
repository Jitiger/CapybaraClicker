-- 카피바라 클리커의 진행 데이터를 담는 표와 보안 규칙.
-- Supabase 대시보드의 SQL Editor에 붙여 한 번 실행한다. 여러 번 실행해도 괜찮다.

-- 한 플레이어가 한 행을 갖는다. 계정이 지워지면 진행 데이터도 함께 지워진다.
create table if not exists public.player_data
(
    user_id    uuid        primary key references auth.users (id) on delete cascade,
    currencies jsonb       not null default '{}'::jsonb,
    upgrades   jsonb       not null default '{}'::jsonb,
    updated_at timestamptz not null default now()
);

-- 행 수준 보안을 켠다. 켜지 않으면 anon 키를 가진 누구나 남의 진행 데이터를 읽고 고칠 수 있다.
alter table public.player_data
    enable row level security;

-- 다시 실행할 수 있도록 같은 이름의 규칙을 먼저 지운다.
drop policy if exists "본인 행만 읽기" on public.player_data;
drop policy if exists "본인 행만 넣기" on public.player_data;
drop policy if exists "본인 행만 고치기" on public.player_data;

-- 로그인한 사람은 자기 행만 읽는다.
create policy "본인 행만 읽기"
    on public.player_data for select
    using (auth.uid() = user_id);

-- 처음 접속해 행을 만들 때도 자기 식별자로만 넣을 수 있다.
create policy "본인 행만 넣기"
    on public.player_data for insert
    with check (auth.uid() = user_id);

-- 고칠 때도 자기 행만, 자기 식별자인 채로만 고칠 수 있다.
create policy "본인 행만 고치기"
    on public.player_data for update
    using (auth.uid() = user_id)
    with check (auth.uid() = user_id);

-- 지우기 규칙은 만들지 않는다. 규칙이 없으면 아무도 지우지 못한다.
