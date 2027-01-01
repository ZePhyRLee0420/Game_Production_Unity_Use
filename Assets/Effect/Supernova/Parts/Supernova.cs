using UnityEngine;

namespace SolarBurst
{
    [DisallowMultipleComponent]
    public sealed class Supernova : MonoBehaviour
    {
        [Min(.01f)] public float scale = 1;
        [Min(0)] public float height = 1.2f;
        // 圧縮時間はチャージ時間に含まれる。
        [Min(.01f)] public float chargeDuration = 4f;
        [Min(0)] public float compressionDuration = .3f;
        [Min(.05f)] public float chargeRadius = .95f;
        [Min(.1f)] public float blastRadius = 3.6f;
        [Min(.1f)] public float waveRadius = 6;
        [Range(0,96)] public int sparkCount = 56;
        [Range(0,48)] public int suctionCount = 28;
        [Min(0)] public float lodDistance = 20;
        [Range(0,2)] public float flash = 1;
        public AnimationCurve expansion = AnimationCurve.EaseInOut(0,0,1,1);
        [SerializeField,HideInInspector] Transform layers;
        [SerializeField,HideInInspector] Renderer core, halo, ring;
        [SerializeField,HideInInspector] ParticleSystem sparks;

        MaterialPropertyBlock block;
        ParticleSystem.Particle[] particles;
        static readonly int State = Shader.PropertyToID("_State");
        float elapsed;
        bool distant;
        float ChargeTime => Mathf.Max(.01f,chargeDuration);
        float EndTime => ChargeTime+1.3f;

#if UNITY_EDITOR
        public void Bind(Transform root, Renderer sphere, Renderer glow, Renderer wave, ParticleSystem system)
        {
            layers=root; core=sphere; halo=glow; ring=wave; sparks=system;
        }
#endif
        void OnEnable()
        {
            if (!layers) return;
            elapsed=0;
            var cam=Camera.main;
            distant=cam && (cam.transform.position-transform.position).sqrMagnitude > lodDistance*lodDistance;
            Sample(0);
        }

        void OnDisable()
        {
            if (layers) layers.gameObject.SetActive(false);
        }

        void Update()
        {
            if (!layers) return;
            elapsed+=Time.deltaTime;
            Sample(elapsed);
            if (elapsed>=EndTime) gameObject.SetActive(false);
        }

        // 同じ時間から常に同じ絵を再現する。共有マテリアルは変更しない。
        public void Sample(float t)
        {
            bool live=t>=0 && t<EndTime;
            layers.gameObject.SetActive(live);
            if (!live) return;
            block ??= new MaterialPropertyBlock();
            // 親の拡大率を相殺し、球の中心と衝撃波の高さを固定する。
            float sizeScale=Mathf.Max(.01f,scale);
            layers.localScale=Vector3.one*sizeScale;
            Vector3 center=Vector3.up*(height/sizeScale);
            float start=ChargeTime-Mathf.Clamp(compressionDuration,0,ChargeTime);
            float age=t-ChargeTime;
            bool burst=age>=0;
            float heat=burst ? Mathf.Clamp01(1-age/.15f) : Mathf.InverseLerp(start,ChargeTime,t);
            float progress=start>0 ? t/start : 1f;
            float radius=burst ? Mathf.Lerp(.14f,blastRadius,expansion.Evaluate(Mathf.Clamp01(age/.48f)))
                : Mathf.Lerp(.07f,chargeRadius,Mathf.SmoothStep(0,1,progress))*(1-.88f*heat*heat);
            float fade=1-Mathf.SmoothStep(0,1,(age-.22f)/.76f);
            // 蓄力中は球体だけを小さく保ち、発光の広がりは維持する。
            float coreRadius=burst ? radius : Mathf.Min(radius,chargeRadius*.2f);
            // 爆発時のノイズの位相と流速を従来の演出に合わせる。
            float shaderTime=age+1.5f;
            Draw(core,center,2*coreRadius,shaderTime,heat,fade,burst);
            float pulse=burst ? heat*flash : 0;
            Draw(halo,center,4*radius+blastRadius*4*pulse,shaderTime,heat,fade*(.66f+pulse),burst);
            float u=Mathf.Clamp01(age/.87f);
            Draw(ring,Vector3.up*(.035f/sizeScale),waveRadius*2.14f*(1-Mathf.Pow(1-u,3)),shaderTime,0,
                burst ? 1-u*u : 0,true);
            sparks.transform.localPosition=center;
            Emit(t,age);
        }

        void Draw(Renderer part,Vector3 pos,float size,float time,float heat,float opacity,bool burst)
        {
            part.enabled=opacity>.001f && size>.001f;
            if (!part.enabled) return;
            part.transform.localPosition=pos;
            part.transform.localScale=Vector3.one*size;
            block.SetVector(State,new Vector4(time,heat,opacity,burst?1:0));
            part.SetPropertyBlock(block);
        }

        // 球面上に均等に配置し、遠距離では粒子数を減らす。
        void Emit(float time,float age)
        {
            // 自動シミュレーションを止めて描画だけを有効にする。
            if (!sparks.isPaused)
            {
                sparks.Play(false);
                sparks.Pause(false);
            }
            particles ??= new ParticleSystem.Particle[96];
            bool burst=age>=0;
            int count=burst?sparkCount:suctionCount;
            if(distant) count/=4;
            int used=0;
            for(int i=0;i<count;i++)
            {
                float seed=Mathf.Repeat(i*.328173f+i*i*.01731f,1);
                float u=burst ? age/(.56f+.74f*seed) : Mathf.Repeat(time*1.7f+seed,1);
                if(u>=1) continue;
                float y=1-2*(i+.5f)/count;
                float side=Mathf.Sqrt(1-y*y), a=i*2.399963f;
                Vector3 dir=new Vector3(Mathf.Cos(a)*side,y,Mathf.Sin(a)*side);
                float distance=burst ? blastRadius*(1.1f+seed*.88f)*(1-Mathf.Pow(1-u,3))
                    : chargeRadius*(.1f+3.6f*(1-u*u));
                float alpha=burst ? 1-u*u : Mathf.Sin(Mathf.PI*u)*Mathf.Clamp01(time*5);
                ref var p=ref particles[used++];
                p.position=dir*distance;
                p.velocity=dir*(burst?1:-1);
                p.startSize=(burst ? .19f : .095f)*alpha;
                p.startColor=new Color(1,burst?1-u*.82f:.64f,.32f,alpha);
                p.startLifetime=p.remainingLifetime=2;
                p.randomSeed=(uint)i+1;
            }
            sparks.SetParticles(particles,used);
        }
    }
}
