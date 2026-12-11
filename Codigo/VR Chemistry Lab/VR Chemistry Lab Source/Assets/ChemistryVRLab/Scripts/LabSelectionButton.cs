using UnityEngine;


namespace ChemistryVRLab
{
    [RequireComponent(typeof(Collider))]
    public sealed class LabSelectionButton : MonoBehaviour
    {
        [SerializeField] ChemistryLabDisplayManager displayManager;
        [SerializeField] ElementCategory category;
        [SerializeField] string elementSymbol;
        [SerializeField] bool isCategoryButton;
        [SerializeField] Renderer buttonRenderer;

        Color baseColor;
        Color hoverColor;

        public ElementCategory Category => category;
        public string ElementSymbol => elementSymbol;
        public bool IsCategoryButton => isCategoryButton;

        public void ConfigureCategory(ChemistryLabDisplayManager manager, ElementCategory targetCategory, Renderer rendererToTint)
        {
            displayManager = manager;
            category = targetCategory;
            elementSymbol = string.Empty;
            isCategoryButton = true;
            buttonRenderer = rendererToTint;
            CaptureColors();
        }

        public void ConfigureElement(ChemistryLabDisplayManager manager, ChemistryElementRecord record, Renderer rendererToTint)
        {
            displayManager = manager;
            category = record.Category;
            elementSymbol = record.Symbol;
            isCategoryButton = false;
            buttonRenderer = rendererToTint;
            CaptureColors();
        }

        void Awake()
        {
            CaptureColors();
            var simpleInteractable = GetComponent<UnityEngine.XR.Interaction.Toolkit.Interactables.XRSimpleInteractable>();
            if (simpleInteractable != null)
                simpleInteractable.selectEntered.AddListener(_ => Activate());
        }

        void OnMouseDown()
        {
            var mode = FindAnyObjectByType<LabInputMode>();
            if (mode != null && mode.ActiveMode != LabControlMode.DesktopPreview) return;
            Activate();
        }

        public void Activate()
        {
            if (displayManager == null)
                return;

            if (isCategoryButton)
                displayManager.SelectCategory(category);
            else
                displayManager.SelectElement(elementSymbol);
        }

        public void SetHighlighted(bool highlighted)
        {
            if (buttonRenderer == null)
                return;

            var color = highlighted ? hoverColor : baseColor;
            if (baseColor.a < 0.1f)
                color.a = highlighted ? 0.055f : baseColor.a;

            var material = buttonRenderer.sharedMaterial;
            material.color = color;
            if (material.HasProperty("_BaseColor"))
                material.SetColor("_BaseColor", color);

            if (material.HasProperty("_EmissionColor"))
            {
                if (highlighted)
                {
                    material.EnableKeyword("_EMISSION");
                    material.SetColor("_EmissionColor", new Color(color.r, color.g, color.b, 1f) * 0.35f);
                }
                else
                {
                    material.DisableKeyword("_EMISSION");
                    material.SetColor("_EmissionColor", Color.black);
                }
            }
        }

        void CaptureColors()
        {
            if (buttonRenderer == null)
                buttonRenderer = GetComponentInChildren<Renderer>();

            baseColor = buttonRenderer != null ? buttonRenderer.sharedMaterial.color : Color.white;
            hoverColor = Color.Lerp(baseColor, Color.white, 0.45f);
        }
    }
}
