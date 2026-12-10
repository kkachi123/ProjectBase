namespace ProjectRE
{
using UnityEngine;

public class UIHUD : MonoBehaviour
{
    [SerializeField] private GameObject _miniMap;

    public void SetMiniMapActive(bool active)
    {
        _miniMap.SetActive(active);
    }

}
}
