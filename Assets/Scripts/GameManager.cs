using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager instantiate;
    [SerializeField] private List<GameObject> fruitPrefabs;
    private GameObject spawnedFruit;
    [SerializeField] Transform fruitCarousel;
    [SerializeField] Transform fruitSpawnPoint;
    [SerializeField] Transform monsterCarousel;
    MonsterMouth mm;

    private int score;
    private float doubleScoreInterval = 0.8f;
    private float lastCaptureTime;
    private int nextSpeedUpScore = 50;
    private int speedUpScoreInterval = 50;
    //privete int newScoreLife = 100;
    private float captureAnglePrecision = 4f;

    private int lifes = 3;
    private bool extraLife = false;

    private bool gameOver = false;
    public bool GameOver => gameOver;

    private AudioSource audioSource;
    [SerializeField] private AudioClip fruitCapturedClip;
    [SerializeField] private AudioClip capturedFailedClip;

    void Awake()
    {
        instantiate = this;
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //Inicializamos lastCaptureTime de forma que sea imposible que la primera captura de fruta
        // suceda menos de doubleScoreTime segundos tras el valor de lastCaptureTime
        lastCaptureTime = -2 * doubleScoreInterval;
        audioSource = GetComponent<AudioSource>();
        mm = monsterCarousel.GetComponent<MonsterMouth>();
        SpawnFruit();
    }

    // Update is called once per frame
    void Update()
    {
        if (gameOver)
        {
            return;
        }

        if (Input.GetKeyDown(KeyCode.Space))
        {
            if (Mathf.Abs(Mathf.DeltaAngle(fruitCarousel.eulerAngles.z, monsterCarousel.eulerAngles.z)) < captureAnglePrecision)
            {
                //FrutaCapturada
                score += spawnedFruit.GetComponent<Fruit>().points;
                //Si ha transcurrido menos tiempo que doubleScoreInterval desde la anterior captura, doblamos la puntuación
                if (Time.time - lastCaptureTime < doubleScoreInterval)
                {
                    score += spawnedFruit.GetComponent<Fruit>().points;
                }

                lastCaptureTime = Time.time;

                if (score >= 100 && !extraLife)
                {
                    lifes++;
                    extraLife = true;
                }

                //Otra opción en la que ponemos aumentamos el umbral para conseguir la siguiente vida hasta el infinito
                /*
                if (score >= newScoreLife)
                {
                    lifes++;
                    newScoreLife = 100000000000;
                }
                */

                if (score > nextSpeedUpScore)
                {
                    mm.SpeedUp();
                    nextSpeedUpScore += speedUpScoreInterval;
                }

                Destroy(spawnedFruit);
                SpawnFruit();

                audioSource.PlayOneShot(fruitCapturedClip);
            }
            else
            {
                audioSource.PlayOneShot(capturedFailedClip);

                lifes--;

                if (lifes <= 0)
                {
                    gameOver = true;
                }
            }
        }
    }

    private void SpawnFruit()
    {
        //Seleccionamos al azar un ángulo entre 0 y 259 grados, y giramos el fruitCarousel
        float fruitSpawnAngle = Random.Range(0, 360);
        //Vector3 newEulerAngles = transform.eulerAngles;
        //newEulerAngles.z = fruitSpawnAngle;
        //transform.eulerAngles = newEulerAngles;

        //Otra forma de hacerlo:
        fruitCarousel.rotation = Quaternion.Euler(0f, 0f, fruitSpawnAngle);
        
        //Seleccionamos al azar un prefab entre los existentes en fruitPrefabs
        GameObject selectedPrefab = fruitPrefabs[Random.Range(0, fruitPrefabs.Count)];

        //Espauneamos la fruta en el lugar ocupado por el fruitSpawnPoint
        spawnedFruit = Instantiate(selectedPrefab, fruitSpawnPoint.position, Quaternion.identity);
    }

    void OnGUI()
    {
        int h = Screen.height;
        int w = Screen.width;
        int labelHeight = 30;
        int labelWidth = 100;
        int margin = 10;

        GUI.Label(new Rect(w-labelWidth-margin, margin, labelWidth, labelHeight), $"Score: {score}");
        GUI.Label(new Rect(margin, margin, labelWidth, labelHeight), $"Lifes: {lifes}");
    }
}
