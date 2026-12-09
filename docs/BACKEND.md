# 뒤끝(Backnd) — 네모원정대 콘솔 현황과 SDK 요약

뒤끝 기능을 쓰거나 콘솔 설정이 필요한 작업을 할 때 먼저 본다. **콘솔은 조회만 하고, 테이블·리더보드·보상·차트·우편 등 무엇이든 바꿔야 하면 무엇을 왜 어떤 값으로 바꿀지 정리해 사용자에게 묻는다**(라이브 서비스, 사용자가 직접 하거나 명시적으로 허락한 것만).

- 콘솔: https://console.thebackend.io/ko/project/1ea3f14d34e89530ea88b3245bc82dc17d5f52ce1554049f19fce9219a847cfce18bb88918cdfe92e761b8b9a3bdd68565c5513c1dd200ae9e080da6ec80a0b8123e6d2d2533d04ee09c7141 (사용자의 Chrome 로그인으로 접속)
- SDK 문서: https://docs.backnd.com/sdk-docs/backend/base/start-up/
- 뒤끝 정기 점검: 2026-10-27(화) 10:00~14:00 KST, 모든 프로젝트 '점검 중'.

## A. 우리 콘솔 현황 (2026-10-21 조회)

### 게임 정보 테이블 (34개, 최대 100)
`Deck`만 스키마 정의, 나머지는 스키마 미정의. public은 `ShowUserData`, `Garden`, `Equipment`.
UserUploadedCloud, UnboxingData(언박싱 스튜디오), Tutorial, Tower(고대의 탑 랭킹), Title(유저 칭호), **SummerEventStage(이벤트 점수, 기간 이벤트 랭킹 공용)**, Stage, ShowUserData, Shop, SeasonPass, SeasonMission, QuizModeTable, QuizModeDailyTable, Quest, PvpScore, Player, NemoData_1, MainQuest, LoginData, LabTree, Items, InfinityMode, HardStage, GuildRadeScore, Goods, Garden, EventTableKey, Equipment, Dock, Deck, DailyDungeon, Attendance, ArtifactCollection, Ads.

### 리더보드 (20개)
- 기간 이벤트 랭킹은 **모두 `SummerEventStage > score`**에 "날짜 지정" 기간을 걸어 이벤트마다 새로 만들었다: 썸머 이벤트, 사막 사원 탐험, 어나더 월드(시즌1·2), 네모랜드 펀치킹, 봄맞이 피크닉, 노블컬렉션(2026-05-03~06-01). 테스트용(○○ 테스트)도 따로 만들었다.
- 상시: 무한모드 이지/노말/하드(`InfinityMode > *_result`, 매주 월 00:00), 퀴즈모드(`QuizModeTable`, 기간) / 퀴즈 일일(`QuizModeDailyTable`, 매일), 아레나(`PvpScore`, 매월 1일), 고대의 탑(`Tower`), 스테이지·하드 관리자 랭킹(`Stage`, `HardStage`, 초기화 없음), 길드 레이드 랭킹.
- 클라이언트는 리더보드 UUID를 하드코딩하지 않고 **차트 파일에서 읽는다**: `SummerEventSystem`이 `Backend.Chart.GetChartContents("194357")`의 첫 행 `key`를 `SMEventStageRankSystem("SummerEventStage", key, 저장버전)`에 넘긴다.

### 리더보드 보상
노블이벤트보상, 퀴즈모드 최종보상, 퀴즈모드 일일 보상, 아레나 종료 보상, 시즌1 아레나 보상, 길드 레이드 보상, 썸머이벤트 보상(이벤트 여러 개가 공유). 예: 노블이벤트보상 = `items` 차트(itemdata_260504.csv)의 상자 아이템 158~166을 1위 / 2위 / 3위 / 4-10 / 11-30 / 31-50 / 51-100 / 101-300 / 전체 보상으로 1개씩.

### 차트 (4개, 파일 31개)
`items`(적용 itemdata_260911.csv, 우편 사용), `titles`(player_title.csv, 우편 사용 — 칭호도 우편으로 줄 수 있다. 새 칭호를 추가하면 이 차트에도 올려야 한다), `event_keys`(랭킹 키 등, 적용 파일 없음), `pickup_gacha`(적용 파일 없음).

### 그 밖
- 펑션: 비활성.
- 우편: 아레나 시즌 Top 1/2/3/10/30/50/100 보상, 월드 컴플리트 1위 등은 관리자 우편으로 수동 발송한다.

## B. SDK 요약 (2026-10-21 문서 조사)

- 조사일: 2026-10-21. 기준 문서: https://docs.backnd.com (Unity SDK 베이스 **5.18.17** 기준 문서), 일부는 문서 저장소 원문(https://github.com/afi-backnd/backnd_developer_docs)에서 확인했다.
- 범위: `sdk-docs/backend/base` 전체 목차 + 콘솔 가이드의 리더보드·테이블·우편·차트 부분. 뒤끝 콘솔에는 접속하지 않았다.
- 표기: "문서에 없음"은 공식 문서에서 확인하지 못한 내용이다. 추측으로 채우지 않았다.

---

## 0. 네모원정대 프로젝트의 현재 상태 (읽기 전에 꼭 확인)

| 항목 | 내용 |
|---|---|
| 프로젝트 SDK | `Assets/TheBackend/Plugins/Backend.dll` FileVersion **5.18.0.0**. dll 안에 `ModifyGuildV5`, `ContributeGoodsV5`, `GetGuildInfoV4`, `ValidateReceipt`, `LeaderboardValuePolicy`가 없다. 따라서 **5.18.2 미만(5.18.0~5.18.1)** 으로 보인다. |
| dll에 있는 것 | `GetLeaderboards`, `GetLeaderboard`, `GetMyLeaderboard`, `GetOtherUserLeaderboardPlace`, `GetLeaderboardByScore`, `GetLeaderboardReward`, `GetPastLeaderboard`, `UpdateMyDataAndRefreshLeaderboard`, `UpdateUserScore`(URank), `GetPastRankList`, `ReceivePostItemAll`, `TransactionWriteV2`, `InsertLogV2`, `GetProbabilitys`, `CDN.*`, `SendUserPost` 등. 리더보드 기능은 전부 쓸 수 있다. |
| 랭킹 코드 | `RankDB.cs`, `InfinitieModeRankSystem.cs`, `PvpRankSystem.cs` 등은 **URank**(`Backend.URank.User.*`, `Backend.URank.Guild.*`)를 쓴다. 여름 이벤트 `SMEventStageRankSystem.cs`는 이미 **Leaderboard**(`Backend.Leaderboard.User.*`)를 쓴다. 기간 이벤트 랭킹은 이 파일이 선례다. |
| 우편 코드 | `PostDB.cs`는 `Backend.UPost.GetPostList(PostType.Admin/Rank/Coupon, 10)`을 SendQueue로 부르고, `ReceivePostItem`으로 수령한다. |
| SDK 업데이트 주의 | **5.18.7에서 URank 함수가 삭제됐다.** SDK를 5.18.7 이상으로 올리면 URank를 쓰는 코드가 전부 컴파일 에러가 난다. 업데이트하려면 먼저 URank를 Leaderboard로 옮겨야 한다. 차트(`Backend.Chart.*`)·확률(`Backend.Probability.*` 구버전)·길드 V3/V4·`Backend.Policy.GetPolicy`도 5.18.7에서 함께 삭제됐다. |

참고: https://docs.backnd.com/sdk-docs/backend/base/update-history/

---

## 1. 설치·초기화

### 1.1 설치
- `Backend-5.18.17.unitypackage`를 Import한다. 베이스와 뒤끝매치가 함께 들어 있다. 설치 후 상단 메뉴에 `The Backend`가 생긴다.
- 콘솔 `프로젝트 설정 > 인증 정보`의 **Client App Id**와 **Signature Key**를 `The Backend > Edit Settings`(Inspector)에 넣는다.
- SDK를 업데이트하면 Inspector 인증값이 초기화될 수 있다. 업데이트 노트를 먼저 읽는다.
- 새 채팅 SDK(BackndChat)를 함께 Import할 때는 `Backend.dll`을 덮어쓰는 항목의 체크를 해제한다.

### 1.2 초기화
- `Backend.Initialize()` / `Backend.Initialize(BackendCustomSetting)`은 동기 함수이고 `BackendReturnObject`를 돌려준다. 비동기 버전은 `Backend.InitializeAsync(callback)`과 `InitializeAsync(settings, callback)`이다.
- 성공하면 statusCode 204를 돌려준다. App ID나 Signature Key가 틀리면 404 NotFoundException, 비어 있으면 400 InitializeFail이다.
- 게임 실행 중 **한 번만** 호출한다. 다른 모든 함수보다 먼저 호출한다.
- `BackendCustomSetting`의 주요 옵션:
  - `timeOutSec`: 기본 100초, 범위 30~100.
  - `useAsyncPoll`: 비동기 콜백을 메인 스레드에서 처리한다. 기본 false이고 HTTP_CLIENT 네트워크 타입에서만 동작한다.
  - `isSendLogReport`, `functionAuthKey`(뒤끝펑션), `packageName`, `waitUntilInitializeFinish`.
- `BackendCustomSetting`을 넘기면 Inspector 값은 무시된다. 두 방식을 섞지 않는다.
- 스크립트에는 `using BackEnd;`를 선언한다. 네임스페이스는 `BackEnd`이고 객체는 `Backend`다(대소문자 주의).

참고: https://docs.backnd.com/sdk-docs/backend/base/start-up/ , https://docs.backnd.com/sdk-docs/backend/base/sdk-initialize/ , https://docs.backnd.com/sdk-docs/backend/base/knowhow/basic/

---

## 2. 호출 방식: 동기 / 비동기 / SendQueue

| 방식 | 형태 | 콜백 스레드 | 권장 상황 |
|---|---|---|---|
| 동기 | `var bro = Backend.X.Y(args);` | 없음. 호출하는 동안 메인 스레드가 멈춘다. | 로그인, 토큰 갱신, 영수증 검증, 결제 아이템 지급처럼 반드시 끝나야 하는 처리 |
| 비동기 | `Backend.X.Y(args, bro => {...});` | 기본은 IO 스레드라서 Unity 객체와 UI에 접근할 수 없다. `useAsyncPoll`을 쓰면 메인 스레드에서 실행된다. | 대부분. 동시 요청은 8개 이하, 순서가 상관없을 때, 종료 시 저장 |
| SendQueue | `SendQueue.Enqueue(Backend.X.Y, args, bro => {...});` | **메인 스레드** | 순차 실행이 필요할 때. 문서가 대부분의 상황에 권장한다. |

