using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class FeedbackObject : MonoBehaviour
{
    public TextMeshProUGUI textValue;
    public TMP_ColorGradient[] colors;
    public Color32[] colorsOutline;
    public Color32[] colorsGlow;
    // Start is called before the first frame update
    void Awake()
    {
        // textValue.colorGradientPreset = colors[0];
        // textValue.fontSharedMaterial.SetColor(ShaderUtilities.ID_OutlineColor, colorsOutline[0]);
        // textValue.fontSharedMaterial.SetColor(ShaderUtilities.ID_GlowColor, colorsGlow[0]);
        // textValue.ForceMeshUpdate();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void DestroyMe()
    {
        Destroy(gameObject);
    }
}
