using LightSide;
using UnityEngine;

namespace UniTextExamples
{
    public sealed class TextAnimation : Panel
    {
        [SerializeField, Min(0.1f)] float revealSeconds = 2.4f;
        [SerializeField, Min(0)] float holdSeconds = 1.6f;
        [SerializeField, Range(0, 12)] float waveHeight = 8f;

        protected override bool ShadeFromBottom => true;
        RevealModifier reveal;

        protected override void Start()
        {
            base.Start();
            Line("C H A P T E R    I V", -412, 232, 14, 310, Paper, true);
            Line("Cloudbreak", -414, 190, 41, 340, Paper, true);
            Line("M A R A", -411, -123, 17, 128, Gold, true);
            Rule(-302, -123, 668);

            var title = Line("", -412, -177, 29, 870, Paper);
            var wave = new WaveModifier
            {
                Amplitude = new Vector2(0, waveHeight),
                Frequency = Mathf.PI,
                Spread = 0.75f
            };
            title.Styles.Add(Style.Tag(wave, "wave"));
            title.Styles.Add(Style.Tag(new ColorModifier(), "sun", "#FFDA8C"));
            title.Text = "See that ship <sun><wave>riding the wind</wave></sun>?";
            var caption = Line("", -412, -221, 27, 850, Paper);
            caption.Styles.Add(Style.WholeText(new RevealModifier()));
            caption.Text = "Last one aboard has to wake the captain.";
            reveal = caption.GetModifier<RevealModifier>();
        }

        void Update()
        {
            float seconds = Mathf.Repeat(Time.timeSinceLevelLoad, revealSeconds + holdSeconds);
            reveal.Front = UnitValue.Percent(100f * Mathf.Clamp01(seconds / revealSeconds));
        }
    }
}
