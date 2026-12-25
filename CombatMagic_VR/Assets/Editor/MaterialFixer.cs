using UnityEngine;
using UnityEditor;

public class MaterialFixer
{
    [MenuItem("Tools/Magic/Fix All Orbs Materials for URP")]
    public static void FixMaterials()
    {
        Shader urpParticleShader = Shader.Find("Universal Render Pipeline/Particles/Unlit");
        if (urpParticleShader == null)
        {
            Debug.LogError("❌ Шейдер 'Universal Render Pipeline/Particles/Unlit' не найден! Убедитесь, что URP установлен.");
            return;
        }

        string[] searchFolders = new[] { "Assets/Orbs", "Assets/Matthew Guz" };
        string[] guids = AssetDatabase.FindAssets("t:Material", searchFolders);

        int count = 0;
        foreach (string guid in guids)
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            Material mat = AssetDatabase.LoadAssetAtPath<Material>(path);

            if (mat != null)
            {
                Texture mainTex = null;
                if (mat.HasProperty("_MainTex")) mainTex = mat.GetTexture("_MainTex");
                else if (mat.HasProperty("_BaseMap")) mainTex = mat.GetTexture("_BaseMap");

                Color tintColor = Color.white;
                if (mat.HasProperty("_TintColor")) tintColor = mat.GetColor("_TintColor");
                else if (mat.HasProperty("_Color")) tintColor = mat.GetColor("_Color");
                else if (mat.HasProperty("_BaseColor")) tintColor = mat.GetColor("_BaseColor");

                mat.shader = urpParticleShader;

                // Настраиваем свойства прозрачности и свечения в URP
                mat.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
                mat.SetFloat("_Surface", 1f);     // Transparent
                mat.SetFloat("_Blend", 2f);       // Additive
                mat.SetFloat("_SrcBlend", 5f);    // SrcAlpha
                mat.SetFloat("_DstBlend", 1f);    // One
                mat.SetFloat("_ZWrite", 0f);
                mat.renderQueue = 3000;

                if (mainTex != null) mat.SetTexture("_BaseMap", mainTex);
                mat.SetColor("_BaseColor", tintColor);

                EditorUtility.SetDirty(mat);
                count++;
            }
        }

        AssetDatabase.SaveAssets();
        Debug.Log($"🎉 УРА! Успешно обновлено материалов в URP: {count}. Розовый цвет должен исчезнуть!");
    }
}
