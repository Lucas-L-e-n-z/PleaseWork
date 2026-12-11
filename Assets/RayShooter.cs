using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class RayShooter : MonoBehaviour
{
    private Camera camera;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        camera = GetComponent<Camera>();

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

    }


    // Update is called once per frame
    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            Vector3 point = new Vector3(camera.pixelWidth / 2, camera.pixelHeight / 2, 0);
            Ray ray = camera.ScreenPointToRay(point);
            RaycastHit hit;
            if (Physics.Raycast(ray, out hit))
            {
                //Debug.Log("Hit " + hit.point);
                GameObject hitobject = hit.transform.gameObject;
                ReactiveTarget target = hitobject.GetComponent<ReactiveTarget>();
                if (target != null)
                {
                    //Debug.Log("Target Hit!");
                    AkUnitySoundEngine.PostTrigger("kill", gameObject);
                    target.ReactToHit();
                } else
                {
                    StartCoroutine(SphereIndicator(hit.point));
                }

                
            }
        }
    }

    private void OnEnable()
    {
        CollectCoin.collected += ReceiveSignal;
    }

    private void OnDisable()
    {
        CollectCoin.collected -= ReceiveSignal;
    }

    private void ReceiveSignal()
    {
        Debug.Log("At this point it is a wise issue.");
        AkUnitySoundEngine.PostTrigger("coin", gameObject);
    }

    //void OnGUI()
    //{
    //  int size = 30;
    //  float positionX = camera.pixelWidth / 2;
    // float positionY = camera.pixelHeight / 2;

    //  GUI.Label(new Rect(positionX, positionY, size, size), "+");
    // }

    private IEnumerator SphereIndicator(Vector3 position)
    {
        GameObject sphere = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        sphere.transform.position = position;

        yield return new WaitForSeconds(0.5f);

        Destroy(sphere);
    }
}