- 비동기 호출은 순서를 보장하지 않는다. **같은 row, 같은 길드 메타·굿즈, 같은 랭킹을 동시에 비동기로 갱신하지 않는다.** 일부 요청이 실패할 수 있다.
- for 루프에서 비동기를 한꺼번에 부르면 요청이 비정상적으로 지연된다. 5.3.0 미만에서는 동시 4개 이상이면 지연된다.
- SendQueue는 요청을 많이 넣으면 뒤로 밀린다.
- **SendQueue를 쓸 수 없는 함수가 있다.** 리더보드 조회 계열(`GetLeaderboards`, `GetLeaderboard`, `GetMyLeaderboard`, `GetOtherUserLeaderboardPlace`, `GetLeaderboardByScore`, `GetLeaderboardReward`, `GetPastLeaderboard`), `Backend.CDN.*`, `Backend.Group.Table.Get`이 그렇다. 이 함수들은 동기나 비동기 콜백으로 부른다. 기존 URank 함수는 SendQueue로 부를 수 있었기 때문에, 그대로 옮기면 안 된다.
- 5.12.0부터 서버 요청이 메인 스레드에서 처리되므로, 에러 핸들러를 위해 `Poll`을 따로 선언하지 않아도 된다.

참고: https://docs.backnd.com/sdk-docs/backend/base/knowhow/sync-async/send-queue/ , https://docs.backnd.com/sdk-docs/backend/base/knowhow/sync-async/async/functions/

---

## 3. BackendReturnObject와 에러 처리

### 3.1 BackendReturnObject 주요 메서드
- 상태: `IsSuccess()`(200번대이면 true), `IsServerError()`(500번대), `GetStatusCode()`, `GetErrorCode()`, `GetMessage()`
- 값: `GetReturnValue()`(문자열), `GetReturnValuetoJSON()`(LitJson JsonData), `GetFlattenJSON()`(타입 표기 제거), `Rows()`, `FlattenRows()`, `GetInDate()`
- 페이징: `FirstKeystring()` / `HasFirstKey()`(게임정보), `LastEvaluatedKeyString()`(공지·이벤트)

### 3.2 타입 표기(마샬링)
- 옛 API는 값을 `{"S":"문자열"}`, `{"N":"123"}`, `{"L":[...]}`, `{"M":{...}}`처럼 타입으로 감싸서 돌려준다.
- 압축 컬럼이 있는 테이블, Leaderboard, UPost는 타입 표기 없이(언마샬) 돌려준다.
- 어느 쪽이든 같은 코드로 다루려면 `FlattenRows()`나 `GetFlattenJSON()`으로 파싱한다.

### 3.3 공통 에러 (서버)

| status | errorCode / message | 의미 | 처리 |
|---|---|---|---|
| 400 | HttpRequestException | 일시적인 네트워크 불안정 | 재시도. `IsClientRequestFailError()` |
| 401 | bad accessToken | 토큰이 만료됐거나 다른 기기에서 로그인함 | 토큰 갱신 또는 재로그인. `IsBadAccessTokenError()` |
| 401 | bad client_date | 기기 시간이 10분 이상 틀림 | 기기 시간 확인 |
| 401 | bad serverStatus: maintenance | 서버 점검 중 | 점검 안내. `IsMaintenanceError()` |
| 403 | Forbidden (과다 호출) | 한 IP에서 초당 1회를 넘게 호출해 5분간 차단됨 | `IsTooManyRequestError()`. 요청을 멈춘다. |
| 403 | Forbidden by Local | 차단 기간 중에 보낸 요청 | 보내지 않는다. |
| 403 | blocked device | 기기가 차단됨 | 재시도하지 않는다. `IsDeviceBlockError()` |
| 403 | 테스트 모드 | 테스트 모드는 활성 유저 10명이 상한 | 서버 설정 확인 |
| 408 | Timeout | 서버 20초 / SDK 기본 100초 | 재시도 |
| 410 | Gone | 5.7.0 이상으로 올린 뒤 유저 정보 갱신이 덜 됨 | 로그인을 한 번 더 한다. |
| 424 | FailedDependency | 무료 플랜 한도 초과 | 플랜 확인 |
| 429 | ProvisionThroughputExceeded | DB 처리량 초과 | 백오프 후 재시도 |
| 5xx | 서버 과부하·타임아웃 | 복잡한 쿼리나 큰 테이블 | `IsServerError()`. 쿼리를 단순하게 한다. |

- 과다 호출 에러는 429가 아니라 **403**이다. 429는 DB 처리량 에러다.
- 전역 핸들러는 `Backend.ErrorHandler.OnMaintenanceError`, `OnTooManyRequestError`, `OnTooManyRequestByLocalError`, `OnOtherDeviceLoginDetectedError`, `OnDeviceBlockError`다. `OnDeviceBlockError`는 Inspector에서 Auto Refresh Token을 켜야 동작한다. `Backend.IsInitialized`를 확인한 뒤에 등록한다.
- 에러 메시지는 완전 일치가 아니라 "포함" 여부로 비교하라고 문서가 권장한다.

참고: https://docs.backnd.com/sdk-docs/backend/base/knowhow/object-for-return/start/ , https://docs.backnd.com/sdk-docs/backend/base/common-errors/on-server/ , https://docs.backnd.com/sdk-docs/backend/base/common-errors/handlers/unity-main-thread-request/ , https://docs.backnd.com/sdk-docs/backend/base/common-errors/for-blocking-device/

---

## 4. 요금(과금) 최적화 요점

- 과금 항목은 호출 횟수, DB 읽기·쓰기 처리량, 저장 용량, 백업이다. 단가는 문서에 없다.
- 문서의 권장 사항:
  - 영구 에러(점검, 토큰 만료)를 반복 재시도하지 않는다. 모르는 에러에서는 재시도를 멈추고 에러 UI를 띄운다.
  - 상태 확인 함수를 매초 폴링하지 말고 `OnMaintenanceError` 같은 핸들러를 쓴다.
  - 차트와 고정 데이터는 로그인 후 한 번 받아 캐시한다.
  - 새 row를 Insert하지 말고 기존 row를 `UpdateV2`로 수정한다.
  - 여러 쓰기는 트랜잭션으로 묶는다(최대 10개).
  - 자동 저장 주기는 5~20분이다(예: 10분).
  - **랭킹 조회는 5~20분 캐시**한다(예: 10분). 길드 정보와 길드 랭킹은 약 5분 캐시한다.
  - 우편은 수 초가 아니라 20~30분 간격으로 조회한다. 구버전 `GetPostListV2`는 한 번에 100개를 읽어 읽기량이 크다.
  - 우편 수령과 결제 영수증은 즉시 저장하고, 일반 재화 변화는 주기 저장에 묶는다.
  - 게임 로그는 `InsertLogV2`를 쓰고 보관 기간(`graceDays`, 기본 90일)을 줄인다.
  - 랜덤 조회는 신버전 `Backend.RandomInfo.GetRandomData`를 쓴다.
- 리더보드 초기화 때 "필드 0 초기화"를 켜면 참여자 수만큼 DB 처리량이 생긴다.

참고: https://docs.backnd.com/sdk-docs/backend/base/optimize-cost/

---

## 5. 로그인·회원 (`Backend.BMember`)

| 기능 | 대표 API | 비고 |
|---|---|---|
| 커스텀 가입/로그인 | `CustomSignUp(id, pw[, etc])`, `CustomLogin(id, pw)` | `UpdateCustomEmail`, `FindCustomID`, `ConfirmCustomPassword` |
| 게스트 | `GuestLogin([etc])`, `GetGuestID()`, `DeleteGuestInfo()` | ID 형식은 `guest-<UUID>`이고 기기 로컬에 저장된다. 앱을 삭제하거나 기기를 바꾸면 **복구할 수 없다**(서버 데이터는 남는다). 유저에게 반드시 고지해야 한다. |
| 페더레이션 | `AuthorizeFederation(token, FederationType.X)`, `CheckUserInBackend`, `ChangeCustomToFederation`, `ChangeToFederation`, `UpdateFederationEmail` | Google(GPGS V2), Apple, Facebook, LINE, Steam. 게스트를 페더레이션으로 전환한 뒤에는 게스트 로그인이 `bad customId`로 실패한다. |
| 토큰 | `LoginWithTheBackendToken()`, `RefreshTheBackendToken()`, `IsAccessTokenAlive()` | access_token은 1일, refresh_token은 1년. 유저당 유효한 access_token은 하나뿐이라서, 다른 기기에서 로그인하면 이전 기기는 401이 된다. |
| 내 정보 | `GetUserInfo()`, `GetUserInfoV2()` | 로그인 후 `Backend.UserNickName`, `Backend.UserInDate`, `Backend.UID`(웹 쿠폰용)를 쓸 수 있다. |
| 닉네임 | `CreateNickname(n)`, `UpdateNickname(n)`, `CheckNicknameDuplication(n)` | 20자 이하, 앞뒤 공백 불가. 중복이면 409. |
| 국가 | `UpdateCountryCode`, `GetMyCountryCode`, `GetCountryCodeByIndate` | |
| 로그아웃 | `Logout()` | 토큰이 만료된다. |
| 탈퇴 | `WithdrawAccount([graceHours])` | 0이면 즉시 탈퇴하고, 데이터는 다음 정시에 삭제된다. 유예 기간 중에 로그인하면 탈퇴가 취소된다. 구 함수 `SignOut`은 유예가 7일로 고정이다. Apple 로그인을 쓰면 `RevokeAppleToken`이 필요하다. |
| 멀티 캐릭터 | `Backend.MultiCharacter.*` (`CreateCharacter`, `SelectCharacter` 등) | 5.18.14에서 `Backend.MultiCharacter.Account`가 삭제되고 `Backend.BMember`로 통합됐다. |

