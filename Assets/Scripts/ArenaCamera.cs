using UnityEngine;

[RequireComponent(typeof(Camera))]
public class ArenaCamera : MonoBehaviour
{
    void LateUpdate()
    {
        var view = GetComponent<Camera>();
        view.orthographicSize = Mathf.Max(5.8f, 9.8f / view.aspect);
    }
}
