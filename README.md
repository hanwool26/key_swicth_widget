# key_switch_widget

윈도우에서 **CapsLock** 또는 **한/영키**를 눌렀을 때, 화면에 **반투명(불투명에 가까운) 알림창**이 잠깐 나타났다 사라지는 간단한 위젯입니다.

## 동작

- **CapsLock**: 토스트에 **CapsLock ON/OFF** 표시
- **한/영키**: 토스트에 **IME(한글/영문) + CapsLock ON/OFF**를 함께 표시 (IME 상태 읽기 실패 시 `한/영`으로 표시)

## 종료 방법

- **Ctrl + Alt + Esc** 를 누르면 프로그램이 종료됩니다.

## C# 버전 빌드/실행

- **요구사항**: Windows, **.NET 8 SDK**
  - 설치: [Microsoft .NET 다운로드](https://dotnet.microsoft.com/download)

## 트레이 아이콘

- 실행하면 **트레이 아이콘**이 생성됩니다.
- 트레이 아이콘 **우클릭 메뉴**:
  - **일시정지/재개**
  - **종료**
- 트레이 아이콘 **더블클릭**: 일시정지/재개 토글

### 실행(디버그)

```bash
cd KeySwitchWidgetCs
dotnet run
```

### 배포용 EXE(단일 파일) 만들기

```bash
cd KeySwitchWidgetCs
dotnet publish -c Release -r win-x64 /p:PublishSingleFile=true /p:SelfContained=true
```

- 결과물 예시: `KeySwitchWidgetCs\bin\Release\net8.0-windows\win-x64\publish\KeySwitchWidget.exe`

## 앱 아이콘(참고)

현재는 저장소에 `.ico` 파일을 포함하지 않고, **코드로 트레이 아이콘을 생성**해서 사용합니다(`KeySwitchWidgetCs/AppIcon.cs`).
EXE 파일 자체 아이콘(탐색기에서 보이는 아이콘)을 바꾸고 싶다면 `KeySwitchWidgetCs/Resources/app.ico` 를 추가하면 됩니다(추가 시 자동 적용).

### 스타일리쉬한 기본 아이콘 자동 생성

이 저장소에는 `KeySwitchWidgetCs/IconGen` 이 포함되어 있어 `Resources/app.ico` 를 **자동 생성**할 수 있습니다.

```bash
cd KeySwitchWidgetCs
dotnet run --project .\IconGen\IconGen.csproj -- ..\Resources\app.ico
```


