using UnityEngine;

public class TubeDetector : MonoBehaviour
{
    public Tube currentTube;

    void Update()
    {
        Vector2 inputPos = Vector2.zero;
        bool inputDetected = false;

#if UNITY_EDITOR
        if (Input.GetMouseButtonDown(0))
        {
            inputPos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            inputDetected = true;
        }
#else
        if (Input.touchCount > 0 && Input.GetTouch(0).phase == TouchPhase.Began)
        {
            inputPos = Camera.main.ScreenToWorldPoint(Input.GetTouch(0).position);
            inputDetected = true;
        }
#endif

        if (inputDetected)
        {
            RaycastHit2D hit = Physics2D.Raycast(inputPos, Vector2.zero, Mathf.Infinity, LayerMask.GetMask("Tube"));

            if (hit.collider != null && hit.collider.gameObject == gameObject)
            {
                GameManager.Instance.SelectedTube(currentTube);
            }
        }
    }
}
