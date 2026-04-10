using System.Collections.Generic;
using UnityEngine;

// 단순 입력 구조체 (예: 좌우 이동, 점프)
[System.Serializable]
public struct PlayerInput
{
    public float moveX;
    public bool jump;

    public static PlayerInput Zero => new PlayerInput { moveX = 0f, jump = false };
}

public class InputBuffer : MonoBehaviour
{
    // 틱 -> 입력
    private Dictionary<ulong, PlayerInput> inputMap = new Dictionary<ulong, PlayerInput>();

    // 로컬에서 수집한 입력을 현재 틱에 붙여넣기
    public void StoreLocalInput(ulong tick, PlayerInput input)
    {
        inputMap[tick] = input;
    }

    // 원격에서 도착한 입력 (네트워크로부터)
    public void StoreRemoteInput(ulong tick, PlayerInput input)
    {
        inputMap[tick] = input;
    }

    public PlayerInput GetInput(ulong tick)
    {
        if (inputMap.TryGetValue(tick, out var inp)) return inp;
        return PlayerInput.Zero; // 디폴트: 무입력(또는 예측 로직 추가)
    }

    public bool HasInput(ulong tick)
    {
        return inputMap.ContainsKey(tick);
    }

    // 오래된 틱 제거 (메모리 관리)
    public void PruneBefore(ulong tick)
    {
        var keys = new List<ulong>(inputMap.Keys);
        foreach (var k in keys)
            if (k < tick) inputMap.Remove(k);
    }
}