- 닉네임이 없는 유저는 랭킹 응답에서 `nickname` 키가 빠진다(아래 랭킹 절 참고).

참고: https://docs.backnd.com/sdk-docs/backend/base/user/signup-and-login/ , https://docs.backnd.com/sdk-docs/backend/base/user/guest/signup-and-login/ , https://docs.backnd.com/sdk-docs/backend/base/user/token/accesstoken/ , https://docs.backnd.com/sdk-docs/backend/base/user/nickname/insert/ , https://docs.backnd.com/sdk-docs/backend/base/user/withdraw/ , https://docs.backnd.com/sdk-docs/backend/base/user/federation/basic/

---

## 6. 게임 정보 (`Backend.GameData`)

### 6.1 테이블 개념 (콘솔 `게임 정보 관리 > 테이블`)
- 테이블은 콘솔에서 먼저 만든다. 최대 **100개**다. 이름은 32자 이하, 영문·숫자·언더스코어만 쓸 수 있고 영문으로 시작해야 한다. **이름은 나중에 바꿀 수 없다.**
- Public / Private:

| 테이블 | 읽기 | 쓰기 |
|---|---|---|
| public | 모든 유저의 데이터를 돌려준다. | 다른 유저의 row도 수정할 수 있다(SDK 5.4.0 이상). |
| private | 자기 데이터만 돌려준다. | 자기 데이터만 수정할 수 있다. |

  - 타입은 나중에 수정할 수 있다. 다만 **리더보드에 연결된 테이블을 Public으로 바꾸면** 리더보드 갱신이 `400 bad public Table`로 실패한다. **리더보드용 테이블은 반드시 Private로 둔다.**
- 스키마:
  - 정의 테이블: 콘솔에서만 컬럼을 늘릴 수 있다. 기본값과 **압축 컬럼**을 지원한다. 스키마는 생성 후 바꿀 수 없다. 타입은 datetime, string, list, map, bool, int, float, double이다.
  - 미정의 테이블: NoSQL처럼 클라이언트가 컬럼을 자유롭게 추가한다. 압축 컬럼은 쓸 수 없다.
- 비활성 테이블은 SDK에서 접근하면 412 PreconditionFailed가 난다.
- 테이블을 삭제해도 메타데이터만 지워진다. 데이터는 따로 초기화하거나 삭제해야 한다.
- 용량: **row 하나에 400KB**(넘으면 413), 한 번에 컬럼 **약 290개**(넘으면 400 ValidationException).
- 숫자: 정수는 9007199254740991(2^53-1)까지 안전하다. 이보다 크면 낮은 자릿수가 깨진다. double은 유효숫자 16~18자리이고, C#에서 지수 표기로 올 수 있다.
- 예약 컬럼(param에 넣으면 무시되거나 405): `gamer_id`, `inDate`, `updatedAt`, `owner_inDate`, `client_date`, `partition`, `sender`, `receiver`, `reservationDate`.

### 6.2 API

| 기능 | API (동기 기준. 모두 비동기 콜백과 SendQueue를 지원) | 핵심 |
|---|---|---|
| 테이블 목록 | `GetTableList()` | |
| 삽입 | `Insert(table[, Param])` | 새 row의 inDate는 `bro.GetInDate()`로 얻는다. 성공하면 200. |
| 내 row 1개 | `GetMyData(table, inDate[, select[]])` | public이든 private이든 자기 데이터만 돌려준다. row가 없어도 200이고 `row`가 빈 객체다. |
| 내 row 조건 조회 | `GetMyData(table, where[, select][, limit][, firstKey])` | **limit 1~100**(기본 10). 결과가 없어도 200이고 `rows`가 빈 배열이다. **IsSuccess만 믿지 말고 row 수를 확인한다.** |
| 전체 유저 조회 | `Get(table, where[, limit][, select][, firstKey][, TableSortOrder])` | limit 1~100, 기본 DESC. private 테이블이면 자기 row만 나온다. 특정 유저의 public row는 `where.Equal("owner_inDate", gamerInDate)`로 찾는다. |
| inDate 직접 조회 | `GetV2(table, inDate, owner_inDate[, select])` | public이면 다른 유저 row도 읽는다. |
| 수정 (권장) | `UpdateV2(table, inDate, owner_inDate, Param)` | 내 row(public/private)와 **다른 유저의 public row**를 수정할 수 있다. param에 있는 컬럼만 바뀐다. 성공하면 204. 다른 유저의 private row를 고치려 하면 403. |
| 수정 (쿼리) | `Update(table, where, Param)` | **자기 데이터만** 수정한다. where에 여러 row가 걸리면 가장 최근 Insert한 row 하나만 바뀐다. |
| 연산 | `UpdateWithCalculationV2(table, inDate, owner_inDate, Param)` / `UpdateWithCalculation(table, where, Param)` | `param.AddCalculation(col, GameInfoOperator.addition/subtraction..., v)`를 쓴다. `Add()`와 섞으면 에러다. 숫자 컬럼만 된다. 단순 Update보다 DB 사용량이 크다. |
| 삭제 | `DeleteV2(table, inDate, owner_inDate)` / `Delete(table, where)` | |
| 트랜잭션 쓰기 | `TransactionWriteV2(List<TransactionValue>)` | **최대 10개**. 하나라도 실패하면 전부 실패한다. 같은 row에 작업 2개를 넣을 수 없다. inDate 기준 작업은 `SetUpdateV2`/`SetDeleteV2`만 쓴다. Insert가 있으면 200과 `putItem`, 없으면 204. |
| 트랜잭션 읽기 | `TransactionReadV2(...)` | `SetGet(Where)`, `SetGetV2(inDate)` |
| Where | `Equal`, `NotEqual`, `Greater(OrEqual)`, `Less(OrEqual)`, `Between`, `IsNull`, `IsNotNull`, `IsEmpty`, `IsNotEmpty`, `Contains`, `NotContains`, `BeginsWith` | Or 조건은 없다. 테이블에 있는 컬럼만 검색된다. 닉네임으로는 직접 검색할 수 없다. |

- 페이징: 응답의 `firstKey`가 null이면 끝이다. 값이 있으면 다음 호출에 넘긴다. firstKey를 생략하면 가장 최근 Insert한 데이터부터 나온다.
- 비동기로 같은 row를 동시에 쓰면 일부가 실패할 수 있다.

### 6.3 유저 데이터 관리 (`Backend.PlayerData`)와 클라우드 세이브
- 목차에는 `Backend.PlayerData`(`InsertData`, `UpdateData`, `UpdateDataWithCalculation`, `DeleteData`, `GetMyData`, `GetOtherData`, `GetAllData`, `TransactionWrite/Read`)가 따로 있다. 게임 정보와 비슷한 별도 데이터 계층이다. 두 기능을 비교하는 설명은 문서에 없다. 네모원정대는 `GetOtherData`를 한 곳에서 쓴다.
- 리더보드 집계 대상으로 "데이터베이스(Database 서비스) 테이블"도 고를 수 있다. 이 경우 SDK 5.18.5 이상이 필요하다.
- 클라우드 세이브: `GetCollectionNames`, `Upload`, `Download`, `Delete`.

참고: https://docs.backnd.com/guide/console-guide/backnd-base/game-information/table/ , https://docs.backnd.com/sdk-docs/backend/base/game-information/insert/ , https://docs.backnd.com/sdk-docs/backend/base/game-information/get-own-game/using-query/ , https://docs.backnd.com/sdk-docs/backend/base/game-information/get-all/using-query/ , https://docs.backnd.com/sdk-docs/backend/base/game-information/update/using-indate/ , https://docs.backnd.com/sdk-docs/backend/base/game-information/update/using-query/ , https://docs.backnd.com/sdk-docs/backend/base/game-information/calculate/using-indate/ , https://docs.backnd.com/sdk-docs/backend/base/game-information/transaction/write-v2/ , https://docs.backnd.com/sdk-docs/backend/base/game-information/clause-where/basic/ , https://docs.backnd.com/sdk-docs/backend/base/game-information/compress-caution/ , https://docs.backnd.com/sdk-docs/backend/base/player-data/compress-caution/

---

## 7. 차트 (`Backend.CDN.Content`)

- 콘솔 `차트 관리`에서 csv/xlsx를 올린다. 우편 보상에 쓸 차트는 **생성할 때 "우편 사용"을 켜야** 관리자 우편과 랭킹 보상의 아이템 목록에 나온다.
- 신 API (CDN):
  - `Backend.CDN.Content.Table.Get([folderId])`: 차트 목록(`chartName`, `chartId`, `selectedChartFileId`). 파일이 선택되지 않은 차트는 빠진다.
  - `Backend.CDN.Content.Get(List<ContentTableItem>[, progress, callback])`: 내용을 받는다. 결과는 `GetContentDictionarySortByChartId()`로 읽고, 키는 **차트 ID**다(파일 ID가 아니다).
  - 로컬 캐시: `Backend.CDN.Content.Local.Save / Load / Update / Delete / Reset`.
  - 모두 SendQueue로 부를 수 없다.
- 구 API: `Backend.Chart.GetChartListV2`, `GetChartContents`, `GetAllChartAndSaveV2`, `GetLocalChartData` 등. 전부 Deprecated이고 **5.18.7에서 삭제**됐다. `GetContentDictionarySortByChartName`은 5.18.0에서 Deprecated됐다(ChartId 버전을 쓴다).
- 권장 사용법: 로그인 후 한 번 받아 로컬에 저장하고 캐시한다.

참고: https://docs.backnd.com/sdk-docs/backend/base/chart/chart-table/ , https://docs.backnd.com/sdk-docs/backend/base/chart/chart-content/ , https://docs.backnd.com/sdk-docs/backend/base/chart/Local/save/

---

## 8. 확률 (`Backend.CDN.Probability`, `Backend.Probability`)

- 콘솔 `확률 관리`에 확률 카드(파일)를 올린다. 확률은 소수점 **7자리**까지 쓸 수 있고, 8자리 이상이면 500 에러가 난다.
- `Backend.CDN.Probability.Table.Get()`: 카드 목록. `Backend.CDN.Probability.Get(...)`: 내용.
- 뽑기:
  - `Backend.Probability.GetProbability(cardFileId)`: 1회.
  - `Backend.Probability.GetProbabilitys(cardFileId, count)`: n회, **최대 100회**. 확률 카드 version2에서만 된다.
  - 결과는 `GetFlattenJSON()["elements"]`로 읽는다.
