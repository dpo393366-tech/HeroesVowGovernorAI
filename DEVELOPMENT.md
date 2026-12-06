# 2026-12-06 r169–r175 publication

Includes the previously local r169 recruitment/route work, r170 arrival-aware consumption forecast, r171 physical cargo and empty-assembly recovery, r172 deferred cargo bootstrap/starvation correction, r173 native musters and defender/native convoy separation, r174 coroutine-safe muster admission and event-only resource observations, and r175 fixes.

r175 root evidence: pooled GetOne/Recycle retains m_startAssembleDay; reset only freshly validated nominations. UpdateOneDay retires marching AI below 20 food-days, conflicting with a 15-day arrival allowance; manifests now include native floor plus prior margin. A scoped daily callback exception protects only a valid support mission with positive food/morale and an existing route affordable with a two-day margin. No global Dismiss suppression. Ci_CityCtrl.OnTriggerEnter treats a reinforcement as a solo raid (army*4 vs city defenders); a nested callback scope preserves only that live city's valid committed reinforcement and leaves native trigger/join logic intact. FinishMove can dismiss a no-longer-hostile city objective before queued recovery runs; known automatic city arrivals now hand off before that tail, preserving diplomacy, new/manual orders and native physical return.

Live reference: team17105 (19.06 food-days, morale93) low-reserve retirement; city trigger retirements17248/17284/17486/17515; XinDu->YuZhang17233 FinishMove retirement with3,766,321 food, later mutual Ally relation. The user's 460k count and prior YuZhang180k identity are not independently verified. Do not present the latter as fixed by a known matching reproduction.

Validation: r17558 boundary checks, r17435, all earlier AI/treasury/settings regression suites,140 production callbacks over77 installed-native-signature stand-ins. r175 not yet observed in gameplay. r174 recorded27 field convoy arrivals without repeated arrival IDs or credit exceptions; this does not prove all future supply scenarios. No 60fps guarantee.

# 2026-12-06 · r168 interceptor ownership, stationary waypoints and interior reserves

- Live r167: 13 missing-opponent cleanups were followed by orphan dismissal. Example 10374 still had 30,000 soldiers and 41 movement points. RepairOrphanResponse removed the target but retained geometry, excluding CampIdle; the daily sweep then dismissed it. Released interception now clears obsolete geometry, installs recovery ownership before callbacks and uses the existing sliced scheduler. Delayed native route completion is also monitored, including Camp state. New/manual/private/battle/merge/city/capture orders remain protected; ordinary empty/provisionless dismissal remains available.
- Live Xu Huang 10490: after intervening battles, Expedition with no actual target or route, zero speed and one native intermediate waypoint. RememberCampaign previously required no waypoints before creating the very progress monitor needed to clear them. Targetless ordinary marches are now observed without immediately canceling movement; only lack of actual progress for the existing decision period triggers recovery. No new per-frame scan or path search.
- Safe established interior cities with known same-faction/allied neighbors, no incoming attack and no player mayor/governor now retain 10 percent and at least one garrison unit. Normal/emergency support, attack selection, capacity estimation and final departure checks use the same policy. Border, unknown adjacency, newly occupied and personally managed cities retain existing protection. Officer, food, capacity and requested support demand remain mandatory.
- Native navigation evidence: Wo_DeployTeamCtrl.SetPosition enables its pooled agent before Warp; SetDestination can enable it before rebinding. Explicit placement now samples within 0.75 world units using the agent area mask and places the disabled agent before native activation. No remote teleport, forced path, frame loop or log suppression. Separate Wo_DeployFollowCtrl.GetOne instantiation warnings are recorded; this repair does not rewrite that prefab or claim every engine warning is eliminated.
- Validation: 56 new production-method regressions, full existing AI/treasury/settings suite, 109 installed-Harmony callback contracts across 65 stand-ins. Disabling either target handoff or waypoint observation independently fails the new reproductions. Real installed updater fixture retains local repair, accepts future changed release, and preserves settings/save. Native callbacks in regressions are simulated; post-r168 live movement remains unverified.
- Installed locally as 1.5.52 r168 and embedded in both all-in-one BATs; 20 config files unchanged. Public release unchanged. r167 live observation established 12 retirement handoffs through native city entry; intermediate battle -> original ongoing front still lacked a complete observed case. Urd/name uncertain and the user-reported Wang army require location correlation; Sima Yi was present in Hanzhong defender roster at the captured instant.

# 2026-12-06 · r167 travelling support battle-end handoff

- Live r166 case: army10049 (280000 soldiers) changes from TianShui to an intermediate battle at02:02:50, then is dismissed at02:02:59 with39 movement points and an empty battle target. TianShui remains active at02:03:50.
- Current native Update atRVA30c2b69 clears targetWar (+0x130) when the first battle participant list (+0x28) is empty. Native Recycle empties that list. Our old ForgetBattle erased the mission registry without a replacement owner; RepairCorridorSteps also overwrote the original front. These two lifecycle gaps feed the otherwise legitimate daily orphan cleanup.
- Preserve the original front separately during breakthrough. Before native battle recycling, transfer eligible travelling support to the existing sliced campaign queue, including save-loaded native orders. Reassess the original live front first, then another genuinely needed battle; otherwise use existing physical return/provisions/capacity logic. Retired original references are cleared before pooling.
- Protect the handoff across daily orphan/interception cleanup and scheduler slices, not by globally blocking Dismiss. Respect new/manual/city/pursuit/merge orders, player/private armies, dedicated defense/cover owners, changed army identity and ordinary zero-food dismissal. No per-frame scan, added timer, teleport, created soldiers or new tuning settings.
- Validation:39 new lifecycle regressions plus a real corridor transition assertion; full AI/treasury/settings regression suite and107 installed-Harmony callback contracts pass. Removing the handoff reproduces premature dismissal; removing original-front retention independently fails the corridor test. Actual installed updater binary tested in an isolated fixture: local repair is retained, a subsequent changed release still updates, repeat startup is a no-op, settings/save unchanged.
- Installed locally as1.5.52 r167; both all-in-one BAT payloads updated. Existing20 configuration files verified unchanged. Public release not changed by this repair. Actual r167 gameplay handoff remains to be observed after restart.

