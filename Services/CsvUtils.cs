using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;

namespace ITAssetManagement.Services;

/// <summary>
/// Минималистичный, но RFC4180-совместимый CSV reader/writer без внешних
/// зависимостей: корректно обрабатывает запятые, кавычки и переносы строк
/// внутри полей. Формат хранения — UTF-8 с BOM (открывается в Excel без "кракозябр").
/// </summary>
public static class CsvUtils
{
    public static readonly CultureInfo Culture = CultureInfo.InvariantCulture;

    public static List<string[]> ReadAll(string path)
    {
        var rows = new List<string[]>();
        if (!File.Exists(path)) return rows;

        using var reader = new StreamReader(path, Encoding.UTF8);
        var field = new StringBuilder();
        var row = new List<string>();
        bool inQuotes = false;
        int ch;
        bool anyCharInField = false;

        while ((ch = reader.Read()) != -1)
        {
            char c = (char)ch;
            if (inQuotes)
            {
                if (c == '"')
                {
                    if (reader.Peek() == '"') { field.Append('"'); reader.Read(); }
                    else inQuotes = false;
                }
                else field.Append(c);
            }
            else
            {
                if (c == '"') { inQuotes = true; anyCharInField = true; }
                else if (c == ',')
                {
                    row.Add(field.ToString());
                    field.Clear();
                    anyCharInField = false;
                }
                else if (c == '\r') { /* игнор, ждём \n */ }
                else if (c == '\n')
                {
                    row.Add(field.ToString());
                    field.Clear();
                    if (row.Count > 1 || row[0].Length > 0 || anyCharInField)
                        rows.Add(row.ToArray());
                    row = new List<string>();
                    anyCharInField = false;
                }
                else { field.Append(c); anyCharInField = true; }
            }
        }
        // последняя строка без завершающего \n
        if (field.Length > 0 || row.Count > 0)
        {
            row.Add(field.ToString());
            if (row.Count > 1 || row[0].Length > 0)
                rows.Add(row.ToArray());
        }
        return rows;
    }

    public static string Escape(string? value)
    {
        value ??= "";
        if (value.Contains(',') || value.Contains('"') || value.Contains('\n') || value.Contains('\r'))
            return "\"" + value.Replace("\"", "\"\"") + "\"";
        return value;
    }

    public static string BuildRow(params string?[] fields)
    {
        var parts = new string[fields.Length];
        for (int i = 0; i < fields.Length; i++) parts[i] = Escape(fields[i]);
        return string.Join(",", parts);
    }

    public static void WriteAll(string path, string headerRow, IEnumerable<string> dataRows)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        using var writer = new StreamWriter(path, false, new UTF8Encoding(true));
        writer.WriteLine(headerRow);
        foreach (var r in dataRows) writer.WriteLine(r);
    }

    public static void AppendRow(string path, string headerRowIfMissing, string dataRow)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        bool exists = File.Exists(path);
        using var writer = new StreamWriter(path, true, new UTF8Encoding(!exists));
        if (!exists) writer.WriteLine(headerRowIfMissing);
        writer.WriteLine(dataRow);
    }

    public static string DateToStr(DateTime d) => d.ToString("yyyy-MM-dd HH:mm:ss", Culture);
    public static string? DateToStr(DateTime? d) => d.HasValue ? DateToStr(d.Value) : "";
    public static DateTime ParseDate(string s) => DateTime.Parse(s, Culture, DateTimeStyles.None);
    public static DateTime? ParseDateNullable(string s) =>
        string.IsNullOrWhiteSpace(s) ? null : ParseDate(s);
}
