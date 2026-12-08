using System;
using System.Globalization;
using UnityEngine;

// 출석 상태를 계정(이메일)마다 PlayerPrefs에 저장하는 저장소.
public class PlayerPrefsAttendanceRepository : IAttendanceRepository
{
    // 날짜는 기기 언어와 상관없이 같은 글자로 적는다.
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

    public Attendance Load()
    {
        // 두 키가 모두 없으면 한 번도 저장한 적이 없는 첫 실행이다. 깨진 것이 아니므로 경고하지 않는다.
        bool hasCount = PlayerPrefs.HasKey(CountKey);
        bool hasDate = PlayerPrefs.HasKey(DateKey);
        if (!hasCount && !hasDate)
        {
            return new Attendance();
        }

        // 받은 칸 수를 읽는다. 키가 없으면 범위 밖 값이 되어 깨짐으로 걸린다.
        int claimedCount = PlayerPrefs.GetInt(CountKey, -1);

        // 날짜를 읽는다. 빈 글자는 "받은 날 없음"이고, 읽지 못하는 글자는 깨진 것이다.
        string rawDate = PlayerPrefs.GetString(DateKey, string.Empty);
        DateTime? lastClaimDate = null;
        bool isDateBroken = false;
        if (!string.IsNullOrEmpty(rawDate))
        {
            if (DateTime.TryParseExact(rawDate, DateFormat, CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime parsed))
            {
                lastClaimDate = parsed.Date;
            }
            else
            {
                isDateBroken = true;
            }
        }

        // 칸 수가 범위 밖이거나, 날짜를 읽지 못했거나, "0칸 ⇔ 날짜 없음"을 어겼으면 깨진 것이다.
        bool isBroken = isDateBroken
            || claimedCount < 0
            || claimedCount > Attendance.DayCount
            || (claimedCount == 0) != (lastClaimDate == null);

        // 깨졌으면 둘 다 기본값으로 돌려 어긋난 상태를 만들지 않고, 경고만 한 줄 남긴다.
        if (isBroken)
        {
            Debug.LogWarning($"{_email}의 출석 저장값이 깨져 처음 출석으로 되돌립니다. (칸 수: {claimedCount}, 날짜: \"{rawDate}\")");
            return new Attendance();
        }

        return new Attendance(claimedCount, lastClaimDate);
    }

    public void Save(IReadOnlyAttendance attendance)
    {
        // 저장할 출석이 없으면 적을 것도 없다.
        if (attendance == null)
        {
            throw new ArgumentNullException(nameof(attendance));
        }

        // 두 값을 함께 적는다. 받은 날이 없으면 빈 글자로 둔다.
        PlayerPrefs.SetInt(CountKey, attendance.ClaimedCount);
        PlayerPrefs.SetString(
            DateKey,
            attendance.LastClaimDate?.ToString(DateFormat, CultureInfo.InvariantCulture) ?? string.Empty);

        // 수령은 자주 일어나지 않으므로 바로 디스크에 기록한다.
        PlayerPrefs.Save();
    }

    // 계정의 이메일 뒤에 받은 칸 수를 둔다. 예: capy@clicker.dev_Attendance_ClaimedCount
    private string CountKey => $"{_email}_Attendance_ClaimedCount";

    // 계정의 이메일 뒤에 마지막 수령 날짜를 둔다. 예: capy@clicker.dev_Attendance_LastClaimDate
    private string DateKey => $"{_email}_Attendance_LastClaimDate";
}
