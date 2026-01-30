using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerMove : MonoBehaviour
{
    private bool isDragging = false;
    
    void Start()
    {
        
    }

    void Update()
    {
        /*********************************プレイヤーの操作*******************************************************************************/
        if (Input.touchCount > 0)
        {
            Touch touch = Input.GetTouch(0);

            if (touch.phase == TouchPhase.Began)
            {
                Vector2 touchPosition = Camera.main.ScreenToWorldPoint(touch.position);

                if (Vector2.Distance(touchPosition, transform.position) < 1.0f)
                {
                    isDragging = true;
                }
            }

            if (touch.phase == TouchPhase.Moved && isDragging)
            {
                Vector2 touchPosition = Camera.main.ScreenToWorldPoint(touch.position);
                transform.position = new Vector2(touchPosition.x, touchPosition.y);
            }

            if (touch.phase == TouchPhase.Ended || touch.phase == TouchPhase.Canceled)
            {
                isDragging = false;
            }
        }
        /************************************************************************************************************************************/
    }

}


