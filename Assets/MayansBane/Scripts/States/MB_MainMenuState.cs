using Game.Managers;
using Game.States;
using Injection;
using MayansBane.UI;

namespace MayansBane.States
{
    public sealed class MB_MainMenuState : GameState
    {
        [Inject]
        private HudManager _hudManager;

        public override void Initialize()
        {
            _hudManager.ShowAdditional<MB_MainMenuHudMediator>();
        }

        public override void Dispose()
        {
            _hudManager.HideAdditional<MB_MainMenuHudMediator>();
        }
    }
}
