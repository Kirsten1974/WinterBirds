using UnityEngine;
using UnityEditor; //manually added to allow MenuItem

public class Editor_ToolsWindow_MakeItRain : MonoBehaviour
{
    [MenuItem("Tools/Bird Game Actions/Make It Rain")]
    public static void MakeItRain()
    {
        Debug.Log("Made it rain");
    }
}
