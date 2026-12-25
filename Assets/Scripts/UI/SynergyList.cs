using UnityEngine;
using UnityEngine.InputSystem;

public class SynergyList : MonoBehaviour
{
    [SerializeField]
    private GameObject _synergyList;

    public void OnClieked(InputAction.CallbackContext context)
    {
        _synergyList.SetActive(!_synergyList.activeSelf);
    }
}
