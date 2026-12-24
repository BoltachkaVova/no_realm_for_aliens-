using TowerDefence.Scripts.Game.Level.Altars;
using TowerDefence.Scripts.Game.Level.Base;
using UnityEngine;

namespace TowerDefence.Scripts.Game.Level.Cells
{
    public class AltarCell : BaseCell
    {
        [SerializeField] private SpriteRenderer cellIcon;
        
        public Altar Altar { get; private set; }
        
        public void SetupIcon(Sprite icon) =>  cellIcon.sprite = icon;

        public void SetAltar(Altar altar)
        {
            Altar = altar;
            cellIcon.enabled = false;
        }

        public void RemoveAltar()
        {
            Altar = null;
            cellIcon.enabled = true;
        }

        public override void ReturnToPool()
        {
            RemoveAltar();
            base.ReturnToPool();
        }
    }
}