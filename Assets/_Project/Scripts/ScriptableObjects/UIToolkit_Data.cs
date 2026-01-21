using UnityEngine;
using UnityEngine.UIElements;

[CreateAssetMenu(fileName = "UIToolkit_Data", menuName = "Game/UIToolkit_Data")]
public class UIToolkit_Data : ScriptableObject
{
    public DisplayStyle displayMaterial = DisplayStyle.None;
    public DisplayStyle displayMesh = DisplayStyle.None;
    public DisplayStyle displayHandler = DisplayStyle.None;
    public DisplayStyle displayHandlerMaterial = DisplayStyle.None;
    public DisplayStyle displayOption = DisplayStyle.None;

    [ContextMenu("AllOn")]
    public void AllOn()
    {
        displayMaterial = DisplayStyle.Flex;
        displayMesh = DisplayStyle.Flex;
        displayHandler = DisplayStyle.Flex;
        displayHandlerMaterial = DisplayStyle.Flex;
        displayOption = DisplayStyle.Flex;
    }

    [ContextMenu("AllOff")]
    public void AllOff()
    {
        displayMaterial = DisplayStyle.None;
        displayMesh = DisplayStyle.None;
        displayHandler = DisplayStyle.None;
        displayHandlerMaterial = DisplayStyle.None;
        displayOption = DisplayStyle.None;
    }

    public void Option(bool value) => displayOption = value ? DisplayStyle.Flex : DisplayStyle.None;

    public void Pensile()
    {
        displayMaterial = DisplayStyle.Flex;
        displayMesh = DisplayStyle.Flex;
        displayHandler = DisplayStyle.Flex;
        displayHandlerMaterial = DisplayStyle.Flex;
    }

    public void TavoloOGround() => displayMaterial = DisplayStyle.Flex;
}
