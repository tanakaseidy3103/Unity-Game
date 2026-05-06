using UnityEngine;

#if FUSION_PRESENT
using Fusion;
#endif

// Nome do arquivo deve ser PlayerSpawner.cs
public class PlayerSpawner : MonoBehaviour
{
#if FUSION_PRESENT
    // Versão com Fusion (apenas compila se você definir o símbolo FUSION_PRESENT no PlayerSettings
    // ou instalar/definir corretamente o define da integração Fusion)
    public GameObject PlayerPrefab;
    public Transform[] SpawnPoints;

    // Se você quer callbacks, registre este componente no NetworkRunner:
    // runner.AddCallbacks(GetComponent<PlayerSpawner>());

    // Método público para ser chamado por um NetworkRunner/manager quando um player entrar
    public void OnPlayerJoined(NetworkRunner runner, PlayerRef player)
    {
        if (runner.IsServer)
        {
            Transform spawnPoint = SpawnPoints[player.RawEncoded % SpawnPoints.Length];
            runner.Spawn(PlayerPrefab, spawnPoint.position, spawnPoint.rotation, player);
        }
    }
#else
    // Fallback que garante que o script compila sem Fusion
    public GameObject PlayerPrefab;
    public Transform[] SpawnPoints;

    void Awake()
    {
        Debug.LogWarning("Fusion não detectado: PlayerSpawner funcionando em modo stub. Instale Photon Fusion para multiplayer.");
    }

    // Método não referenciado — apenas para facilitar testes locais
    public void SpawnLocally(int index = 0)
    {
        if (PlayerPrefab == null || SpawnPoints == null || SpawnPoints.Length == 0) return;
        int idx = Mathf.Clamp(index, 0, SpawnPoints.Length - 1);
        Instantiate(PlayerPrefab, SpawnPoints[idx].position, SpawnPoints[idx].rotation);
    }
#endif
}
