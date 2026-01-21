using System;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.UIElements;

public enum CanChange
{
    None,
    Ground,
    Tavolo,
    Pensile,
    Maniglia
}

[RequireComponent (typeof(UIDocument))]
public class UI_Manager : MonoBehaviour
{
    [Serializable]
    private class MiniScene
    {
        public CinemachineCamera camera;
        public CanChange canChange;
        public bool useOption;
    }

    [SerializeField] private MiniScene[] _miniScene;
    private int _indexMiniScene;
    private const int _priority = 10;

    private UIDocument _document;
    private VisualElement _root;
    [SerializeField] private UIToolkit_Data _uIToolkitData;
    [SerializeField] private PensileManager _pensileManager;

    private string[] s_changeVisual = { "Camere", "PreviewCam", "NextCam" };
    private VisualElement _changeVisual;
    private Button _previewCam;
    private Button _nextCam;

    private string[] s_changeMaterial = { "Material", "PreviewMaterial", "NextMaterial" };
    private VisualElement _changeMaterial;
    private Button _previewMaterial;
    private Button _nextMaterial;

    private string[] s_changeMesh = { "Mesh", "PreviewMesh", "NextMesh" };
    private VisualElement _changeMesh;
    private Button _previewMesh;
    private Button _nextMesh;

    private string[] s_changeHandler = { "Handler", "PreviewHandler", "NextHandler" };
    private VisualElement _changeHandler;
    private Button _previewHandler;
    private Button _nextHandler;

    private string[] s_changeHandlerMaterial = { "HandlerMaterial", "PreviewHandlerMaterial", "NextHandlerMaterial" };
    private VisualElement _changeHandlerMaterial;
    private Button _previewHandlerMaterial;
    private Button _nextHandlerMaterial;

    private string[] s_option = { "Opzioni", "ApriChiudi" };
    private VisualElement _option;
    private Button _apriChiudi;

    void Awake()
    {
        _document = GetComponent<UIDocument>();
        _root = _document.rootVisualElement;

        _changeVisual = _root.Q<VisualElement>(s_changeVisual[0]);
        _previewCam = _changeVisual.Q<Button>(s_changeVisual[1]);
        _nextCam = _changeVisual.Q<Button>(s_changeVisual[2]);

        _changeMaterial = _root.Q<VisualElement>(s_changeMaterial[0]);
        _previewMaterial = _changeMaterial.Q<Button>(s_changeMaterial[1]);
        _nextMaterial = _changeMaterial.Q<Button>(s_changeMaterial[2]);

        _changeMesh = _root.Q<VisualElement>(s_changeMesh[0]);
        _previewMesh = _changeMesh.Q<Button>(s_changeMesh[1]);
        _nextMesh = _changeMesh.Q<Button>(s_changeMesh[2]);

        _changeHandler = _root.Q<VisualElement>(s_changeHandler[0]);
        _previewHandler = _changeHandler.Q<Button>(s_changeHandler[1]);
        _nextHandler = _changeHandler.Q<Button>(s_changeHandler[2]);

        _changeHandlerMaterial = _root.Q<VisualElement>(s_changeHandlerMaterial[0]);
        _previewHandlerMaterial = _changeHandlerMaterial.Q<Button>(s_changeHandlerMaterial[1]);
        _nextHandlerMaterial = _changeHandlerMaterial.Q<Button>(s_changeHandlerMaterial[2]);

        _option = _root.Q<VisualElement>(s_option[0]);
        _apriChiudi = _option.Q<Button>(s_option[1]);

        _uIToolkitData.AllOff();
        for(int i = 0; i < _miniScene.Length; ++i)
        {
            _miniScene[i].camera.Priority = 0;
        }
        _miniScene[_indexMiniScene].camera.Priority = _priority;

        _previewCam.clicked += () => ChangeCamera(false);
        _nextCam.clicked += () => ChangeCamera(true);

        _previewMaterial.clicked += () => ChangeMaterial(false);
        _nextMaterial.clicked += () => ChangeMaterial(true);

        _previewMesh.clicked += () => ChangeDoorMesh(false);
        _nextMesh.clicked += () => ChangeDoorMesh(true);

        _previewHandlerMaterial.clicked += () => ChangeHandlerMaterial(false);
        _nextHandlerMaterial.clicked += () => ChangeHandlerMaterial(true);

        _previewHandler.clicked += () => ChangeHandlerMesh(false);
        _nextHandler.clicked += () => ChangeHandlerMesh(true);
    }

    private void ChangeCamera(bool plus)
    {
        _miniScene[_indexMiniScene].camera.Priority = 0;
        _uIToolkitData.AllOff();

        if (plus)
        {
            _indexMiniScene = (_indexMiniScene + 1 >= _miniScene.Length) ? 0 : ++_indexMiniScene;
        }
        else
        {
            _indexMiniScene = (_indexMiniScene - 1 < 0) ? _miniScene.Length - 1 : --_indexMiniScene;
        }

        _miniScene[_indexMiniScene].camera.Priority = _priority;
        switch (_miniScene[_indexMiniScene].canChange)
        {
            case CanChange.None:
                break;
            case CanChange.Ground:
                _uIToolkitData.TavoloOGround();
                break;
            case CanChange.Tavolo:
                _uIToolkitData.TavoloOGround();
                break;
            case CanChange.Pensile:
                _uIToolkitData.Pensile();
                break;
            case CanChange.Maniglia:
                break;
        }
    }

    private void ChangeMaterial(bool plus)
    {
        switch (_miniScene[_indexMiniScene].canChange)
        {
            case CanChange.None:
                break;
            case CanChange.Ground:
                _pensileManager.SetMaterial(plus, CanChange.Ground);
                break;
            case CanChange.Tavolo:
                _pensileManager.SetMaterial(plus, CanChange.Tavolo);
                break;
            case CanChange.Pensile:
                _pensileManager.SetMaterial(plus, CanChange.Pensile);
                break;
            case CanChange.Maniglia:
                break;
        }
    }

    private void ChangeDoorMesh(bool plus)
    {
        _pensileManager.ChangeDoor(plus);
    }

    private void ChangeHandlerMaterial(bool plus)
    {
        _pensileManager.SetMaterial(plus, CanChange.Maniglia);
    }

    private void ChangeHandlerMesh(bool plus)
    {
        _pensileManager.ChangeHandler(plus);
    }
}