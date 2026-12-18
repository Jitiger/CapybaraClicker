using System.Collections.Generic;
using UnityEngine;
using System.Linq;

// Linq: Langauage Integrated Query(언어 통합 쿼리)의 약자로,
// C#.NET 에서 배열, 리스트, 데이터베이스 같은 데이터를 일관된 문법으로 질의(조회, 필터링, 정렬, 변환)할 수 있게 해주는 기능
// 쿼리(질의)를 C#에 통합한 문법

public class Student
{
    public string Name;
    public int Age;
    public string Address;

    public override string ToString()
    {
        return $"{Name}({Age}) in {Address}";
    }
}

public class GameProject
{
    public string Name;
    public int Team;
    public string TeamName;

    public override string ToString()
    {
        return $"{Team}팀 ({TeamName}): {Name}";
    }
}

public class LinqExample : MonoBehaviour
{
    private List<Student> _students = new List<Student>
    {
        new Student { Name = "김철수", Age = 36, Address = "서울" },
        new Student { Name = "정우재", Age = 24, Address = "경기" },
        new Student { Name = "하지호", Age = 32, Address = "경기" },
        new Student { Name = "오나현", Age = 21, Address = "서울" },
        new Student { Name = "김민석", Age = 22, Address = "인천" },
        new Student { Name = "김상곤", Age = 30, Address = "경기" }
    };

    private List<GameProject> _gameProjects = new List<GameProject>()
    {
      new GameProject { Name = "김예찬", Team = 1, TeamName = "일망타진" },
      new GameProject { Name = "장준혁", Team = 1, TeamName = "일망타진" },
      new GameProject { Name = "심호승", Team = 1, TeamName = "일망타진" },
      new GameProject { Name = "임찬영", Team = 1, TeamName = "일망타진" },
      new GameProject { Name = "박욱영", Team = 2, TeamName = "이판사판" },
      new GameProject { Name = "김민수", Team = 2, TeamName = "이판사판" },
      new GameProject { Name = "박철규", Team = 2, TeamName = "이판사판" },
      new GameProject { Name = "홍준순", Team = 2, TeamName = "이판사판" },
      new GameProject { Name = "남경원", Team = 3, TeamName = "삼뜨라용마인" },
      new GameProject { Name = "이양빈", Team = 3, TeamName = "삼뜨라용마인" },
      new GameProject { Name = "정재윤", Team = 3, TeamName = "삼뜨라용마인" },
      new GameProject { Name = "박현서", Team = 3, TeamName = "삼뜨라용마인" },
      new GameProject { Name = "송재현", Team = 4, TeamName = "사줘참치" },
      new GameProject { Name = "송재욱", Team = 4, TeamName = "사줘참치" },
      new GameProject { Name = "김문규", Team = 4, TeamName = "사줘참치" },
      new GameProject { Name = "김호준", Team = 4, TeamName = "사줘참치" },
      new GameProject { Name = "정우재", Team = 5, TeamName = "카카오톡" },
      new GameProject { Name = "강윤민", Team = 5, TeamName = "카카오톡" },
      new GameProject { Name = "이혜원", Team = 5, TeamName = "카카오톡" },
      new GameProject { Name = "김민석", Team = 5, TeamName = "카카오톡" },
      new GameProject { Name = "김상곤", Team = 6, TeamName = "육퀴즈" },
      new GameProject { Name = "성주열", Team = 6, TeamName = "육퀴즈" },
      new GameProject { Name = "오나현", Team = 6, TeamName = "육퀴즈" },
      new GameProject { Name = "정성훈", Team = 6, TeamName = "육퀴즈" },
      new GameProject { Name = "황유찬", Team = 6, TeamName = "육퀴즈" },
      new GameProject { Name = "하지호", Team = 7, TeamName = "칠성사이다" },
      new GameProject { Name = "안광희", Team = 7, TeamName = "칠성사이다" },
      new GameProject { Name = "유승훈", Team = 7, TeamName = "칠성사이다" },
      new GameProject { Name = "조규혁", Team = 7, TeamName = "칠성사이다" },
      new GameProject { Name = "최재원", Team = 7, TeamName = "칠성사이다" }
    };

    private void Start()
    {
        //경기에 살면서 나이가 30이상인 사람만
        // where: 필터링
        IEnumerable<Student> ageOver30 = _students.Where(student => student.Age >= 30 && student.Address == "경기");


        foreach (Student student in ageOver30)
        {
            Debug.Log(student);
        }

        //SELECT: 최종 결과물에서 원하는 데이터만 추출한다.
        IEnumerable<string> ageOver30Name = _students.
            Where(student => student.Age >= 30 && student.Address == "경기")
            .OrderBy(student => student.Age) // OrderBy: 오름차순 vs OrderByDescending: 내림차순
            .Select(student => student.Name);
        // 메서드 체이닝: 자기 자신을 반환하므로 점(.)을 이용해서 계속 이어붙일 수 있다.
        // 메서드 체이닝 패턴

        // Group By; 기준 값이 같은 요소끼리 묶는다.
        var addressGroups = _students.GroupBy(student => student.Address);
        foreach (var group in addressGroups) // 딕셔너리 형태로 <그룹, 학생들 리스트>
        {
            Debug.Log(group.Key);
            foreach (var student in group)
            {
                Debug.Log(student);
            }
        }

        Debug.Log("----------");

        // 집계
        Debug.Log(_students.Count(s => s.Age >= 30));
        Debug.Log(_students.Sum(s => s.Age));
        Debug.Log(_students.Average(s => s.Age));
        Debug.Log(_students.Max(s => s.Age));
        Debug.Log(_students.Min(s => s.Age));

        // 나이 많은 앞 2사람
        var topAge2 = _students.OrderByDescending(student => student.Age).Take(2);

        // 나이 3번째로 많은 사람
        var topAge3th = _students.OrderByDescending(student => student.Age).Skip(2).Take(1);

        // 중복 없는 팀 명만 알고 싶다.
        var teamNames = _gameProjects.Select(gameProject => gameProject.TeamName).Distinct();
        foreach (var name in teamNames)
        {
            Debug.Log(name);
        }
    }


}