# 2026-12-06 · r166 defense/relief ownership

- Current r165 log: support9835 departs towardCS1065 at01:38:50.586, then native orphan sweep dismisses it at01:38:51.766 with17route points remaining. RouteNewRelief intentionally clears native city destination; NonCityOrderPurpose omitted cover/defense registries. Shared TrackedReliefPurpose now validates identity, destination ownership and command replacement in both native refresh and cleanup.
- Tianshui9958 completes assembly through StartDeploy into Camp with responseTeam9957 but responseToPlayer=false. Current native disassembly confirms StartDeploy camps without an immediate target, and FCNNKGDJPKG assigns/uses responseTeam independently of that flag. CampaignControlled previously took ownership before the next native defense decision. NativeDefensePending excludes that gap from orphan recovery while the registered opponent still has hostile purpose. It does not set flags, issue attack commands or change native strength thresholds.
- Invalid/pooled enemy, canceled threat, lost destination, replaced order, empty army and true orphan continue to be handled normally. No per-frame world scan or additional pathfinding added.
- Added22 ownership checks; all52 Orphan155 checks pass with existing full suite and native hook checks. Independently disabling each fix reproduces its regression failure. Runtime movement after r166 restart remains unverified.

# 2026-12-06 공동 출진 r162 (1.5.52 교체 배포)

- 적 세력과 아군 NPC 도독 모두 가까운 최대 3개 도시의 실제 여유 병력으로 공동 출진합니다. 제공 도시에서 집결지까지 검증된 실제 이동 기준 20일 이내, 집결은 승인 후 최대 50일입니다.
- 원래 수비 설정을 위험 지역의 상한으로 유지하고, 인접 위협이 약한 지역은 기본 35%부터 위험도에 비례하여 병력을 남깁니다. 최소 수비 부대 수와 실제 국경 위협 전력 예산은 별도로 유지합니다.
- 상대 병력의 75%라는 일률적 출진 제한과 출진 후 병력 수만으로 철수하는 제한을 제거합니다. 실제 지휘관 보정 전투력과 군량·경로·장수·수비 조건을 사용합니다. 이 PC의 출진 전력 설정은 1.1배를 유지합니다.
- 승인 후 작은 적 전력 변화로 집결을 취소하지 않습니다. 실제 합류 후 바닐라 병합을 사용하고 최종 전력이 상대의 50% 미만이면 공격하지 않습니다. 마감 시 미도착 병력은 제외하고 도착 병력이 승인 기준을 충족할 때만 출진합니다.
- 실패한 공동 편성을 같은 전력 조건으로 반복 생성하지 않습니다. 재검토는 최소 15일 뒤, 제공 가능한 전력이 10% 넘게 늘거나 목표 필요 전력이 10% 넘게 감소했을 때 가능합니다.
- 직접 명령, 주인공 직할/태수 도시, 출진 금지/지정 적국 정책을 유지합니다. 저장에는 기존 게임의 모드용 정수 기록을 통해 집결 임무를 보존합니다. 다른 저장의 부대나 기록을 변경하지 않습니다.
- 집결 도중 전투가 시작되면 기존 부대를 전투 지원에 연결합니다. 출발한 부대의 취소는 기존 실제 귀환/군량 부족 처리로 넘깁니다.

검증: 공동 출진·직할/직접 명령·저장 복원·임무 탈취 방지·기한·병력/군량 보존·실패 1000회 반복 호출 등 38개 추가 검사, 전체 회귀검사 및 현재 게임 API/Harmony 연결 검사를 통과했습니다. 게임 내 장기간 이동/공격 검증은 아직 하지 않았습니다. 현재 실행 중인 게임은 종료하거나 조작하지 않았습니다.

# 2026-12-05 · 도독 AI 1.5.52 — 할거 토벌 접촉 직전 회군 수정

- 토벌 출진 전에는 기존 우세 전력 기준을 유지합니다. 출진한 뒤에는 적 실제 전력의 50% 미만인 큰 열세에서만 전력 부족으로 철수합니다. 행군 중 전력이 출진 여유분보다 조금 낮아졌다는 이유로 돌아가지 않습니다.
- 공동 토벌의 집결 이동과 합류 직후 판단에도 같은 기준을 적용합니다. 군량·사기·도독 정책·수동 명령 보호는 유지합니다.
- 회군 시 아군·적 전력, 병력, 사기와 군량을 함께 기록하여 판단 근거를 확인할 수 있게 했습니다.
- 후방 도시 야외 합류, 할거전 추가 지원, 군량 소진 부대 해산 등 기존 수정과 사용자 설정은 유지합니다. 버전은 1.5.52입니다.

검증: 실제 보고된 전력587553/출진 기준593108 재현, 50% 경계값, 집결·합류 회귀검사 및 전체 자동 검사·현재 게임 함수 연결 검사 통과. 수정 후 실제 게임에서 흉노왕과 교전하는지는 아직 검증하지 않았습니다.

