# Title 배경 교체 결과

## 작업 의도

Title의 외부 에셋 배경과 모닥불을 Pixelcore로 직접 그린 그림으로 바꿨다. Title은 F1 야영지의 밤이고, 새 게임을 누르면 같은 모닥불 앞에서 아침을 맞으며 시작한다.

## 작업 전후

변경은 커밋 `b53427fca`에 있다.

| 범위 | 변경 전 | 변경 후 |
| --- | --- | --- |
| 배경 | 외부 배경·땅 타일·모닥불·조명·기사를 따로 놓았다. | `TitleScene/Background` 하나가 전체를 보여 준다. 기사와 빛까지 그림에 들어 있다. |
| 움직임 | 모닥불, 조명, 앉은 기사를 각각 재생했다. | 불꽃, 연기, 불티, 기사의 숨, 별, 깃발, 풀이 2.4초로 반복한다. |

- **그림:** `Assets/Art/UI/Title/Title_Background_Sheet.png`. 640×320 24프레임(6×4칸, 32 PPU, Point, 압축 없음)이고 `Title_Background.anim`이 초당 10장으로 재생한다. 재질은 `Sprite-Unlit-Default`다.
- **다시 만드는 방법:** `E:\Unity\Project\PixelcoreWork\ProjectBase\Forest\title-camp`의 `DECISIONS.md`
- **화면 비율:** 2:1까지 배경이 채운다. 더 넓은 화면에서는 양옆에 카메라 배경색이 보인다.

## 검증 결과

- 1920×1080과 1280×720에서 제목, 메뉴, 버전 글자가 모두 읽힌다.
- 새 게임은 F1의 같은 모닥불 앞에서 시작하고, 이어하기도 동작한다.
- `Title.unity`에 외부 배경·타일·모닥불 에셋 참조가 없다.
- 쓰지 않게 된 `Knight_Sit`·`Knight_Title`, `TitleCampfire`·`TitleCampfireSparks`·`TitleFireLight`는 2027-01-02에 지웠다.
