using CsvHelper;
using System.Globalization;
using System.IO;
using UnityEngine;

public class CsvTest : MonoBehaviour
{
    public TextAsset csv;

    public class CsvData
    {
        public string Id {  get; set; }
        public string String { get; set; }
    }

    private void Start()
    {
        TextAsset csv = Resources.Load<TextAsset>("DataTables/StringTableKR"); // 확장자 쓰면 x
        using (var reader = new StringReader(csv.text))
        using (var csvReader = new CsvReader(reader, CultureInfo.InvariantCulture))
        {
            var records = csvReader.GetRecords<CsvData>();
            foreach(var record in records)
            {
                Debug.Log($"{record.Id} : {record.String}");
            }
        }
    }
}
