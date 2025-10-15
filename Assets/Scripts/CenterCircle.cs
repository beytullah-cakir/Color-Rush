using UnityEngine;
using UnityEngine.EventSystems;

public class CenterCircle : MonoBehaviour
{
    public bool isRight, isLeft;
    public float rotateSpeed;

    void Start()
    {
    }


    void Update()
    {
        TouchControl();
        ManageDirection();
    }


    private void ManageDirection()
    {
        if (isRight) transform.Rotate(-Vector3.forward * rotateSpeed * Time.deltaTime);
        if (isLeft) transform.Rotate(Vector3.forward * rotateSpeed * Time.deltaTime);
    }

    private void TouchControl()
    {
        if (Input.touchCount > 0)
        {
            Touch touch = Input.GetTouch(0);
            if (touch.phase == TouchPhase.Stationary)
            {
                isRight = Input.GetTouch(0).position.x > Screen.width / 2;
                isLeft = Input.GetTouch(0).position.x < Screen.width / 2;
            }

            if (touch.phase == TouchPhase.Ended) isRight = isLeft = false;
            
        }
    }
}