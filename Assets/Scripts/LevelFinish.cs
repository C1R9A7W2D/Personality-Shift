using UnityEngine;

public class LevelFinish : MonoBehaviour
{
    [SerializeField]
    GameObject finishCanvas;

    public void SelectUpgrade(int index)
    {
        print("selected" + index);
    }

    public void SelectUpgrade()
    {
        SelectUpgrade(0);
    }

    private void Start()
    {
        finishCanvas.SetActive(false);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        finishCanvas.SetActive(true);
    }
}
