using UnityEngine;

public class MonsterMouth : MonoBehaviour
{
    private float angularSpeed = 100f;
    private float speedIncrement = 20f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (GameManager.instantiate.GameOver)
        {
            return;
        }

        transform.Rotate(Vector3.forward * angularSpeed * Time.deltaTime);
    }

    public void SpeedUp()
    {
        angularSpeed += speedIncrement;
    }
}
