using TowerDefence.Scripts.Game.Level.Base;
using UnityEngine;

namespace TowerDefence.Scripts.Game.Level.Cells
{
    public class AltarCell : BaseCell
    {
        [SerializeField] private SpriteRenderer cellIcon;
        
        public void SetupIcon(Sprite icon) =>  cellIcon.sprite = icon;
    }
}