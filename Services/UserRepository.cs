using System;
using System.Collections.Generic;
using System.Linq;
using ITAssetManagement.Models;

namespace ITAssetManagement.Services;

public class UserRepository
{
    private const string Header = "Id,Username,PasswordHash,Salt,FullName,Role,IsActive,LastLogin";

    public List<User> LoadAll()
    {
        var rows = CsvUtils.ReadAll(PathProvider.UsersCsv);
        var list = new List<User>();
        for (int i = 1; i < rows.Count; i++) // пропускаем заголовок
        {
            var f = rows[i];
            if (f.Length < 8) continue;
            list.Add(new User
            {
                Id = int.Parse(f[0]),
                Username = f[1],
                PasswordHash = f[2],
                Salt = f[3],
                FullName = f[4],
                Role = Enum.Parse<UserRole>(f[5]),
                IsActive = f[6] == "1" || f[6].Equals("true", StringComparison.OrdinalIgnoreCase),
                LastLogin = CsvUtils.ParseDateNullable(f[7])
            });
        }
        return list;
    }

    public void SaveAll(IEnumerable<User> users)
    {
        var rows = users.Select(u => CsvUtils.BuildRow(
            u.Id.ToString(), u.Username, u.PasswordHash, u.Salt, u.FullName,
            u.Role.ToString(), u.IsActive ? "1" : "0", CsvUtils.DateToStr(u.LastLogin)));
        CsvUtils.WriteAll(PathProvider.UsersCsv, Header, rows);
    }

    public int NextId(List<User> users) => users.Count == 0 ? 1 : users.Max(x => x.Id) + 1;
}