- 구 API `GetProbabilityCardListV2`, `GetProbabilityContents`는 Deprecated다.

참고: https://docs.backnd.com/sdk-docs/backend/base/probability/probability-table/ , https://docs.backnd.com/sdk-docs/backend/base/probability/lotto-by-number/

---

## 9. 우편 (`Backend.UPost`)

### 9.1 신/구 우편

| 항목 | 구버전 `Backend.Social.Post` | 신버전 `Backend.UPost` (권장) |
|---|---|---|
| 조회 | `GetPostListV2()`: 최근 100개를 한 번에 | `GetPostList(PostType, limit)`: 종류별로 조회. 오래된 수령 가능 우편부터 limit개씩 |
| 수령 | `ReceiveAdminPostItemV2(inDate)` | `ReceivePostItem(PostType, inDate)`, `ReceivePostItemAll(PostType)` |
| 관리자 우편 아이템 | 아이템이 1종인 우편만 | 여러 종 |
| JSON | 타입 표기(S/N/M/L) 있음 | 타입 표기 없음 |

### 9.2 우편 종류와 만료

| 종류 (`PostType`) | 발신 | 만료 | 삭제 시점 | 실시간 알림 |
|---|---|---|---|---|
| Admin (관리자) | 콘솔 | 1/3/6/12/24시간, 7/15/30일 중 선택 | 수령하면 자동 삭제 | 지원 |
| **Rank (랭킹 보상)** | 서버(리더보드 초기화 시 자동) | **지급 후 7일** | 수령하면 자동 삭제 | **미지원** |
| Coupon | 웹 쿠폰 페이지 | 기한 없음 | 수령하면 삭제 | 미지원 |
| Webshop | 웹숍 구매 | 30일 | 수령하면 삭제 | |
| User (유저) | 유저 | 15일 | `DeleteUserPost`를 호출해야 삭제 | 지원 |

- 종류마다 최대 100개까지 받을 수 있다.
- 만료된 우편은 목록에서 사라지고 발신자에게 돌아가지 않는다.

### 9.3 API
- `Backend.UPost.GetPostList(PostType.X[, limit])`
  - limit은 **10~100**(기본 10). 10 미만을 넣으면 10이 된다.
  - 우편이 없으면 `{"postList":[]}`.
  - 공통 필드: `title`, `content`, `author`, `nickname`, `inDate`, `sentDate`, `expirationDate`, `reservationDate`, `items[]`(`item`, `itemCount`, `chartName`).
  - 랭킹 우편은 `rankType`("user"/"guild")과 언어별 `postTitle`이 추가된다. 아이템은 1종이다.
  - 유저 국가 코드에 맞는 관리자 우편이 있으면 그 언어로 돌려준다.
- `Backend.UPost.ReceivePostItem(PostType, postInDate)`
  - **GetPostList로 목록에 올라온 우편만** 수령할 수 있다. PostType이 다르면 수령되지 않는다.
  - 반환은 `postItems[]`. 없는 inDate이면 404 "post not found".
  - **아이템은 DB에 자동 반영되지 않는다.** 클라이언트가 지급하고 저장해야 한다. 중복 지급을 막는 장치(멱등성)는 문서에 없으니 직접 설계한다.
- `Backend.UPost.ReceivePostItemAll(PostType)`: 목록에 올라온 해당 종류를 전부 수령한다. 남은 우편이 없으면 404.
- `Backend.UPost.SendUserPost(receiverInDate, PostItem)`
  - 보낸 사람의 게임 정보 셀(TableName, RowInDate, Column)을 아이템으로 보낸다. 보낸 뒤 그 셀은 `NULL`이 된다.
  - 하루 **50통**, 넘으면 429. 회수할 수 없다. 제목 1~20자, 내용 1~50자.
- `DeleteUserPost(...)`: 유저 우편 삭제.

### 9.4 콘솔 관리자 우편
- 대상은 전체 또는 특정 유저(최대 1,000명). 즉시, 예약, 반복 발송을 고를 수 있다(30분 단위). 같은 시각에 두 통을 보낼 수 없다.
- 국가별 버전은 최대 5개. 아이템은 0~10종이다.
- 발송을 삭제하면 이미 수령한 아이템은 남고, 수령하지 않은 아이템은 소멸한다.
- 랭킹 보상 발송 내역은 콘솔 `우편 발송 > 랭킹 보상` 탭에서 본다. 제목은 "랭킹명(시작-끝)"처럼 자동으로 만들어지고, 전체 보상은 "전체 대상"으로 표기된다. 상세 화면에는 **수령한 유저만** 나온다.
- 구버전 웹숍 우편(5.18.6 이하)은 `Backend.NewFunctions.Mail.*((MailType)5)`로 읽는다.

참고: https://docs.backnd.com/sdk-docs/backend/base/post/difference-to-old/ , https://docs.backnd.com/sdk-docs/backend/base/post/kinds/ , https://docs.backnd.com/sdk-docs/backend/base/post/get-list/adminstrator/ , https://docs.backnd.com/sdk-docs/backend/base/post/get-list/rank/ , https://docs.backnd.com/sdk-docs/backend/base/post/get-one/console-post/ , https://docs.backnd.com/sdk-docs/backend/base/post/get-all/console-post/ , https://docs.backnd.com/sdk-docs/backend/base/post/send/ , https://docs.backnd.com/guide/console-guide/backnd-base/post/adminstrator/ , https://docs.backnd.com/guide/console-guide/backnd-base/post/reward-rank/

---

## 10. 랭킹 — 리더보드(신규) / URank / 구버전 랭킹 ★

### 10.1 세 가지 랭킹의 관계

| 구분 | 콘솔 | SDK | 상태 |
|---|---|---|---|
| **리더보드** (콘솔 메뉴 "리더보드", 문서상 "신규 랭킹") | 지금 새로 만들 수 있는 유일한 랭킹 | `Backend.Leaderboard.User.*`, `Backend.Leaderboard.Guild.*` | **권장** |
| URank | 같은 리더보드 UUID를 쓴다 | `Backend.URank.User.*`, `Backend.URank.Guild.*` | 문서가 `[Legacy] 랭킹 관리`로 숨김 처리했다. **5.18.7에서 삭제** |
| 구버전 랭킹 / 구버전 실시간 랭킹 | **새로 만들 수 없다.** 이미 만든 것은 계속 동작한다. | 더 오래된 함수 | 구버전 랭킹은 하루 4회(06/12/18/24시 KST) 집계하고, 보상은 최대 100위까지다. |

- URank와 Leaderboard는 **같은 콘솔 리더보드(UUID)**를 대상으로 한다. URank 문서도 uuid를 `GetLeaderboards`로 확인하라고 안내한다. 차이는 SDK 함수 쪽에 있다.

| 항목 | Leaderboard | URank |
|---|---|---|
| 그룹 구분 리더보드 | 소속 그룹의 리더보드를 갱신하고 조회한다. | 그룹에 속해 있어도 **NULL 그룹에만** 등록되고 조회된다. |
| 응답 | 언마샬(타입 표기 없음), `rows`와 `totalCount` | 타입 표기(`{"S":..}`)가 있다. 점수 컬럼 이름은 항상 `score`다. |
| 에러 메시지 | leaderboard 기준 문구 | rank 기준 문구 |
| SendQueue | **조회 함수는 쓸 수 없다** | 쓸 수 있다 |

- 함수 대응:

| URank (구) | Leaderboard (신) |
|---|---|
| `URank.User.GetRankTableList` | `Leaderboard.User.GetLeaderboards` |
| `URank.User.UpdateUserScore(uuid, table, rowInDate, param)` | `Leaderboard.User.UpdateMyDataAndRefreshLeaderboard(uuid, table, rowInDate, param)` |
| `URank.User.GetRankList(uuid[, limit][, offset])` | `Leaderboard.User.GetLeaderboard(uuid[, limit][, offset])` |
| `URank.User.GetMyRank(uuid[, gap])` | `Leaderboard.User.GetMyLeaderboard(uuid[, gap])` |
| `URank.User.GetUserRank(uuid, inDate[, gap])` | `Leaderboard.User.GetOtherUserLeaderboardPlace(uuid, inDate[, gap])` |
| `URank.User.GetRankListByScore` | `Leaderboard.User.GetLeaderboardByScore(uuid, score)` |
| `URank.User.GetRankRewardList` | `Leaderboard.User.GetLeaderboardReward(uuid)` |
| `URank.User.GetPastRankList(uuid, limit, offset)` (limit 1~100) | `Leaderboard.User.GetPastLeaderboard(uuid, limit, offset)` (limit 1~50) |
| `URank.Guild.UpdateGuildMetaData` | `Leaderboard.Guild.UpdateGuildInfoAndRefreshLeaderboard(uuid, metaKey, value)` |
| `URank.Guild.ContributeGuildGoods` / `UseGuildGoods` | `Leaderboard.Guild.UpdateMyGuildGoodsAndRefreshLeaderboard(uuid, goodsType, GoodsUse.Give/Spend, value)` |
| `URank.Guild.GetMyGuildRank`, `GetGuildRank`, ... | `Leaderboard.Guild.GetMyLeaderboard`, `GetOtherGuildLeaderboardPlace`, ... |

- **혼용 금지:** 같은 유저가 URank 갱신과 Leaderboard 갱신을 섞어 쓰면 NULL 그룹과 소속 그룹 양쪽에 점수가 들어갈 수 있다.
- 공식 "랭킹 기능 구현하기" 가이드 예제는 아직 `URank.User.UpdateUserScore`를 쓴다. 이 부분은 문서가 갱신되지 않은 것이다. 새 코드는 Leaderboard로 쓴다.

참고: https://docs.backnd.com/sdk-docs/backend/base/leaderboard/difference-to-rank/ , https://docs.backnd.com/guide/console-guide/backnd-base/rank/old-rank/ , https://docs.backnd.com/guide/console-guide/backnd-base/rank/old-realtime/ , https://docs.backnd.com/sdk-docs/backend/base/guideline/rank/insert/ , (Legacy URank 원문) https://github.com/afi-backnd/backnd_developer_docs/tree/HEAD/sdk-docs/backend/02-base/14-rank