# 2026-12-05 · 도독 AI 1.5.52 — 할거 공동 토벌·전투 지원 연결 수정

- 인접 도시 단독으로 부족한 할거 토벌 전력은 안전한 실제 이동 경로로 20일 이내 합류할 수 있는 후방 도시에서도 편성합니다. 도시 수용 한도를 소비하지 않는 야외 합류 후 실제 전력을 다시 확인합니다.
- 인접 도시가 병력을 내보낼 여력이 없어도 안전한 야외 집결지로 사용할 수 있습니다. 출진 불가능한 제공 도시 하나 때문에 다른 후방 도시의 토벌 편성까지 취소하지 않으며, 후방 한 부대만으로 충분하면 추가 병력을 불필요하게 동원하지 않습니다.
- 후방 출신 장수가 합류 부대의 지휘관이 되어도 원래 출신지가 적 인접 지역이 아니라는 이유로 토벌을 취소하지 않습니다. 장수·부대의 실제 출신지는 바꾸지 않습니다.
- 정식 세력이 없는 할거 부대와의 실제 교전도 추가 지원과 경로상 전투 지원 대상으로 판단합니다. 사병·임의의 무소속·중립 세력·이벤트 전투를 적으로 간주하지 않습니다.
- 남겨 둘 수비 병력·장수·군량, 도독 정책, 이동 시간, 직접 명령 보호를 유지합니다. 전력이 충분해도 출진 직전 취소될 경우 군량·사기 등 정확한 사유를 기록합니다.
- 군량이 0이거나 가장 가까운 안전한 귀환지까지 필요한 군량이 부족한 자동 관리 부대의 현장 해산 수정도 포함합니다.
- 버전 1.5.52 및 사용자 설정은 유지합니다.

검증: 후방 공동 토벌·저장된 명령 복구·할거전 지원·제외 대상 회귀검사와 전체 자동 검사, 현재 게임 함수 연결 검사 통과. 실제 게임에서 수정 후 공동 토벌 도착과 지원 합류는 아직 검증하지 않았습니다. 과거 충분한 전력 편성의 출진 직전 취소 원인 일부는 당시 로그 부족으로 미확정입니다.


# 2026-12-05 · 1.5.51 행군 유지·철수 기준 수정

- 출진 후 평가 전력이 방어측의 50% 미만일 때만 전력 열세로 철수합니다. 정확히 50%이거나 근소하게 열세이면 교전을 유지합니다. 아군 도독과 적 AI에 동일하게 적용합니다.
- 병력 수가 방어측 절반 미만인 위험 조건, 군량과 수동 명령·사병·전투 중 부대 보호는 유지합니다. 철수할 때는 실제 이동으로 복귀하며 즉시 해산하지 않습니다.
- 집결 후 경로가 있어도 이동을 시작하지 못하는 문제와, 경로 계산 중 부대가 회수되어 전체 경로 처리가 잠기는 문제를 수정했습니다.
- 목적지가 유효한 정체 부대는 기존 목표로 이동을 재시도합니다. 정체만으로 야영·해산하거나 목적지를 3일간 제외하던 처리를 제거했습니다. 토벌대의 집결 대기는 행군 정체 시간에서 제외합니다.
- 현재 게임의 건물 철거 연결 오류와 안전한 귀환 도시 앞에서 수용 공간 부족으로 계속 야영하던 문제를 수정했습니다.
- 기존 F12 설정을 유지합니다. 1.5.48~1.5.50의 로컬 수정 사항을 함께 포함한 공개 배포입니다.

검증: 현재 게임 빌드 컴파일, 전체 자동 회귀 및 함수 연결 검사 통과. 이전 로컬 1.5.50에서는 실제 공격 부대 5개의 전투 진입과 경로 잠금 해제를 확인했습니다. 이번 50% 철수 기준은 실제 로그 수치와 경계값 모의검사로 확인했으며, 새 버전의 실게임 장기 검증은 하지 않았습니다.

# 2026-12-05 · 1.5.49 도시 재건축 행업 수정

- 현재 게임의 실제 건물 철거 호출 경로에 맞춰 재건축·유지보수·성벽 철거 연결을 수정했습니다. 잘못 연결된 동명 유사 함수에서 건물 목록을 무한 반복하던 행업을 해결합니다.
- 귀환 분산 배치와 안전한 입성 목적지를 찾지 못한 부대가 아군 도시 앞에서 계속 야영하면 바닐라 해산 절차를 실행합니다. 수동 지휘·사병·전투·지원 임무와 필요한 지역 방어는 보호합니다.
- 기존 설정과 나머지 AI 정책은 유지합니다.

검증: 실제 행업의 관리/네이티브 실행 스택 수집, 바닐라 철거 호출 경로 대조, 현재 빌드 컴파일 및 전체 자동 회귀 검사 통과. 수정 후 실게임 재현 검증은 아직 하지 않았습니다.

# 2026-12-05 · 1.5.48 이동 실행 연결 수정

- 1.5.47에서 추가한 이동 정체 실패 횟수 누적·목적지 3일 제외 판단을 원복했습니다. 기존 출진·귀환 판단과 설정값을 유지합니다.
- 검증된 이동 경로를 지정한 뒤 원본 SetDestination의 동일 목적지 처리를 호출하여 비활성 이동 구성요소를 정상 시작합니다. 추가 경로 검색이나 이동 속도 변경은 하지 않습니다.
- 부대 이동 구성요소가 없거나 이동 시작에 실패하면 성공으로 기록하지 않습니다.

검증: 현재 게임 빌드로 컴파일 및 전체 회귀검사 통과. 실게임 이동 개선 검증은 재시작 후 확인 예정입니다.

