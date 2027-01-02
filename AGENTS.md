# ProjectBase 작업 지침

작업 전에 [공통 지침](Docs/Skill/AGENTS.md)을 확인한다. Plan 또는 Markdown 작성·갱신은 [Plan Guide](Docs/Skill/Plan_Guide.md)를 따른다. 요구사항·기존 사용자 변경·현재 소스와 에셋을 먼저 확인하고, 작업에 필요한 문서만 읽는다.

## 변경 검토와 진행

- 설계나 변경 제안을 받으면 현재 코드에 근거해 허점·영향·대안을 먼저 설명한다.
- 사용자가 명시적으로 진행을 지시한 범위에서만 문서와 코드를 수정한다. 검토 중인 제안은 합의 후 확정사항으로 기록한다.
- 구현 작업 전에 진행 방식을 단계별로 설명하고 승인을 받는다. 설명에는 만들거나 고칠 스크립트와 클래스별 역할, 배치하거나 수정할 Scene·Prefab·에셋, 테스트 방식, 질문 사항을 포함한다.
- 유의할 점이나 불명확한 점이 있으면 임의로 판단하지 않고 질문한다. 작업 중 계획에 없던 작업이 필요해지면 멈추고 확인한다.
- 같은 검증은 최대 3회(처음 1회와 수정 후 재시도 2회)까지만 실행한다. 그래도 실패하면 멈추고 실패 내용과 선택지를 보고하며, 이후 진행 방식은 사용자가 정한다. 이 기준은 공통 지침의 반복 검증 안내보다 우선한다.

## 코드 구조

- SOLID·OCP·DRY 원칙을 지키고 유지보수와 확장을 고려해 설계한다.
- KISS·YAGNI도 함께 지킨다. 확장 구조는 두 번째 종류가 이미 있거나 계획 문서에 있을 때만 만들고, 아니면 가장 단순한 코드로 쓴다. 중복은 같은 이유로 함께 바뀌는 코드만 합친다.
- 클래스는 반드시 하나의 역할만 수행한다. 계획 단계에서 클래스별 역할을 한 줄로 정하고, 역할이 둘이 되면 나눈다.
- 확장이 예정된 지점(능력, 장비, 저장 대상 등)은 interface 또는 추상 클래스로 만든다. 새 종류는 새 구현 클래스로 추가하고 기존 클래스에 분기를 늘리지 않으며, 호출하는 쪽은 추상 타입에 의존한다. 데이터 에셋은 수치만 담는다. 단, 개체마다 복제해 실행하는 전략 SO(공격 SO 등)는 로직과 실행 상태를 가질 수 있으며, 원본 에셋에는 실행 상태를 남기지 않는다.
- 확장 예정이 없는 일회성 코드는 추상화하지 않는다(공통 지침의 단순함 우선).

## 분야별 확인

- **기획:** 기능 범위·우선순위를 정하거나 새 콘텐츠를 만들 때 [게임 기획서](Docs/GameDesign/Game_Design_Document.md)의 목표와 제약, [월드 설계서](Docs/GameDesign/World_Design.md)의 지역·맵·보스 설계를 기준으로 판단한다. 현재 단계와 일정은 [2차 완성본 제작 마일스톤](Docs/GameDesign/Second_Build_Milestones.md)을 확인한다.
- **진행 시스템(월드 상태·저장·능력 해금):** [진행 시스템 진행 현황](Docs/Progression/Progression_Progress.md)과 `Work/`의 진행 중 계획을 확인한다.
- **FSM·Agent·공격:** [FSM 진행 현황](Docs/FSM/FSM_Progress.md)과 작업에 맞는 [State 확장](Docs/FSM/ProjectSkill/FSM_State_Extension_Guide.md), [Agent 제작](Docs/FSM/ProjectSkill/FSM_Agent_Creation_Guide.md), [지상 Monster 제작](Docs/FSM/ProjectSkill/FSM_Grounded_Monster_Creation_Guide.md), [Player 공격 확장](Docs/FSM/ProjectSkill/Player_Attack_Extension_Guide.md) Guide를 확인한다. 변경 이력은 [FSM 로그](Docs/FSM/Refactoring_Log/FSM_Refactoring_Source_Log.md)를 참고한다.
- **Map·방·Chunk:** 고정 맵 작업은 [고정 맵 진행 현황](Docs/Map/Fixed_Map/Fixed_Map_Progress.md)과 [맵 Scene 제작 Guide](Docs/Map/Fixed_Map/ProjectSkill/Fixed_Map_Scene_Creation_Guide.md)를 확인한다. 보존 중인 랜덤 맵(프로젝트 범위 제외)은 [Map 진행 현황](Docs/Map/Map_Progress.md)과 [코드 구조](Docs/Map/Map_Code_Architecture_Guide.md)를 확인하고, 대상에 따라 Map Assembly 또는 Chunk Generation의 세부 문서를 읽는다. Chunk Generation 문서는 [문서 안내](Docs/Map/Chunk_Generation/README.md)의 사용자용·AI 작업용 폴더 기준을 따른다.
- **UI:** [UI 진행 현황](Docs/UI/UI_Progress.md)과 `Assets/Scripts/Managers/UIManager/`의 실제 화면·관리 코드를 확인하고 연결된 Prefab·Scene과 해당 프로젝트 문서를 조사한다. 사용 가능한 Unity UI Skill은 작업에 맞게 적용한다.
- **디자인·Sprite·Tile:** 대상 원본과 프로젝트 에셋·설정, 관련 분야 Guide를 먼저 확인한다. 맵 그래픽은 월드 설계서의 [맵 디자인](Docs/GameDesign/World_Design.md#맵-디자인) 규칙과 [맵 디자인 결과](Docs/GameDesign/Work/Result/Map_Design_Result.md)의 부품 목록을 따른다. 보존 중인 랜덤 맵(프로젝트 범위 제외)만 [방 그래픽 제작 규칙](Docs/Map/Chunk_Generation/Work/Room_Art_Authoring_Guide.md)을 참고한다. 사용 가능한 Sprite·Pixel 관련 Skill은 작업에 맞게 적용한다. pixelcore로 맵·캐릭터 등 그림을 만들 때는 [공통 제작 규칙](../PixelcoreWork/README.md)(`E:\Unity\Project\PixelcoreWork\README.md`)을 먼저 읽고 폴더 구조와 정리 규칙을 따른다. 사용자가 최종본을 확정하고 커밋까지 마치면, 자신이 만든 이전 판·탈락한 후보·중간 렌더·임시 파일을 지우고 최종본과 그것을 다시 만드는 데 필요한 파일만 남긴다.

현재 코드 구조는 분야와 관계없이 [구조 문서](Docs/Architecture/README.md)에서 확인하고, 코드 구조를 바꾸면 같은 단계에서 함께 고친다. 작업 순서와 검증·인수인계는 [AI 협업 개발 절차](Docs/AI_Assisted_Development_Workflow.md)를 참고하고, 작업을 마치면 [문서 정리 Guide](Docs/Skill/Doc_Maintenance_Guide.md)에 따라 관련 문서를 갱신한다. 문서는 현재 소스보다 우선하지 않으며, 프로젝트 문서와 지침이 충돌하면 현재 사용자 지시와 실제 구현을 확인한다.
