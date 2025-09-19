using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Line : MonoBehaviour
{

    public float moveSpeed;
    float xDirection;       // Hướng di chuyển của line


    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        // Khi bấm nút sang trai trả -1, bấm nút sang phải trả về 1
        xDirection = Input.GetAxisRaw("Horizontal");

        float moveStep = moveSpeed * xDirection * Time.deltaTime;

        // Kiểm tra vị trí để line không bị move tràn màn hình
        if (transform.position.x <= -8f && xDirection < 0 || transform.position.x >= 8f && xDirection > 0)
        {
            return; // Ngắt hết các câu lệnh bên dưới nó
        }
        

        //Thiết lập vị trí mới sau khi nhấn mũi tên
        transform.position =transform.position +  new Vector3(moveStep, 0, 0);
    }
}
