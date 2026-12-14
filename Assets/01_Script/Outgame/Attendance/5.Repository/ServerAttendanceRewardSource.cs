using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Threading.Tasks;
using CsvHelper;
using CsvHelper.Configuration;
using CsvHelper.Configuration.Attributes;
using UnityEngine;
using UnityEngine.Networking;

// 게임 서버가 주는 출석 보상 CSV를 받아 CsvHelper로 읽어 보상 표로 만드는 공급자.
public class ServerAttendanceRewardSource : IAttendanceRewardSource
{
    private readonly string _url;

    public ServerAttendanceRewardSource(string url)
    {
        _url = url;
    }

    public async Task<AttendanceRewardTable> LoadAsync()
    {
        // 1. 서버에 CSV를 달라고 요청한다
        using UnityWebRequest request = UnityWebRequest.Get(_url);

        // 2. 응답이 올 때까지 기다린다. 기다리는 동안 화면은 멈추지 않는다
        await request.SendWebRequest();

        // 3. 받지 못했으면 까닭을 담아 알린다
        if (request.result != UnityWebRequest.Result.Success)
        {
            throw new InvalidOperationException($"출석 보상표를 받지 못했습니다: {request.responseCode} {request.error}");
        }

        // 4. 받은 CSV를 읽어 표로 만든다
        return Parse(request.downloadHandler.text);
    }

    // day,type,amount 머리글을 가진 CSV를 읽어 1일차부터 차례로 담은 표를 돌려준다.
    public static AttendanceRewardTable Parse(string csv)
    {
        // 머리글의 앞뒤 빈칸과 대소문자가 달라도 같은 칸으로 본다
        CsvConfiguration configuration = new CsvConfiguration(CultureInfo.InvariantCulture)
        {
            PrepareHeaderForMatch = args => args.Header.Trim().ToLowerInvariant(),
        };

        // CsvHelper가 머리글 이름으로 칸을 찾아 한 줄씩 읽어 준다. 자리가 아니라 이름으로 찾는다
        List<Row> rows = new List<Row>();
        using (StringReader stringReader = new StringReader(csv ?? string.Empty))
        using (CsvReader reader = new CsvReader(stringReader, configuration))
        {
            foreach (Row row in reader.GetRecords<Row>())
            {
                rows.Add(row);
            }
        }

        // 표에서는 자리가 곧 칸 번호이므로 일차 순으로 세운다
        rows.Sort((left, right) => left.Day.CompareTo(right.Day));

        // 읽은 줄을 보상 값으로 바꾼다. 규칙 검사는 표가 맡는다
        List<AttendanceReward> rewards = new List<AttendanceReward>();
        foreach (Row row in rows)
        {
            rewards.Add(new AttendanceReward(ToCurrencyType(row.Type), row.Amount));
        }

        return new AttendanceRewardTable(rewards);
    }

    // 서버가 보낸 종류 글자를 재화 종류로 바꾼다. 모르는 글자는 Count로 두어 표 검사에서 걸리게 한다.
    private static CurrencyType ToCurrencyType(string type)
    {
        if (Enum.TryParse(type, true, out CurrencyType parsed) && parsed != CurrencyType.Count)
        {
            return parsed;
        }

        return CurrencyType.Count;
    }

    // 서버가 돌려주는 CSV 한 줄. CsvHelper가 값을 넣어 주므로 설정할 수 있는 프로퍼티로 둔다.
    public class Row
    {
        [Name("day")] public int Day { get; set; }

        [Name("type")] public string Type { get; set; }

        [Name("amount")] public double Amount { get; set; }
    }
}
