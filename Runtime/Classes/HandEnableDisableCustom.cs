using System;
using System.Collections.Generic;
using Leap.Attributes;
using UnityEngine;

namespace Leap.Unity
{

    [DefaultExecutionOrder(1)]
    public class HandEnableDisableCustom : MonoBehaviour
    {
        public delegate void HandDisabled();
        public static event HandDisabled OnHandDisabled;
        [Serializable]
        public class FadeRendererMaterialColorReferences
        {
            [Tooltip("The renderer to use when accessing the Color parameters")]
            public Renderer renderer;

            [Tooltip("The ID of the material from the Renderer's Materials array")]
            public int materialID;

            [Tooltip("An array of Color parameter names which will be used")]
            public string[] colorParamNames;

            [HideInInspector]
            public float[] defaultAlphas;

            [HideInInspector]
            public float[] fadeStartAlphas;
        }

        [SerializeField]
        private LeapProvider leapProvider;

        [SerializeField]
        private Chirality chirality;

        [Space]
        [Tooltip("Should this GameObject begin disabled?")]
        [SerializeField]
        private bool disableOnAwake = true;

        [Tooltip("When enabled, freezes the hand in its current active state")]
        public bool freezeHandState;

        [Header("Fading")]
        [Tooltip("Should the hand fade it's alpha when the hand begins tracking?")]
        public bool fadeOnHandFound;

        [Indent]
        [Units("Seconds")]
        [SerializeField]
        [Tooltip("The length of time the fade will take when the hand begins tracking")]
        private float fadeInTime = 0.1f;

        [Tooltip("Should the hand fade it's alpha, before disabling, when the hand stops tracking?")]
        public bool fadeOnHandLost = true;

        [Indent]
        [Units("Seconds")]
        [SerializeField]
        [Tooltip("The length of time the fade will take when the hand stops tracking")]
        private float fadeOutTime = 0.1f;

        [Space]
        [Tooltip("Show options to reference specific Renderers, Materials and Color parameters to fade. \n\nWhen not enabled, hand renderers are automatically detected.")]
        public bool customFadeRenderers;

        [SerializeField]
        [Tooltip("A collection of Shader Color parameters that will be used to fade, referenced via Renderer, Material ID and Color parameter names")]
        private FadeRendererMaterialColorReferences[] renderersToFade;

        private bool fadingIn;

        private bool fadingOut;

        private float fadeEndTime;
        public GameObject[] objectToDisable;

        public void Awake()
        {
            if (leapProvider == null && (!Hands.TryGetProviderAndChiralityFromHandModel(base.gameObject, out leapProvider, out chirality) || leapProvider == null))
            {
                Debug.LogWarning("HandEnableDisable can not work as intended as no LeapProvider was associated with the component.", base.gameObject);
                return;
            }

            leapProvider.OnHandFound -= HandFound;
            leapProvider.OnHandFound += HandFound;
            leapProvider.OnHandLost -= HandLost;
            leapProvider.OnHandLost += HandLost;
            if (disableOnAwake)
            {
                base.gameObject.SetActive(value: false);
                objectToDisable[0].SetActive(value: false);
                objectToDisable[1].SetActive(value: false);
            }
        }

        private void Start()
        {
            if (!customFadeRenderers)
            {
                AutoPopulateFadeRenderers();
            }

            PopulateFadeDefaultAlphas();
        }

        private void OnDestroy()
        {
            if (!(leapProvider == null))
            {
                leapProvider.OnHandFound -= HandFound;
                leapProvider.OnHandLost -= HandLost;
            }
        }

        private void OnValidate()
        {
            if (leapProvider == null)
            {
                Hands.TryGetProviderAndChiralityFromHandModel(base.gameObject, out leapProvider, out chirality);
            }
        }

        private void HandFound(Chirality _foundChirality)
        {
            if (freezeHandState || _foundChirality != chirality)
            {
                return;
            }

            fadingOut = false;
            base.gameObject.SetActive(value: true);
            objectToDisable[0].SetActive(value: true);
            objectToDisable[1].SetActive(value: true);
            if (fadeOnHandFound)
            {
                fadingIn = true;
                CacheFadeStartAlphas();
                fadeEndTime = Time.time + fadeInTime;
            }
            else
            {
                if (fadeEndTime == 0f)
                {
                    return;
                }

                FadeRendererMaterialColorReferences[] array = renderersToFade;
                foreach (FadeRendererMaterialColorReferences fadeRendererMaterialColorReferences in array)
                {
                    for (int j = 0; j < fadeRendererMaterialColorReferences.colorParamNames.Length; j++)
                    {
                        Color color = fadeRendererMaterialColorReferences.renderer.materials[fadeRendererMaterialColorReferences.materialID].GetColor(fadeRendererMaterialColorReferences.colorParamNames[j]);
                        color.a = fadeRendererMaterialColorReferences.defaultAlphas[j];
                        fadeRendererMaterialColorReferences.renderer.materials[fadeRendererMaterialColorReferences.materialID].SetColor(fadeRendererMaterialColorReferences.colorParamNames[j], color);
                    }
                }
            }
        }

