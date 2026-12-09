# 분석 이벤트 (Firebase Analytics)

신규 유저가 어디서 떠나는지, 리텐션이 어떤지 보려고 심은 이벤트다. 코드는 `Assets/Script/Firebase/AnalyticsLog.cs`.

- Firebase 콘솔(프로젝트는 `Assets/google-services.json`)의 Analytics에서 본다. 이벤트는 앱에서 보낸 뒤 대시보드에 몇 시간~하루 늦게 나타난다.
- **에디터에서는 보내지 않는다**(콘솔에 `[Analytics] 이벤트명` 로그만). 테스트·Golden Master 데이터가 섞이지 않게.
- Firebase가 준비되기 전(`CrashlyticsInit`) 이벤트는 최대 200개까지 모았다가 보낸다. 전송 오류는 게임에 영향 없음.
- 경제 로그(결제·가챠 결과·강화 등 약 40종)는 지금처럼 뒤끝 `Backend.GameLog`에 남는다. Firebase는 퍼널·리텐션용.

## 자동 수집 (코드 없이 SDK가 보냄)

`first_open`(설치 후 첫 실행), `session_start`, `user_engagement`(체류 시간), `app_update`, `in_app_purchase`(스토어 결제) 등. **D1·D7 리텐션 코호트는 이것만으로 콘솔의 리텐션 화면에 나온다.**

## 직접 보내는 이벤트

| 이벤트 | 언제 | 파라미터 | 위치 |
|---|---|---|---|
| `tutorial_step` | 튜토리얼 하나를 처음 마쳤을 때 | `tutorial_id` | `DB/Tutorial/TutorialDB.SetClearedTutorial` |
| `stage_start` | 스테이지(모든 모드) 입장 | `mode`(StageType), `stage`("월드-스테이지"), `hard`(0/1) | `Stage/Flow/NormalStageSystem.AwakeInit` |
| `stage_clear` | 클리어 | 위 + `wave`(진행 웨이브), `duration_sec` | `Stage/Flow/StageFlowController.OpenStageClear` |
| `stage_fail` | 실패 | 위와 같음 | `StageFlowController.OpenStageFail` |
| `player_level_up` | 플레이어 레벨 상승 | `level` | `DB/Player/PlayerLevelDB.SetPlayerLevel` |
| `gacha_pull` | 비용을 내고 뽑기 실행 | `gacha_type`(버튼 클래스: NemoGachaButton, EquipmentGachaButton, TreasureGachaButton 등), `gacha_id`, `count` | `Gacha/GachaButton` |
| `ad_reward` | 보상형 광고 보상 지급 | `placement`(광고 위치 로그 문자열) | `Adjust/AdjustManager.OnReward` |
| `iap_purchase` | 결제 완료(영수증 확인 후) | `product_id` | `IAP/IAPManager.LogOrderCompleteEvent` |

유저 속성: `player_level`, `payer`("1" = 결제 경험), `last_clear_stage`(일반 스테이지 마지막 클리어 키).

## 콘솔에서 만들어 볼 퍼널

1. **첫날 이탈 지점**: `first_open` → `tutorial_step`(첫 id) → `tutorial_step`(마지막 id) → `stage_clear`(stage=1-1) → `stage_clear`(1-5) → `gacha_pull`.
2. **진행 벽**: `stage_fail`을 `stage`별로 보고, 같은 스테이지에서 실패가 몰리는 곳(그 뒤로 접속이 끊기는 곳)을 찾는다. `wave`로 어느 웨이브에서 지는지 본다.
3. **첫 결제까지**: `first_open` → `gacha_pull` → `iap_purchase`, 그리고 `payer` 속성별 리텐션 비교.
4. **광고 의존도**: `ad_reward`를 `placement`별로.

## 이벤트를 추가할 때

- `AnalyticsLog.Event("이름", new Firebase.Analytics.Parameter("키", 값))`. 이름은 영문 소문자+밑줄 40자 이내, 파라미터는 25개 이내.
- 게임 동작에 영향이 없는 자리(상태를 바꾼 뒤)에 넣고, 이 표에 한 줄 추가한다.
- 너무 자주 일어나는 동작(매 공격, 매 프레임)은 넣지 않는다.
