using LightSide;
using UnityEngine;

namespace UniTextExamples
{
    public sealed class TextDecals : Panel
    {
        Transform drum;
        UniTextWorld label;
        Material finish;

        void Start()
        {
            Begin("Curved surface", "3D", Gold, false);
#if UNITEXT_EXAMPLES_UNIGUI
            if (!LightSideRenderingSettings.IncludeWorldShaders)
#else
            if (!LightSideSettings.IncludeWorldShaders)
#endif
            {
                Label("Enable World Shaders in LightSide Core settings.", 38, 0, 0, 1120, Paper);
                return;
            }
            StageCamera();
            var target = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            drum = new GameObject("Turntable").transform;
            drum.position = Vector3.up * 0.52f;
            target.transform.SetParent(drum, false);
            target.transform.localScale = new Vector3(6.4f, 1.28f, 6.4f);
            finish = FlatMaterial(Hex("633AD0"));
            target.GetComponent<Renderer>().sharedMaterial = finish;

            var go = new GameObject("Print", typeof(RectTransform));
            var rect = (RectTransform)go.transform;
            rect.SetParent(drum, false);
            rect.localPosition = new Vector3(0, 0, -3.4f);
            rect.sizeDelta = new Vector2(630, 240);
            rect.localScale = Vector3.one * 0.01f;
            go.SetActive(false);
            label = go.AddComponent<UniTextWorld>();
            label.RaycastTarget = false;
            label.Font = Display;
            label.FontSize = 136;
            label.WordWrap = false;
            label.HorizontalAlignment = HorizontalAlignment.Center;
            label.VerticalAlignment = VerticalAlignment.Middle;
            label.Text = "WRAP";
            label.color = Paper;
            var decal = go.AddComponent<UniTextDecal>();
            decal.Receivers.Add(target.GetComponent<MeshFilter>());
            decal.SurfaceOffset = .01f;
            go.SetActive(true);

            ActionButton("WRAP", -160, 278, () => label.Text = "WRAP");
            ActionButton("LIVE", 160, 278, () => label.Text = "LIVE");
        }

        void Update()
        {
            if (drum) drum.localRotation = Quaternion.Euler(-10, 31 * Mathf.Sin(Time.timeSinceLevelLoad * 1.5f), -8);
        }

        void OnEnable()
        {
            if (drum) drum.gameObject.SetActive(true);
        }

        void OnDisable()
        {
            if (drum) drum.gameObject.SetActive(false);
        }

        protected override void OnDestroy()
        {
            if (drum) Destroy(drum.gameObject);
            if (finish) Destroy(finish);
            base.OnDestroy();
        }
    }
}
