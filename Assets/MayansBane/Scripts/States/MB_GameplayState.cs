using Game.Managers;
using Game.States;
using Injection;
using MayansBane.UI;

namespace MayansBane.States
{
    public sealed class MB_GameplayState : GameState
    {
        [Inject]
        private HudManager _hudManager;

        public override void Initialize()
        {
            _hudManager.ShowAdditional<MB_GameplayHudMediator>();
        }

        public override void Dispose()
        {
            _hudManager.HideAdditional<MB_GameplayHudMediator>();
        }
    }
}
