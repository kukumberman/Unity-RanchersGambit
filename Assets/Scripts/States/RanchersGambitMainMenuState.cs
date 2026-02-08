using Game.Managers;
using Game.States;
using Injection;
using Root.UI;

namespace Root.States
{
    public sealed class RanchersGambitMainMenuState : GameState
    {
        [Inject]
        private HudManager _hudManager;

        public override void Initialize()
        {
            _hudManager.ShowAdditional<MainMenuHudMediator>();
        }

        public override void Dispose()
        {
            _hudManager.HideAdditional<MainMenuHudMediator>();
        }
    }
}
