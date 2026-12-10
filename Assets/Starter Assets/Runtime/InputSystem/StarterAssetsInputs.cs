using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

namespace StarterAssets
{
	public class StarterAssetsInputs : MonoBehaviour
	{
		[Header("Character Input Values")]
		public Vector2 move;
		public Vector2 look;
		public int weaponSwitch;
		public bool aim;
		public bool attack;
		public bool jump;
		public bool sprint;
		public bool dodge;
		public bool interact;
		public bool toggleInventory;

        [Header("Movement Settings")]
		public bool analogMovement;

		[Header("Mouse Cursor Settings")]
		public bool cursorLocked = true;
		public bool cursorInputForLook = true;

#if ENABLE_INPUT_SYSTEM
		public void OnMove(InputValue value)
		{
			MoveInput(value.Get<Vector2>());
		}

		public void OnLook(InputValue value)
		{
			if(cursorInputForLook)
			{
				LookInput(value.Get<Vector2>());
			}
		}
		public void OnWeaponSwitch(InputValue value)
		{
			WeaponSwitchInput(value.Get<float>());
		}

		public void OnJump(InputValue value)
		{
			JumpInput(value.isPressed);
		}

		public void OnSprint(InputValue value)
		{
			SprintInput(value.isPressed);
		}
		public void OnAim(InputValue value)
		{
			AimInput(value.isPressed);
		}
        public void OnAttack(InputValue value)
        {
            AttackInput(value.isPressed);
        }
		public void OnDodge(InputValue value)
		{
			DodgeInput(value.isPressed);
		}
		public void OnInteract(InputValue value)
        {
            InteractInput(value.isPressed);
        }
        public void OnToggleInventory(InputValue value)
        {
            ToggleInventoryInput(value.isPressed);
        }
#endif


        public void MoveInput(Vector2 newMoveDirection)
		{
			move = newMoveDirection;
		} 

		public void LookInput(Vector2 newLookDirection)
		{
			look = newLookDirection;
		}
		public void WeaponSwitchInput(float newWeaponSlot)
		{
			if(newWeaponSlot > 0)
				weaponSwitch = Mathf.RoundToInt(newWeaponSlot);
		}
		public void JumpInput(bool newJumpState)
		{
			jump = newJumpState;
		}

		public void SprintInput(bool newSprintState)
		{
			sprint = newSprintState;
		}
		public void AimInput(bool newAimState)
		{
			aim = newAimState;
		}
		public void AttackInput(bool newAttackState)
		{
			attack = newAttackState;
		}
		public void DodgeInput(bool newDodgeState)
		{
			dodge = newDodgeState;
		}
        public void InteractInput(bool newInteractState)
        {
            interact = newInteractState;
        }
        public void ToggleInventoryInput(bool newToggleInventoryState)
        {
            toggleInventory = newToggleInventoryState;
        }
        private void OnApplicationFocus(bool hasFocus)
		{
			SetCursorState(cursorLocked);
		}

		private void SetCursorState(bool newState)
		{
			Cursor.lockState = newState ? CursorLockMode.Confined : CursorLockMode.None;
		}
	}
	
}