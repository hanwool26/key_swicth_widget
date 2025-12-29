# EXE 아이콘 설정

`Resources/app.ico` 파일을 추가하면, 빌드 시 EXE(파일) 아이콘으로 자동 적용됩니다.

## 권장 아이콘 규격

- `.ico` 내부에 여러 사이즈 포함 권장: 16, 24, 32, 48, 64, 128, 256
- 배경 투명(알파) 가능

## 사용 방법

1) `Resources/app.ico` 를 이 폴더에 넣기
2) 빌드/배포:

```bash
dotnet publish -c Release -r win-x64 /p:PublishSingleFile=true /p:SelfContained=true
```


