using UnityEngine;
using UnityEngine.EventSystems;

public class LevelFinish : MonoBehaviour
{
    [SerializeField]
    private GameObject finishCanvasPrefab;
    private GameObject finishCanvas;

    private void Start()
    {
        finishCanvas = Instantiate(finishCanvasPrefab);
        finishCanvas.SetActive(false);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        finishCanvas.SetActive(true);
    }
}
