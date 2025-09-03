using System.Collections.Generic;
using UnityEngine;

public class StringTable : DataTable
{
    public static readonly string Unknown = "키가 존재하지 않음";

    public class Data
    {
        public string Id { get; set; }
        public string String { get; set; }
    }

    private readonly Dictionary<string, string> dictionary = new Dictionary<string, string>();

    public override void Load(string fileName)
    {
        dictionary.Clear();

        var path = string.Format(FormatPath, fileName);  // 문자열 포메팅 통해 파일 경로 생성
        var textAsset = Resources.Load<TextAsset>(path); // 생성된 경로 통해서 에셋 불러오기 (파일 전체 내용이 문자열로 들어있음)
        var list = LoadCSV<Data>(textAsset.text);        // 즉 위 CSV 문자열 전체

        foreach (var item in list)
        {
            if (!dictionary.ContainsKey(item.Id))
            {
                dictionary.Add(item.Id, item.String);
            }
            else
            {
                Debug.LogError($"키 중복: {item.Id}");
            }
        }
    }

    public string Get(string key)
    {
        if (!dictionary.ContainsKey(key))
        {
            return Unknown;
        }

        return dictionary[key];
    }
}