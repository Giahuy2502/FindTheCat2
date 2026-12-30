using UnityEngine;

// Lop cha cua moi manager. Manager phai dat san trong Game.unity
public class Singleton<T> : MonoBehaviour where T : MonoBehaviour
{
    private static T instance;

    // lay manager dang co trong scene, thieu thi bao loi ro ten lop
    public static T Instance
    {
        get
        {
            if (instance == null) instance = FindAnyObjectByType<T>();
            if (instance == null) Debug.LogError(typeof(T).Name + " chua co trong scene");
            return instance;
        }
    }
}
