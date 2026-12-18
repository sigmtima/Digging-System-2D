using Core;
using UnityEngine;

namespace _Project.Scripts.Player.Movement
{
    public class PlayerJumpState : BaseState<PlayerContext>
    {
        public PlayerJumpState(PlayerContext context) : base(context)
        {
        }

        public override void Enter()
        {
            Debug.Log("Прыжок");
            Context.PlayerAnimator.Play(AnimationHashes.Jump);
            Context.Rb.AddForce(Vector2.up * Context.Controller.MovementData.JumpData.JumpForce, ForceMode2D.Impulse);
        }

        public override void Exit()
        {
        }

        public override void Update()
        {
        }

        public override void FixedUpdate()
        {
            if (Context.Controller.isGrounded) Context.Controller.ChangeState(Context.Controller.MoveState);
        }

        public override void LateUpdate()
        {
        }
    }
}