### 10.2 콘솔 사전 설정 (리더보드 생성)
1. **게임 정보 테이블을 만든다.** 반드시 **Private**이어야 하고, 점수 컬럼은 **숫자형**이어야 한다. 스키마는 자유다.
   - **유저당 row 1개**로 운영한다. 초기화 때 "필드 0 초기화"가 유저의 **가장 최근 생성 row**에 적용되므로, row가 여럿이면 엉뚱한 row가 0이 될 수 있다.
2. 콘솔 `리더보드 > 리더보드 생성하기`에서 아래 항목을 정한다.
   - **그룹 구분 여부**
     - 구분하면 그룹마다 따로 집계하고, 그룹이 NULL인 유저는 정산과 **보상에서 제외**된다.
     - 구분하지 않으면 리더보드가 1개다.
     - 길드 리더보드는 구분하지 않는 쪽을 권장한다.
   - **초기화 주기**
     - 매일, 매주, 매N월(최대 6개월), 없음(누적), **날짜 지정**(시작일·종료일을 정하고 반복하지 않음).
     - 초기화 시각은 00~23시 중에서 고른다.
     - "없음"은 초기화가 없으므로 **보상을 줄 수 없다.**
     - "날짜 지정"은 **종료 하루 뒤에 초기화**된다. 이때 보상이 정산된다.
   - **집계 대상**: 유저 또는 길드(길드는 메타 또는 굿즈 기준).
   - **집계 필드**: 테이블과 숫자 컬럼. 콘솔은 그 테이블의 최근 100개 데이터를 보고 필드 목록을 보여 준다.
   - **추가 항목(extraData)**: 유저 리더보드만 된다. 256바이트 이하.
   - **필드 초기화**
     - 초기화 때 집계 필드를 0으로 만들지 고른다. 추가 항목은 초기화되지 않는다.
     - 게임 정보 테이블이면 이번 주기에 갱신한 유저만, DB 테이블이면 전체 유저가 대상이다.
     - 참여자 수만큼 DB 처리량이 생긴다.
   - **정렬**: 내림차순 또는 오름차순.
   - **보상 테이블**과 **언어별 보상 우편 제목**.
3. 만든 뒤 **UUID**를 복사한다. 코드는 UUID로 리더보드를 가리킨다.
4. 생성 후 수정할 수 있는 것은 **보상 테이블과 보상 우편 제목뿐**이다. 주기, 테이블, 컬럼, 정렬을 바꾸는 방법은 문서에 없다. 바꿔야 하면 새로 만든다고 보는 것이 안전하다.
5. 리더보드 최대 개수는 문서에 없다.

참고: https://docs.backnd.com/guide/console-guide/backnd-base/rank/details/ , https://docs.backnd.com/guide/console-guide/backnd-base/rank/create/ , https://docs.backnd.com/guide/console-guide/backnd-base/rank/modify/ , https://docs.backnd.com/guide/getting-started/how-to-use/rank (원문: guide/getting-started/02-how-to-use/05-rank.md)

### 10.3 초기화 타이밍과 1시간 잠금 ★
- 여러 프로젝트와 리더보드를 차례로 초기화하기 때문에, **초기화는 설정 시각부터 1시간 안에** 일어난다. 정각에 바로 되지 않을 수 있다.
- **초기화가 시작된 뒤 1시간 동안** 다음이 막힌다.
  - 리더보드 갱신: `UpdateMyDataAndRefreshLeaderboard`가 **428 Precondition Required**("ranking is being counted").
  - 콘솔 점수 수정과 순위 삭제.
  - 길드 메타·굿즈 V5 변경: 428.
- 콘솔 즉시 초기화는 예정 시각 앞뒤 1시간(예: 4시 예정이면 3~5시) 동안 쓸 수 없다. 초기화 예약이 있는 리더보드에서만 된다.
- 기간이 끝난 **일회성(날짜 지정) 리더보드에 갱신하면 428**이다. 이벤트가 끝난 뒤 클라이언트가 계속 갱신을 시도하지 않게 막는다.
- 동점은 정렬 기준과 같은 방향으로 gamer_id(UUID)를 사전순 정렬해 가린다.
- 순위는 점수를 갱신하는 즉시 **실시간**으로 집계된다.
- 탈퇴하거나 삭제된 유저도 콘솔에서 순위를 지우거나 초기화하기 전까지 순위에 남는다.

### 10.4 보상 자동 지급 (우편) ★
- 설정 위치: 콘솔 리더보드의 **보상** 탭 → "보상 생성하기". 아이템은 **차트**에서 고른다. 차트는 우편 사용이 켜져 있어야 한다.
  - 보상 구간(같은 보상을 받는 순위 범위)은 **최대 20개**다.
  - 순위는 **최대 10,000위**까지 지정할 수 있다. 한 구간은 **최대 3,000위**까지다.
  - **전체 보상**(참여자 전원)을 별도로 1개 둘 수 있다. 한 번의 초기화에서 유저가 받을 수 있는 보상은 **최대 2개**(전체 보상 + 순위 보상)다.
  - 보상에 쓰는 차트가 바뀌면 리더보드 보상도 다시 설정해야 한다.
- 지급 흐름:
  1. 리더보드가 초기화될 때 서버가 최종 순위로 정산한다.
  2. 대상 유저에게 **랭킹 보상 우편(`PostType.Rank`)**이 자동 발송된다. 클라이언트가 할 일은 없다.
  3. 클라이언트는 `Backend.UPost.GetPostList(PostType.Rank, n)`으로 목록을 받는다. 그다음 `ReceivePostItem(PostType.Rank, inDate)`나 `ReceivePostItemAll(PostType.Rank)`으로 수령한다.
  4. 수령 응답의 `postItems`를 보고 **클라이언트가 아이템을 지급하고 저장한다.** 서버는 게임 데이터를 바꾸지 않는다.
- 만료: **7일**. 문서에 따라 "지급으로부터 7일" 또는 "랭킹 종료(갱신) 후 일주일"로 적혀 있다.
- 랭킹 우편은 실시간 알림(푸시)이 없다. 로그인할 때나 우편함을 열 때 조회한다.
- 우편 하나에는 아이템이 1종이다.
- 어느 리더보드의 어느 구간 보상인지 알려 주는 **전용 필드는 없다.**
  - `title`/`content`는 "랭킹명(1 - 10)" 형식이다. 언어별 제목은 콘솔에서 정한다.
  - `items[].chartName`과 `item` 내용(차트 행)으로 구분한다.
  - 실무에서는 **차트 행에 보상 종류 ID(예: 칭호 ID)를 넣어** 그것으로 판별하는 것이 안전하다.
- 길드 랭킹 보상은 GetPostList를 호출할 때 그 길드에 있어야 받을 수 있다. 확인하기 전에 탈퇴하면 받지 못한다.
- 클라이언트에서 보상 설정 보기: `Backend.Leaderboard.User.GetLeaderboardReward(uuid)` → `startRank`, `endRank`, `rewardItemCount`, `rewardChartName`, `rewardItems`. 보상이 없으면 404 "rank reward not found". 보기 전용이다.

참고: https://docs.backnd.com/guide/console-guide/backnd-base/rank/reward/ , https://docs.backnd.com/sdk-docs/backend/base/leaderboard/user/get-reward/ , https://docs.backnd.com/sdk-docs/backend/base/post/get-list/rank/ , https://docs.backnd.com/guide/console-guide/backnd-base/post/reward-rank/ , https://docs.backnd.com/guide/getting-started/how-to-use/post

### 10.5 시즌/기간 랭킹 만드는 법
- **정기 시즌**(일·주·N월): 초기화 주기를 고르고 "필드 0 초기화"를 켠다. 보상 테이블을 걸면 매 시즌 끝에 자동 지급된다. 클라이언트는 같은 UUID를 계속 쓴다.
- **1회성 이벤트**(2주 이벤트 등): 초기화 주기를 **"날짜 지정"**으로 하고 시작일과 종료일을 넣는다.
  - 기간 동안 갱신을 받는다. 종료 후 갱신하면 428이다.
  - **종료 하루 뒤** 초기화 시각에 정산하고 보상 우편을 보낸다. 초기화 시각부터 1시간 안에 처리된다.
  - `GetLeaderboards()` 응답의 `date`가 `"custom"`이고, `rankStartDateAndTime`/`rankEndDateAndTime`에 **실제 집계 시작·종료 시각**이 들어 있다. 이 값으로 이벤트 UI의 남은 시간을 그릴 수 있다. 2~6개월 주기에서는 이 값이 실제 집계 시각이 아니므로 그대로 표시하지 않는다.
  - `initializationTime`은 `"02:00:00 UTC+09:00"` 같은 문자열이다. 시간대를 확인하고 파싱한다.
  - 다음 이벤트는 **새 리더보드를 만들고 새 UUID**를 쓴다. 클라이언트는 UUID를 하드코딩하지 말고 차트나 서버 설정으로 받게 하면 앱 업데이트 없이 교체할 수 있다.
- **지난 회차 결과**: `GetPastLeaderboard(uuid, limit=10, offset=0)`
  - limit 1~50.
  - **보상이 설정된 리더보드만** 되고, **보상을 받은 유저만** 나온다(상위 10위만 보상이면 11위부터는 안 나온다).
  - **직전 회차 1개만** 조회한다. 누적 리더보드는 428이다.
  - 일회성 리더보드는 초기화 날짜 전에 부르면 400이다. 집계가 아직 끝나지 않았으면 200과 빈 `rows`다.
  - 특정 유저의 과거 기록만 따로 조회할 수 없다.
- 콘솔 상세 조회에서는 누적을 제외한 **과거 회차 기록을 보고 CSV로 내려받을 수 있다.** 그룹형은 최근 1개월 안에 삭제된 그룹까지 고를 수 있다.

참고: https://docs.backnd.com/sdk-docs/backend/base/leaderboard/user/get-leaderboard/ , https://docs.backnd.com/sdk-docs/backend/base/leaderboard/user/get-past/ , https://docs.backnd.com/guide/console-guide/backnd-base/rank/search/

### 10.6 유저 리더보드 API (`Backend.Leaderboard.User`)

