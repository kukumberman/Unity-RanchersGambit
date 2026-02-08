using Game;
using UnityEngine;
using Root.Enums;
using Root.States;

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

        public bool OverrideInitialState => Application.isEditor ? _overrideInitialState : false;

        public StateType InitialState => _initialState;

        private void Awake()
        {
            _gameStart.InitialStateFunc = () =>
            {
                return new RanchersGambitInitializeState();
            };
        }
    }
}
