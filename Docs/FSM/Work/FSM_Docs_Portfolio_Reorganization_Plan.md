# FSM 문서 정리와 포트폴리오 자료 분리 계획

## 목표

FSM 구조 문서는 현재 구조만 설명하게 줄이고, 리팩토링 전후 구조·기준 커밋·효과는 `Docs/Portfolio/ProjectRE/`에 주제별로 모은다. 포트폴리오(Notion Project RE 페이지)를 다시 쓸 때 이 폴더만 보고 주제별 "이전 구조 → 개선 구조"와 작업 구간·작성 방식을 옮길 수 있다.

## 변경 범위

### 포트폴리오 자료 (신설)

`Docs/Portfolio/ProjectRE/`

| 파일 | 내용 |
| --- | --- |
| `README.md` | 개발 구간 표, 주제 목록(주제 문서·Notion 절·작성 방식), 보관 자료 안내 |
| `FSM_Transition_Refactoring.md` | Notion 02. State·Factory·전이 규칙, Controller 상속, Setup 조립 분리 |
| `Attack_SO_Refactoring.md` | Notion 03. 공격 전략 SO와 실행 수명, Player 콤보 공격 |
| `Combat_Editor_Refactoring.md` | Notion 06. 타격 배열 편집, 현재 SO 구조 대응 |
| `Boss_Controller_Refactoring.md` | 데몬 슬라임 Controller 책임 분리, 보스 실행 공용화, 어깨 탄환 ObjectPool |
| `Archive/` | 2026-09-27 PDF 2개(작성 당시 기준) |

**주제 문서 형식:** 요약 → 작업 구간·기준 커밋 → 작성 방식 → 이전 구조(그림·문제) → 개선 구조(그림·변경) → 효과 → 근거(로그 절·결과 문서). 작성 방식은 "직접 작성 / 바이브 코딩 기반" 칸만 두고 사용자가 채운다.

**개발 구간 (git 기준):** 포트폴리오에 쓸 구간은 나중에 고르므로 모두 남긴다.

| 구간 | 기간 | 경계 커밋 |
| --- | --- | --- |
| 기반 제작(FSM·BT AI·UI·인벤토리·청크 맵) | 2026-03-18 ~ 2026-09-16 | `9281d1b4a` ~ `3cacbbdcd` |
| 포트폴리오 샘플 프로젝트 | 2026-09-01 ~ 2026-09-05 | `221ac2933` ~ |
| 목표 없는 구조 리팩토링 | 2026-09-20 ~ 2026-12-08 | `887255a8f` ~ `5ed1eb28b` |
| 목표 제작(1개월 빌드) | 2026-12-09 ~ | `3c3c1c269` ~ |

- Notion의 시작일(2026.03.11)과 첫 커밋(03-18)이 다르다. README에 둘 다 적는다.
- 고정 맵·진행 시스템·UI·사운드 등 FSM 밖 주제는 README 목록에 기존 결과 문서 링크만 둔다(예: [고정 맵 Additive 결과](../../Map/Fixed_Map/Work/Result/Fixed_Map_Additive_Result.md)). 주제 문서는 필요할 때 같은 형식으로 추가한다.

### FSM 문서

