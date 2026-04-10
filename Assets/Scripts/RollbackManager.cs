using System.Collections.Generic;
using UnityEngine;

// 중앙 관리자: 스냅샷 저장, 롤백, 리플레이
public class RollbackManager : MonoBehaviour
{
    public static RollbackManager Instance { get; private set; }

    // 보관할 최대 스냅샷 수
    public int maxSnapshots = 300;
    private LinkedList<Snapshot> snapshots = new LinkedList<Snapshot>();

    private List<ISnapshotable> snapshotables = new List<ISnapshotable>();

    public int rollbackCount = 0;

    void Awake()
    {
        if (Instance == null) Instance = this;
    }

    public void RegisterSnapshotable(ISnapshotable s)
    {
        if (!snapshotables.Contains(s)) snapshotables.Add(s);
    }

    public void UnregisterSnapshotable(ISnapshotable s)
    {
        snapshotables.Remove(s);
    }

    // 틱 시작(선택적)
    public void OnTickStart(ulong tick) { }

    // 틱 시뮬레이션: 여기서 입력을 가져와서 각 엔티티의 FixedUpdate-like 로직을 호출
    public void SimulateTick(ulong tick)
    {
        // 1) 스냅샷 저장 (현재 상태)
        SaveSnapshot(tick);

        // 2) 각 엔티티의 시뮬레이션 진행: 실제 구현에서는 각 엔티티가 tick과 입력을 받아 업데이트
        // 예: SimplePlayer는 자체적으로 RollbackManager에 등록되어 Simulate(tick) 호출을 받도록 구성
        foreach (var s in snapshotables)
        {
            if (s is Player sp) sp.Simulate(tick);
        }
    }

    public void OnTickEnd(ulong tick) { PruneOldSnapshots(); }

    private void SaveSnapshot(ulong tick)
    {
        var snap = new Snapshot { tick = tick };
        foreach (var s in snapshotables)
        {
            // 엔티티마다 고유 ID가 있다고 가정(간단히 GetHashCode 사용, 실제론 명시적 ID 권장)
            int id = s.GetHashCode();
            var data = s.SerializeState();
            snap.entityStates[id] = data;
        }

        snapshots.AddLast(snap);
        if (snapshots.Count > maxSnapshots) snapshots.RemoveFirst();
    }

    private void PruneOldSnapshots()
    {
        while (snapshots.Count > maxSnapshots) snapshots.RemoveFirst();
    }

    // 롤백: targetTick으로 복원 후 targetTick부터 최신Tick까지 입력 재적용(리플레이)
    public void RollbackTo(ulong targetTick, InputBuffer inputBuffer)
    {
        // 가장 가까운 snapshot 찾기 (targetTick의 스냅샷이 존재하면 그걸 사용)
        LinkedListNode<Snapshot> node = snapshots.Last;
        while (node != null && node.Value.tick > targetTick) node = node.Previous;

        if (node == null)
        {
            Debug.LogWarning("No snapshot to rollback to.");
            return;
        }

        // 복원
        var snap = node.Value;
        foreach (var s in snapshotables)
        {
            int id = s.GetHashCode();
            if (snap.entityStates.TryGetValue(id, out var data))
            {
                s.DeserializeState(data);
            }
            else
            {
                Debug.LogWarning($"Snapshot missing entity {id}");
            }
        }

        // 리플레이: snapshot.tick+1 .. currentTick
        ulong from = snap.tick + 1;
        ulong to = DeterministicSimulator.Instance.currentTick;
        for (ulong t = from; t <= to; t++)
        {
            foreach (var s in snapshotables)
            {
                if (s is Player sp)
                {
                    var inp = inputBuffer.GetInput(t);
                    sp.ApplyInputAndSimulate(t, inp); // 입력을 주고 시뮬레이션(결정론적)
                }
            }
        }

        rollbackCount++;
    }
}
