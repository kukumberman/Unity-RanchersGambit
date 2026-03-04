using Game;
using Root.Enums;
using Root.States;
using UnityEngine;

namespace Root
{
    public sealed class RanchersGambitStartBehaviour : MonoBehaviour
    {
        [SerializeField]
        private GameStartBehaviour _gameStart;

        [SerializeField]
        private bool _overrideInitialState;

        [SerializeField]
        private StateType _initialState;

        [SerializeField]
        private bool _overrideInitialSeed;

        [SerializeField]
        private int _initialSeed;

        [SerializeField]
        private GameTableConfigProviderMono _configProviderDev;

        [SerializeField]
        private GameTableConfigProviderMono _configProviderProd;

        public bool UseWorldSpaceCanvas;

        public bool OverrideInitialState => Application.isEditor ? _overrideInitialState : false;

        public StateType InitialState => _initialState;

        public bool OverrideInitialSeed => Application.isEditor ? _overrideInitialSeed : false;

        public int InitialSeed => _initialSeed;

        public GameTableConfig GameTableConfig =>
            (Application.isEditor ? _configProviderDev : _configProviderProd).Config;

        private void Awake()
        {
            _gameStart.InitialStateFunc = () =>
            {
                return new RanchersGambitInitializeState();
            };
        }
    }
}
