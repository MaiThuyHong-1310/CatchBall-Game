using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameController : MonoBehaviour
{
    public GameObject ball;
    public float spawnTime;     //thời gian tạo bóng mới

    float m_spawnTime;



    int m_score;
    bool m_isGameover;

    // Start is called before the first frame update
    void Start()
    {
        m_spawnTime = 0;

    }

    // Update is called once per frame
    void Update()
    {
        m_spawnTime = m_spawnTime - Time.deltaTime;

        if (m_isGameover)
        {
            m_spawnTime = 0;
            return;
        }
        if (m_spawnTime <= 0)
            {
                SpawnBall();

                m_spawnTime = spawnTime;    // đưa về giá trị ban đầu
            }
    }

    public void SpawnBall()
    {
        Vector2 spawnPos = new Vector2(Random.Range(-7, 7), 6);

        if (ball != null)       //chưa được add cái gameobject vào
        {
            Instantiate(ball, spawnPos, Quaternion.identity);       //khởi tạo đối tượng trong sence
        }
    }

    public void SetScore(int value)
    {
        m_score = value;
    }

    public int GetScore()
    {
        return m_score;
    }

    public void IncreamentScore()
    {
        m_score++;
    }

    public bool IsGameover()
    {
        return m_isGameover;
    }

    public void SetGameoverState(bool state)
    {
        m_isGameover = state;
    }
}
