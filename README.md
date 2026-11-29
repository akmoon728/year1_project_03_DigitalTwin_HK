# HK Car Configurator
![Configurator_MainScreen](./documents/screenshot_main.png) <br />
> [GitHub 저장소 이동](https://github.com/HJ-polarbear/HK_Car_Configurator)

본 프로젝트는 UNITY SOFTWARE 기반 디지털 트윈 프로젝트의 일환이다. <br />
Kia EV9 3D 모델의 외장·내장·휠을 바꿔 보고, 쇼룸 안에서 차량 주위를 <br />
돌거나 실내 4개 좌석에 앉아 둘러볼 수 있는 차량 컨피규레이터다. <br />

**FOR EDUCATIONAL PURPOSES ONLY - NOT FOR DISTRIBUTION**

`Unity 6000.6.0f1` `URP` `Windows` `C#` · 팀 HK (문강호, 임현진) <br />
최종 배포일: 2026.10.14

> [시연 영상 링크(zipfile 다운로드)](https://github.com/HJ-polarbear/HK_Car_Configurator/releases)

---

## 목차
1. [프로젝트 소개](#1-프로젝트-소개)
2. [주요 기능](#2-주요-기능)
3. [실행 방법](#3-실행-방법)
4. [조작 방법](#4-조작-방법)
5. [개발 환경](#5-개발-환경)
6. [프로젝트 구조](#6-프로젝트-구조)
7. [설계](#7-설계)
8. [요구사항 달성 현황](#8-요구사항-달성-현황)
9. [QA 결과](#9-qa-결과)
10. [기술적 도전과제와 해결](#10-기술적-도전과제와-해결)
11. [알려진 이슈와 향후 계획](#11-알려진-이슈와-향후-계획)
12. [팀 구성과 역할](#12-팀-구성과-역할)
13. [문서](#13-문서)
14. [에셋 출처](#14-에셋-출처)

---

## 1. 프로젝트 소개
>[참고 자료](./documents/)

### 1-1. 배경과 목적
학습 시간 차량 외부 옵션 변경 컨피규레이터에서 범위를 확장해 나가는 의의로, 여러 가지 추가 기능과의 조합을 삽입해 비교해보고자 추진하게 되었다. 이 프로젝트는 양산형 차량(Kia EV9)의 1:1 가상 모델을 주제로, 사용자가 실제 쇼룸에 들어온 것처럼 물리적 환경을 디지털 공간으로 복제해 그 결과를 3D로 바로 확인할 수 있는 Digital Twin 환경을 구축하는 것을 목표로 삼았다.

### 1-2. 핵심 구현 목표
- 옵션 선택 후 1초 이내에 차량에 반영되는 외장·내장·휠 커스터마이징
- 외부 궤도 카메라, 프리셋 시점, 자동 회전, 실내 시점을 오가는 카메라 연출
- 옵션 데이터(ScriptableObject)만 추가하면 선택지를 늘릴 수 있는 구조
- 서버 없이 실행되는 Windows 독립형 애플리케이션


## 2. 주요 기능
> 📝 기능 동결(develop `96f6458`) 기준으로 **실제 구현된 것만** 표로. 기능마다 GIF/스크린샷 자리
> **TODO 이미지: 외장 색상 변경 GIF -->**
> **TODO 이미지: 휠 교체 GIF -->**
> **TODO 이미지: 내장 색상 변경 GIF -->**
> **TODO 이미지: 카메라 프리셋·자동 회전 GIF -->**
> **TODO 이미지: 실내 시점·좌석 이동 GIF -->**

| 기능 | 내용 | 미리보기 |
|---|---|---|
| 외장 색상 | Original / White / Red / DeepBlue | (GIF) |
| 휠 교체 | Original / TypeA / TypeB / TypeC | (GIF) |
| 내장 색상 | Black / Brown / Beige | (GIF) |
| 창문 | ↑ ↓ 버튼으로 4개 창문 열기·닫기 | (GIF) |
| 외부 카메라 | 마우스 드래그 회전, 휠 확대·축소, FULL SHOT / MID SHOT / CLOSE UP 프리셋 | (GIF) |
| 자동 회전 | AUTO ROTATE로 차량 주위를 일정 속도로 회전 | (GIF) |
| 실내 시점 | INTERIOR VIEW로 운전석 진입, 둘러보기 + 좌석 버튼으로 4개 좌석 간 이동 | (GIF) |
| 쇼룸 연출 | 스튜디오 배경, 스포트라이트, 램프, 전조등·후미등 | (이미지) |


## 3. 실행 방법

### 3-1. 빌드로 실행 (권장)
1. [Releases](https://github.com/HJ-polarbear/HK_Car_Configurator/releases)에서 `HK_Car_Configurator_BuildApp.zip`을 내려받는다. 
2. 압축을 풀고 `HK_Car_Configurator.exe`를 실행한다.
3. 전체 화면으로 디폴트 실행된다. Alt+Enter로 창 모드로 바꿀 수 있고, **Alt+F4**로 종료한다.

- 지원 환경: Windows 10/11 64bit
- 압축을 푼 폴더 안의 파일(`HK_Car_Configurator_Data`, `UnityPlayer.dll` 등)은 exe와 같은 위치에 있어야 한다.

### 3-2. Unity 에디터에서 열기
1. 저장소를 클론한다.(https://github.com/HJ-polarbear/HK_Car_Configurator.git)
2. Unity Hub에서 **Unity 6000.6.0f1**로 프로젝트를 연다.
3. `Assets/01_Scenes/Showcase.unity`를 열고 Play를 눌러 실행한다.

> 쇼룸 배경에 유료 에셋 [URP Lab Studio](https://assetstore.unity.com/packages/3d/vehicles/land/urp-lab-studio-274828)를 사용했으므로, 저장소에 에셋이 포함되어 있지 않으면 Asset Store에서 구매한 뒤 Package Manager의 My Assets에서 Import를 별도 실행해야 한다.


## 4. 조작 방법
| 입력 | 외부 시점 | 실내 시점 |
|---|---|---|
| 마우스 좌클릭 드래그 | 차량 주위 회전 | 고개를 돌려 둘러보기 |
| 마우스 휠 | 확대·축소 | 시야각(FOV) 확대·축소 |
| 방향키 | 회전 | - |
| 옵션 버튼 | 외장·내장·휠·창문 변경 | 외장·내장·휠·창문 변경 |
| 카메라 뷰 버튼 | 프리셋 이동, 자동 회전, 실내 진입 | 외부로 나가기 |
| 좌석 버튼 | - | 바라본 좌석으로 이동 |


## 5. 개발 환경
> 📝 Unity 버전, URP, Input System(New), TextMeshPro, 협업 도구(GitHub, 브랜치 전략 develop / feature-*)와 선택 이유
| 구분 | 내용 |
|---|---|
| 엔진 | Unity 6000.6.0f1 |
| 렌더 파이프라인 | Universal Render Pipeline 17.6.0 |
| 입력 | Input System 1.20.0 (New Input System 전용) |
| UI | uGUI 2.6.0, TextMeshPro |
| 언어·IDE | C#, Visual Studio |
| 협업 | GitHub, Git LFS |
| 플랫폼 | Windows PC |


## 6. 프로젝트 구조
```
Assets/
├─ 01_Scenes/      # Showcase.unity (메인 씬)
├─ 02_Data/        # 옵션 선택지 데이터 (ScriptableObject)
│  ├─ ExteriorColor/ # 차체 외장 색상 변경 옵션
│  └─ InteriorColor/ # 차량 내부 인테리어 색상 옵션
├─ 03_Scripts/     # Core · Data · Options · Camera · Door · Wheel · UI
│  ├─ Core/         # ConfiguratorManager, OptionCategory
│  ├─ Data/         # OptionData, MaterialChoice, OptionChoice
│  ├─ Options/      # OptionSwitcher, MaterialSwitcher, PaintTargets
│  ├─ Camera/       # OrbitCamera, CameraViewController, TurntableCamera, InteriorCamera
│  ├─ Door/         # WindowController
│  ├─ Wheel/        # WheelSetController
│  └─ UI/           # SeatPortalButton
├─ 04_Materials/   # 차체·내장 색상 Material
├─ 05_Prefabs/     # EV9 차량 모델, 교체 휠 Prefab
└─ 06_Settings/    # URP 설정
```

| 스크립트 | 역할 |
|---|---|
| `ConfiguratorManager` | 씬에 하나만 있는 총괄 매니저(싱글톤). UI 버튼의 선택을 카테고리에 맞는 Switcher로 전달하고, 시작할 때 모든 Switcher를 초기화 |
| `OptionSwitcher` | 카테고리 하나의 현재 선택 번호를 관리하는 추상 부모. 범위 검사, 초기화 전 호출 차단, 기본값 복원 |
| `MaterialSwitcher` | Material 교체형 카테고리(외장·내장 색상). 같은 카테고리의 `PaintTargets`를 모아 선택한 Material을 칠함 |
| `PaintTargets` | "이 Renderer의 몇 번 슬롯에 어느 카테고리 색을 칠할지" 표시하는 마커 |
| `OptionData` / `MaterialChoice` | 선택지 데이터(ScriptableObject). 이름, 미리보기 색, 적용할 Material |
| `WheelSetController` | 기본 휠 4개와 교체 휠 묶음 3종 중 하나만 켜서 휠을 교체 |
| `WindowController` | 창문 메시를 정해진 거리만큼 부드럽게 내리고 올림 |
| `OrbitCamera` | 차량 중심 궤도 카메라. 드래그·방향키 회전, 휠 줌, 각도·높이·거리 제한, 프리셋 지점으로 부드러운 이동 |
| `CameraViewController` | CAMERA VIEW 버튼을 받아 메인·자동 회전·실내 카메라 중 하나만 켬 |
| `TurntableCamera` | 차량 주위를 일정 속도로 도는 자동 회전 카메라 |
| `InteriorCamera` | 좌석 4곳 중 한 곳에 고정된 실내 카메라. 드래그로 둘러보기, 휠로 시야각 조절, 좌석 이동 |
| `SeatPortalButton` | 실내에서 다른 좌석을 바라보면 그 좌석 위에 떠오르는 이동 버튼 |


## 7. 설계
옵션 데이터(ScriptableObject), 적용 로직(Switcher), 입력(UI 버튼)을 분리해 UI 코드가 차량을 직접 건드리지 않는 등 설계 구조를 갖췄다. 

### 클래스 다이어그램
![ClassDiagram_Overview](./documents/classDiagram2_1_overview.png) <br />
> 더 자세한 내용은 [클래스 설계서](documents/HK_임현진_문강호_HKCarConfigurator_ClassDesign.pdf) 확인.

### 옵션 선택 흐름
1. 사용자가 색상 버튼을 누르면 `ConfiguratorManager.SelectOption(카테고리, 번호)`이 호출된다.
2. 매니저가 같은 카테고리의 `OptionSwitcher`를 찾아 `Select(번호)`를 호출한다.
3. `OptionSwitcher`가 초기화 여부와 번호 범위를 확인한 뒤 적용을 자식 클래스에 맡긴다.
4. `MaterialSwitcher`가 등록된 `PaintTargets`의 Material 슬롯을 선택한 Material로 바꾼다.

### 카메라 전환 흐름
`CameraViewController`가 메인(궤도)·자동 회전·실내 카메라 오브젝트 중 하나만 켜 둔다. 프리셋 버튼은 메인 카메라로 돌아온 뒤 `OrbitCamera`를 해당 지점으로 이동시키고, 실내 진입은 `InteriorCamera`의 좌석을 정한 뒤 실내 카메라를 켠다.


## 8. 요구사항 달성 현황
[SRS](documents/HK_임현진_문강호_HKCarConfigurator_SRS.pdf) 3.1 기능 요구사항 기준으로, 최초 배포일인 2026년 10월 14일 기능 동결 시점 기준으로 구현된 현황이다.

| ID | 요구사항 | 우선순위 | 상태 | 비고 |
|---|---|---|---|---|
| FR-01 | 3D 차량 표시 | Must | ✅ 완료 | |
| FR-02 | 차량 회전 | Must | ✅ 완료 | 마우스 드래그, 방향키 |
| FR-03 | 확대·축소 | Must | ✅ 완료 | 최대 확대 시 차체 관통 이슈 ([11장](#11-알려진-이슈와-향후-계획)) |
| FR-04 | 외장 색상 변경 | Must | ✅ 완료 | 4종 |
| FR-05 | 실내 색상·재질 변경 | Must | ✅ 완료 | 3종 |
| FR-06 | 시트 옵션 선택 | Must | 🔶 부분 | 내장 색상으로 시트 색만 변경, 시트 형태 교체 없음 |
| FR-07 | 휠 옵션 선택 | Should | ✅ 완료 | 4종 |
| FR-08 | 유리 색상·투명도 변경 | Could | ❌ 미구현 | |
| FR-09 | 조명 변경·제어 | Could | ❌ 미구현 | 쇼룸·차량 조명 배치만, 사용자 제어 없음 |
| FR-10 | 도어 열기·닫기 | Should | ❌ 미구현 | 현 모델 애셋 구조 상 불가능: `창문 열기·닫기` SR-Code 통합 & Could -> Should 격상 |
| FR-11 | 창문 열기·닫기 | Should | ✅ 완료 | 4개 일괄 제어 |
| FR-12 | 현재 옵션 상태 UI 표시 | Must | ❌ 미구현 | |
| FR-13 | 옵션 초기화 | Should | 🔶 부분 | 초기화 로직(`ResetAll`)은 구현, 초기화 버튼 없음 |
| FR-14 | 내·외부 카메라 모드 전환 | Must | ✅ 완료 | 프리셋 3종, 자동 회전, 실내 4좌석 |
| *별도 추가* | 시스템 화면 전환 옵션 UI | Must | ❌ 미구현 | `종료`버튼, `전체/창 화면 모드`전환형 버튼 ([11장](#11-알려진-이슈와-향후-계획)) |

**완료 8 · 부분 2 · 미구현 4**


## 9. QA 결과
빌드된 실행 파일에서 사용자 흐름(`실행 → 카메라 → 실내 → 외장 → 내장 → 창문 → 빌드 환경`) 순서로 테스트 진행. 
> 자세한 내용은 [QA 시트](documents/HK_임현진_문강호_HKCarConfigurator_QASheet.pdf)에서 확인할 수 있다.

- 테스트 환경: Windows PC, `HK_Car_Configurator.exe` (Build and Run), 전체 화면 1920x1080
- 테스트 케이스: 42개

| Pass | Fail | No Run |
|:---:|:---:|:---:|
| 37 | 4 | 1 |

| TC | 항목 | 내용 | 원인 구분 |
|---|---|---|---|
| TC_CFG_005 | 쇼룸 조명 | 좌우 전조등 점등 상태가 서로 다름 | 에셋(모델·Material) |
| TC_CFG_009 | 마우스 휠 확대 | 차체 앞·뒤에서 최대로 확대하면 카메라가 차량 내부로 들어감 | 스크립트 |
| TC_CFG_039 | 열린 창문 외관 | 실내 시점에서 창문을 내리면 유리가 차량 안 공중에 떠 보임 | 씬·Inspector 설정 |
| TC_CFG_047 | 종료 | 화면에 종료 버튼이 없어 Alt+F4로만 종료 가능 | UI |

No Run 1건은 다른 PC에서 실행하는 테스트(TC_CFG_048)이다. (*14일 배포 전 확인 완료*)


## 10. 기술적 도전과제와 해결

### 씬 파일 머지 충돌
- **문제**: 두 사람이 각자 브랜치에서 `Showcase.unity`에 오브젝트를 추가한 뒤 develop에 합치려 하자 씬 파일 전체가 충돌로 표시됨.
- **원인**: Unity 씬은 YAML 텍스트라 두 브랜치가 같은 위치에 새 오브젝트를 끼워 넣으면 Git이 줄 단위로 합치지 못합니다. 실제로 같은 오브젝트를 동시에 고친 곳은 없었습니다.
- **해결**: 오브젝트 단위로 양쪽 추가분을 모두 살려 씬을 다시 합쳤고, 이후에는 규칙적인 행동수칙을 정해 서로가 다른 시점에 push 하며 pull을 해야 할 시점 전 공유 및 확인하는 체계로 협업 속도를 맞췄다. 또한, 기능 단위로 세분하된 역할을 분담하고 develop에 자주 합치도록 합의했다.

### 모델에 포함된 Material을 수정할 수 없는 문제
- **문제**: 차량 FBX를 씬에 Unpack해서 쓰다 보니 차체·내장 Material이 FBX 안에 묶인 읽기 전용 상태라 색상을 바꿀 수 없었음.
- **해결**: 원본 Material을 복제해 `04_Materials`에 색상별 Material을 만들고, 런타임에는 `PaintTargets`가 가리키는 Renderer 슬롯의 `sharedMaterials`를 교체하는 방식으로 바꿨다. `sharedMaterials`를 바꾸기 때문에 색을 바꿀 때마다 Material 인스턴스가 새로 생기지 않는다.

### 3D 좌석 위에 UI 버튼 띄우기
- **문제**: 실내에서 다른 좌석을 바라볼 때만 그 좌석 위에 이동 버튼을 띄워야 했다.
- **해결**: 매 프레임 좌석 위치를 `WorldToScreenPoint`로 화면 좌표로 바꿔 버튼을 옮기고, 카메라 뒤쪽이거나 화면 가장자리 밖이면 숨겼다. 버튼 오브젝트를 끄면 스크립트도 멈추기 때문에 `CanvasGroup`의 투명도·클릭 여부로 보이기와 숨기기를 처리했다.


## 11. 알려진 이슈와 향후 계획
> 📝 QA Fail 4건(전조등 점등 불일치, 최대 확대 시 차체 관통, 실내에서 창문이 떠 보임, 종료 버튼 없음) + 기능 동결로 빠진 기능(시트, 유리, 조명 제어, 도어, 상태 표시, 초기화 버튼)

### 알려진 이슈
- 최대 확대 거리에서 카메라가 차체를 뚫고 들어감 (TC_CFG_009)
- 실내 시점에서 창문을 내리면 유리가 공중에 떠 보임 (TC_CFG_039)
- 좌우 전조등 점등 상태 불일치 (TC_CFG_005)
- 종료 버튼 없음, Alt+F4로 종료 (TC_CFG_047)

### 향후 계획
- 시트 형태 교체, 유리 색상·투명도, 조명 켜기·끄기, 도어 열기·닫기 (FR-06, 08, 09, 10)
- 현재 선택 옵션 표시와 초기화 버튼 (FR-12, 13)
- 창문 개별 제어, 창문이 열리면 해당 좌석으로 이동하는 버튼
- 휠 교체를 `OptionSwitcher` 구조로 통합해 데이터 추가만으로 휠 옵션을 늘리기
- 해상도에 맞춰 UI 크기를 조정하는 Canvas Scaler 설정
- 내부 인테리어 구조 변경 옵션 데이터 추가 -> 하우스-인-베히클(Modelhouse-in-vehicle) 컨피규레이터·모델오피스 컨피규레이터·카 컨피규레이터 기능 통합 등 차량 내부를 다양한 용도 공간으로 개조한 모델로 프로젝트 확장


## 12. 팀 구성과 역할
| 이름 | GitHub | 담당 |
|---|---|---|
| 임현진 | [@HJ-polarbear](https://github.com/HJ-polarbear) | GitHub 저장소 구성, 창문 동작, 휠 교체, UI 구현·버튼 연결, 차량·쇼룸 조명, 쇼룸 배경, 발표 |
| 문강호 | [@akmoon728](https://github.com/akmoon728) | 클래스 설계, 옵션 데이터·Switcher 구조, 외장·내장 색상, 카메라(궤도·프리셋·자동 회전·실내), 에셋 탐색, WBS·문서화, README 정리 |

공동: SRS 작성, 씬 구성, 빌드·통합 테스트


## 13. 문서 및 기타 자료
| 문서 | 내용 |
|---|---|
| [SRS](documents/HK_임현진_문강호_HKCarConfigurator_SRS.pdf) | 소프트웨어 요구사항 명세서 |
| [WBS](documents/HK_임현진_문강호_HKCarConfigurator_WBS.pdf) | 작업 분해 구조와 일정 |
| [클래스 설계서](documents/HK_임현진_문강호_HKCarConfigurator_ClassDesign.pdf) | 클래스 구조, 다이어그램, 동작 흐름 |
| [QA 시트](documents/HK_임현진_문강호_HKCarConfigurator_QASheet.pdf) | 테스트 케이스와 결과 |
| [발표 자료](documents/HK_임현진_문강호_HKCarConfigurator_PresentationSlide.pdf) | 프로젝트 발표용 슬라이드 |


## 14. 에셋 출처
> 📝 휠 모델의 출처와 라이선스

| 에셋 | 사용처 | 제작자 | 출처 | 라이선스 |
|---|---|---|---|---|
| 2024 Kia EV9 GT-Line | 차량 모델 | [Ddiaz Design](https://sketchfab.com/ddiaz-design) | [Sketchfab](https://sketchfab.com/3d-models/2024-kia-ev9-gt-line-1e3c87edd3224342bc4eac5bf15a2d90) | (모델 페이지의 License 표기 그대로) |
| URP Lab Studio | 쇼룸 배경·조명 | URPLabStudio | [Unity Asset Store](https://assetstore.unity.com/packages/3d/vehicles/land/urp-lab-studio-274828) | Standard Unity Asset Store EULA (유료) |
> **TO-DO: | (확인 필요) | 교체 휠 TypeA·B·C | | | |**

"2024 Kia EV9 GT-Line" (https://sketchfab.com/3d-models/2024-kia-ev9-gt-line-1e3c87edd3224342bc4eac5bf15a2d90) by Ddiaz Design (https://sketchfab.com/ddiaz-design) is licensed under (라이선스 이름과 링크).
본 프로젝트에서는 차체·내장 Material을 교체하고 씬 배치를 위해 일부 오브젝트를 정리했다.

> Kia, EV9은 기아(주)의 상표이며, 이 프로젝트는 학습 목적으로 제작되었으며 기아(주)와 아무런 관련이 없음을 명시한다.