        private void HandLost(Chirality _lostChirality)
        {
            if (!freezeHandState && _lostChirality == chirality)
            {
                fadingIn = false;
                if (fadeOnHandLost)
                {
                    fadingOut = true;
                    CacheFadeStartAlphas();
                    fadeEndTime = Time.time + fadeOutTime;
                }
                else
                {
                    OnHandDisabled.Invoke();
                    base.gameObject.SetActive(value: false);
                    objectToDisable[0].SetActive(value: false);
                    objectToDisable[1].SetActive(value: false);
                }
            }
        }

        private void Update()
        {
            if (fadingOut)
            {
                HandleFade();
                if (Time.time > fadeEndTime)
                {
                    fadingOut = false;
                    base.gameObject.SetActive(value: false);
                    objectToDisable[0].SetActive(value: false);
                    objectToDisable[1].SetActive(value: false);
                }
            }

            if (fadingIn)
            {
                HandleFade(_fadeIn: true);
                if (Time.time > fadeEndTime)
                {
                    fadingIn = false;
                }
            }
        }

        private void HandleFade(bool _fadeIn = false)
        {
            FadeRendererMaterialColorReferences[] array = renderersToFade;
            foreach (FadeRendererMaterialColorReferences fadeRendererMaterialColorReferences in array)
            {
                for (int j = 0; j < fadeRendererMaterialColorReferences.colorParamNames.Length; j++)
                {
                    Color color = fadeRendererMaterialColorReferences.renderer.materials[fadeRendererMaterialColorReferences.materialID].GetColor(fadeRendererMaterialColorReferences.colorParamNames[j]);
                    if (_fadeIn)
                    {
                        float t = (fadeInTime - (fadeEndTime - Time.time)).Map(0f, fadeInTime, 0f, 1f);
                        color.a = Mathf.Lerp(fadeRendererMaterialColorReferences.fadeStartAlphas[j], fadeRendererMaterialColorReferences.defaultAlphas[j], t);
                    }
                    else
                    {
                        float t2 = (fadeOutTime - (fadeEndTime - Time.time)).Map(0f, fadeOutTime, 0f, 1f);
                        color.a = Mathf.Lerp(fadeRendererMaterialColorReferences.fadeStartAlphas[j], 0f, t2);
                    }

                    fadeRendererMaterialColorReferences.renderer.materials[fadeRendererMaterialColorReferences.materialID].SetColor(fadeRendererMaterialColorReferences.colorParamNames[j], color);
                }
            }
        }

        private void CacheFadeStartAlphas()
        {
            FadeRendererMaterialColorReferences[] array = renderersToFade;
            foreach (FadeRendererMaterialColorReferences fadeRendererMaterialColorReferences in array)
            {
                fadeRendererMaterialColorReferences.fadeStartAlphas = new float[fadeRendererMaterialColorReferences.colorParamNames.Length];
                for (int j = 0; j < fadeRendererMaterialColorReferences.colorParamNames.Length; j++)
                {
                    fadeRendererMaterialColorReferences.fadeStartAlphas[j] = fadeRendererMaterialColorReferences.renderer.materials[fadeRendererMaterialColorReferences.materialID].GetColor(fadeRendererMaterialColorReferences.colorParamNames[j]).a;
                }
            }
        }

        private void AutoPopulateFadeRenderers()
        {
            Renderer[] componentsInChildren = base.gameObject.GetComponentsInChildren<Renderer>(includeInactive: true);
            renderersToFade = new FadeRendererMaterialColorReferences[componentsInChildren.Length];
            for (int i = 0; i < componentsInChildren.Length; i++)
            {
                renderersToFade[i] = new FadeRendererMaterialColorReferences();
                renderersToFade[i].renderer = componentsInChildren[i];
                renderersToFade[i].materialID = 0;
                List<string> list = new List<string> { "_Color", "_MainColor", "_OutlineColor", "_FresnelColor" };
                for (int j = 0; j < list.Count; j++)
                {
                    if (!componentsInChildren[i].materials[0].HasColor(list[j]))
                    {
                        list.RemoveAt(j);
                        j--;
                    }
                }

                renderersToFade[i].colorParamNames = list.ToArray();
            }
        }

        private void PopulateFadeDefaultAlphas()
        {
            FadeRendererMaterialColorReferences[] array = renderersToFade;
            foreach (FadeRendererMaterialColorReferences fadeRendererMaterialColorReferences in array)
            {
                fadeRendererMaterialColorReferences.defaultAlphas = new float[fadeRendererMaterialColorReferences.colorParamNames.Length];
                for (int j = 0; j < fadeRendererMaterialColorReferences.colorParamNames.Length; j++)
                {
                    fadeRendererMaterialColorReferences.defaultAlphas[j] = fadeRendererMaterialColorReferences.renderer.materials[fadeRendererMaterialColorReferences.materialID].GetColor(fadeRendererMaterialColorReferences.colorParamNames[j]).a;
                }
            }

            CacheFadeStartAlphas();
        }
    }
}