| 함수 | 시그니처 / 파라미터 | 반환·주의 |
|---|---|---|
| 목록 | `GetLeaderboards()` | `GetLeaderboardTableList()` → `uuid`, `title`, `date`(day/week/month/2months~6months/infinity/custom), `order`, `table`, `column`, `isDivision`, `isReset`, `initializationTime`, `rankStartDateAndTime`, `rankEndDateAndTime`, `extraDataColumn`, `rewardPostTitle`. `initializationDay`(0=일요일~6)와 `initializationDate`(숫자 또는 `"end"`)는 JSON에만 있다. |
| 갱신 | `UpdateMyDataAndRefreshLeaderboard(string uuid, string tableName, string rowInDate, Param param)` | 테이블 row와 리더보드를 **한 번에** 갱신한다(GameData.Update + 리더보드). **이 함수를 거치지 않은 테이블 변경은 리더보드에 반영되지 않는다.** 성공하면 204. |
| 전체 순위 | `GetLeaderboard(uuid[, limit=10][, offset=0])` | **limit 1~50**. 50명씩 offset으로 끝까지 읽을 수 있다. `GetTotalCount()`, `GetUserLeaderboardList()` → `gamerInDate`, `nickname`, `score`, `index`, `rank`, `extraData`, `extraName`. 소속 그룹 기준이고, 그룹이 없으면 NULL 그룹이다. 비어 있으면 `{"rows":[]}`. |
| 내 순위 | `GetMyLeaderboard(uuid[, gap=0])` | gap 0~25(위아래 n명씩). 점수를 올린 적이 없으면 **404 "userRank not found"**. 이 경우를 "순위 없음"으로 처리한다. |
| 특정 유저 | `GetOtherUserLeaderboardPlace(uuid, userInDate[, gap])` | 404는 leaderboard / gamer / userRank not found 세 가지다. |
| 점수로 찾기 | `GetLeaderboardByScore(uuid, int/long score)` | 같은 점수 유저 전부와 앞뒤 1명씩. 앞뒤 중 어느 쪽이 높은 점수인지 문서끼리 다르게 적혀 있으니 실제 응답으로 확인한다. |
| 보상 정보 | `GetLeaderboardReward(uuid)` | 10.4 참고 |
| 과거 순위 | `GetPastLeaderboard(uuid, limit, offset)` | 10.5 참고 |

**갱신 조건과 에러 (UpdateMyDataAndRefreshLeaderboard)**
- 리더보드에 등록된 테이블이어야 하고, 유저 리더보드여야 한다(아니면 400 bad table).
- **내 row**여야 하고, row가 **이미 있어야** 한다. 그래서 먼저 `GameData.Insert`로 row를 만든다. 다른 사람이나 없는 inDate이면 404다.
- param에 **점수 컬럼이 반드시** 있어야 한다(없으면 400 bad rankData column). 값은 int, long, float, double만 된다.
- 점수 범위: 정수 ±2^53, 실수는 float 범위. 벗어나면 저장이나 조회가 깨질 수 있다.
- 추가 항목 컬럼은 param에 없어도 된다. row에 값이 있으면 함께 올라간다. 256바이트를 넘으면 에러다(한글 2바이트 기준 약 32자). 여러 값은 `|` 같은 구분자로 이어서 하나의 문자열로 만든다. 직렬화한 JSON은 키 이름 때문에 크기를 넘기 쉬우니 피한다.
- 스키마 테이블이면 컬럼 타입이 맞아야 한다(400 BadParameterException). 선언하지 않은 컬럼은 404다.
- 테이블이 Public이 되면 400 bad public Table.
- 초기화 시작 후 1시간 동안, 그리고 끝난 일회성 리더보드에는 **428**.
- 데이터베이스 테이블과 연동하면 SDK 5.18.5 이상이 필요하고, `rowIndate`에 `row.GetPrimaryKey()`를 넣는다.
- 점수가 "최고 기록일 때만" 갱신되는지에 대한 규칙은 **문서에 없다.** 보낸 값이 그대로 저장된다고 보고, 최고 기록 유지는 클라이언트가 비교한 뒤 호출해야 한다.
- 닉네임이 없는 유저는 응답에 `nickname` 키가 없다. `ContainsKey`로 확인한다(없이 접근하면 `KeyNotFoundException`).

**표준 흐름 (공식 가이드 기준을 Leaderboard로 옮긴 것)**
```csharp
// 1) 내 row inDate 확보: 한 번만 하고 캐시한다
var get = Backend.GameData.GetMyData(TABLE, new Where());
string rowInDate = get.FlattenRows().Count > 0
    ? get.FlattenRows()[0]["inDate"].ToString()
    : Backend.GameData.Insert(TABLE).GetInDate();

// 2) 점수 갱신 (최고 기록일 때만 호출)
Param p = new Param();
p.Add("score", bestScore);          // 콘솔에서 집계 필드로 고른 컬럼명
p.Add("extra", $"{level}|{titleId}"); // 추가 항목(선택)
Backend.Leaderboard.User.UpdateMyDataAndRefreshLeaderboard(UUID, TABLE, rowInDate, p, bro => {
    // 428이면 정산 중이거나 기간 종료. 재시도하지 않는다.
});

// 3) 조회는 SendQueue가 아니라 비동기 콜백으로 (5~20분 캐시)
Backend.Leaderboard.User.GetLeaderboard(UUID, 50, 0, bro => { /* GetUserLeaderboardList() */ });
Backend.Leaderboard.User.GetMyLeaderboard(UUID, 0, bro => { /* 404 userRank not found = 미참여 */ });
```

참고: https://docs.backnd.com/sdk-docs/backend/base/leaderboard/user/update/ , https://docs.backnd.com/sdk-docs/backend/base/leaderboard/user/get-list/ , https://docs.backnd.com/sdk-docs/backend/base/leaderboard/user/get-mine/ , https://docs.backnd.com/sdk-docs/backend/base/leaderboard/user/get-user/ , https://docs.backnd.com/sdk-docs/backend/base/leaderboard/user/get-score/ , https://docs.backnd.com/sdk-docs/backend/base/leaderboard/user/what-is-extra-data/

### 10.7 길드 리더보드 (`Backend.Leaderboard.Guild`)
- 집계 기준은 길드 **메타**(숫자 키) 또는 **굿즈**(`totalGoods1Amount`~`totalGoods10Amount`)다. 추가 항목은 없다.
- 갱신:
  - `UpdateGuildInfoAndRefreshLeaderboard(uuid, metaKey, int/long/float/double value)`: 메타를 갱신하고 리더보드에 반영한다. 키가 없으면 새로 만든다.
  - `UpdateMyGuildGoodsAndRefreshLeaderboard(uuid, goodsType, GoodsUse.Give/Spend, value)`: 굿즈를 기부하거나 사용하고 반영한다. Spend는 길드 마스터만 할 수 있다. value는 1 이상이다.
  - 다른 함수(`ContributeGoodsV3`, `ModifyGuild*`, `UseGuildGoods`)로 바꾼 값은 **리더보드에 반영되지 않는다.**
  - 초기화 중이거나 끝난 일회성 리더보드에는 428.
- 조회: `GetLeaderboards`, `GetLeaderboard`, `GetMyLeaderboard`, `GetOtherGuildLeaderboardPlace`, `GetLeaderboardByScore`, `GetLeaderboardReward`, `GetPastLeaderboard`. 유저 리더보드와 같은 형태다.
- 그룹형으로 만들면 `GetMyLeaderboard`는 길드 소속 기준, `GetLeaderboard`는 유저 소속 기준이다. 그래서 그룹 구분 없이 운영하는 것을 권장한다.

참고: https://docs.backnd.com/sdk-docs/backend/base/leaderboard/guild/get-leaderboard/ , https://docs.backnd.com/sdk-docs/backend/base/leaderboard/guild/update-by-goods/ , https://docs.backnd.com/sdk-docs/backend/base/leaderboard/guild/update-by-meta/

### 10.8 그룹 (`Backend.Group`)
- `Backend.Group.Table.Get([limit][, lastEvaluatedKey])`: 그룹 목록. SendQueue로 부를 수 없다.
- `Backend.Group.Get()`, `Member.Get()`, `Update(groupUuid, groupName[, LeaderboardValuePolicy])`.
- 그룹을 바꾸면 이전 그룹 리더보드의 데이터가 삭제된다. `LeaderboardValuePolicy`는 None(기본, 순위·점수·집계 필드 초기화), Reset(집계 필드 유지), Recalculate(새 그룹에 합산) 중에서 고른다.
- 길드 마스터는 그룹을 바꿀 수 없고, 길드원은 그룹을 바꾸면 길드에서 빠진다.
- 네모원정대 dll에는 `LeaderboardValuePolicy`가 없다. 그룹 기능은 쓰지 않는 것으로 보인다.

참고: https://docs.backnd.com/sdk-docs/backend/base/group/get-table/ , https://docs.backnd.com/sdk-docs/backend/base/group/update/

---

## 11. 공지 / 이벤트 / 정책 / 문의 (`Backend.Notice`, `Backend.Event` 등)

| 기능 | 신 API | 구 API ([Legacy]) | 비고 |
|---|---|---|---|
| 공지 목록 | `NoticeListV2([limit][, offset])` | `NoticeList` | 다음 페이지 offset은 `LastEvaluatedKeyString()`. 유저 언어 버전이 있으면 그 언어로 오고, 없으면 기본 언어(`fallback`)다. |
| 공지 1개 | `NoticeOneV2` | `NoticeOne` | |
| 임시 공지 | `GetTempNotice` | | 점검이나 긴급 공지 |
| 이벤트 | `EventListV2([limit][, offset])`, `EventOneV2` | `EventList`, `EventOne` | `startDate`, `endDate`, `content`(`contentImageKey`, `popUpImageKey`, `linkUrl`, `linkButtonName`). 이벤트는 **표시용 콘텐츠**이고 보상 지급 기능이 없다. |
| 약관·정책 | `GetPolicyV3` | `GetPolicyV2`, `GetPolicy`(5.18.7에서 삭제) | |
| 1:1 문의 | `GetQuestionAuthorize`(웹뷰), `SendQuestion`, `GetQuestionList` 등 | | |

