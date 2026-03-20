# GPhoto Legacy

간단한 이미지 및 페이로드 파일 관리 Windows Forms 도구  
Copyright (c) 2025 AkaKSR  
MIT License

## 주요 기능

- 이미지 파일 목록을 DataGridView에서 관리 (No., 파일명, 페이로드 플래그, 생성된 페이로드 파일명 등)
- 선택 체크박스 컬럼 및 헤더 체크박스로 전체 선택/해제 가능
- 페이로드 파일 생성
- 업로드 진행률 및 취소 기능 제공
- XML 파일 불러오기/저장 지원
- 배치 처리 기능 (페이로드 일괄 주입/추출)
- GUI 기반 미리보기 및 설명 입력

## 폴더 및 파일 구조

- `MainForm.cs` / `MainForm.Designer.cs`: 메인 UI 및 로직, DataGridView 컬럼 정의, 체크박스 동작, 파일 관리
- `UploadProgressForm.cs`: 업로드 진행률 표시 및 취소
- `build_singlefile_fd.sh`, `build_singlefile_fd.ps1`: 단일 실행 파일 빌드 스크립트
- `privacypolicy.html`: 개인정보 처리방침
- `docs/`, `ico/`: 문서 및 아이콘 리소스

## 빌드 및 실행

### 단일 실행 파일 빌드

- Bash:  
  `./build_singlefile_fd.sh`
- PowerShell:  
  `./build_singlefile_fd.ps1`
- RID 지정 예시:  
  `RID=win-x86 ./build_singlefile_fd.sh`  
  `./build_singlefile_fd.ps1 -RID win-x86`

### 실행

- 생성된 EXE는 `publish/<RID>/singlefile-fd/`에 위치
- 탐색기에서 더블클릭 시 콘솔 없이 GUI 실행
- 콘솔에서 실행:  
  `start "" "C:\path\to\publish\win-x64\singlefile-fd\GPhoto.exe"`

## 설정 및 보안

설정 파일 및 보안 관련 기능은 현재 제공하지 않습니다.

## 개발 및 디버깅

- 로컬 Debug 빌드:  
  `dotnet build`  
  `dotnet run --project ./GPhoto.csproj`
- self-contained 빌드:  
  스크립트에서 `-p:SelfContained=true` 옵션 사용

## 라이선스

MIT License (`LICENSE` 파일 참조)