# 2026-12-05 · 행군 복구 r149

도독 AI 1.5.47 — 행군 정체 복구 수정

- 이동이 멈춘 목적지를 실패로 기록하고 3일 동안 재선택하지 않도록 수정했습니다.
- 귀환 부대 분산과 공격 재판단에도 같은 제한을 적용해, 움직이지 못한 경로로 명령을 반복하는 문제를 줄였습니다.
- 수동 명령·주인공 부대·전투 중 부대 보호와 기존 F12 설정을 유지합니다.

검증: 전체 회귀검사 통과. 실제 저장에서 기존 버전의 반복 정체 기록과 코드 원인을 대조했습니다. 수정본의 장기간 캠페인 및 모든 지형에서의 이동을 보장하는 검증은 아닙니다.

[설치 ZIP 다운로드](https://github.com/dpo393366-tech/HeroesVowGovernorAI/releases/download/v1.5.47/HeroesVow_GovernorAI_API2.zip)


# 2026-12-04 · 게임 27134488 호환 검증

도독 AI 1.5.46 — 최신 게임 호환 수정

- 게임 빌드 27134488의 도시·이동 시간·건설·장수 편성·국고 분배 연결을 갱신했습니다.
- NPC 도독 관할, 주인공 직할 도시 보호, 수동 출정 보호와 세력 전체 지원·보급 범위를 유지합니다.
- 기존 F12 설정과 저장파일을 유지합니다. 구성: StrategicSupport 1.5.46 / TreasuryAwards 1.4.5 / 설정 1.4.1.
- 기존 자동 업데이트 설치자는 재설치 없이 게임 시작 시 최신 파일로 갱신됩니다. 구버전과 현행 업데이트 파일명을 함께 유지합니다. 게임은 최신 버전으로 업데이트하고, 사용자 설정과 저장 파일은 그대로 유지합니다.

검증: 기존 정책 회귀검사, 최신 게임 함수 연결 대조, 모드 시작·리소스 로딩 완료, 설치·복원 37건과 업데이트 48건 검사 통과. 실제 캠페인 장기 플레이는 검증하지 않았습니다.

[설치 ZIP 다운로드](https://github.com/dpo393366-tech/HeroesVowGovernorAI/releases/download/v1.5.46/HeroesVow_GovernorAI_API2.zip)


이하 항목은 이전 버전의 검증 기록입니다.

## jurisdiction-r147 (1.5.45)

`JurisdictionBlock` is the shared civic policy: a valid same-faction NPC governor/ruler record is required, and player mayor/governor cities are always excluded. `StaffingDestination` applies it to both relocation endpoints; `Eligible` additionally retains the native city-management permission. `SupportCity` and `ProtectedCities` retain faction-wide military/logistics scope. No same-governor restriction is imposed.

Administrative quotas, quality exchanges, the native ordinary transfer guard, national strategy admission, title recipients and treasury auto recipients use this scope. Mutation boundaries revalidate appointment/ownership after yielded work. Existing travel, mission returns, direct UI orders, and disabled-mod native transfers remain available. No persistent settings or assignments are rewritten to enforce scope.

TreasuryAwards 1.4.4 adds `RunScopedAutomaticSteps(power, predicate)` and its synchronous wrapper. Filtering happens before percentage/ranking and immediately before each debit. Old APIs and manual rewards retain compatibility; StrategicSupport skips automatic awards if the scoped companion API is absent. Settings 1.4.1 explains the scope in F12. New Jurisdiction147Tests: 89 assertions; treasury scope: 4 assertions. Test.ps1 also compiles against installed game references and verifies Harmony target signatures. These are mocks/signature checks, not a live campaign result.

## r144–r146: manual assembly, joint hunt and bounded road work

Manual confirmation now captures the native auto-assembly UI coroutine scope and fully formed RefreshLeader roster. Manual protection is registered before attack cancellation guards. Delayed departure, mission completion/five-day grace, immediate disband handoff and private/player scopes remain unchanged. Twenty-two focused mock checks passed; native signature binding checked. Previously unmarked/disbanded armies are not retroactively reconstructed.

Joint hunt uses nearby cities' actual native assembled power when no individual source is sufficient. Validated road ETA ranks available sources; participants physically travel to a safe friendly field rendezvous, then merge using the native method. Ownership/world identity, home defense, manual commands, food, route safety, actual arrival, soldier conservation and final power are rechecked. A target already fighting the same faction hands existing participants to normal support; invalid/stalled plans return through ordinary recovery. 270 focused checks include 60 seeded conditions and 1000 repeated active-plan evaluations without additional route searches or generation. Native behavior is mocked, not live hunt success.

Performance review covered107 retained BepInEx logs/rotations including subfolders (474323 lines) plus the preceding Player log. Current-session16 renewal rollback exceptions reveal that same-parcel conversion lacked the completed-goal/construction-time safeguards already used by multi-parcel rebuilding. Both now share the guard. Unexpected post-registration failures still restore the original and preserve resource accounting; diagnostic context identifies city and definitions.

Route commands now search alternatives using saved fixed geometry and freshly validate only the chosen legs. Dijkstra candidates retain predecessor/leg references instead of copying every accumulated corner list. Linear minimum selection avoids sorting temporary objects. Read-only graph work coalesces at most16 nodes/0.2ms while retaining policy/native-query yield boundaries and the outer frame budget. Sparse managed-queue diagnostics report8ms+ steps at most once per5s through the existing background writer; no global/native Update profiler hooks were restored.

Five before/after managed-fixture runs on80 cities: moving-origin100 commands33900->1300 native-path calls; median managed time37.744->23.232ms; warm graph yields81->6; allocation389632->304824 bytes. Native path calls are stand-ins, so these are not live FPS measurements. Twenty seeded directed road graphs match an independent shortest-path oracle. New672 assertions and the full existing regression suite pass. Three defect-reintroduction controls fail as expected (all-alternative native search, omitted physical validation, omitted renewal preflight). 100 production callbacks compile through installed Harmony over58 managed stand-ins with actual native signatures.

Local installed StrategicSupport hash: FFE7EF263285F30F6D3AFD550C9896F5C358C747EDD0ECD53844A780B949310F. Live campaign/FPS verification remains pending. A separate model module's603.27ms ApplyEntry spike and multi-second world/menu gaps are not claimed fixed by this AI release. Model instrumentation changes are outside this repository/package.

## r143: fixed map geometry separate from passage decisions

Audit scope:17 retained/snapshotted files,261186 unique lines dated2026-11-23 00:19:35 through04:20:36, across9 startups. Reloaded saves and missing definitive result events mean this is not a complete unique win/loss ledger. Current r141 contains104 player-faction support-order records and no matching observed immediate departure cancellations. Dispatch is not arrival.

Jianye:team24295 started with130000 soldiers and adjusted729501 vs required495591; battle observed128848 vs157206. Forty-eight cold source quotes took21860ms before decision. Nearest ETA20.7 exceeded estimated hold20.5, so no support; team later reached0 soldiers. Chengdu before reload:44-source pass (23 reused/21 calculated)19375ms; nearest20.6 vs hold18.3. Reloaded battle:queue3750ms plus44 cold quotes12406ms. Wuwei30000 vs188464:43 quotes7453ms; ETA40.8 vs hold28.9. These elapsed times include scheduling/pause, not exclusive CPU time or controlled FPS measures.

Geometry:positive exact-coordinate native corner chains shared across factions within the current map registry. Bounded8192 entries/262144 corners; individual eviction rather than clearing every road. No faction owner or diplomacy in the geometry key. Successful route choices no longer expire after3s; saved battle roads no longer refresh after60s solely by time. Actual owner/relation/topology comparisons and intermediate-territory permissions still run. Final selected commands still validate native geometry; physical failure invalidates the affected leg. New world or endpoint cannot reuse old coordinates. No disk persistence across game restarts is claimed.

Cold support expands through road-adjacency rings, with validated actual ETA ranking inside each ring, then all remaining candidates. Unknown farther-ring routes are not claimed globally slower; warm plans retain global order. Actual path permission/corridor checks are mandatory. Preparation no longer scans whole-map policy on each inner yielded geometry step; route completion still validates policy before publishing. Added simulation elapsed time to existing plan-end action record distinguishes future simulation time from wall-clock pauses.

Verification:1260 new assertions, including200 identical route plans with zero extra native searches,80 sources and12 ownership changes/960 plans with zero extra native geometry searches, changing passage during yields, new world/endpoints, selected-command physical failure, and second-ring relief before100 unrelated routes. Four defect reintroduction controls must fail (geometry reuse/TTL/rings/physical guard). Existing regression suite and99 Harmony callbacks/57 stand-ins pass. Native calls are mocks in simulations; no claim of live r143 FPS or restored lost battles.

## r142: cold loaded-battle relief and hunt scheduling

Live r141 verification: target22175 (Xiongnu) was hunted by team23175 from CS1032 at 04:02:09, with five officers and100000 soldiers, adjusted918129 vs required593108. Actual battle entry04:02:33; target reached zero soldiers04:03:46;61359 survivors received a return order and reached home04:04:48. This verifies that particular r141 hunt, not every raider or r142 performance.

Remaining failure: a save loaded with Chengdu already fighting bypassed pre-march preparation. Queue wait3750ms plus44 cold quotes12406ms preceded the first support decision. Nearest ETA20.6s exceeded estimated remaining hold10.3s then. No relief was dispatched. r142 splits a cold pass into direct-road-neighbour and remaining batches, each sorted by validated road ETA; warm passes retain global ranking. Unknown remote paths are not claimed slower. Existing dispatch reservations and final route/policy/live-force checks remain mandatory.

Battle planning and other critical jobs alternate within the existing critical share; hunt gets an existing urgent lane. Unrelated cities are filtered before hunt-source and muster-destination yields. Existing20-day hunt/convoy limit is unchanged; logging now distinguishes path failure from travel limit. No additional frame time budget or troop movement acceleration.

Verification:27 focused mock assertions including100 remote battle sources,200 unrelated hunt cities and300 watchers;3 negative controls restore the whole-world cold batch, unrelated city yields or shared watcher FIFO and must fail. Existing regression suite, actual native reference build and hook checks also pass. Native actions in the mock suite are substitutes; live r142 support latency and FPS remain unverified.

## r141: 공격 전력 누락·토벌 집결·행군 중 지원 준비

Observed in the reported session: Shuofang attack 22225 was approved with requiredAdjusted=1350 and 10000 soldiers while field defenders were present. Wuwei army22629 had30000 soldiers against188464 at battle start. Its cold support pass calculated43 routes in7453ms before ranking; nearest ETA40.8 exceeded observed hold28.9. Chengdu army22740 had10000 against205890; initial routing did not produce a dispatch before that battle ended.

Changes: deduplicated local/incoming field defenders plus unreserved garrison, separate manpower floor(.75 at new autonomous attack; .5 at march reconsideration, alongside parity), safe full-pool native allocation, capability-change retry suppression for manpower failures, scheduled march reassessment and same-endpoint prewar route preparation. Native path validation/corridor handling remains mandatory. Manual/private/active-combat/support orders are preserved. No claim that numerical thresholds guarantee a battle result.

Hunt: actual insufficient assembled force now remains a deficit even if uncommanded roster power looks sufficient. Safe full-pool generation avoids stopping at the misleading native request threshold. Incoming cargo reservations and real arrival rechecks retained; blocked muster stages now log a reason.

Verification: existing full regression suite,100 focused production-code mock checks,4 negative controls (removed field census/manpower check/muster deficit/prewar cache must fail), actual native reference build and Harmony stand-ins. Not live gameplay/FPS verification. Actual march ETA uses existing complete path corners without new path searches; prewar route generation yields through existing scheduler budget.

# 구성·빌드·검증 정보

일반 사용자는 [설치 설명](INSTALL.ko.md)과 [기능 설명](GUIDE.ko.md)을 먼저 읽으세요.

## 포함 버전

| 구성 | 버전 | 역할 |
|---|---|---|
| StrategicSupport | 1.5.45 | 도독 AI, 등용 큐, 보고 제어 |
| TreasuryAwards | 1.4.4 | 국고 물품 분배 |
| HeroesVowSettings | 1.4.1 | F12 설정 창 |
| GovernorAutoUpdate | 1.0.0 | 게임 시작 자동 업데이트 |

## 검증 범위

`intercept-defender-r140`은 공격받는 도시의 실제 소유자와 전투 양측을 확인하여, 동맹이 공격자인 전투의 방어 지원군을 요격 대상으로 잘못 포함하던 조건을 수정합니다. 바닐라 요격 함수의 후보 없음 정리 중에만 기존 자동 요격대의 즉시 해산을 막고, 목적 재판단 및 실제 경로 복귀를 수행합니다. 일반 입성·수동 해산·전투 사망·다른 호출 경로의 해산은 유지합니다. 전후 모든 해산 경로가 해결됐다는 의미는 아닙니다.

분할 복귀는 실제 장수별 병력 묶음의 순서와 도시 수용량을 반영합니다. 추가 요격 검사 359개와 분할 복귀 검사 435개(생성된 편성 160개), 기존 회귀검사 및 설치 게임의 실제 서명을 사용하는 연결 검사를 통과했습니다. 검사 횟수에는 반복 단언이 포함되며 게임 API는 대역입니다. 이전의 과도한 요격 조건을 다시 넣으면 새 검사가 실패합니다.

에디터 호환성은 전역 갱신 성능 계측 제거와 관련 동작 회귀검사에 더해 사용자 환경에서 충돌 오류 해소를 확인했습니다. 유언비어 주기 보정·효과 호출 진단은 AI 소스와 배포 파일에서 완전히 분리했습니다. 해당 보정의 실전 반복 알림 해소 여부는 별도 통합모드에서 확인할 사항입니다.

`capacity-evacuation-r124` (v1.5.44)은 기존 건물의 완공·목표 진행과 부지·건물 종류·해금 변경을 구분하여 건설 계획의 반복 폐기를 줄입니다. 건설 실행 직전 자금·부지·조건 검사를 유지하며 계산을 최대 0.5ms/256단계로 묶고 실행 시 즉시 양보합니다. 단독 토벌 전력이 부족하면 실제 군량·병력 수송으로 공동 집결하고, 도착 후 지휘관 보정을 포함한 전력을 다시 검사합니다. 초과 병력 이송에는 시간 내 도착하는 다른 도시의 군량 지원을 연결합니다. 공여 도시는 후방 5일/국경 15일분과 기존 보급 예약을 보존합니다. 국경 방어 부족 시 강한 병력을 유지하고, 그 외에는 큰 부대부터 손실을 줄입니다. 수송 기록은 자원을 변경하지 않고 실제 입고와 출발지 환불을 구분합니다.

이번 변경의 추가 모의검사 54건(건설 15·공동 토벌 14·수송 기록 10·초과 병력 이송 15)과 기존 회귀검사를 통과했습니다. 103개 Harmony 콜백을 설치 게임의 57개 대상 서명으로 검사했습니다. 이전 건설 취소 조건·이송 우선순위·보급 연결 누락을 복원한 대조군은 새 검사에서 실패했습니다. 실제 저장에서 수정 후 건설·토벌 출발·중산 병력 이송 및 FPS 개선은 아직 미확인입니다. 하내/업→상당 수송의 과거 소멸 원인은 기존 로그에 종결 기록이 없어 미확정이며, 이번 입고 추적을 통해 확인합니다.

`family-protection-r121`은 가문 사병 육성 보호(기본 켜짐)와 가문 전체 전근 제외(기본 꺼짐)를 F12 장수 배치 탭에 추가합니다. 실제 사병의 모집·훈련 잔여 여부로 완료 후 보호를 해제하며, 가문 전체 제외가 켜진 경우에는 유지합니다. 자동 배치·맞교환의 후보 및 실행 직전 검사, 바닐라 동일 세력 도시 이동 명령을 보호하고 직접 UI 명령은 허용합니다. 추가 모의검사 23건은 5명 육성 유지·다른 장수 배치, 완료 해제, 업무 표시 지연, 옵션 변경 중 재검사, 임관 상태, 가문 탈퇴, 직접 명령 등을 검사합니다. F12의 독립 토글·재발견 보존도 검사했습니다. 96개 Harmony 콜백·53개 대체 메서드를 설치된 게임 서명으로 검사했으며 실제 플레이 화면 및 장기 저장에서의 동작은 미확인입니다.

`attack-readiness-r120`은 전력 부족 공격의 날짜 만료 재편성을 제거하고, 마지막 실제 편성 전력과 가용 병력·지휘 여력을 비교해 재검토합니다. 전력 부족 외의 취소에는 기존 재시도 규칙을 유지합니다. 추가 162개 단언에는 73일 경과를 확인하는 두 반복 검사(146개 단언)가 포함됩니다. 동일 조건에서 실제 편성 함수를 호출하는 모의검사는 최초 실패 1회 뒤 추가 편성을 만들지 않았으며, 적 약화·병력 증가·지휘 여력 개선·소유권 및 저장 전환을 별도로 검사했습니다. 실제 r119 재시도 코드를 복원하면 새 검사가 실패합니다. 제보자가 제공한 52,080 대 122,999 기록은 전력 부족 판정을 뒷받침하지만, 이어지는 해산 줄은 다른 목표여서 같은 부대의 연속 기록으로 확정하지 않았습니다. 제보자의 73일·114회 수치는 독립 검증하지 못했으며 수정 후 실제 플레이 결과는 미확인입니다.

`dispatch-lifecycle-r119`는 실제 도시 이탈 직후 원점 근처 해산의 재시도 누락, 공격 편성의 비전력 취소 사유 누락, 적 전력 추정치의 미세 변화·중복 참조 정리에 따른 불필요한 재편성을 보완합니다. 추가 27개 모의검사에서 출발·경로 설치·즉시 해산 순서와 정상 도착·합류·병합·입성·재지시·전투 종료·부대 재사용의 제외 조건을 확인했습니다. 실제 r118 지원 관찰 코드와 공격 코드를 각각 복원한 두 대조군은 새 검사에서 실패합니다. 해산 직전 판정 사유와 제한된 호출 경로 기록을 추가했습니다. 제보의 발췌 세 줄만으로 최초 해산 사유나 다른 모드와의 충돌 여부를 확정하지는 않았습니다.

전투 지원 반복 편성 보완은 같은 실패 조건에서 143회 재판단, 이후 일일 재판단, 상황 변경 시 조기 재시도, 출발 전 취소와 정상 해산 구분, 전투·저장 전환, 군량 환급을 포함한 165개 추가 검사를 통과했습니다. 이전 실제 편성 코드를 사용한 대조군은 반복 생성 검사에 실패합니다. 제보자의 홍농 전투 원본 로그·저장은 제공되지 않았으므로 그 사례의 최초 취소 원인과 수정 후 실제 동작은 아직 확인하지 못했습니다.

실제 게임 참조 빌드, 93개 Harmony 콜백 연결 검사 및 AI·국고·등용 큐·설정 창 모의 회귀검사를 수행했습니다. 야영 정체 수정은 실제 로그의 호출 순서를 재현하여 기존 코드에서 실패하고 수정 코드에서 통과하는 것을 확인했습니다.

1.5.43 야영 지연 추가 수정은 실제 로그의 58~106초 귀환 판단 지연을 조사하여 아군 도시 전체 경로 선조사와 작업 대기열 경쟁을 보완합니다. 10·46·80·140개 도시, 도로 우회, 수용량·소유권 변경, 전투 진입, 정지 행군, 수백 개 작업의 동시 대기를 포함한 48개 추가 모의검사를 통과했습니다. 실제 도로 길이로 귀환지를 선택하며, 기하학적 하한은 이미 확인한 경로보다 짧을 수 없는 후보의 계산 생략에만 사용합니다. 게임 적용 후의 실제 지연·FPS 개선은 별도 로그 검증 대상입니다.

자동 업데이트는 44개 검사, 설치기는 37개 검사를 통과했습니다. 실제 BepInEx 로더를 격리된 폴더에서 실행해 GitHub에서 파일을 내려받고 기존 1.5.42를 1.5.43으로 교체하는 것을 확인했습니다. 게임 본체를 실행한 장기 플레이 검증과는 구분됩니다.

도시 배치는 현재 후보를 비교하는 제한된 탐색입니다. 모든 모드 건물 조합에 대한 수학적 전역 최적해나 실전 무결점을 보장하지 않습니다.

## 소스 빌드

Windows PowerShell, .NET 6 SDK/런타임, .NET SDK 7 이상 및 지원 게임의 BepInEx/interop 참조가 필요합니다. 기존 배포는 SDK 7.0.203과 .NET 6.0.16 참조로 빌드했습니다. 게임/BepInEx DLL은 각자의 설치본에서 참조합니다.

```powershell
.\Build.ps1 -GameDir 'D:\SteamLibrary\steamapps\common\LegendOfHeros'
.\Test.ps1 -GameDir 'D:\SteamLibrary\steamapps\common\LegendOfHeros'
```

빌드는 `src/StrategicSupport`, `src/TreasuryAwards`, `src/Settings`, `src/Updater`에 DLL을 생성하며 게임 파일은 바꾸지 않습니다. `Test.ps1`은 모의검사와 실제 게임 메서드 서명 검사를 수행하며 게임을 실행하지 않습니다. 과거 고장 DLL을 사용하는 내부 음성 대조군 검사는 공개 소스에 그 바이너리를 넣지 않아 제외했습니다. 설치용 ZIP은 릴리스 자산을 사용하세요. `installer`는 설치기 소스이며 `payload` 바이너리는 릴리스 ZIP에만 포함합니다.

## 2026-11-23 교체 배포 검증

1.5.44 교체본은 wall-construction-r133까지의 수정입니다. 건설 대기열·성벽 등록 및 복구·중간 전투 지원 경로에 대한 회귀검사를 포함합니다. 모의 검사의 게임 API는 대역을 사용하며 실제 플레이 전체의 성공을 뜻하지 않습니다. 실제 낙양 로그에서는 배치 계획 확정과 일반 건물 및 성벽 건물 착공 기록을 확인했으나, 모든 공사의 완공과 모든 전투 경로는 검증하지 않았습니다. 무도는 도시 규모 조건 때문에 학원 목표가 제외되는 상태를 확인했으며 이번 배포에서 해당 정책을 변경하지 않았습니다.

## 2026-11-23 방어·요격 수정 검증 (defense-intercept-r135)

지원 합류 점검 분리, 위협받는 현지 방어대 유지, 동맹 전투 지원대 차단의 목적 판정을 보완했습니다. 전체 회귀검사와 실제 게임 참조를 사용하는 빌드·Harmony 연결 검사를 통과했습니다. 추가 모의검사는 방어 16건·요격 18건이며, 원인 코드를 다시 넣는 음성 대조 4건도 각각 의도한 검사에서 실패했습니다. 모의검사의 이동·전투 API는 대역을 사용합니다. 수정본의 실제 게임 행동과 전후 프레임 비교는 아직 검증하지 않았습니다.

## 2026-12-05 전투 지원 과다 출진 수정 (r160)

관측된 적 손실의 50% 예측 한도에 도달하면 아군 관측 손실의 외삽도 같은 시점에서 중단합니다. 적의 전멸을 확정하지 않으며, 새 관측·도착 지원군·적 증원은 계속 반영합니다. 교전 전 추정 손실의 기존 25% 한도와 관측된 일방적 손실·도착 전 붕괴 판정은 유지합니다. Relay82Tests에 실제 전투 수치와 ETA 0~300초, 지원·적 증원·붕괴 경계 및 구간 분할 검사를 추가했습니다. 모의검사와 함수 연결 검증이며 실게임 검증은 별도입니다.

## 2026-12-05 직접 출정 등록 보호 (r161)

현재 게임의 UI_DeployUI.JCFLJFCIGHD.MoveNext 정상 신규 부대 분기는 RefreshLeader를 호출하지 않고 JCCFMNEPIHL.JBIMEHIEAAL에 등록합니다. 해당 함수는 m_id를 발급한 후 세계 부대 목록에 추가합니다. 등록 postfix에서 기존 출정 확인 범위·AI 제외·완성 명단 조건으로 사용자 명령을 기록하여, 지연 StartDeploy의 도독 정책 검사가 직접 명령을 취소하지 않게 합니다. 기존 RefreshLeader 경로도 유지합니다. 현재 로그의 부대6827/6844는 native-designated-enemy로 취소된 사실을 확인했습니다. 새 등록 경로 13건을 포함한 자동 검사와 실제 함수 연결 검사 통과이며, 수정 후 실게임 검증은 별도입니다.

## 기존 사용자 업데이트 경로

배포할 때 `update-channels.json`의 모든 파일명을 유지합니다. 구버전 업데이트기는 이름을 바꿀 수 없으므로 구형 이름도 최신 파일과 동일한 내용으로 게시해야 합니다. `python tests/CheckUpdateChannels.py RELEASE_JSON ASSET_DIRECTORY`로 공개 메타데이터와 파일을 검사합니다. 전투·AI DLL과 사용자 설정은 이 경로 복구에서 변경하지 않습니다.

검증: `tests/LegacyUpdateProbe.cs`는 이전 배포 ZIP의 실제 업데이트 DLL을 로드하여 구형/현행 채널 선택, 손상된 다운로드 거절, 실제 DLL 교체, 같은 파일 재적용 생략, 설정·저장·다른 모드 보존을 확인합니다. 실행 인자는 `시험게임폴더 공개릴리스JSON 다운로드폴더`이며 시험게임폴더의 probe.json에 updater/engine/channel/destinations/expected/preserved를 지정합니다. 실제 게임 실행 시험과는 별도입니다.

## 2026-12-06 공동 출진 배포 검증

r162를 기존 v1.5.52에 교체 배포합니다. 현행 API2 ZIP과 구형 Standalone ZIP은 바이트 단위로 동일하게 유지합니다. 새 릴리스나 태그 이동 없이 갱신하며, 기존 F12 설정을 덮어쓰지 않습니다. 공동 출진 모의검사 38건과 전체 회귀검사, 107개 Harmony 콜백·63개 대역 및 현재 게임 메서드 서명 검사를 통과했습니다. 설치 37건·업데이트 48건 검증과 실제 캠페인 플레이 검증은 구분하며, 후자는 미확인입니다.

## 2026-12-06 실행 로그에서 확인한 공동 편성 순서 충돌 (r163)

00:53:37 부대8995의 RecordDismissal > DismissSupport > ReturnJointMember > EndJointAttack > GuardJointAttack > GuardAttackStart 기록으로 승인 전 집결 부대가 출발 콜백에서 해산되는 경로를 확인했습니다. 협력형 계산의 각 중단점 사이에 native StartDeploy를 삽입하는 검사는 r162에서 실패하고 r163에서 통과합니다. 준비 부대를 승인까지 비활성화하고, 이미 예약된 출발 콜백은 해산 없이 보류합니다. 승인 후 활성화, 중도 취소 후 계산 재개 시 추가 부대 생성 금지, 단일 제공 부대로 전력 충족 시 정상 출진도 검사했습니다. 공동 출진 검사 총44건 및 전체 회귀검사 통과. 실제 실행 중인 r162를 강제 교체하지 않으며 r163 게임 내 재검증은 다음 실행이 필요합니다.
