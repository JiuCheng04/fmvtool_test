using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;

public class TestTool
{
    [MenuItem("工具/工具测试")]
    private static void EditorTest()
    {
        Debug.Log("输出测试信息");
    }
}
