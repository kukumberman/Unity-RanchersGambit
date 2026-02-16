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
        private GameTableConfig _gameTableConfig;

        public bool OverrideInitialState => Application.isEditor ? _overrideInitialState : false;

        public StateType InitialState => _initialState;

        public bool OverrideInitialSeed => Application.isEditor ? _overrideInitialSeed : false;

        public int InitialSeed => _initialSeed;

        public GameTableConfig GameTableConfig => _gameTableConfig;

        private void Awake()
        {
            _gameStart.InitialStateFunc = () =>
            {
                return new RanchersGambitInitializeState();
            };
        }
    }
}
