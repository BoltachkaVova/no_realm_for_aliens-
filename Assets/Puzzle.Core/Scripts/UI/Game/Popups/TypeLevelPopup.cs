using Cysharp.Threading.Tasks;
using Puzzle.Core.Scripts.UI.Base.Popup;

namespace Puzzle.Core.Scripts.UI.Game.Popups
{
    public class TypeLevelPopup : BasePopup
    {
        public override void Construct(params object[] objects)
        { }
        public override async void Open()
        {
            base.Open();
            await UniTask.WaitForSeconds(2); // todo animation
            Close();
        }
    }
}