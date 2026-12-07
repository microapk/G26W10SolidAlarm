namespace SolidAlarm;

//-----------------------------------
// [ISP, DIP] interface 설계
//-----------------------------------
public interface IAlarmSound {
    string Play();
}

// [ISP] 응용: 볼륨 조절은 별도 interface로 분리
// IAlarmSound에 넣으면 DogSound, CatSound도 쓰지 않는 SetVolume을 억지로 구현해야 함
public interface IVolumeControl {
    int Volume { get; }
    void SetVolume(int volume);
}

//-----------------------------------
// [LSP, OCP] interface 구현
//-----------------------------------
public class DogSound : IAlarmSound {
    public string Play() => "멍멍! 주인님 산책가야죠!";
}

public class CatSound : IAlarmSound {
    public string Play() => "야옹! 집사는 밥을 대령해라!";
}

// [OCP] 응용: 새 소리 추가. AlarmClock은 한 줄도 수정하지 않음
public class LionSound : IAlarmSound {
    public string Play() => "어흥! 지각이다 일어나라!";
}

// [ISP] 응용: 볼륨 조절이 되는 스피커만 두 interface를 함께 구현
public class SpeakerSound : IAlarmSound, IVolumeControl {
    public int Volume { get; private set; } = 5;

    public void SetVolume(int volume) => Volume = Math.Clamp(volume, 0, 10);

    public string Play() => $"삐삐삐! (볼륨 {Volume})";
}

//-----------------------------------
// [DIP] interface에 의존 (생성자 DI)
//-----------------------------------
public class AlarmClock(IAlarmSound sound) {
    public void WakeUp() {
        Console.WriteLine($"[알람] {sound.Play()}");
    }
}

//-----------------------------------
public class Program {
    public static void Main() {
        // [LSP] 어떤 구현체를 넣어도 AlarmClock은 똑같이 동작
        IAlarmSound[] sounds = [new DogSound(), new CatSound(), new LionSound()];
        foreach (IAlarmSound sound in sounds) {
            new AlarmClock(sound).WakeUp();
        }

        // [ISP] 볼륨 조절은 IVolumeControl을 구현한 SpeakerSound에서만 가능
        SpeakerSound speaker = new();
        speaker.SetVolume(8);
        new AlarmClock(speaker).WakeUp();
    }
}
