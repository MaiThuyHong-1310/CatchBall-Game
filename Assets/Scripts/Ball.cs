using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Ball : MonoBehaviour
{

    GameController m_gc;
    private void Start()
    {
        m_gc = FindObjectOfType<GameController>();
    }
    private void OnCollisionEnter2D(Collision2D col)   // Hàm bắt va chạm giữa hai vật thể và tham so ben trong là vung va cham
    {
        if (col.gameObject.CompareTag("Player"))
        {
            m_gc.IncreamentScore();
            Destroy(gameObject);
            Debug.Log("Qua bong da va cham voi gia do");
        }
        else if (col.gameObject.CompareTag("DeathZone"))
        {
            Debug.Log("Qua bong da va cham voi DeathZone");
        }
    }

    private void OnTriggerEnter2D(Collider2D col)
    {
        if (col.CompareTag("DeathZone"))
        {
            m_gc.SetGameoverState(true);
            Destroy(gameObject);
            Debug.Log("Qua bong da va cham voi DeathZone, Game Ôver");
        }
    }
}
