
using UnityEngine;

public class BuffSpiralLine : MonoBehaviour
{
    [Header("Line Renderers")]
    public LineRenderer line01;
    public LineRenderer line02;

    [Header("Shape")]

    // エフェクト全体の拡大・縮小倍率
    [Min(0.01f)]
    public float effectScale = 1f;

    [Min(2)]
    public int segments = 256;

    public float turns = 1.2f;
    public float startRadius = 2.8f;
    public float endRadius = 0.85f;
    public float height = 1.65f;
    public float width = 0.3f;

    [Header("Animation")]

    [Min(0.01f)]
    public float duration = 1f;

    [Range(0.01f, 1f)]
    public float trailLength = 0.48f;

    public bool loop = false;

    [Header("Particle System")]

    // パーティクルシステムの参照
    public ParticleSystem energyParticles;

    // パーティクルの放出範囲
    public float particleRadius = 0.8f;

    // パーティクルのサイズ
    public float particleMinSize = 0.025f;
    public float particleMaxSize = 0.075f;

    // パーティクルの上昇速度
    public float particleMinSpeed = 1.5f;
    public float particleMaxSpeed = 2.5f;

    // パーティクルの生存時間
    public float particleMinLifetime = 0.4f;
    public float particleMaxLifetime = 0.65f;

    // 1秒あたりの放出数
    public float particleRate = 12f;

    private float elapsed;
    private bool finished;

    void OnEnable()
    {
        // 再生状態を初期化
        elapsed = 0f;
        finished = false;

        SetupLine(line01);
        SetupLine(line02);

        SetupParticles();
    }

    void OnDisable()
    {
        // エフェクトの無効化時にパーティクルを消去
        if (energyParticles != null)
        {
            energyParticles.Stop(
                true,
                ParticleSystemStopBehavior.StopEmittingAndClear
            );
        }
    }

    void SetupLine(LineRenderer line)
    {
        // ローカル座標を使用する
        line.useWorldSpace = false;
        line.loop = false;
        line.positionCount = 0;

        // 拡大・縮小倍率に応じて線幅を設定
        line.widthMultiplier = width * effectScale;

        // 線の両端を細くする
        line.widthCurve = new AnimationCurve(
            new Keyframe(0f, 0f),
            new Keyframe(0.2f, 1f),
            new Keyframe(0.5f, 0.9f),
            new Keyframe(0.7f, 0.65f),
            new Keyframe(1f, 0f)
        );

        line.enabled = true;
    }

    void SetupParticles()
    {
        if (energyParticles == null)
            return;

        // パーティクルの再生状態を初期化
        energyParticles.Stop(
            true,
            ParticleSystemStopBehavior.StopEmittingAndClear
        );

        // Mainモジュールの設定
        var main = energyParticles.main;

        main.duration = duration;
        main.loop = false;
        main.playOnAwake = false;
        main.startDelay = 0f;

        // 初期速度を無効にする
        main.startSpeed = 0f;

        // 重力の影響を無効にする
        main.gravityModifier = 0f;

        // ローカル空間でシミュレーションする
        main.simulationSpace =
            ParticleSystemSimulationSpace.Local;

        main.scalingMode =
            ParticleSystemScalingMode.Hierarchy;

        // パーティクルの生存時間を設定
        main.startLifetime =
            new ParticleSystem.MinMaxCurve(
                particleMinLifetime,
                particleMaxLifetime
            );

        // 拡大・縮小倍率に応じてサイズを調整
        main.startSize =
            new ParticleSystem.MinMaxCurve(
                particleMinSize * effectScale,
                particleMaxSize * effectScale
            );

        // マテリアルの色を維持する
        main.startColor = Color.white;

        // 最大パーティクル数
        main.maxParticles = 30;

        // Shapeモジュールの設定
        var shape = energyParticles.shape;

        shape.enabled = true;
        shape.shapeType = ParticleSystemShapeType.Circle;

        // 円形の放出範囲を設定
        shape.radius = particleRadius * effectScale;
        shape.radiusThickness = 1f;
        shape.arc = 360f;

        shape.randomDirectionAmount = 0f;
        shape.sphericalDirectionAmount = 0f;

        // Emissionモジュールの設定
        var emission = energyParticles.emission;

        emission.enabled = true;
        emission.rateOverTime = particleRate;
        emission.rateOverDistance = 0f;

        // バースト放出を無効にする
        emission.SetBursts(
            new ParticleSystem.Burst[0]
        );

        // Velocity over Lifetimeの設定
        var velocity =
            energyParticles.velocityOverLifetime;

        velocity.enabled = true;

        // ワールド座標のY軸方向へ移動させる
        velocity.space =
            ParticleSystemSimulationSpace.World;

        velocity.x = 0f;

        velocity.y =
            new ParticleSystem.MinMaxCurve(
                particleMinSpeed * effectScale,
                particleMaxSpeed * effectScale
            );

        velocity.z = 0f;

        // 回転方向と放射方向への移動を無効にする
        velocity.orbitalX = 0f;
        velocity.orbitalY = 0f;
        velocity.orbitalZ = 0f;
        velocity.radial = 0f;
        velocity.speedModifier = 1f;

        // パーティクルの再生を開始
        energyParticles.Play();
    }

