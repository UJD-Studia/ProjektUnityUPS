using System;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace UcieczkaPrzedSesja.EditorTools
{
    /// <summary>
    /// Automatycznie konfiguruje ustawienia importu wszystkich grafik 2D Pixel Art
    /// trafiających do katalogu Assets/Art/.
    /// </summary>
    public sealed class PixelArtAutoImporter : AssetPostprocessor
    {
        private const string ArtRootPrefix = "Assets/Art/";
        private const string SheetSuffixToken = "_sheet";
        private const float PixelsPerUnit = 64f;

        private void OnPreprocessTexture()
        {
            // Normalizujemy separatory ścieżek, aby reguła działała niezależnie od systemu operacyjnego.
            string normalizedPath = assetPath.Replace('\\', '/');
            if (!normalizedPath.StartsWith(ArtRootPrefix, StringComparison.OrdinalIgnoreCase))
            {
                return;
            }

            TextureImporter importer = assetImporter as TextureImporter;
            if (importer == null)
            {
                return;
            }

            // Podstawowe ustawienia dla ostrego Pixel Art 64x64 bez kompresji i mipmap.
            importer.textureType = TextureImporterType.Sprite;
            importer.filterMode = FilterMode.Point;
            importer.textureCompression = TextureImporterCompression.Uncompressed;
            importer.mipmapEnabled = false;
            importer.alphaIsTransparency = true;
            importer.spritePixelsPerUnit = PixelsPerUnit;

            // Wykrycie arkusza wieloklatkowego na podstawie sufiksu "_sheet" w nazwie pliku.
            string fileName = Path.GetFileNameWithoutExtension(normalizedPath);
            bool isSpriteSheet = fileName.IndexOf(SheetSuffixToken, StringComparison.OrdinalIgnoreCase) >= 0;
            SpriteImportMode desiredMode = isSpriteSheet ? SpriteImportMode.Multiple : SpriteImportMode.Single;

            if (importer.spriteImportMode != desiredMode)
            {
                importer.spriteImportMode = desiredMode;
            }

            // Ustawiamy Pivot na środek dolnej krawędzi (Bottom Center: 0.5, 0) oraz FullRect pod Tiled DrawMode i Y-Sorting.
            TextureImporterSettings settings = new TextureImporterSettings();
            importer.ReadTextureSettings(settings);
            settings.spriteMeshType = SpriteMeshType.FullRect;
            settings.spriteAlignment = (int)SpriteAlignment.BottomCenter;
            settings.spritePivot = new Vector2(0.5f, 0f);
            importer.SetTextureSettings(settings);

            importer.spritePivot = new Vector2(0.5f, 0f);
        }
    }
}
