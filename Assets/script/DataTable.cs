using CsvHelper;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Collections.Generic;

public abstract class DataTable
{
    public static readonly string FormatPath = "DataTables/{0}";

    public abstract void Load(string fileName);

    public static List<T> LoadCSV<T>(string csvText)
    {
        using (var reader = new StringReader(csvText)) // 한 줄 씩 읽고
        using (var csvReader = new CsvReader(reader, CultureInfo.InvariantCulture)) // 칸 별로 나눠서 ("Id", "Name", "Price" 를 컬럼 이름으로 기억)
        {
            var records = csvReader.GetRecords<T>(); // 각 줄을 읽어 "객체" 생성 (CSV → T 객체의 모음 (IEnumerable<T>))
            return records.ToList(); // 리스트로 내보내기
        }
    }
}
