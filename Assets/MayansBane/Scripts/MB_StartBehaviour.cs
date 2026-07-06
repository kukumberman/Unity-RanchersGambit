using Game;
using MayansBane.Enums;
using MayansBane.States;
using UnityEngine;

namespace MayansBane
{
    public sealed class MB_StartBehaviour : MonoBehaviour
    {
        [SerializeField]
        private GameStartBehaviour _gameStart;

        [SerializeField]
        private bool _overrideInitialState;

        [SerializeField]
        private MB_StateType _initialState;

        public bool OverrideInitialState => Application.isEditor ? _overrideInitialState : false;

        public MB_StateType InitialState => _initialState;

        private void Awake()
        {
            _gameStart.InitialStateFunc = () =>
            {
                return new MB_InitializeState();
            };
        }
    }
}
