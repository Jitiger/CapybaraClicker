using System;
using System.Globalization;
using UnityEngine;

// 출석 기록을 PlayerPrefs에 계정마다 저장하는 저장소.
public class PlayerPrefsAttendanceRepository : IAttendanceRepository
{
    // 기기 언어와 상관없이 같은 글자로 적기 위한 날짜 모양.
    private const string DateFormat = "yyyy-MM-dd";

    // 모든 키 앞에 붙이는 로그인한 계정의 이메일.
    private readonly string _email;

    public PlayerPrefsAttendanceRepository(string email)
    {
        // 이메일이 비어 있으면 계정의 칸을 고를 수 없다.
        if (string.IsNullOrEmpty(email))
        {
            throw new ArgumentException("저장소에는 로그인한 계정의 이메일이 필요합니다.", nameof(email));
        }

        _email = email;
    }

    public AttendanceRecord Load()
    {
        // 저장된 날짜 글자를 읽는다. 없으면 빈 글자다.
        string raw = PlayerPrefs.GetString(GetKey("LastVisitDate"), string.Empty);

        // 날짜로 읽지 못하면 한 번도 출석하지 않은 것으로 본다.
        if (!DateTime.TryParseExact(raw, DateFormat, CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime lastVisitDate))
        {
            return AttendanceRecord.Empty;
        }

        // 저장된 값이 망가졌어도 기록이 만들어지도록 규칙 안으로 맞춰 읽는다.
        int currentDay = Mathf.Clamp(PlayerPrefs.GetInt(GetKey("CurrentDay"), 1), 1, Attendance.TotalDays);
        int claimedDay = Mathf.Clamp(PlayerPrefs.GetInt(GetKey("ClaimedDay"), 0), 0, currentDay);

        return new AttendanceRecord(lastVisitDate, currentDay, claimedDay);
    }

    public void Save(AttendanceRecord record)
    {
        // 한 번도 출석하지 않은 기록이면 날짜 칸을 비운다.
        string raw = record.LastVisitDate?.ToString(DateFormat, CultureInfo.InvariantCulture) ?? string.Empty;

        // 세 칸을 함께 적고 디스크에 바로 기록한다.
        PlayerPrefs.SetString(GetKey("LastVisitDate"), raw);
        PlayerPrefs.SetInt(GetKey("CurrentDay"), record.CurrentDay);
        PlayerPrefs.SetInt(GetKey("ClaimedDay"), record.ClaimedDay);
        PlayerPrefs.Save();
    }

    private string GetKey(string name)
    {
        // 계정의 이메일 뒤에 칸마다 키를 따로 둔다. 예: capy@clicker.dev_Attendance_CurrentDay
        return $"{_email}_Attendance_{name}";
    }
}
