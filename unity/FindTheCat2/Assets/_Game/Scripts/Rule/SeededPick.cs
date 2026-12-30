using System;
using System.Collections.Generic;

// Bo sinh so giong het demo, cung seed thi moi may ra cung ket qua. Khong dung UnityEngine.Random
public static class SeededPick
{
    // tron 0..length-1 theo seed roi lay count so dau
    public static List<int> Pick(int count, int length, int seed)
    {
        long state = seed * 7919L + 13;
        // sinh so tiep theo trong khoang 0 den 1
        double Next() { state = state * 16807 % 2147483647; return state / 2147483647.0; }

        List<int> ids = new List<int>(length);
        for (int i = 0; i < length; i++) ids.Add(i);
        for (int i = 0; i < 40; i++) Next();
        for (int i = length - 1; i > 0; i--)
        {
            int j = (int)Math.Floor(Next() * (i + 1));
            (ids[i], ids[j]) = (ids[j], ids[i]);
        }
        return ids.GetRange(0, Math.Min(count, length));
    }
}
