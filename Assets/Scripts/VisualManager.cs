using UnityEngine;

public class VisualManager : MonoBehaviour
{   
    public static VisualManager Instance;
    [SerializeField] ParticleSystem[] fx;
    [SerializeField] GameObject[] fxObj;


    private void Awake()
    {
        if(Instance == null)
            Instance = this;
    }


    public void CreateFx(int fxindex, Vector3 pos, Color color)
    {
        pos.z = -2f;
        ParticleSystem fxobj = Instantiate(fx[fxindex], pos, Quaternion.identity);
        var main = fxobj.main;
        main.startColor = color;
    }

    public void CreateTrailsFx(int indexfx, Vector3 pos )
    {
        pos.z = -2f;
        Instantiate(fxObj[indexfx], pos, Quaternion.identity);
    }
    
}
