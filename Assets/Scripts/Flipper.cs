using UnityEngine;

public class Flipper : MonoBehaviour
{
    [SerializeField] SpriteRenderer renderer;

    float timer = 0f;
    float timerMax = 5f;

    void Update()
    {
        timer += Time.deltaTime;
        if (timer >= timerMax)
        {
            timer = 0f;
            renderer.flipX = !renderer.flipX;
            timerMax = Random.Range(1f, 10f);
        }
    }
}
