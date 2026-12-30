// Enum dung trong luat choi. Nam o asmdef Rule nen khong duoc dung UnityEngine
namespace MyNamespace
{
    // so cua enum nam trong save (id = loai * 1000 + so thu tu), chi them vao cuoi
    public enum ItemType { Main = 0, SideA = 1, SideB = 2, Key = 3 }

    public enum LevelMode { Normal, Daily }

    public enum DailyMode { Easy = 0, Normal = 1 }
}
