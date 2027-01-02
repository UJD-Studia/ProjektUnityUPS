using System;
using System.IO;
using UnityEditor;
using UnityEditor.U2D.Sprites;
using UnityEngine;

namespace UcieczkaPrzedSesja.EditorTools
{
    /// <summary>
    /// Automatycznie konfiguruje ustawienia importu wszystkich grafik 2D Pixel Art
    /// trafiających do katalogu Assets/Art/ oraz tnie arkusze *_sheet.png na siatkę 64x64 px.
    /// </summary>
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
    public sealed class PixelArtAutoImporter : AssetPostprocessor
    {
        private const string ArtRootPrefix = "Assets/Art/";
        private const string CharactersRootPrefix = "Assets/Art/Characters/";
        private const string SheetSuffixToken = "_sheet";
        private const float PixelsPerUnit = 64f;
        private const int CellSize = 64;

        // Stała kolejność wierszy w arkuszach postaci (od góry pliku PNG w dół).
        private static readonly string[] CharacterDirections = { "S", "SE", "E", "NE", "N" };

        private void OnPreprocessTexture()
        {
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

            string fileName = Path.GetFileNameWithoutExtension(normalizedPath);
            bool isSpriteSheet = fileName.IndexOf(SheetSuffixToken, StringComparison.OrdinalIgnoreCase) >= 0;
            SpriteImportMode desiredMode = isSpriteSheet ? SpriteImportMode.Multiple : SpriteImportMode.Single;

            if (importer.spriteImportMode != desiredMode)
            {
                importer.spriteImportMode = desiredMode;
            }

            // Pivot na środku dolnej krawędzi (Bottom Center: 0.5, 0) oraz FullRect pod Tiled DrawMode i Y-Sorting.
            TextureImporterSettings settings = new TextureImporterSettings();
            importer.ReadTextureSettings(settings);
            settings.spriteMeshType = SpriteMeshType.FullRect;
            settings.spriteAlignment = (int)SpriteAlignment.BottomCenter;
            settings.spritePivot = new Vector2(0.5f, 0f);
            importer.SetTextureSettings(settings);
            importer.spritePivot = new Vector2(0.5f, 0f);

            if (isSpriteSheet)
            {
                SliceSpriteSheetIfNeeded(importer, normalizedPath, fileName);
            }
        }

        private static void SliceSpriteSheetIfNeeded(TextureImporter importer, string normalizedPath, string fileName)
        {
            importer.GetSourceTextureWidthAndHeight(out int texWidth, out int texHeight);
            if (texWidth < CellSize || texHeight < CellSize || texWidth % CellSize != 0 || texHeight % CellSize != 0)
            {
                return;
            }

            int cols = texWidth / CellSize;
            int rows = texHeight / CellSize;
            int expectedCount = cols * rows;
            bool isFiveDirCharacterSheet =
                normalizedPath.StartsWith(CharactersRootPrefix, StringComparison.OrdinalIgnoreCase) &&
                rows == CharacterDirections.Length;

            SpriteDataProviderFactories factory = new SpriteDataProviderFactories();
            factory.Init();
            ISpriteEditorDataProvider dataProvider = factory.GetSpriteEditorDataProviderFromObject(importer);
            if (dataProvider == null)
            {
                return;
            }

            dataProvider.InitSpriteEditorDataProvider();
            SpriteRect[] existing = dataProvider.GetSpriteRects();

            // Zachowujemy istniejące pocięcie (i wewnętrzne Sprite ID), jeśli siatka, nazwy i pivoty już się zgadzają.
            if (existing != null && existing.Length == expectedCount && IsGridUpToDate(existing, texHeight, cols, rows, fileName, isFiveDirCharacterSheet))
            {
                return;
            }

            SpriteRect[] rects = new SpriteRect[expectedCount];
            int index = 0;

            for (int row = 0; row < rows; row++)
            {
                // W Unity oś Y tekstury rośnie ku górze, więc wiersz 0 (S) leży na samej górze arkusza.
                float rectY = texHeight - (row + 1) * CellSize;
                string rowTag = isFiveDirCharacterSheet ? CharacterDirections[row] : row.ToString();

                for (int col = 0; col < cols; col++)
                {
                    string spriteName = $"{fileName}_{rowTag}_{col}";
                    GUID spriteId = FindExistingId(existing, spriteName);

                    rects[index++] = new SpriteRect
                    {
                        name = spriteName,
                        spriteID = spriteId,
                        rect = new Rect(col * CellSize, rectY, CellSize, CellSize),
                        alignment = SpriteAlignment.BottomCenter,
                        pivot = new Vector2(0.5f, 0f)
                    };
                }
            }

            dataProvider.SetSpriteRects(rects);
            dataProvider.Apply();
        }

        private static bool IsGridUpToDate(
            SpriteRect[] existing,
            int texHeight,
            int cols,
            int rows,
            string fileName,
            bool isFiveDirCharacterSheet)
        {
            int idx = 0;
            for (int row = 0; row < rows; row++)
            {
                float expectedY = texHeight - (row + 1) * CellSize;
                string rowTag = isFiveDirCharacterSheet ? CharacterDirections[row] : row.ToString();

                for (int col = 0; col < cols; col++)
                {
                    SpriteRect rect = existing[idx++];
                    string expectedName = $"{fileName}_{rowTag}_{col}";
                    if (rect.name != expectedName)
                    {
                        return false;
                    }

                    if (rect.rect != new Rect(col * CellSize, expectedY, CellSize, CellSize))
                    {
                        return false;
                    }

                    if (rect.alignment != SpriteAlignment.BottomCenter || rect.pivot != new Vector2(0.5f, 0f))
                    {
                        return false;
                    }
                }
            }

            return true;
        }

        private static GUID FindExistingId(SpriteRect[] existing, string spriteName)
        {
            if (existing != null)
            {
                for (int i = 0; i < existing.Length; i++)
                {
                    if (existing[i].name == spriteName)
                    {
                        return existing[i].spriteID;
                    }
                }
            }

            return GUID.Generate();
        }
    }
}
