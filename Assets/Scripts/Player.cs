using System;
using UnityEngine;

public class Player : MonoBehaviour, ISnapshotable
{
    public int playerId = 0;

    // 상태
    public Vector2 position;
    public Vector2 velocity;

    // 물리 파라미터 (결정론적 연산만 사용)
    public float speed = 5f;
    public float gravity = -9.81f;
    public float jumpImpulse = 5f;

    private InputBuffer inputBuffer;

    void Start()
    {
        inputBuffer = FindObjectOfType<InputBuffer>();
        RollbackManager.Instance.RegisterSnapshotable(this);
    }

    void OnDestroy()
    {
        RollbackManager.Instance.UnregisterSnapshotable(this);
    }

    // 일반적인 Unity Update는 사용하지 않음. 시뮬레이션은 RollbackManager의 SimulateTick에서 호출.
    public void Simulate(ulong tick)
    {
        var inp = inputBuffer.GetInput(tick);
        ApplyInputAndSimulate(tick, inp);
    }

    // 입력 적용 + 결정론적 물리 한 스텝
    public void ApplyInputAndSimulate(ulong tick, PlayerInput input)
    {
        // 수평 이동 (결정론적)
        velocity.x = input.moveX * speed;
        // 점프: 간단히 임펄스로 처리 (추적 가능한 flag 필요)
        if (input.jump)
        {
            // 여기서는 중복 점프 방지를 위해 간단 조건 사용(예: y == 0)
            if (Mathf.Approximately(position.y, 0f))
                velocity.y = jumpImpulse;
        }

        // 통합 (Euler 통합 — 실제론 결정론적 통합법 사용)
        float dt = 1f / DeterministicSimulator.Instance.ticksPerSecond;
        velocity.y += gravity * dt;
        position += velocity * dt;

        // 지면 접촉 처리
        if (position.y < 0f)
        {
            position.y = 0f;
            if (velocity.y < 0f) velocity.y = 0f;
        }

        // 시각적 갱신
        transform.position = new Vector3(position.x, position.y, transform.position.z);
    }

    // Snapshot 직렬화/역직렬화 (간단 압축: 4 floats -> 16 bytes)
    public byte[] SerializeState()
    {
        byte[] b = new byte[16];
        Buffer.BlockCopy(BitConverter.GetBytes(position.x), 0, b, 0, 4);
        Buffer.BlockCopy(BitConverter.GetBytes(position.y), 0, b, 4, 4);
        Buffer.BlockCopy(BitConverter.GetBytes(velocity.x), 0, b, 8, 4);
        Buffer.BlockCopy(BitConverter.GetBytes(velocity.y), 0, b, 12, 4);
        return b;
    }

    public void DeserializeState(byte[] data)
    {
        if (data == null || data.Length < 16) return;
        position.x = BitConverter.ToSingle(data, 0);
        position.y = BitConverter.ToSingle(data, 4);
        velocity.x = BitConverter.ToSingle(data, 8);
        velocity.y = BitConverter.ToSingle(data, 12);
        transform.position = new Vector3(position.x, position.y, transform.position.z);
    }
}
