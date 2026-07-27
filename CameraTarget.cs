using UnityEngine;
using Cinemachine;

public class CameraTarget : MonoBehaviour
{
    [SerializeField] GameObject roger1;
    [SerializeField] DifficultyManager diffiMan;
    [SerializeField] CinemachineVirtualCamera camera;
    GameObject roger2;
    float zoomDistance = 20f;
    float minZoom = 60f;
    float maxZoom = 100f;

    void Update()
    {
        //If co-op is enabled, tracks a position directly between p1 and p2 to try to keep both in screen. If distance exceeds zoomDistance, zooms out. Zooms in when close again.
        if (roger2 != null)
        {
            transform.position = (roger1.transform.position + roger2.transform.position) / 2;
            float dist = Vector3.Distance(roger1.transform.position, roger2.transform.position);
            if (dist >= zoomDistance)
            {
                camera.m_Lens.FieldOfView = maxZoom;
            }
            else camera.m_Lens.FieldOfView = minZoom;  
        }
        //Otherwise just tracks p1 as usual.
        else
        {
            transform.position = roger1.transform.position;
        }
    }

    //Gets reference to p2, called by difficulty manager when co-op is toggled on.
    public void GetP2Reference()
    {
        roger2 = diffiMan.player2;
    }    
}
