using System.Collections;
using MyNamespace;
using UnityEngine;
using UnityEngine.SceneManagement;

// Nam trong Loading.unity, scene nhe chay dau tien. Mo Game.unity chong len, tai xong level sap choi thi nhuong man.
// Khoi tao SDK, dang nhap... sau nay cung cho o day
public class LoadingManager : MonoBehaviour
{
    private const float GAME_PART = 0.6f;                    // phan thanh nap danh cho Game.unity, con lai cho level
    private const float FILL_SPEED = 2.5f;

    [SerializeField] private RectTransform fill;
    [SerializeField] private float minSecond = 1f;           // tai nhanh may cung hien du chung nay, khong thi chop mat

    // chay ngay khi mo app
    private void Start() => StartCoroutine(CoLoad());

    // chay thanh nap theo tien do that roi bao GameManager vao game
    private IEnumerator CoLoad()
    {
        fill.anchorMax = new Vector2(0f, 1f);
        float startTime = Time.unscaledTime;
        AsyncOperation load = SceneManager.LoadSceneAsync(Variables.GAME_SCENE, LoadSceneMode.Additive);
        bool isGameReady = false;
        float shown = 0f;
        while (shown < 1f)
        {
            yield return null;
            float target = load.progress * GAME_PART;
            if (isGameReady) target = GAME_PART + (1f - GAME_PART) * DataManager.Instance.PreloadProgress;
            else if (load.isDone)
            {
                SceneManager.SetActiveScene(SceneManager.GetSceneByName(Variables.GAME_SCENE));
                isGameReady = true;                          // frame sau GameManager da goi tai truoc level
            }
            target = Mathf.Min(target, (Time.unscaledTime - startTime) / minSecond);
            shown = Mathf.Max(shown, Mathf.MoveTowards(shown, target, Time.unscaledDeltaTime * FILL_SPEED));
            fill.anchorMax = new Vector2(shown, 1f);
        }
        GameManager.Instance.EnterGame(() => SceneManager.UnloadSceneAsync(gameObject.scene));
    }
}
