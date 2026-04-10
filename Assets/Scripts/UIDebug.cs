using UnityEngine;

public class UIDebug : MonoBehaviour
{
    void OnGUI()
    {
        if (RollbackManager.Instance == null || DeterministicSimulator.Instance == null) return;

        GUILayout.BeginArea(new Rect(10, 10, 300, 200), GUI.skin.box);
        GUILayout.Label($"Tick: {DeterministicSimulator.Instance.currentTick}");

        var snapshots = RollbackManager.Instance == null ? "0" : RollbackManager.Instance.GetType().Name;
        GUILayout.Label($"Saved snapshots: {snapshots}");
        GUILayout.Label($"Rollback count: {RollbackManager.Instance.rollbackCount}");
        if (GUILayout.Button("Force Rollback 30 ticks"))
        {
            var inputBuf = FindObjectOfType<InputBuffer>();
            ulong target = DeterministicSimulator.Instance.currentTick > 30 ? DeterministicSimulator.Instance.currentTick - 30 : 0;
            RollbackManager.Instance.RollbackTo(target, inputBuf);
        }
        GUILayout.EndArea();
    }
}
