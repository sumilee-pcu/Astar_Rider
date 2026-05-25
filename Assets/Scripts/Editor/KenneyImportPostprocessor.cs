#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

namespace DeliveryKing.EditorTools
{
    /// <summary>
    /// ThirdParty/Kenney/ 아래의 PNG를 임포트할 때 자동으로
    /// Sprite + PPU=16 + Point Filter 로 설정한다 (픽셀아트 표준).
    ///
    /// 새 Kenney 팩을 추가해도 자동 적용 — 학생이 임포트 설정 신경 안 써도 됨.
    /// </summary>
    public class KenneyImportPostprocessor : AssetPostprocessor
    {
        private void OnPreprocessTexture()
        {
            if (!assetPath.Contains("/ThirdParty/Kenney/")) return;

            var ti = (TextureImporter)assetImporter;
            ti.textureType        = TextureImporterType.Sprite;
            ti.spriteImportMode   = SpriteImportMode.Single;
            ti.spritePixelsPerUnit = 16f;
            ti.filterMode         = FilterMode.Point;
            ti.textureCompression = TextureImporterCompression.Uncompressed;
            ti.alphaIsTransparency = true;
            ti.mipmapEnabled      = false;

            var s = ti.spriteImportMode == SpriteImportMode.Single
                ? new TextureImporterSettings() : null;
            if (s != null)
            {
                ti.ReadTextureSettings(s);
                s.spriteMeshType = SpriteMeshType.FullRect; // 픽셀아트는 FullRect 권장
                ti.SetTextureSettings(s);
            }
        }
    }
}
#endif