    void Update()
    {
        // 再生終了後は処理を行わない
        if (finished)
            return;

        elapsed += Time.deltaTime;

        // アニメーションの進行度を計算
        float progress = elapsed / duration;

        // 2本の軌跡に180度の位相差を設定
        DrawLine(line01, progress, 0f);
        DrawLine(line02, progress, Mathf.PI);

        // 軌跡が完全に消えた場合の処理
        if (progress >= 1f + trailLength)
        {
            if (loop)
            {
                // 螺旋とパーティクルを同時に再生
                elapsed = 0f;

                SetupLine(line01);
                SetupLine(line02);

                SetupParticles();
            }
            else
            {
                // 螺旋エフェクトの表示を終了
                line01.enabled = false;
                line02.enabled = false;

                // 残りのパーティクルは自然に消失させる
                finished = true;
            }
        }
    }

    void DrawLine(
        LineRenderer line,
        float progress,
        float phase)
    {
        // 軌跡の表示範囲を計算
        float start = Mathf.Max(
            0f, progress - trailLength
        );

        float end = Mathf.Min(
            1f, progress
        );

        // 表示範囲がない場合は軌跡を消去
        if (start >= end)
        {
            line.positionCount = 0;
            return;
        }

        // 軌跡を構成する頂点数を設定
        line.positionCount = segments;

        for (int i = 0; i < segments; i++)
        {
            float ratio =
                (float)i / (segments - 1);

            float t = Mathf.Lerp(
                start, end, ratio
            );

            // 各頂点の座標を設定
            line.SetPosition(
                i, GetPoint(t, phase)
            );
        }

        // 出現時に線幅を徐々に広げる
        float fadeIn = Mathf.Clamp01(
            progress / 0.12f
        );

        // 消失時に線幅を徐々に細くする
        float fadeOut = 1f - Mathf.Clamp01(
            (progress - 1f) / trailLength
        );

        // 拡大・縮小倍率と進行度に応じて線幅を調整
        line.widthMultiplier =
            width * effectScale * fadeIn * fadeOut;

        // 透明度のグラデーションを生成
        Gradient gradient = new Gradient();

        gradient.SetKeys(
            new GradientColorKey[]
            {
                new GradientColorKey(
                    Color.white, 0f),

                new GradientColorKey(
                    Color.white, 1f)
            },

            new GradientAlphaKey[]
            {
                new GradientAlphaKey(
                    0f, 0f),

                new GradientAlphaKey(
                    fadeOut, 0.2f),

                new GradientAlphaKey(
                    fadeOut, 0.7f),

                new GradientAlphaKey(
                    0f, 1f)
            }
        );

        // グラデーションを適用
        line.colorGradient = gradient;
    }

    Vector3 GetPoint(float t, float phase)
    {
        // 前半で徐々に中心へ収束させる
        float shrink = Mathf.Clamp01(t / 0.5f);

        // 現在の回転半径を計算
        float radius = Mathf.Lerp(
            endRadius,
            startRadius,
            Mathf.Pow(1f - shrink, 2f)
        );

        // 位相差を含めた回転角度を計算
        float angle =
            t * turns * Mathf.PI * 2f + phase;

        // 回転しながら自然に上昇させる
        float y =
            height * Mathf.Pow(t, 1.65f);

        // XZ平面上の回転座標を計算
        float x = Mathf.Cos(angle) * radius;
        float z = Mathf.Sin(angle) * radius;

        // 軌跡全体を等比で拡大・縮小する
        return new Vector3(x, y, z) * effectScale;
    }
}
