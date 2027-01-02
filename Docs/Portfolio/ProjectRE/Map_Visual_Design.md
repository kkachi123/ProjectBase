# 맵 시각 디자인

맵의 제작 방식을 정한 과정과, 그 방식으로 맵을 디자인하는 과정을 요약한다.

Notion 절: 새 절 후보 · 맵 조건: [월드 설계서](../../GameDesign/World_Design.md)

| 기간 | 기준 커밋 | 작성 방식 |
| --- | --- | --- |
| 2026-12-18 ~ | `64c4824df` ~ | 맵 구조의 방향 설계와 지시(예: 대시와 벽 점프를 활용하는 길), 배치도 확인과 수정, 그림에 쓸 AI 스킬 선택은 직접. 배치도·그림·스크립트 제작은 AI(Claude Code + pixelcore) |

pixelcore는 도형·재질·빛을 코드로 지정해 픽셀 아트를 그리는 도구다.

## 제작 방식을 정한 과정

1. **에셋 팩으로 시작:** 마을 광장에 어울리는 원경 네 가지를 같은 화면에서 비교해 저녁 마을을 골랐다.

   ![원경 후보 비교](Images/Map_Design/V1_02_Background_Candidates.png)

2. **문제 발견:** 에셋 팩의 집이 원경·소품과 화풍이 달랐다. 집과 소품을 원경과 같은 도구로 그려 보니 한 화면으로 어울렸다.

   ![집 시험](Images/Map_Design/V1_03_House_Trial.png)

3. **결정:** 마을은 pixelcore로 만든다. 부품을 하나씩 만들어 맞추지 않고, 맵 전체를 한 장으로 먼저 디자인해 승인받은 뒤 부품으로 나눈다. 전체 분위기를 먼저 확인할 수 있고, 부품의 색과 빛이 저절로 맞는다.

## 맵을 디자인하는 과정

```mermaid
flowchart LR
    A[맵 조건] --> B[배치도] --> C[디자인 한 장] --> D[피드백·수정] --> E[부품 분해] --> F[게임에서 확인]
```

마을 광장(V1)을 예로 든다.

**1. 배치도** — 동선과 카메라 한 화면의 범위를 먼저 본다. V1은 배치도 없이 시작해 나중에 정리했고, V3부터는 배치도를 먼저 그린다.

![V1 배치도](Images/Map_Design/V1_01_Layout.png)

**2. 피드백과 수정** — 장식처럼 보이던 철창 문은 숲과 이어지는 동굴로, 언덕 위 사각형 같던 성은 산 위의 성으로 고쳤다.

![동굴 입구 수정 전후](Images/Map_Design/V1_04_Cave_Before_After.png)

![성 수정 전후](Images/Map_Design/V1_05_Castle_Before_After.png)

**3. 최종 디자인**

![V1 최종 디자인](Images/Map_Design/V1_06_Design.png)

**4. 부품 분해** — 다시 배치할 수 있는 Sprite와 타일, 패럴랙스 원경으로 나눈다.

![V1 부품](Images/Map_Design/V1_07_Parts.png)

**5. 게임에서 확인** — 부품으로 만든 맵을 게임 카메라로 걸어 다니며 본다.

![V1 게임 화면](Images/Map_Design/V1_08_InGame.png)

## 맵별 결과

