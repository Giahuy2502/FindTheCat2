using System;
using MyNamespace;
using UnityEngine;

// Hai bo mau giao dien: ngay va dem. Tranh trong level khong doi theo
[CreateAssetMenu(fileName = "ThemeSO", menuName = "Game/ThemeSO")]
public class ThemeSO : ScriptableObject
{
    [Serializable]
    public struct Role
    {
        public ThemeRole role;
        public Color day;
        public Color night;
        public Sprite daySprite;                             // de trong = chi doi mau
        public Sprite nightSprite;
    }

    [SerializeField] private Role[] roles;

    // tim mau va hinh cua 1 vai tro
    public Role GetRole(ThemeRole role) => Array.Find(roles, item => item.role == role);
}
