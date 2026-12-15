using System.Collections.Generic;
using UnityEngine;

namespace Stealth
{
    public class OcclusionFader : MonoBehaviour
    {
        [SerializeField] Transform target;
        [SerializeField] LayerMask occluderMask;
        [SerializeField] Vector3 targetOffset = new(0f, 1f, 0f);
        [SerializeField] float radius = 0.4f;
        [SerializeField] float fadedValue = 0.15f;
        [SerializeField] float fadeSpeed = 6f;

        static readonly int FadeId = Shader.PropertyToID("_Fade");

        readonly RaycastHit[] hits = new RaycastHit[16];
        readonly Dictionary<Renderer, float> fades = new();
        readonly HashSet<Renderer> blocking = new();
        readonly List<Renderer> keys = new();
        MaterialPropertyBlock block;

        void Awake() => block = new MaterialPropertyBlock();

        void LateUpdate()
        {
            if (target == null) return;

            Vector3 aim = target.position + targetOffset;
            Vector3 toAim = aim - transform.position;
            float dist = toAim.magnitude - radius;

            blocking.Clear();
            int count = Physics.SphereCastNonAlloc(transform.position, radius, toAim.normalized,
                hits, Mathf.Max(dist, 0f), occluderMask, QueryTriggerInteraction.Ignore);

            for (int i = 0; i < count; i++)
            {
                var c = hits[i].collider;
                var r = c.GetComponent<Renderer>() ?? c.GetComponentInChildren<Renderer>();
                if (r == null) continue;
                blocking.Add(r);
                if (!fades.ContainsKey(r)) fades[r] = 1f;
            }

            keys.Clear();
            keys.AddRange(fades.Keys);

            foreach (var r in keys)
            {
                if (r == null) { fades.Remove(r); continue; }

                float goal = blocking.Contains(r) ? fadedValue : 1f;
                float v = Mathf.MoveTowards(fades[r], goal, fadeSpeed * Time.deltaTime);

                if (v >= 1f && goal >= 1f)
                {
                    r.SetPropertyBlock(null);   // back to normal
                    fades.Remove(r);
                    continue;
                }

                fades[r] = v;
                r.GetPropertyBlock(block);
                block.SetFloat(FadeId, v);
                r.SetPropertyBlock(block);
            }
        }
    }
}