- 이미지 키는 `http://upload-console.thebackend.io/` 뒤에 붙여 쓴다. iOS는 ATS에서 HTTP 예외 설정이 필요하다.
- 네모원정대는 `Backend.Notice.NoticeList`(구)와 `GetTempNotice`를 쓴다.

참고: https://docs.backnd.com/sdk-docs/backend/base/operation/notice/get-list/ , https://docs.backnd.com/sdk-docs/backend/base/operation/event/get-list/

---

## 12. 쿠폰 (`Backend.Coupon`)

- `CouponList()`: 콘솔 쿠폰 목록(`uuid`, `title`, `type`=serial/single, `version`=new/old, `redundant`).
- `UseCoupon(string couponCode)`
  - 성공하면 200을 돌려준다. 신규 쿠폰은 `itemObject[]`(`item`, `itemCount`), 구버전 쿠폰은 `items`와 `itemCount`다.
  - **아이템은 자동으로 지급되지 않는다.** 클라이언트가 지급하고 저장한다.
- 실패는 전부 **404 NotFoundException**이다(이미 사용, 소진, 만료, 중복 불가 시리얼). 메시지가 비슷해서 원인을 구분하기 어렵다.
- 웹 쿠폰 페이지에서 쓴 쿠폰은 쿠폰 우편(`PostType.Coupon`)으로 온다. 만료가 없고, 유저는 `Backend.UID`로 식별한다.

참고: https://docs.backnd.com/sdk-docs/backend/base/coupon/get-list/ , https://docs.backnd.com/sdk-docs/backend/base/coupon/using/

---

## 13. 길드 (`Backend.Guild` / `Backend.Social.Guild`)

| 영역 | 최신 API | 비고 |
|---|---|---|
| 생성 | `CreateGuildV4(name, goodsCount[, param][, isOpenGuild][, countryCode])` | 굿즈 종류 1~10개(생성 후 수정 불가). 이름은 2~16자 한글·영문·숫자이고 숫자로 시작할 수 없다. 이름이 중복이면 409. 이미 길드가 있으면 412. 생성 조건은 콘솔 `길드 관리 > 설정`에서 정한다. |
| 가입·탈퇴 | `ApplyGuildV3`, `WithdrawGuildV3` | |
| 조회 | `GetGuildListV4`, `GetMyGuildInfoV4`, `GetGuildInfoV4`, `GetGuildIndateByGuildNameV3`, `GetGuildMemberListV3`, `GetRandomGuildInfoV3` | 5.18.14에서 V3 조회 함수가 Deprecated됐다. |
| 메타 | **`ModifyGuildV5`** (V3, V4 Deprecated) | V5는 리더보드 정산 시간에 428을 낸다. 길드 이름은 바꿀 수 없다. |
| 굿즈 | **`ContributeGoodsV5`**, **`UseGoodsV5`** (V3, V4 Deprecated), `GetMyGuildGoodsV3`, `GetGuildGoodsByIndateV3` | 5.18.2에서 V5로 대체됐고, 5.18.7에서 V3/V4가 삭제됐다. |
| 마스터 | `NominateMasterV3`, `NominateViceMasterV3`, `ReleaseViceMasterV3`, `SetRegistrationValueV3`, `UpdateCountryCodeV3`, `UpdateGuildName`, `ClaimGuildMaster` | |
| 운영진 | `GetApplicantsV3`, `ApproveApplicantV3`, `RejectApplicantV3`, `ExpelMemberV3` | |

- 길드 마스터가 탈퇴하면 마스터가 없는 길드가 된다. 혼자 있던 길드는 자동으로 삭제된다.
- 네모원정대 dll(5.18.0대)에는 V5와 `GetGuildInfoV4`가 없다. 지금은 V3을 쓴다.

참고: https://docs.backnd.com/sdk-docs/backend/base/guild/create-and-join/create/ , https://docs.backnd.com/sdk-docs/backend/base/guild/metadata/change-forbidden-during-reset-time/

---

## 14. 친구 / 쪽지 / 유저 검색 / 랜덤 조회

- **친구** (`Backend.Friend`)
  - `GetFriendList([limit=100][, offset])`, `RequestFriend(gamerInDate)`, `GetSentRequestList`, `GetReceivedRequestList`, `RevokeSentRequest`, `AcceptFriend`, `RejectFriend`, `BreakFriend`.
  - 친구 최대 수는 콘솔 `프로젝트 설정 > 소셜 설정`에서 정한다. **기본값이 0이라서 설정하지 않으면 친구를 추가할 수 없다.**
- **쪽지** (`Backend.Message`): `SendMessage`, `GetReceivedMessageList`, `GetSentMessageList`, `DeleteReceivedMessage`, `DeleteSentMessage`. 보유 수와 글자 수는 콘솔에서 정한다. 만료가 없다.
- **유저 검색** (`Backend.Social`): `GetUserInfoByNickName(V2)`, `GetUserInfoByInDate(V2)`. V2가 최신이다.
- **랜덤 조회**
  - 신 API는 `Backend.RandomInfo`의 `GetRandomDataTableList`, `SetRandomData`, `GetRandomData`, `DeleteRandomData`다. 등록한 값만 별도 풀에서 조회하고 평균 0.5초 이하다. 그룹별 풀도 쓸 수 있다.
  - 구 API는 `Backend.Social.GetRandomUserInfo`, `Guild.GetRandomGuildInfoV3`다. DB 전체를 검색해 1초를 넘고 데이터가 많을수록 느려진다. 비권장이고 중단될 수 있다.

참고: https://docs.backnd.com/sdk-docs/backend/base/friend/list-friends/ , https://docs.backnd.com/sdk-docs/backend/base/friend/request-to-another-user/request/ , https://docs.backnd.com/sdk-docs/backend/base/random-search/difference-with-original/ , https://docs.backnd.com/sdk-docs/backend/base/find-user/find-by-nickname-v2/

---

## 15. 채팅

- **구 뒤끝챗은 서비스가 종료됐다.** 활성화된 프로젝트도 2025-02-28까지만 쓸 수 있었고, 2025-03-01부터 사용할 수 없다. 프로젝트에 남아 있는 `BackndChat.dll`과 관련 코드가 어느 쪽 SDK인지 확인이 필요하다.
- **신 채팅 SDK**(BackndChat 1.4.x)는 별도 unitypackage다.
  - `ChatClient`, `ChatClientArguments`, `IChatClientListener`를 쓰고, 매 프레임 `ChatClient.Update()`를 호출한다. 메시지는 `SendChatMessage(group, channel, number, msg)`로 보낸다.
  - 콘솔 `Chat > 설정`에서 활성화하고 Chat UUID를 넣는다.
  - 베이스 로그인과 **닉네임**이 필수다.
  - 연결이 끊기면 자동으로 재연결한다(최대 120초 간격).

참고: https://docs.backnd.com/sdk-docs/backend/chat/start-up/ , https://docs.backnd.com/sdk-docs/chat/intro/

---

## 16. 실시간 알림 (`Backend.Notification`)

- `Connect()`, `Disconnect()`, `IsConnected()`.
- 핸들러:
  - 콘솔 쪽: `OnNewNoticeCreated`, `OnNewEventCreated`, `OnServerStatusChanged`, `OnNewPostCreated`
  - 유저 쪽: 친구 요청·접속, 길드, 쪽지·우편·환불
  - 재연결 실패: `OnReconnectFailed`
- 관리자 우편, 유저 우편, 쪽지 도착은 알림을 받을 수 있다. **리더보드 보상 우편과 쿠폰 우편은 알림이 없다.**

참고: https://docs.backnd.com/sdk-docs/backend/base/notify/connect-to-notify-server/

---

## 17. 서버 시간·유틸 (`Backend.Utils`)

- `GetServerTime()`: 로그인 없이 쓸 수 있다.
  - `GetReturnValuetoJSON()["utcTime"]`, 예: `2019-04-10T08:54:43.274Z`. **UTC**다(KST는 +9).
  - `DateTime.Parse`는 문화권 설정을 따르므로 `InvariantCulture`나 RoundtripKind로 파싱한다. 5.18.17에서 문화권 관련 버그가 몇 가지 수정됐다.
- `GetServerStatus()`: `serverStatus` 0=온라인, 1=오프라인, 2=점검. 콘솔 `서버 설정 > 프로젝트 상태`의 값이다.
- `GetLatestVersion()`: 콘솔 버전 관리 값. 5.18.17에서 버그가 수정됐다.
- `GetGoogleHash()`: 안드로이드 해시키 확인용.
- 뒤끝 파일시스템: 게스트 정보 등 로컬 저장소.
- 기간 한정 이벤트의 시작·종료 판정은 기기 시간이 아니라 서버 시간이나 리더보드의 `rankStart/EndDateAndTime`으로 한다.

참고: https://docs.backnd.com/sdk-docs/backend/base/sdk-utils/get-servertime/ , https://docs.backnd.com/sdk-docs/backend/base/sdk-utils/get-project-status/

---

## 18. 뒤끝펑션 (`Backend.BFunc`)

- 서버에 .NET 함수를 배포해 두고 클라이언트에서 실행한다. 배포는 .NET SDK와 콘솔에서 한다.
- `GetFunctionList()`, `InvokeFunction(string funcName, Param body)`.
- **펑션 안에서 에러가 나도 호출 자체는 200 성공으로 돌아온다.** `returnValue["result"]`를 직접 검사해야 한다.
- 함수 이름에 한글을 쓸 수 없다(400). 인증키(`BackendFunctionToken` 또는 `functionAuthKey`)가 틀리면 401, 없는 함수이면 404.
- 타임아웃, 크기, 호출 제한은 문서에 없다.
- 영수증 검증이나 TBC 충전을 펑션에서 처리하는 예제가 있다.

참고: https://docs.backnd.com/sdk-docs/backend/base/function/list-functions/ , https://docs.backnd.com/sdk-docs/backend/base/function/execute-function/ , https://docs.backnd.com/sdk-docs/function/intro/

---

## 19. 결제 영수증 검증 (`Backend.Receipt`)

