using System;
using Spine.Unity;
using UnityEngine;

namespace TowerDefence.Scripts.Game.Level.Units
{
    [Serializable]
    public class UnitView
    {
        private const int MainTrack = 0;
        private const int HitTrack = 1;
        
        private const string IdleAnimation = "idle";
        private const string WalkAnimation = "walk";
        
        private const string HitAnimation = "take_damage";
        private const string DeathAnimation = "death";

        [SerializeField] private SkeletonAnimation skeleton;

        private string _current;

        public void SetSkin(string skin)
        {
            skeleton.Initialize(false);
            skeleton.AnimationState.ClearTracks();
            skeleton.Skeleton.SetSkin(skin);
            skeleton.Skeleton.SetToSetupPose();
            _current = null;
        }

        public void PlayIdle() => Play(IdleAnimation);
        public void PlayWalk() => Play(WalkAnimation);

        private void Play(string animation)
        {
            if (_current == animation) return;

            _current = animation;
            skeleton.AnimationState.SetAnimation(0, animation, true);
        }
        
        public void PlayHit()
        {
            skeleton.AnimationState.SetAnimation(HitTrack, HitAnimation, false);
            skeleton.AnimationState.AddEmptyAnimation(HitTrack, 0.1f, 0f);
        }

        public float PlayDeath()
        {
            skeleton.AnimationState.ClearTrack(HitTrack);
            _current = DeathAnimation;
            return skeleton.AnimationState
                .SetAnimation(MainTrack, DeathAnimation, false)
                .Animation.Duration;
        }
    }
}