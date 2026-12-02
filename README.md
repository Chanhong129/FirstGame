# 🚀 Mars Rocket Idle (FirstGame)

화성까지 로켓을 날려 보내는 방치형(Idle/Incremental) 웹 게임입니다.
**Blazor WebAssembly (.NET 9)** 로 만들었고, 게임 로직은 순수 C# 클래스로 분리되어 있어요.

## 실행 방법

필요한 것: [.NET 9 SDK](https://dotnet.microsoft.com/download/dotnet/9.0) (Visual Studio 2022 17.12+ / 또는 단독 SDK)

```powershell
cd FirstGame
dotnet run            # 실행
dotnet watch          # 코드를 고치면 자동으로 다시 빌드/새로고침 (개발할 때 추천)
```

실행 후 브라우저에서 **http://localhost:5291** 을 열면 됩니다.
같은 와이파이의 휴대폰에서 테스트하려면: `dotnet run --urls http://0.0.0.0:5291` 후 `http://<PC의 IP>:5291` 로 접속하세요.

빌드만 하려면 솔루션 폴더에서 `dotnet build`, 배포용 파일은 `dotnet publish -c Release` (결과: `wwwroot` 정적 파일).

## 게임 규칙

- **발전기 가동**(클릭)과 **패시브 수입**으로 크레딧을 모읍니다.
- 업그레이드 5종: ☀️ 태양광 패널, 🔥 로켓 엔진, 👩‍🚀 승무원, ⛽ 연료 탱크, 🤖 자동화 AI (구매할수록 가격이 비싸져요).
- 태양광/엔진/승무원은 **20개마다 생산량 ×2**.
- 엔진이 있어야 로켓이 날아가요. 지구 → 우주 경계 → 저궤도 → 달 → 소행성 지대 → **화성** 순서로 마일스톤이 있고, 달성할 때마다 크레딧 수입 +10%.
- 화성에 도착하면 **새 미션**을 시작할 수 있어요. 진행은 초기화되지만 모든 생산량 +25% 영구 보너스(프레스티지)를 얻어요.
- **자동 저장**(5초마다, 탭을 숨기거나 닫을 때도) — 브라우저 localStorage에 저장됩니다.
- **오프라인 진행**: 창을 닫고 있던 시간(최대 8시간)만큼 진행이 반영돼요.

## 프로젝트 구조

```
FirstGame.slnx
FirstGame/
├─ Program.cs                 서비스 등록
├─ Game/                      ← 게임 로직 (UI와 무관한 C#)
│  ├─ GameEngine.cs           규칙/밸런스 상수, 클릭·틱·구매·프레스티지·오프라인 계산
│  ├─ GameState.cs            저장되는 데이터 (JSON 직렬화)
│  ├─ GameService.cs          게임 루프(100ms 타이머) + localStorage 저장/불러오기
│  ├─ UpgradeDefinition.cs    업그레이드 정의/가격 공식
│  ├─ Milestone.cs            마일스톤(달, 소행성대, 화성 …)
│  └─ NumberFormatter.cs      1.23K, 4.5M 같은 숫자 표기
├─ Pages/Home.razor           메인 화면
├─ Components/                RocketTrack(로켓 트랙), UpgradeRow(상점 한 줄)
└─ wwwroot/                   index.html, css/app.css, js/storage.js (localStorage 연동)
```

## 밸런스 조정

`Game/GameEngine.cs` 맨 위의 상수와 `Game/UpgradeDefinition.cs`의 가격/성장률만 고치면 됩니다.

## 플레이하기

배포되면 여기서 바로 플레이할 수 있어요: **https://chanhong129.github.io/FirstGame/**

`main`에 푸시하면 GitHub Actions가 자동으로 빌드해서 GitHub Pages에 올립니다. 처음 한 번은 저장소의 [Settings → Pages](https://github.com/Chanhong129/FirstGame/settings/pages)에서 Source를 **GitHub Actions**로 설정해야 해요.