| 대상 | 변경 |
| --- | --- |
| `Architecture/Agent_FSM_Architecture.md` | "리팩토링 의도·전·개선 효과·검증"을 포트폴리오로 옮기고 규칙·현재 구조·흐름·확장만 남긴다. `Agent_Controller_Comparison`의 대상별 클래스 관계(1~6절)를 합친다. |
| `Architecture/Attack_Strategy_Architecture.md` | 같은 방식으로 현재 구조만 남긴다. |
| `Architecture/Projectile_Pooling_Architecture.md` | "도입 의도·개선 효과"를 옮기고 구조·대여와 반환·사용법을 남긴다. |
| `Architecture/Combat_Editor_Architecture.md` | 전후 비교를 옮기고 구조 그림과 사용법 절을 추가한다(Sound 점검 창 형식). |
| `Architecture/Agent_Controller_Comparison.md` | 1~6절은 Agent FSM 문서로, 7절 중 남은 후속 검토는 진행 현황 보류 항목으로 옮긴 뒤 삭제한다. |
| `Demon_Slime_Refactoring/` 2개 | 이전 구조(`ef6ecfa4`)와 분리 결과를 보스 주제 문서로 옮기고 폴더를 삭제한다. 이후 이름 변경(`DemonSlime*` → `Boss*`)은 주제 문서에 표시한다. |
| `Player_Combo_Attack_Refactoring_Summary.md` | 콤보 개선 과정을 공격 주제 문서로 옮기고 삭제한다. 삭제된 Plan1~6 링크는 옮기지 않는다. |
| `Refactoring_Log/FSM_Refactoring_Source_Log.md` | 3절 "현재 구조 요약"(SPUM 교체 전 `Hero_*` Animator 기준)을 삭제하고 구조 문서로 링크한다. 1·2·4절 이력은 유지하고, 머리말의 PDF 안내를 보관 위치로 고친다. |
| `Refactoring_Log/*.pdf` 2개 | `Docs/Portfolio/ProjectRE/Archive/`로 옮긴다. |
| `Hollow_Knight_Boss_Research/` | `Docs/FSM/Research/`로 옮긴다. |
| `FSM_Progress.md` | 상태 표와 남은 검증·보류만 남긴다. 완료 단계 체크리스트는 로그 링크로 대신하고, 끝난 보류(InGameChunk Managers 연결, 보스방 통합)를 지운다. Player 남은 검증은 SPUM 교체 후 기준으로 다시 적는다. |
| `Docs/Document_Cleanup_Review.md` | 2026-11-08 기준 검토 문서라 삭제한다. |

- `Work/Result/` 결과 문서 4개와 `ProjectSkill/` 가이드 4개는 그대로 둔다. 주제 문서는 결과 문서를 요약하고 링크하며 내용을 복사하지 않는다.
- 옮기는 전후 그림은 원문 그대로 가져오고, 지금 코드와 이름이 다른 곳은 그림 아래에 현재 이름을 적는다.

## 핵심 단계

- [ ] 1. 포트폴리오 폴더와 README: 개발 구간 표, 주제 목록(작성 방식 빈칸), PDF `Archive/` 이동. 결과: README에서 모든 주제와 보관 자료로 이동할 수 있다.
- [ ] 2. 주제 문서 4개: 구조 문서·데몬 슬라임 문서·콤보 요약의 전후 내용과 기준 커밋을 옮긴다. 결과: 각 문서에 이전·개선 구조 그림과 근거 링크가 있다.
- [ ] 3. 구조 문서 정리: Agent FSM(Comparison 통합)·공격 전략·투사체 풀·Combat Editor(사용법 추가)를 현재 구조만 남긴다. 결과: 구조 문서에 "리팩토링 전" 절이 없다.
- [ ] 4. 삭제·이동: Comparison, 데몬 슬라임 폴더, 콤보 요약, 문서 정리 검토 삭제와 로그 3절 삭제, 조사 자료 이동.
- [ ] 5. 진행 현황 축약.
- [ ] 6. 링크 점검: `Docs` 전체에서 깨진 파일·절 링크를 0개로 만든다.

## 검증 기준

- 삭제·축약 전 문서의 전후 그림, 기준 커밋(`9cfebe21`, `d1ff759e`, `865da4a4`, `38e1d007e`, `ef6ecfa4`), 효과 문장이 주제 문서 중 한 곳에 있다.
- 정리한 구조 문서 4개(Agent FSM, 공격 전략, 투사체 풀, Combat Editor)에 현재 코드에 없는 클래스 이름이 없고, Progression·UI·Sound 구조 문서와 같은 절 구성(규칙·구조·흐름·확장)이다.
- 주제 문서마다 작업 구간·기준 커밋·작성 방식 칸·근거 링크가 있다.
- `Docs` 전체 Markdown 링크 검사에서 없는 파일과 없는 절이 0개다.
