using UnityEngine;

public sealed class GameTableConfigProviderMono : MonoBehaviour
{
    [SerializeField]
    private GameTableConfig _config;

    public GameTableConfig Config => _config;
}
