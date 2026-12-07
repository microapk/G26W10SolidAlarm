# G26W10SolidAlarm

SOLID 원칙을 알람 시계 예제로 연습한 콘솔 프로젝트

- 과목: 비주얼 프로그래밍
- 주차: 10주차 (SOLID)
- 환경: Visual Studio, .NET 10, C#

## 수업에서 배운 내용

- OOP와 설계 대원칙 (SoC, 느슨한 결합과 높은 응집도, 정보 은닉)
- SOLID 5원칙 (SRP, OCP, LSP, ISP, DIP)
- interface와 생성자 DI로 구현체를 바꿔 끼우는 방법

## 응용한 내용

- `LionSound` 추가: `AlarmClock`을 수정하지 않고 확장 (OCP)
- 볼륨 조절을 `IVolumeControl`로 분리하고 `SpeakerSound`만 구현 (ISP)
- `IAlarmSound[]` 배열로 여러 구현체를 같은 코드로 실행 (LSP)

## 주요 파일

| 파일 | 역할 |
| --- | --- |
| `Program.cs` | interface, 구현체, AlarmClock, Main 전체 |

## 실행 방법

1. `G26W10SolidAlarm.csproj`를 Visual Studio로 열기
2. Ctrl + F5로 실행

## 참고

- 콘솔 앱이라서 실행 화면은 콘솔 출력 캡처

## 실행 화면

![실행 화면](screenshot.png)
