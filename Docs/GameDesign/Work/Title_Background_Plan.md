# Title 배경 교체 계획

## 목표

`Title.unity`의 외부 에셋 배경과 모닥불을 Pixelcore로 그린 그림으로 바꾼다. Title은 F1 야영지의 밤이다. 새 게임을 누르면 같은 모닥불 앞에서 아침을 맞으며 시작한다.

## 변경 범위

- `Assets/Scenes/Build/Title.unity`: `TitleScene/Background` 하나가 배경 전체를 보여 준다. 기사, 모닥불, 땅, 빛이 모두 그림에 들어 있어 조명과 별도 오브젝트가 없다. UI와 카메라는 그대로다.
- `Assets/Art/UI/Title/Title_Background_Sheet.png`: 640×320 24프레임(6×4칸, 32 PPU, Point, 압축 없음). `Title_Background.anim`이 초당 10장, 2.4초로 반복한다. 재질은 `Sprite-Unlit-Default`다.
- 움직이는 것: 불꽃과 불빛, 연기, 불티, 기사의 숨, 별, 성의 깃발, 풀과 덩굴.
- 원본과 다시 만드는 방법: `E:\Unity\Project\PixelcoreWork\ProjectBase\Forest\title-camp`의 `DECISIONS.md`.
- 화면 비율은 2:1까지 배경이 채운다. 그보다 넓은 화면에서는 양옆에 카메라 배경색이 보인다.

## 핵심 단계

- [x] 게임 화면 크기의 시안을 그렸다.
- [x] 시안 전체를 24프레임 반복 그림으로 만들었다.
- [x] `Title.unity`의 배경·땅·모닥불·조명·기사를 새 배경 하나로 바꿨다.
- [x] 쓰지 않게 된 `WOODS_Ground.asset`과 그 규칙 문서를 지웠다.
- [ ] 쓰지 않게 된 나머지 에셋의 삭제 여부를 정한다. 대상은 `Knight_Sit`·`Knight_Title`, `TitleCampfire`·`TitleCampfireSparks`·`TitleFireLight`다.

## 검증 기준

- [x] 1920×1080과 1280×720에서 제목, 메뉴, 버전 글자가 모두 읽힌다.
- [x] 새 게임을 누르면 F1의 같은 모닥불 앞에서 시작하고, 이어하기도 동작한다.
- [x] `Title.unity`에 외부 배경·타일·모닥불 에셋 참조가 없다.
