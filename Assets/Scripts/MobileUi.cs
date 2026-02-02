using UnityEngine;
using YG;

public class MobileUi : MonoBehaviour
{
    bool isMobile;

    private void Start()
    {
        isMobile = YG2.envir.isMobile;
        gameObject.SetActive(isMobile);
    }
}
