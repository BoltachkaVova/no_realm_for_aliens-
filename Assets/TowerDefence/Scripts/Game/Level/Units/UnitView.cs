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

        private const string AttackAnimation = "attak";
        private const string AttackEvent = "attack";

        private const string IdleAnimation = "idle";
        private const string WalkAnimation = "walk";

        private const string HitAnimation = "take_damage";
        private const string DeathAnimation = "death";

        [SerializeField] private SkeletonAnimation skeleton;

        private string _current;

        private Action _hit;

        public void Subscribe(Action onHit)
        {
            _hit = onHit;
            skeleton.AnimationState.Event += OnAnimationEvent;
        }

        public void Unsubscribe()
        {
            _hit = null;

            var state = skeleton.AnimationState;
            if (state == null) return;

            state.Event -= OnAnimationEvent;
        }

        private void OnAnimationEvent(Spine.TrackEntry entry, Spine.Event e)
        {
            if (e.Data.Name == AttackEvent)
                _hit?.Invoke();
        }

        public void SetSkin(string skin)
        {
            skeleton.Initialize(false);
            skeleton.AnimationState.ClearTracks();
            skeleton.Skeleton.SetSkin(skin);
            skeleton.Skeleton.SetToSetupPose();
            skeleton.UpdateTiming = UpdateTiming.ManualUpdate;
            
            _current = null;
        }

        public void PlayIdle() => Play(IdleAnimation);
        public void PlayWalk() => Play(WalkAnimation);
        
        public void Tick(float deltaTime) => skeleton.Update(deltaTime);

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
        
        public void LookAt(float direction)
        {
            if (direction == 0f) return;
            skeleton.Skeleton.ScaleX = direction > 0f ? 1f : -1f;
        }

        public void PlayAttack(float interval)
        {
            var state = skeleton.AnimationState;
            var entry = state.SetAnimation(MainTrack, AttackAnimation, false);
            entry.TimeScale = Mathf.Max(1f, entry.Animation.Duration / interval);

            state.AddAnimation(MainTrack, IdleAnimation, true, 0f);
            _current = IdleAnimation;
        }
    }
}