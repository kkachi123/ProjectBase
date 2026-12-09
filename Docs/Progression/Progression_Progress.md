# 진행 시스템 개발 진행 현황

월드 상태·저장·능력 해금처럼 플레이 진행을 기록하고 이어 주는 시스템의 개발·검증 상태를 정리한다. 동작 기준은 [게임 기획서 5절](../GameDesign/Game_Design_Document.md#5-시스템), 주차 일정은 [1개월 제작 마일스톤](../GameDesign/Production_Milestones.md)을 따른다.

## 현재 상태

| 대상 | 상태 | 현재 구성·다음 작업 |
| --- | --- | --- |
| Run 역할 분리 | 완료 | `AdventureRunManager`의 절차를 맵 진입·Player 생성·이동·리스폰·화면 전환 클래스로 나눴다. 기존 Run 흐름 Play 회귀 확인. [Scene 로드 구조](../Map/Fixed_Map/Architecture/Fixed_Map_Scene_Loading_Architecture.md) |
| 월드 상태·저장 | 완료 | `Managers.World`가 능력·1회성 기록·체크포인트를 보관하고, `Managers.Save`가 변경 때마다 `save.json`에 저장한다. 에디터 맵 바로 Play는 저장하지 않는다. 불러오기 연결은 계획 4단계. |
| 체크포인트 회복 | 완료 | `MapCheckpoint`가 닿을 때 체력을 회복하고 체크포인트를 월드 상태에 등록·저장한다. 표시는 `CheckpointIndicator`가 맡고, 리스폰은 월드 상태의 체크포인트를 쓴다. |
| 새 게임·이어하기 | 미시작 | 계획 4단계 |
| Dash 해금 | 미시작 | 계획 5단계 |

상태는 **미시작·진행 중·구현 완료/검증 필요·완료·보류**를 사용한다. 구현·연결 확인과 실제 Play 검증은 구분한다.

## 문서 운영

- 작업 계획은 `Work/`에 두고 진행에 맞춰 단계를 체크한다.
- 계획을 마치면 `Work/Result/`에 결과(목적, 변경 전후 구조, 효과, 검증)를 정리하고 계획 문서는 삭제한다.
- 구현으로 생긴 구조는 `Architecture/`에 구조 문서로 추가하고, 이 문서의 현재 상태 표에서 연결한다.
