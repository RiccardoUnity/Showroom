using UnityEngine;

public class PensileManager : MonoBehaviour
{
    [SerializeField] private Pensile[] _pensile;
    [SerializeField] private MeshRenderer _tavolo;
    [SerializeField] private MeshRenderer _ground;

    [SerializeField] private Material[] _pensileMaterials;
    private int _indexPensileMaterials;
    [SerializeField] private Material[] _handlerMaterials;
    private int _indexHandlerMaterial;
    [SerializeField] private Material[] _groundMaterials;
    private int _indexGroundMaterials;

    private int _indexMeshDoor;
    private int _indexMeshHandler;

    private void SetIndex(ref int index, int indexMax, bool plus)
    {
        if (plus)
        {
            index = (index + 1 >= indexMax) ? 0 : ++index;
        }
        else
        {
            index = (index - 1 < 0) ? indexMax - 1 : --index;
        }
    }

    private void SetMaterialPensileAndTavolo(bool plus)
    {
        SetIndex(ref _indexPensileMaterials, _pensileMaterials.Length, plus);
        foreach (Pensile pensile in _pensile)
        {
            pensile.SetMaterial(_pensileMaterials[_indexPensileMaterials]);
        }
        _tavolo.material = _pensileMaterials[_indexPensileMaterials];
    }

    public void SetMaterial(bool plus, CanChange canChange)
    {
        switch (canChange)
        {
            case CanChange.None:
                break;
            case CanChange.Ground:
                SetIndex(ref _indexGroundMaterials, _groundMaterials.Length, plus);
                _ground.material = _groundMaterials[_indexGroundMaterials];
                break;
            case CanChange.Tavolo:
                SetMaterialPensileAndTavolo(plus);
                break;
            case CanChange.Pensile:
                SetMaterialPensileAndTavolo(plus);
                break;
            case CanChange.Maniglia:
                SetIndex(ref _indexHandlerMaterial, _handlerMaterials.Length, plus);
                foreach (Pensile pensile in _pensile)
                {
                    pensile.SetHandlerMaterial(_handlerMaterials[_indexHandlerMaterial]);
                }
                break;
        }
    }

    public void ChangeDoor(bool plus)
    {
        SetIndex(ref _indexMeshDoor, _pensile[0].GetDataDoorMeshesLenght(), plus);
        foreach (Pensile pensile in _pensile)
        {
            pensile.SetDoorMesh(_indexMeshDoor);
        }
    }

    public void ChangeHandler(bool plus)
    {
        SetIndex(ref _indexMeshHandler, _pensile[0].GetDataHandlerMeshesLenght(), plus);
        foreach (Pensile pensile in _pensile)
        {
            pensile.SetHandlerMesh(_indexMeshHandler);
        }
    }
}