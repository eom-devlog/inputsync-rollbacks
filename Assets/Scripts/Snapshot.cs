using System;
using System.Collections.Generic;
using UnityEngine;

// 각 엔티티는 Snapshotable 인터페이스를 구현
public interface ISnapshotable
{
    // 스냅샷 생성/복원: 간단히 바이트 배열 또는 가볍게 구조체로 표현
    byte[] SerializeState();
    void DeserializeState(byte[] data);
}

// 예: 플레이어 상태 (position + velocity) - 압축을 단순화하여 float -> 4바이트 사용
[Serializable]
public struct PlayerState
{
    public float x, y;
    public float vx, vy;
    public byte extraFlags; // 압축 가능한 작은 상태
}

// 스냅샷 컨테이너
[Serializable]
public class Snapshot
{
    public ulong tick;
    // 엔티티 ID -> serialized bytes
    public Dictionary<int, byte[]> entityStates = new Dictionary<int, byte[]>();
}
