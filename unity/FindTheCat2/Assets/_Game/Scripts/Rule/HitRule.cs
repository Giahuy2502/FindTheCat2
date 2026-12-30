using System;
using System.Collections.Generic;

// Vung cham cua 1 vat theo toa do Root cua Level. (left, top) la goc co x, y NHO nhat
public struct HitArea
{
    public float x, y, radius, left, top, width, height;
}

public static class HitRule
{
    private const float MAX_RADIUS = 0.46f;
    private const float RADIUS_SCALE = 1.1f;
    private const float MIN_TOUCH_DP = 24f;
    private const float BOX_PADDING_DP = 6f;

    // dpPerUnit: 1 don vi Unity dang rong bao nhieu dp tren man hinh. Tra ve -1 neu khong trung gi
    public static int FindNearest(IReadOnlyList<HitArea> areas, IReadOnlyList<bool> isFound, float px, float py, float dpPerUnit)
    {
        int nearest = -1;
        double minDistance = double.MaxValue;
        float padding = BOX_PADDING_DP / dpPerUnit;
        float minRadius = MIN_TOUCH_DP / dpPerUnit;
        for (int i = 0; i < areas.Count; i++)
        {
            if (isFound[i]) continue;
            HitArea a = areas[i];
            double dx = a.x - px, dy = a.y - py;
            double distance = Math.Sqrt(dx * dx + dy * dy);
            bool inCircle = distance <= Math.Max(Math.Min(a.radius, MAX_RADIUS) * RADIUS_SCALE, minRadius);
            bool inBox = px > a.left - padding && px < a.left + a.width + padding
                      && py > a.top - padding && py < a.top + a.height + padding;
            if (!inCircle && !inBox) continue;
            if (distance >= minDistance) continue;
            minDistance = distance;
            nearest = i;
        }
        return nearest;
    }
}
