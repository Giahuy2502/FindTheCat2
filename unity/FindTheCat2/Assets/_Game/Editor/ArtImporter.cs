using System;
using System.IO;
using UnityEditor;
using UnityEngine;

// Tu dat cai dat cho moi anh moi keo vao _Game: pivot Center, khong mipmap, dung ti le
public class ArtImporter : AssetPostprocessor
{
    [Serializable] private class UIFile { public UIPiece[] items; }
    [Serializable] private class UIPiece { public string name; public float[] border; }

    private const string ROOT = "Assets/_Game/";
    private const string UI_JSON = ROOT + "Art/UI/ui.json";

    // dat lai cai dat cho toan bo anh trong _Game, chi dung khi doi quy uoc
    [MenuItem("Game/Art/Dat lai cai dat moi anh")]
    public static void ReimportAll()
    {
        try
        {
            AssetDatabase.StartAssetEditing();
            foreach (string guid in AssetDatabase.FindAssets("t:Texture2D", new[] { ROOT.TrimEnd('/') }))
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                if ((!path.EndsWith(".png") && !path.EndsWith(".jpg")) || !(AssetImporter.GetAtPath(path) is TextureImporter importer)) continue;
                Apply(importer, path);
                importer.SaveAndReimport();
            }
        }
        finally
        {
            AssetDatabase.StopAssetEditing();
        }
    }

    // chi dat cho anh moi, anh da chinh tay thi giu nguyen
    private void OnPreprocessTexture()
    {
        if (!assetPath.StartsWith(ROOT)) return;
        TextureImporter importer = (TextureImporter)assetImporter;
        if (importer.importSettingsMissing) Apply(importer, assetPath);
    }

    // dat pivot, ti le, vien va kieu nen theo thu muc cua anh
    private static void Apply(TextureImporter importer, string assetPath)
    {
        bool isUI = assetPath.Contains("/Art/UI/");
        bool isBackground = assetPath.EndsWith("Background.png") || assetPath.Contains("/Art/Home/Home_");

        TextureImporterSettings settings = new TextureImporterSettings();
        importer.ReadTextureSettings(settings);
        settings.textureType = TextureImporterType.Sprite;
        settings.spriteMode = (int)SpriteImportMode.Single;
        settings.spriteAlignment = (int)SpriteAlignment.Center;
        settings.spriteMeshType = SpriteMeshType.FullRect;    // vung cham tinh theo khung anh nen khong cat luoi
        settings.spritePixelsPerUnit = GetPixelsPerUnit(assetPath);
        settings.mipmapEnabled = false;
        settings.readable = false;
        settings.alphaIsTransparency = true;
        settings.wrapMode = assetPath.EndsWith("film.png") ? TextureWrapMode.Repeat : TextureWrapMode.Clamp;
        if (isUI) settings.spriteBorder = GetBorder(Path.GetFileNameWithoutExtension(assetPath));
        importer.SetTextureSettings(settings);
        importer.maxTextureSize = 2048;
        importer.textureCompression = TextureImporterCompression.CompressedHQ;
        if (Path.GetFileName(assetPath).StartsWith("Wipe_"))      // anh khoang cach, nen la vien bi gon
        {
            importer.textureCompression = TextureImporterCompression.Uncompressed;
            return;
        }
        SetMobile(importer, "Android", isBackground);
        SetMobile(importer, "iPhone", isBackground);
    }

    // nen nen 6x6, hinh co vien thi 4x4 de khong nhoe vien
    private static void SetMobile(TextureImporter importer, string platform, bool isBackground)
    {
        TextureImporterPlatformSettings settings = importer.GetPlatformTextureSettings(platform);
        settings.overridden = true;
        settings.maxTextureSize = 2048;
        settings.format = isBackground ? TextureImporterFormat.ASTC_6x6 : TextureImporterFormat.ASTC_4x4;
        importer.SetPlatformTextureSettings(settings);
    }

    // bao nhieu pixel thi bang 1 don vi Unity
    private static float GetPixelsPerUnit(string path)
    {
        string name = Path.GetFileNameWithoutExtension(path);
        if (path.Contains("/Levels/")) return name == "Background" ? 100f : 300f;
        if (path.Contains("/Art/UI/")) return 400f / 3f;      // 4 px anh = 3 don vi tren man chuan 1080 x 1920
        if (path.Contains("/Art/Items/"))
        {
            switch (name)
            {
                case "SideA_Pop": return 458.3f;
                case "SideB_Pop": return 392.9f;
                case "Key_Pop": return 500f;
                default: return 400f;
            }
        }
        return 100f;
    }

    // vien co dinh cua hinh 9 manh, doc tu ui.json. Thu tu: trai, tren, phai, duoi
    private static Vector4 GetBorder(string name)
    {
        if (!File.Exists(UI_JSON)) return Vector4.zero;
        UIPiece piece = Array.Find(JsonUtility.FromJson<UIFile>(File.ReadAllText(UI_JSON)).items, item => item.name == name);
        return piece == null ? Vector4.zero : new Vector4(piece.border[0], piece.border[3], piece.border[2], piece.border[1]);
    }
}