| 구분 | API | 비고 |
|---|---|---|
| 신 (통합) | `ValidateReceipt(ReceiptParam)` | `new ReceiptParam(receipt)`는 Google/Apple을 자동으로 판별한다. `ReceiptParam(type, receipt)`로 google/apple/onestore를 지정할 수도 있다. `Subscription()`, `AddDetail*`, `SetGamerId`, `SetIapPrice`(원스토어 필수). Unity IAP 5.x의 iOS는 `jwsRepresentation`을 쓴다. |
| 구 ([Legacy]) | `IsValidateGooglePurchase`, `IsValidateApplePurchase`, `IsValidateOneStorePurchase` | 네모원정대가 지금 쓰는 함수다. 프로젝트 dll에는 `ValidateReceipt`가 없다. |
| 환불 | `GetRefundList`, `UpdateRefundStatus` | |

- 에러:
  - **409 UsedReceipt**: 이미 검증된 영수증이다. 응답의 `receiptInfo`로 처음 검증 시각과 상세를 알 수 있다. 중복 지급을 막으려면 게임 데이터에 지급 기록을 따로 남긴다.
  - **402 AbnormalReceipt**: 환불되거나 취소된 영수증.
  - 400: 토큰이나 상품 ID 문제.
- 콘솔 `프로젝트 설정 > 스토어 정보`에 Google·Apple·원스토어 키를 넣는다. Google 권한 변경은 반영까지 1~2시간 걸릴 수 있다.
- 결제와 지급은 **동기** 호출을 권장한다.

참고: https://docs.backnd.com/sdk-docs/backend/base/receipt/validate-receipt/

---

## 20. 게임 로그 (`Backend.GameLog`)

- `InsertLogV2(string logType, Param param)`
  - 성공하면 204를 돌려준다. **DB 쓰기 처리량이 생기지 않고 호출 비용만 든다.**
  - 구 `InsertLog`는 호출 비용과 DB 쓰기가 둘 다 든다.
- logType에는 영문·숫자·`-`·`_`·공백만 쓸 수 있다.
- Param 제한:
  - 항목 **100개**, 전체 **1MB**. 넘으면 428.
  - 키가 숫자나 `_`로 시작하면 안 된다. `nickname`, `gamer_id`, `indate`, `unknown_fields`는 쓸 수 없다. 대소문자만 다른 중복 키도 안 된다(405).
- 콘솔 스키마에 없는 필드는 `unknown_fields`에 저장된다. 보관 기간은 콘솔 스키마나 `graceDays`(기본 90일)로 정한다.
- 콘솔에 반영되기까지 최대 5분 걸린다.
- 네모원정대는 `InsertLogV2`를 57곳에서 쓴다. 비용을 줄이려면 꼭 필요한 이벤트만 남긴다.

참고: https://docs.backnd.com/sdk-docs/backend/base/game-log/insert/

---

## 21. 구 API → 신 API 대응 요약

| 영역 | 구 (Deprecated/Legacy) | 신 (권장) | 삭제 버전 |
|---|---|---|---|
| 랭킹 | `Backend.URank.User/Guild.*` | `Backend.Leaderboard.User/Guild.*` | 5.18.7 삭제 |
| 랭킹(더 오래된 것) | 구버전 랭킹·실시간 랭킹 (콘솔 생성 불가) | 리더보드 | 기존 것만 동작 |
| 우편 | `Backend.Social.Post.GetPostListV2`, `ReceiveAdminPostItemV2` | `Backend.UPost.GetPostList/ReceivePostItem(All)` | |
| 웹숍 우편 | `Backend.NewFunctions.Mail.*((MailType)5)` | `UPost` + `PostType.Webshop` | 5.18.6 이하만 구 방식 |
| 차트 | `Backend.Chart.*` | `Backend.CDN.Content.*` | 5.18.7 삭제 |
| 확률 목록·내용 | `Backend.Probability.GetProbabilityCardListV2/GetProbabilityContents` | `Backend.CDN.Probability.*` (뽑기는 `GetProbability(s)` 유지) | 5.18.7 삭제 |
| 정책 | `GetPolicy`, `GetPolicyV2` | `GetPolicyV3` | `GetPolicy`는 5.18.7 삭제 |
| 공지·이벤트 | `NoticeList`, `EventList` | `NoticeListV2`, `EventListV2` | |
| 게임정보 수정·삭제 | `Update/Delete(where)` | `UpdateV2/DeleteV2(inDate, owner_inDate)` (inDate를 알면) | 둘 다 있음 |
| 트랜잭션 | `TransactionWrite/Read` | `TransactionWriteV2/ReadV2` | |
| 게임 로그 | `InsertLog` | `InsertLogV2` | |
| 길드 메타·굿즈 | `ModifyGuildV3/V4`, `ContributeGoodsV3/V4`, `UseGoodsV3/V4` | `ModifyGuildV5`, `ContributeGoodsV5`, `UseGoodsV5` | 5.18.7 삭제 |
| 길드 조회 | `GetGuildListV3`, `GetMyGuildInfoV3`, `GetGuildInfoV3` | V4 | 5.18.14 Deprecated |
| 영수증 | `IsValidateGooglePurchase/ApplePurchase` | `ValidateReceipt(ReceiptParam)` | Legacy |
| 랜덤 조회 | `Social.GetRandomUserInfo`, `Guild.GetRandomGuildInfoV3` | `Backend.RandomInfo.*` | 중단될 수 있음 |
| 탈퇴 | `SignOut` (7일 고정) | `WithdrawAccount(graceHours)` | |
| 멀티 캐릭터 계정 | `Backend.MultiCharacter.Account` | `Backend.BMember` | 5.18.14 삭제 |
| 채팅 | 구 뒤끝챗 | 신 채팅 SDK (BackndChat) | 2025-03-01 서비스 종료 |

참고: https://docs.backnd.com/sdk-docs/backend/base/update-history/

---

## 22. 네모원정대 이벤트 랭킹에 쓸 만한 구성 (제안)

목표는 기간 한정 이벤트 랭킹(2주, 상위 10위 칭호 보상)이다. 아래는 문서 내용에 근거한 제안이다. 라이브 동작을 바꾸는 부분이므로 적용 전에 사용자 확인이 필요하다.

1. **API는 Leaderboard를 쓴다.** 프로젝트 dll(5.18.0대)에 필요한 함수가 다 있다. 여름 이벤트 `SMEventStageRankSystem.cs`가 같은 패턴(`GetLeaderboard(key, 50, 0, cb)`, `UpdateMyDataAndRefreshLeaderboard`, `GetMyLeaderboard`)을 쓰고 있으니 그 구조를 재사용한다. URank는 쓰지 않는다. 5.18.7 이상으로 올리면 삭제되고, 섞어 쓰면 그룹 문제가 생긴다.
2. **콘솔 설정(사용자가 직접 한다)**
   - 테이블: 기존 이벤트처럼 공용 **`SummerEventStage`**(private, `score`, 유저당 row 1개)를 쓴다. 새 테이블은 만들지 않는다(A장 참고).
   - 리더보드: 유저 대상, 그룹 구분 없음, 초기화 주기 **"날짜 지정"**(시작일~종료일 14일), 정렬은 점수 성격에 맞게. 기존 이벤트 리더보드 설정을 그대로 따른다.
   - 보상: 칭호 지급용 **차트**를 만들고 **우편 사용을 켠다.** 행에 칭호 ID 컬럼(예: 316~319)을 넣는다. 보상 구간을 1~10위로 등록하고, 필요하면 1위, 2~3위, 4~10위처럼 나눈다. 구간은 최대 20개다. 언어별 보상 우편 제목도 정한다.
3. **일정 계산**
   - 종료일 다음 날 초기화 시각부터 1시간 안에 정산과 랭킹 보상 우편 발송이 끝난다.
   - 우편은 **7일 뒤 만료**된다. 공지에 "종료 후 ○일 ○시경 우편 지급, 7일 내 수령"을 적는다.
   - 종료 후 갱신은 428이므로, 클라이언트는 `rankEndDateAndTime`(GetLeaderboards) 또는 서버 시간으로 종료를 판정하고 갱신 호출을 멈춘다.
4. **점수 갱신**
   - 로그인하거나 이벤트에 들어올 때 이벤트 테이블 row의 inDate를 한 번 확보한다(`GetMyData` → 없으면 `Insert`).
   - 판이 끝날 때 **최고 기록이 바뀐 경우에만** `UpdateMyDataAndRefreshLeaderboard`를 비동기로 한 번 호출한다. 서버가 최고 기록만 남겨 준다는 보장이 문서에 없다.
   - extraData(256바이트)에 칭호나 대표 유닛 등을 `|`로 이어 넣으면 랭킹 UI에 함께 보여 줄 수 있다.
5. **조회와 캐시**
   - Top 10~50은 `GetLeaderboard(uuid, 50, 0, cb)`, 내 순위는 `GetMyLeaderboard(uuid, 0, cb)`로 받는다. 404 userRank not found는 "미참여"로 처리한다.
   - **SendQueue로는 부를 수 없다.** 결과는 5~20분 캐시한다.
   - nickname 키가 없을 수 있으니 확인하고 읽는다.
6. **보상 수령**
   - 기존 `PostDB.cs`가 이미 `GetPostList(PostType.Rank, 10)`을 조회하고 `ReceivePostItem`으로 수령한다. 이 흐름에 "차트 행의 칭호 ID → 칭호 지급"을 연결한다.
   - 지급 결과는 **즉시 저장**한다. 수령 API에 멱등성 장치가 없으니 칭호 보유 여부로 중복을 막는다.
   - 우편 하나에 아이템이 1종이므로, 칭호 하나와 재화를 함께 주려면 구간을 나누거나 전체 보상(최대 2개 수령)을 활용한다.
7. **UUID 관리**: 회차마다 새 리더보드(새 UUID)를 만들어야 한다. UUID와 기간은 하드코딩하지 말고 차트나 서버 데이터로 받게 해 두면 다음 시즌에 앱을 업데이트하지 않아도 된다. 지난 회차 Top 10은 `GetPastLeaderboard`로 직전 회차 하나만, 보상받은 유저만 볼 수 있다. 명예의 전당이 필요하면 콘솔 CSV를 쓰거나 따로 저장한다.
8. **fixture 모드 주의(CLAUDE.md)**: 테스트할 때 점수 갱신은 실제 서버 랭킹에 기록된다. 라이브 리더보드 UUID로 테스트하지 말고, 테스트용 리더보드를 따로 만들어 쓴다.