| 맵 | 의도 | 배치도 | 디자인 | 게임 화면 |
| --- | --- | --- | --- | --- |
| F1 입구 야영지 | 모닥불 옆에서 시작해 먼 성을 바라보는 첫 화면. 거대한 나무 아래를 지나 숲으로 들어간다 | [보기](Images/Map_Design/F1_01_Layout.png) | [보기](Images/Map_Design/F1_02_Design.png) | [보기](Images/Map_Design/F1_03_InGame.png) |
| F2 밝은 숲 | 멀리 목적지인 성이 보이는 아침 숲. 처음 싸우고, 처음 떨어지고, 벽 틈의 빛을 따라 처음 숨은 방을 찾는다 | [보기](Images/Map_Design/F2_01_Layout.png) | [보기](Images/Map_Design/F2_02_Design.png) | [보기](Images/Map_Design/F2_03_InGame.png) |
| F3 깊은 숲 | 햇빛이 드는 위에서 어두운 숲 바닥까지, 거대한 나무 하나를 감아 내려가는 길. 나무 속 쉼터의 등불과 바닥의 빛나는 버섯이 길을 알려 준다 | [보기](Images/Map_Design/F3_01_Layout.png) | [보기](Images/Map_Design/F3_02_Design.png) | [보기](Images/Map_Design/F3_03_InGame.png) |
| F4 고블린 야영지 | 망루 꼭대기의 레버가 밧줄로 이어진 목책 문을 연다. 모닥불이 밝힌 마당을 지나면 고블린의 나무 구조물과 다른 오래된 돌 사당이 나온다 | [보기](Images/Map_Design/F4_01_Layout.png) | [보기](Images/Map_Design/F4_02_Design.png) | [보기](Images/Map_Design/F4_03_InGame.png) |
| F5 숲 속 사당 | 벽에 새긴 바람을 타는 기사가 Dash 쓰는 법을 글 없이 알려 준다. 깃털을 얻은 뒤에는 물이 고인 틈을 Dash로 건너야 나갈 수 있다 | [보기](Images/Map_Design/F5_01_Layout.png) | [보기](Images/Map_Design/F5_02_Design.png) | [보기](Images/Map_Design/F5_03_InGame.png) |
| F6 보스 공터 | 데몬 슬라임이 태워 버린 숲의 한가운데. 어둡고 차가운 배경에서 불과 보스만 주황색으로 빛난다. 이기면 장벽이 사라지고 등불이 켜져 마을로 가는 동굴을 알려 준다 | [보기](Images/Map_Design/F6_01_Layout.png) | [보기](Images/Map_Design/F6_02_Design.png) | [보기](Images/Map_Design/F6_03_InGame.png) |
| FT 나무 위 길 | 벽 점프를 얻은 뒤 열리는 숲 위의 길. 나뭇잎 바다 너머로 성을 보며 밧줄 다리와 통나무를 건넌다 | [보기](Images/Map_Design/FT_01_Layout.png) | [보기](Images/Map_Design/FT_02_Design.png) | [보기](Images/Map_Design/FT_03_InGame.png) |
| V1 마을 광장 | 보스를 이긴 뒤 만나는 따뜻하고 안전한 곳 | [보기](Images/Map_Design/V1_01_Layout.png) | [보기](Images/Map_Design/V1_06_Design.png) | [보기](Images/Map_Design/V1_08_InGame.png) |
| V2 예배당 | 마을에 남은 마지막 따뜻한 실내. 처음에 본 어두운 제단과 잠긴 문이, 마을을 구한 뒤 밝아지고 열린다 | [보기](Images/Map_Design/V2_01_Layout.png) | [보기](Images/Map_Design/V2_02_Design.png) | [보기](Images/Map_Design/V2_03_InGame.png) |
| V3 빈집 거리 | 광장 바로 옆인데 사람이 사라진 차가운 거리 | [보기](Images/Map_Design/V3_01_Layout.png) | [보기](Images/Map_Design/V3_02_Design.png) | [보기](Images/Map_Design/V3_03_InGame.png) |
| V4 빈집 실내 | 사람이 떠난 차가운 집들 사이에, 누군가 숨어 지낸 따뜻한 방 하나. 새어 나온 빛이 그 방을 찾게 한다 | [보기](Images/Map_Design/V4_01_Layout.png) | [보기](Images/Map_Design/V4_02_Design.png) | [보기](Images/Map_Design/V4_03_InGame.png) |
| V5 종탑 | 어두운 방에서 하늘이 열린 종루까지, 무너진 계단을 오르는 탑 | [보기](Images/Map_Design/V5_01_Layout.png) | [보기](Images/Map_Design/V5_02_Design.png) | [보기](Images/Map_Design/V5_03_InGame.png) |
| V6 묘지 | 달빛만 남은 묘지 끝에서, 낯선 빛이 새는 납골당으로 이끌리는 길 | [보기](Images/Map_Design/V6_01_Layout.png) | [보기](Images/Map_Design/V6_02_Design.png) | [보기](Images/Map_Design/V6_03_InGame.png) |
| V7 납골당·보스 | 달빛이 닿는 입구에서 초록 불이 타는 의식의 방까지 내려가는 길. 이기면 불이 꺼지고 돌아갈 길이 열린다 | [보기](Images/Map_Design/V7_01_Layout.png) | [보기](Images/Map_Design/V7_02_Design.png) | [보기](Images/Map_Design/V7_03_InGame.png) |
| C1 성문 다리 | 지나온 숲과 마을이 저녁놀 아래 내려다보이는 다리. 닫힌 성문의 불빛과 깃발로 시선을 모으고, 오르는 길은 그 옆의 밝은 모서리 돌로 알려 준다 | [보기](Images/Map_Design/C1_01_Layout.png) | [보기](Images/Map_Design/C1_02_Design.png) | [보기](Images/Map_Design/C1_03_InGame.png) |
| C2 성벽 | 해가 진 하늘을 옆에 두고 성벽을 세 층 오르는 길. 아래에는 지나온 숲과 마을이, 무너진 성벽 사이에는 앞으로 오를 높은 탑이 보인다 | [보기](Images/Map_Design/C2_01_Layout.png) | [보기](Images/Map_Design/C2_02_Design.png) | [보기](Images/Map_Design/C2_03_InGame.png) |
| C3 내부 홀·회랑 | 푸른 달빛이 드는 넓은 홀. 화로 주변만 따뜻하게 밝히고, 끊긴 회랑과 올라간 도개교로 돌아가야 할 길을 보여 준다. 창밖에는 다음에 오를 탑이 보인다 | [보기](Images/Map_Design/C3_01_Layout.png) | [보기](Images/Map_Design/C3_02_Design.png) | [보기](Images/Map_Design/C3_03_InGame.png) |
| C4 탑 | 한 화면 폭으로 네 층을 오르는 탑. 파수 방, 쇠사슬 방, 마법사의 서재를 지나 무너진 꼭대기에서 하늘이 열린다. 위로 갈수록 밝아지고, 지나온 성의 지붕이 아래로 보인다 | [보기](Images/Map_Design/C4_01_Layout.png) | [보기](Images/Map_Design/C4_02_Design.png) | [보기](Images/Map_Design/C4_03_InGame.png) |
| C5 왕좌 홀·보스 | 색유리 창의 달빛이 왕좌를 비추는 막힌 홀. 왕을 이기면 벽과 천장이 무너지고, 같은 자리에서 소용돌이치는 폭풍과 마주한다. 가장 밝은 폭풍의 눈을 보스 머리 뒤에 두어 윤곽을 살린다 | [보기](Images/Map_Design/C5_01_Layout.png) | [보기](Images/Map_Design/C5_02_Design.png) | [보기](Images/Map_Design/C5_03_InGame.png) |
