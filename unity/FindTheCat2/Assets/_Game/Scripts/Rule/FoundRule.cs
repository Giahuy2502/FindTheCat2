using System.Collections.Generic;
using System.Linq;
using MyNamespace;

// id luu trong save = loai * 1000 + so thu tu, vi du vat chinh 12 la 12, SideA 3 la 1003
public static class FoundRule
{
    private const int TYPE_STEP = 1000;
    public const int SPECIAL_ID = 900;                   // vat dac biet la vat chinh so 900, nen dem va goi y chay nhu vat thuong

    // ghep loai va so thu tu thanh 1 id de luu
    public static int ToId(ItemType type, int index) => (int)type * TYPE_STEP + index;
    // lay loai vat tu id
    public static ItemType ToType(int id) => (ItemType)(id / TYPE_STEP);

    // Ban cap nhat game co the doi cho dat do phu va chia khoa.
    // Vat chinh giu theo id. Do phu doi cho thi giu nguyen SO LUONG da tim, de khong mat cong nguoi choi
    public static List<int> Restore(List<int> savedIds, List<int> levelIds)
    {
        List<int> result = savedIds.Intersect(levelIds).ToList();
        foreach (ItemType type in new[] { ItemType.SideA, ItemType.SideB, ItemType.Key })
        {
            int lost = savedIds.Count(id => ToType(id) == type) - result.Count(id => ToType(id) == type);
            result.AddRange(levelIds.Where(id => ToType(id) == type && !result.Contains(id)).Take(lost).ToList());
        }
        return result;
    }
}
