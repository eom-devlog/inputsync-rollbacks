using System;
using UnityEngine;

public class DeterministicSimulator : MonoBehaviour
{
    public static DeterministicSimulator Instance { get; private set; }

    // 틱률 (예: 60 ticks/sec)
    public int ticksPerSecond = 60;
    private float tickDelta;
    private float accumulator;

    public uint rngSeed = 12345; // 네트워크로 동기화된 시드
    private System.Random rng;

    public ulong currentTick { get; private set; } = 0;

    void Awake()
    {
        if (Instance == null) Instance = this;
        tickDelta = 1f / ticksPerSecond;
        rng = new System.Random((int)rngSeed);
    }

    void Update()
    {
        accumulator += Time.deltaTime;
        while (accumulator >= tickDelta)
        {
            Tick();
            accumulator -= tickDelta;
        }
    }

    private void Tick()
    {
        // 틱 시작 (결정론적 RNG 상태는 필요시 RollbackManager와 함께 관리)
        currentTick++;
        // 각 틱에서 시뮬레이터에 등록된 시스템을 실행
        // 예: RollbackManager, SimulationSystem 등
        RollbackManager.Instance?.OnTickStart(currentTick);
        // 시뮬레이션 로직(엔티티 업데이트 등)은 RollbackManager가 호출
        RollbackManager.Instance?.SimulateTick(currentTick);
        RollbackManager.Instance?.OnTickEnd(currentTick);
    }

    // 결정론적 난수 제공 (예제용)
    public int NextInt()
    {
        lock (rng) { return rng.Next(); }
    }

    public void SetSeed(uint seed)
    {
        rngSeed = seed;
        rng = new System.Random((int)seed);
    }
}
