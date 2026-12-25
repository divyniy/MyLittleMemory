using UnityEngine;

public class PlayerInteractor : MonoBehaviour
{
    void Update()
    {
        if(Input.GetKeyDown(KeyCode.E))
        {
            RaycastHit hit;
            Physics.Raycast(transform.position, Camera.main.transform.forward, out hit, 10);

            if(hit.collider != null)
            {
                if(hit.transform.GetComponent<ISceneObject>() != null) hit.transform.GetComponent<ISceneObject>().Interact();
            }
        }
    }
}
