# 2D 액션 러너

톱날은 피하고 지상과 공중의 적은 검으로 공격해 점수를 얻는 횡스크롤 러너입니다. 달리는 속도에 맞춰 동작을 바꾸고, 검이 적에게 닿는 순간에만 공격을 판정하는 것이 목표였습니다.

## 실행과 조작

- Unity Hub에서 **Unity 2021.3.16f1**로 열고 [SampleScene](Assets/Scenes/SampleScene.unity)을 재생한 뒤 S를 눌러 시작합니다.
- 좌우 방향키로 속도를 조절합니다. Space로 점프하고 아래 방향키로 슬라이딩합니다. A를 놓을 때 지상 또는 공중 공격이 시작됩니다.

## 학습 목표와 구현

- **이동 애니메이션** — [PlayerAnimationControl](Assets/Scriptes/PlayerAnimationControl.cs)과 [Animator](Assets/Animation)에서 달리기와 슬라이딩의 세 가지 속도를 Blend Tree로 연결했습니다. 점프와 낙하 중에는 슬라이딩을 제한했습니다.
- **공격 판정** — 애니메이션 이벤트로 검을 휘두르는 구간에만 `breakEnemy`를 켰습니다. [PlayerCollision](Assets/Scriptes/PlayerCollision.cs)이 적과 충돌할 때 이 값을 확인하고 공격 처리 후 다시 끕니다.
- **연속 스크롤** — [MapMove](Assets/Scriptes/MapMove.cs)가 맵과 자식 오브젝트를 함께 왼쪽으로 이동시킵니다. 다음 구간의 적과 장애물은 미리 지정한 후보 위치에서 무작위로 배치합니다.

[2D 액션 러너 시연 영상 보기 (YouTube)](https://youtu.be/XhFUi4H9kOo)

## 트러블슈팅 | 복제한 맵이 다시 복제되는 문제

처음에는 각 맵이 다음에 생성할 맵 목록을 들고 있었습니다. 자기 자신을 참조한 맵이 생성되면서 원본 대신 실행 중인 복제본을 다시 복제해 이름에 `(Clone)(Clone)`이 붙고 이전 구성이 중첩됐습니다.

원본 프리팹 목록을 플레이어의 [MapSpanwContral](Assets/Scriptes/MapSpanwContral.cs)로 옮겼습니다. [MapSpawn](Assets/Scriptes/MapSpawn.cs)은 이 목록에서 현재 스테이지에 해당하는 원본을 선택해 다음 구간을 생성합니다.

## 사용 에셋

- 캐릭터와 적의 스프라이트는 [Knight Files](Assets/Knight%20Files), [2D Birds Pack 3](Assets/2DBirds_Pack3), [War](Assets/War)에서 가져왔습니다.
- [Pixel Adventure 1](Assets/Pixel%20Adventure%201)과 [Cainos](Assets/Cainos)의 리소스를 맵과 오브젝트 구성에 활용했습니다.

## 제한사항

캐릭터 이미지가 부위별 레이어로 나뉘어 있지 않아 직접 뼈대를 연결하는 애니메이션은 적용하지 못했습니다. 특수 아이템도 미완성입니다.
