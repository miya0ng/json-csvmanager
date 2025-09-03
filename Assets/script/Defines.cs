using System.Collections.ObjectModel;
using UnityEngine;

public enum Languages
{
    Korean,
    English,
    Japanese,
}

public class DataTableIds
{
    public static readonly string[] StringTableIds =
    {
        "StringTableKr",
        "StringTableEn",
        "StringTableJp",
    };

    public static string String => StringTableIds[(int)Variables.Language];
}

public static class Variables
{
    public static Languages Language = Languages.Korean;
}