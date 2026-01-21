using UnityEngine;

public class Pensile : MonoBehaviour
{
    private MeshRenderer _renderer;

    [SerializeField] private Data _doorData;
    [SerializeField] private Data _handlerData;

    [SerializeField] private GameObject _door;
    private MeshFilter _meshDoor;
    private MeshRenderer _rendererDoor;
    [SerializeField] private Material _extraMaterial;

    private Material[] _material = new Material[1];
    private Material[] _materials = new Material[2];

    [SerializeField] private GameObject _handler;
    private MeshFilter _meshHandler;
    private MeshRenderer _rendererHandler;
    private Material[] _materialHandler = new Material[1];

    void Awake()
    {
        _renderer = GetComponent<MeshRenderer>();

        _meshDoor = _door.GetComponent<MeshFilter>();
        _rendererDoor = _door.GetComponent<MeshRenderer>();
        _materials[0] = _extraMaterial;
        _materials[1] = _extraMaterial;

        _meshHandler = _handler.GetComponent<MeshFilter>();
        _rendererHandler = _handler.GetComponent<MeshRenderer>();
    }

    public void SetDoorMesh(int index)
    {
        _meshDoor.mesh = _doorData.meshes[index];
        CheckMaterialsDoor();
    }

    public void SetMaterial(Material material)
    {
        _material[0] = material;
        _materials[1] = material;
        _renderer.materials = _material;
        CheckMaterialsDoor();
    }

    private void CheckMaterialsDoor()
    {
        if (_meshDoor.mesh.subMeshCount == 1)
        {
            _rendererDoor.sharedMaterials = _material;
        }
        else if (_meshDoor.mesh.subMeshCount != 1)
        {
            _rendererDoor.sharedMaterials = _materials;
        }
    }

    public void SetHandlerMesh(int index) => _meshHandler.mesh = _handlerData.meshes[index];

    public void SetHandlerMaterial(Material material)
    {
        _materialHandler[0] = material;
        _rendererHandler.sharedMaterials = _materialHandler;
    }

    public int GetDataDoorMeshesLenght() => _doorData.meshes.Length;
    public int GetDataHandlerMeshesLenght() => _handlerData.meshes.Length;
}
