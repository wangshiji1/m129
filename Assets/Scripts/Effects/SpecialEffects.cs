using UnityEngine;

namespace CyberpunkAction.Effects
{
    public class RainbowTrailEffect : MonoBehaviour
    {
        public ParticleSystem trailParticle;
        public float cycleSpeed = 2f;
        private float hueValue = 0f;

        private void Update()
        {
            if (trailParticle == null) return;

            hueValue += cycleSpeed * Time.deltaTime;
            if (hueValue > 1f) hueValue -= 1f;

            Color rainbowColor = Color.HSVToRGB(hueValue, 1f, 1f);
            
            var main = trailParticle.main;
            main.startColor = rainbowColor;

            var colorOverLifetime = trailParticle.colorOverLifetime;
            if (colorOverLifetime.enabled)
            {
                Gradient gradient = new Gradient();
                gradient.SetKeys(
                    new GradientColorKey[] {
                        new GradientColorKey(rainbowColor, 0f),
                        new GradientColorKey(Color.HSVToRGB((hueValue + 0.3f) % 1f, 1f, 1f), 0.5f),
                        new GradientColorKey(Color.HSVToRGB((hueValue + 0.6f) % 1f, 1f, 1f), 1f)
                    },
                    new GradientAlphaKey[] {
                        new GradientAlphaKey(1f, 0f),
                        new GradientAlphaKey(0.8f, 0.5f),
                        new GradientAlphaKey(0f, 1f)
                    }
                );
                colorOverLifetime.color = gradient;
            }
        }
    }

    public class ElectricEffect : MonoBehaviour
    {
        public ParticleSystem electricParticle;
        public LineRenderer[] electricArcs;
        public float arcFrequency = 10f;
        public float arcIntensity = 0.5f;
        public int arcPoints = 10;

        private float timer;

        private void Awake()
        {
            if (electricArcs == null || electricArcs.Length == 0)
            {
                electricArcs = new LineRenderer[3];
                for (int i = 0; i < 3; i++)
                {
                    GameObject arcObj = new GameObject($"ElectricArc_{i}");
                    arcObj.transform.SetParent(transform);
                    electricArcs[i] = arcObj.AddComponent<LineRenderer>();
                    electricArcs[i].startWidth = 0.05f;
                    electricArcs[i].endWidth = 0.02f;
                    electricArcs[i].material = new Material(Shader.Find("Sprites/Default"));
                    electricArcs[i].startColor = new Color(0.5f, 0.8f, 1f, 0.8f);
                    electricArcs[i].endColor = new Color(0.8f, 0.9f, 1f, 0.3f);
                    electricArcs[i].positionCount = arcPoints;
                }
            }
        }

        private void Update()
        {
            timer += Time.deltaTime * arcFrequency;
            
            if (timer >= 1f)
            {
                timer = 0f;
                GenerateElectricArcs();
            }

            if (electricParticle != null)
            {
                var main = electricParticle.main;
                main.startColor = Color.Lerp(new Color(0.5f, 0.8f, 1f), new Color(0.8f, 1f, 1f), Mathf.PingPong(Time.time * 2f, 1f));
            }
        }

        private void GenerateElectricArcs()
        {
            if (electricArcs == null) return;

            foreach (var arc in electricArcs)
            {
                if (arc == null) continue;

                Vector3 startPos = transform.position;
                Vector3 endPos = startPos + Random.insideUnitSphere * arcIntensity;

                for (int i = 0; i < arcPoints; i++)
                {
                    float t = (float)i / (arcPoints - 1);
                    Vector3 point = Vector3.Lerp(startPos, endPos, t);
                    point += Random.insideUnitSphere * (arcIntensity * 0.3f);
                    arc.SetPosition(i, point);
                }
            }
        }

        private void OnDisable()
        {
            if (electricArcs != null)
            {
                foreach (var arc in electricArcs)
                {
                    if (arc != null)
                    {
                        arc.enabled = false;
                    }
                }
            }
        }

        private void OnEnable()
        {
            if (electricArcs != null)
            {
                foreach (var arc in electricArcs)
                {
                    if (arc != null)
                    {
                        arc.enabled = true;
                    }
                }
            }
        }
    }

    public class CameraShake : MonoBehaviour
    {
        public static CameraShake Instance { get; private set; }

        private Vector3 originalPosition;
        private float shakeDuration = 0f;
        private float shakeIntensity = 0f;
        private float shakeDamping = 1.5f;
        private bool isShaking = false;

