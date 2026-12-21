using UnityEngine;

public static class BunkerMaterialLibrary
{
    public static Material Create(string resourceName, Color fallbackColor, float metallic, float smoothness, Vector2 tiling)
    {
        Shader shader = Shader.Find("Universal Render Pipeline/Lit");
        if (shader == null) shader = Shader.Find("Standard");
        if (shader == null) return null;
        Material material = new Material(shader);
        Texture2D texture = Resources.Load<Texture2D>("Textures/" + resourceName);

        if (texture != null)
        {
            if (material.HasProperty("_BaseMap")) material.SetTexture("_BaseMap", texture);
            if (material.HasProperty("_MainTex")) material.SetTexture("_MainTex", texture);
            material.mainTextureScale = tiling;
        }

        if (material.HasProperty("_BaseColor")) material.SetColor("_BaseColor", fallbackColor);
        if (material.HasProperty("_Color")) material.SetColor("_Color", fallbackColor);
        if (material.HasProperty("_Metallic")) material.SetFloat("_Metallic", metallic);
        if (material.HasProperty("_Smoothness")) material.SetFloat("_Smoothness", smoothness);
        if (material.HasProperty("_Glossiness")) material.SetFloat("_Glossiness", smoothness);
        return material;
    }
}
