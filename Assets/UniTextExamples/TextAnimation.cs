using LightSide;
using UnityEngine;

namespace UniTextExamples
{
    public sealed class TextAnimation : Panel
    {
        [SerializeField, Range(0, 52)] float amplitude = 33;
        [SerializeField, Range(1, 8)] float speed = 4;
        readonly WaveModifier[] waves = new WaveModifier[6];
        RevealModifier reveal;
        float elapsed;
        bool paused;

        void Start()
        {
            Begin("Layered motion", "STYLE", Rose);
            for (int i = waves.Length - 1; i >= 0; i--)
            {
                var color = i == 0 ? Lime : (i % 2 == 0 ? Lilac : Rose);
                var word = Label("", 223, 0, 64 - i * 12, 1120, color, true);
                var wave = new WaveModifier
                {
                    Clock = PlaybackClock.Manual,
                    Amplitude = new Vector2(0, amplitude),
                    Frequency = speed,
                    Spread = 0.93f
                };
                word.Styles.Add(Style.WholeText(wave));
                word.Text = "WAVE";
                waves[i] = wave;
            }

            var line = Label("", 42, 0, -154, 1080, Paper);
            line.Styles.Add(Style.WholeText(new RevealModifier()));
            line.Text = "Six layers. One clock. A trail of color.";
            reveal = line.GetModifier<RevealModifier>();
            UniText toggle = null;
            toggle = ActionButton("Pause", -145, 254, () =>
            {
                paused = !paused;
                toggle.Text = paused ? "Play" : "Pause";
            });
            ActionButton("Replay", 145, 254, () =>
            {
                elapsed = 0;
                paused = false;
                toggle.Text = "Pause";
            });
        }

        void Update()
        {
            if (!paused) elapsed += Time.deltaTime;
            for (int i = 0; i < waves.Length; i++)
                waves[i].Phase = elapsed - i * 0.039f;
            reveal.Front = UnitValue.Percent(100f * Mathf.Clamp01(Mathf.Repeat(elapsed, 4) / 2.4f));
        }
    }
}
