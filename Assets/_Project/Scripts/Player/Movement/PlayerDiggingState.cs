using Core;
using UnityEngine;

namespace _Project.Scripts.Player.Movement
{
    public class PlayerDiggingState : BaseState<PlayerContext>
    {
        public PlayerDiggingState(PlayerContext context) : base(context)
        {
        }

        public override void Enter()
        {
            Context.Rb.linearVelocity = new Vector3(0f, 0f, 0f);
            if (!Context.Controller.isGrounded)
            {
                Context.Controller.ChangeState(Context.Controller.IdleState);
                return;
            }

            Context.PlayerAnimator.Play(AnimationHashes.Dig, 0, 0f);
        }

        public override void Exit()
        {
        }

        public override void LateUpdate()
        {
        }

        public override void Update()
        {
            var stateInfo = Context.PlayerAnimator.GetCurrentAnimatorStateInfo(0);
            if (stateInfo.shortNameHash == AnimationHashes.Dig && stateInfo.normalizedTime >= 1f)
                Context.Controller.ChangeState(Context.Controller.IdleState);
        }

        public override void FixedUpdate()
        {
        }
    }
}