using Core;
using UnityEngine;

namespace _Project.Scripts.Player.Movement
{
    public class PlayerMoveState : BaseState<PlayerContext>
    {
        private Vector3 _currentVelocity;

        public PlayerMoveState(PlayerContext context) : base(context)
        {
        }

        public override void LateUpdate()
        {
        }

        public override void Enter()
        {
            Context.PlayerAnimator.Play(AnimationHashes.Walk);
            Context.InputManager.JumpPressed += Context.Controller.JumpPressed;
        }

        public override void Update()
        {
            if (Context.InputManager.MoveInput.x == 0f) Context.Controller.ChangeState(Context.Controller.IdleState);
        }

        public override void FixedUpdate()
        {
            if (Context.InputManager.MoveInput.x < 0f)
                Context.Controller.transform.rotation = Quaternion.Euler(0f, 0f, 0f);
            if (Context.InputManager.MoveInput.x > 0f)
                Context.Controller.transform.rotation = Quaternion.Euler(0f, 180f, 0f);

            var targetSpeedX = Context.InputManager.MoveInput.x * Context.Controller.MovementData.WalkSpeed;
            var accelRate = Mathf.Abs(Context.InputManager.MoveInput.x) > 0f
                ? Context.Controller.MovementData.Acceleration
                : Context.Controller.MovementData.Deceleration;

            var newVelocityX = Mathf.MoveTowards(
                Context.Rb.linearVelocity.x,
                targetSpeedX,
                accelRate * Time.fixedDeltaTime
            );

            Context.Rb.linearVelocity = new Vector2(newVelocityX, Context.Rb.linearVelocity.y);
        }

        public override void Exit()
        {
            Context.InputManager.JumpPressed -= Context.Controller.JumpPressed;
        }
    }
}