        private void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
            }
            originalPosition = transform.localPosition;
        }

        public void Shake(float duration, float intensity)
        {
            if (!isShaking)
            {
                originalPosition = transform.localPosition;
            }

            shakeDuration = duration;
            shakeIntensity = intensity;
            isShaking = true;
        }

        private void Update()
        {
            if (shakeDuration > 0)
            {
                transform.localPosition = originalPosition + Random.insideUnitSphere * shakeIntensity;
                shakeDuration -= Time.unscaledDeltaTime;
                shakeIntensity = Mathf.Lerp(shakeIntensity, 0f, Time.unscaledDeltaTime * shakeDamping);
            }
            else if (isShaking)
            {
                transform.localPosition = originalPosition;
                isShaking = false;
            }
        }
    }

    public class SlowMotionEffect : MonoBehaviour
    {
        public static SlowMotionEffect Instance { get; private set; }

        public AnimationCurve timeScaleCurve;
        public float defaultDuration = 0.2f;
        public float defaultTimeScale = 0.3f;

        private bool isSlowMotion = false;
        private float slowMotionTimer = 0f;
        private float slowMotionDuration = 0f;

        private void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
            }
        }

        public void TriggerSlowMotion(float duration, float targetTimeScale)
        {
            isSlowMotion = true;
            slowMotionTimer = 0f;
            slowMotionDuration = duration;
            defaultTimeScale = targetTimeScale;
            Time.timeScale = targetTimeScale;
        }

        public void TriggerSlowMotion()
        {
            TriggerSlowMotion(defaultDuration, defaultTimeScale);
        }

        private void Update()
        {
            if (isSlowMotion)
            {
                slowMotionTimer += Time.unscaledDeltaTime;
                
                if (slowMotionTimer >= slowMotionDuration)
                {
                    isSlowMotion = false;
                    Time.timeScale = 1f;
                }
                else
                {
                    float t = slowMotionTimer / slowMotionDuration;
                    if (timeScaleCurve != null)
                    {
                        Time.timeScale = Mathf.Lerp(defaultTimeScale, 1f, timeScaleCurve.Evaluate(t));
                    }
                    else
                    {
                        Time.timeScale = Mathf.Lerp(defaultTimeScale, 1f, t);
                    }
                }
            }
        }

        private void OnDestroy()
        {
            Time.timeScale = 1f;
        }
    }

    public class GlitchEffect : MonoBehaviour
    {
        public Material glitchMaterial;
        public float glitchIntensity = 0.1f;
        public float glitchFrequency = 0.1f;
        private float glitchTimer = 0f;
        private bool isGlitching = false;

        public void TriggerGlitch(float duration, float intensity)
        {
            glitchIntensity = intensity;
            glitchTimer = duration;
            isGlitching = true;
        }

        private void OnRenderImage(RenderTexture source, RenderTexture destination)
        {
            if (glitchMaterial != null && isGlitching)
            {
                glitchTimer -= Time.deltaTime;
                
                if (glitchTimer <= 0)
                {
                    isGlitching = false;
                    Graphics.Blit(source, destination);
                    return;
                }

                glitchMaterial.SetFloat("_Intensity", glitchIntensity * Random.Range(0.5f, 1.5f));
                glitchMaterial.SetFloat("_Frequency", glitchFrequency);
                Graphics.Blit(source, destination, glitchMaterial);
            }
            else
            {
                Graphics.Blit(source, destination);
            }
        }
    }

    public class HitStopEffect : MonoBehaviour
    {
        public static HitStopEffect Instance { get; private set; }

        public float defaultDuration = 0.05f;
        private bool isHitStop = false;
        private float hitStopTimer = 0f;

        private void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
            }
        }

        public void TriggerHitStop(float duration)
        {
            isHitStop = true;
            hitStopTimer = duration;
            Time.timeScale = 0f;
        }

        public void TriggerHitStop()
        {
            TriggerHitStop(defaultDuration);
        }

        private void Update()
        {
            if (isHitStop)
            {
                hitStopTimer -= Time.unscaledDeltaTime;
                
                if (hitStopTimer <= 0)
                {
                    isHitStop = false;
                    Time.timeScale = 1f;
                }
            }
        }

        private void OnDestroy()
        {
            Time.timeScale = 1f;
        }
    }
}
