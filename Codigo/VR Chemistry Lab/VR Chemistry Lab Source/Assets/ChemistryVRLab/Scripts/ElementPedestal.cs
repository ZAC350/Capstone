using UnityEngine;
using TMPro;

namespace ChemistryVRLab
{
    public sealed class ElementPedestal : MonoBehaviour
    {
        [SerializeField] Transform platform;
        [SerializeField] Transform contentRoot;
        [SerializeField] TextMeshPro titleText;
        [SerializeField] float loweredY = -0.72f;
        [SerializeField] float raisedY;
        [SerializeField] float liftSpeed = 3.5f;

        GameObject currentContent;
        bool raised;

        public Transform ContentRoot => contentRoot;

        public void FaceTextTowardPlayer()
        {
            if (titleText == null)
                return;

            var localPosition = titleText.transform.localPosition;
            localPosition.z = Mathf.Abs(localPosition.z);
            titleText.transform.localPosition = localPosition;
            LabText.FacePedestalSide(titleText.transform);
        }

        public void Configure(Transform platformTransform, Transform contentRootTransform, TextMeshPro title)
        {
            platform = platformTransform;
            contentRoot = contentRootTransform;
            titleText = title;
            FaceTextTowardPlayer();
            SetRaised(false, true);
        }

        public void SetTitle(string title)
        {
            if (titleText != null)
                titleText.text = title;
        }

        public void SetContent(GameObject content)
        {
            if (currentContent != null)
                Destroy(currentContent);

            currentContent = content;
            if (currentContent != null)
                currentContent.transform.SetParent(contentRoot, false);
        }

        public void SetRaised(bool value, bool instant = false)
        {
            raised = value;
            if (instant && platform != null)
            {
                var local = platform.localPosition;
                local.y = raised ? raisedY : loweredY;
                platform.localPosition = local;
            }
        }

        void Update()
        {
            if (platform == null)
                return;

            var local = platform.localPosition;
            var targetY = raised ? raisedY : loweredY;
            local.y = Mathf.MoveTowards(local.y, targetY, liftSpeed * Time.deltaTime);
            platform.localPosition = local;
        }
    }
}
