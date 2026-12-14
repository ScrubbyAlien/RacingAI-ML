using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerSteering : MonoBehaviour
{
    [SerializeField] CarLogic car;
    [SerializeField] InputActionReference accelerationAction;
    [SerializeField] InputActionReference decelerationAction;
    [SerializeField] InputActionReference movementAction;
    private void Update()
    {
        if (accelerationAction.action.IsPressed())
        {
            car.SetAccelerate(accelerationAction.action.IsPressed());
        }

        if (decelerationAction.action.IsPressed())
        {
            car.SetBrake(decelerationAction.action.IsPressed());
        }

        float direction = movementAction.action.ReadValue<float>();
        car.Turn(direction);
    }

    private void OnEnable()
    {
        accelerationAction.action.Enable();
        decelerationAction.action.Enable();
        movementAction.action.Enable();
    }

    private void OnDisable()
    {
        accelerationAction.action.Disable();
        decelerationAction.action.Disable();
        movementAction.action.Disable();
    }
}
