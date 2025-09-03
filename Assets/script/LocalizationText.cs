using UnityEngine;
using TMPro;

[ExecuteInEditMode] // 원래 MB는 런타임에만 돌지만 이걸 붙이면 에디트하는 중에 붙음
[RequireComponent(typeof(TextMeshProUGUI))]
public class LocalizationText : MonoBehaviour
{
    public string stringId;

#if UNITY_EDITOR // 에디터에서 실행 중일 때만
    public Languages editorLang;
#endif

    private TextMeshProUGUI text;

    private void Awake()
    {
        text = GetComponent<TextMeshProUGUI>();
    }

    //private void Start()
    //{

    //}

    private void OnEnable()
    {
#if UNITY_EDITOR
        if(Application.isPlaying)
        {
            OnChangeLanguage();
        }
        else
        {
            OnChangeLanguage(editorLang);
        }
         
#else
        OnChangeLanguage();
#endif
    }
    public void OnChangeLanguage()
    {
       
        var stringTable = DataTableManager.stringTable;
        text.text = stringTable.Get(stringId);
    }
    public void OnChangeLanguage(Languages lang)
    {
        var tableId = DataTableIds.StringTableIds[(int)lang];
        var stringTable = DataTableManager.Get<StringTable>(tableId);
        text.text = stringTable.Get(stringId);
    }
}