


# HK Car Configurator
![Configurator_MainScreen](./documents/screenshot_main.png) <br />
> [GitHub 저장소 이동](https://github.com/HJ-polarbear/HK_Car_Configurator)

본 프로젝트는 UNITY SOFTWARE 기반 디지털 트윈 프로젝트의 일환이며, <br />
차량의 외장·내장·휠을 바꾸고 실내 4개 좌석 시점까지 둘러보는 차량 컨피규레이터다. <br />
사용한 Kia EV9은 기아(주)의 상표이며 3D 모델은 교육 용도로 외부에서 임포트 해 사용하였으며, <br />
이 프로젝트는 기아와 관련이 없음을 명시한다. <br />

`Unity 6000.6.0f1` `URP` `Windows` `C#` · 팀 HK (문강호, 임현진) <br />
최종 배포일: 2026.10.14

> 📝 **들어갈 내용**: 시연 영상 링크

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
> 📝 주제 선정 배경(양산형 자동차를 고른 이유), 사용자에게 보여주고 싶은 것, 핵심 구현 목표 3~4줄
> 자료: SRS 1.1 목적·1.2 범위, 발표 양식 1.1~1.2

## 2. 주요 기능
> 📝 기능 동결(develop `96f6458`) 기준으로 **실제 구현된 것만** 표로. 기능마다 GIF/스크린샷 자리
> 자료: QA 시트 TC 목록

| 기능 | 내용 | 미리보기 |
|---|---|---|
| 외장 색상 | Original / White / Red / DeepBlue | (GIF) |
| 휠 교체 | Original / TypeA / TypeB / TypeC | (GIF) |
| 내장 색상 | Black / Brown / Beige | (GIF) |
| 창문 | ↑ ↓ 버튼으로 4개 창문 열기·닫기 | (GIF) |
| 카메라 | 궤도 회전·확대, FULL / MID / CLOSE UP, AUTO ROTATE | (GIF) |
| 실내 시점 | INTERIOR VIEW + 좌석 버튼으로 4개 좌석 간 이동 | (GIF) |
| 쇼룸 연출 | 스튜디오 배경, 스포트라이트, 램프 | (이미지) |

## 3. 실행 방법
### 3.1 빌드로 실행 (권장)
> 📝 다운로드 링크 → 압축 해제 → `HK_Car_Configurator.exe` 실행. 대상 OS(Windows 10/11 64bit), 전체 화면, 종료는 Alt+F4
> 자료: QA 시트 빌드 환경 TC(045~049)

### 3.2 Unity 에디터에서 열기
> 📝 Unity Hub에서 `6000.6.0f1`로 열기 → `Assets/01_Scenes/Showcase.unity` → Play. 사용 브랜치, 유료 에셋 포함 여부 안내

## 4. 조작 방법
> 📝 입력별 동작 표 (OrbitCamera·InteriorCamera·UI 버튼 기준)

| 입력 | 외부 시점 | 실내 시점 |
|---|---|---|
| 마우스 좌클릭 드래그 | 차량 주위 회전 | 둘러보기 |
| 마우스 휠 | 확대·축소 | 시야각(FOV) 확대·축소 |
| 방향키 | 회전 | - |
| 화면 버튼 | 옵션 변경, 카메라 전환 | 좌석 버튼으로 이동 |

## 5. 개발 환경
> 📝 Unity 버전, URP, Input System(New), TextMeshPro, 협업 도구(GitHub, 브랜치 전략 develop / feature-*)와 선택 이유
> 자료: SRS 2.4·4.3, 발표 양식 2.1

## 6. 프로젝트 구조
> 📝 폴더 트리 + 핵심 스크립트 한 줄 설명 표

```
Assets/
├─ 01_Scenes/      Showcase.unity
├─ 02_Data/        옵션 데이터(ScriptableObject)
├─ 03_Scripts/     Core · Data · Options · Camera · Door · Wheel · UI
├─ 04_Materials/   차체·내장 색상 Material
├─ 05_Prefabs/     EV9 모델, 휠 Prefab
└─ 06_Settings/    URP 설정
```

| 스크립트 | 역할 |
|---|---|
| ConfiguratorManager | (싱글톤, 옵션 선택 전달) |
| OptionSwitcher / MaterialSwitcher / PaintTargets | |
| WheelSetController | |
| WindowController | |
| OrbitCamera / CameraViewController / TurntableCamera / InteriorCamera | |
| SeatPortalButton | |

## 7. 설계
> 📝 클래스 다이어그램(현재 README의 PNG 5장 재사용), 옵션 선택 흐름 3~4줄
> 자료: ClassDesign 2.2·4장, `documents/classDiagram2_*.png`
![ClassDiagram_Overview](./documents/classDiagram2_1_overview.png) <br />
![ClassDiagram_Core](./documents/classDiagram2_2_core.png) <br />
![ClassDiagram_OptionsData](./documents/classDiagram2_3_options_data.png) <br />
![ClassDiagram_Camera](./documents/classDiagram2_4_camera.png) <br />
![ClassDiagram_Interaction](./documents/classDiagram2_5_interaction.png) <br />

## 8. 요구사항 달성 현황
> 📝 SRS FR-01~14를 완료 / 부분 / 미구현으로 표시 (발표 양식 6.2 점검표와 같은 표)
> 자료: SRS 3.1, QA 시트 "범위 제외(기능 동결)"

| ID | 요구사항 | 우선순위 | 상태 |
|---|---|---|---|
| FR-01 | 3D 차량 표시 | Must | |
| ... | | | |

## 9. QA 결과
> 📝 테스트 환경, 결과 요약(TC 42개: Pass 37 / Fail 4 / No Run 1), Fail 항목 표, QA 시트 링크
> 자료: QASheet PDF

## 10. 기술적 도전과제와 해결
> 📝 1~2건, "문제 → 원인 → 시도 → 해결" 형식 (발표 양식 5.1)
> 후보: 씬 파일(Showcase.unity) 머지 충돌 / Unpack한 FBX의 읽기 전용 Material 처리 / 실내 좌석 버튼을 3D 위치에 맞춰 띄우기

## 11. 알려진 이슈와 향후 계획
> 📝 QA Fail 4건(전조등 점등 불일치, 최대 확대 시 차체 관통, 실내에서 창문이 떠 보임, 종료 버튼 없음) + 기능 동결로 빠진 기능(시트, 유리, 조명 제어, 도어, 상태 표시, 초기화 버튼)
> 자료: QA 시트 "사전 점검 메모"·"범위 제외"

## 12. 팀 구성과 역할
> 📝 이름 · GitHub · 담당 (WBS 기준)

| 이름 | GitHub | 담당 |
|---|---|---|
| 문강호 | | |
| 임현진 | | |

## 13. 문서
> 📝 `documents/` 폴더 링크

- [SRS](documents/) · [WBS](documents/) · [클래스 설계서](documents/) · [QA 시트](documents/)

## 14. 에셋 출처
> 📝 차량 모델(EV9), 스튜디오·조명 에셋(URPLabStudio 등), 휠 모델의 출처와 라이선스
