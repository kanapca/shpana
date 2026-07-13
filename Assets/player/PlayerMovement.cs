using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    public InputActionAsset InputActions;

    private InputAction m_moveAction;
    private InputAction m_lookAction;
    private InputAction m_jumpAction;
    private InputAction m_menuAction;

    private Vector2 m_moveAmt;
    private Vector2 m_lookAmt;
    private Rigidbody m_rigidbody;
    private Collider m_collider;

    public float walkSpeed = 5;
    public float rotateSpeed = 5;
    public float jumpSpeed = 5;
    private bool onGround = false;

    public GameObject menuObj;

    private void OnEnable(){
        InputActions.FindActionMap("Player").Enable();
    }

    private void OnDisable(){
        InputActions.FindActionMap("Player").Disable();
    }

    private void Awake(){
        m_moveAction = InputSystem.actions.FindAction("Move");
        m_lookAction = InputSystem.actions.FindAction("Look");
        m_menuAction = InputSystem.actions.FindAction("menu");
        m_jumpAction = InputSystem.actions.FindAction("Jump");

        m_rigidbody = GetComponent<Rigidbody>();
        m_collider = GetComponent<Collider>();

        var rebinds = PlayerPrefs.GetString("rebinds");
        if(!string.IsNullOrEmpty(rebinds)){
            InputActions.LoadBindingOverridesFromJson(rebinds);
        }
    }

    private void Update(){
        m_moveAmt = m_moveAction.ReadValue<Vector2>();
        m_lookAmt = m_lookAction.ReadValue<Vector2>();

        if(m_jumpAction.WasPressedThisFrame()){
            
            Jump();
        }

        if(m_menuAction.WasPressedThisFrame()){
            Menu();
        }
    }

    public void Menu(){
        if(menuObj.activeInHierarchy){
            menuObj.SetActive(false);
        }
        else{
            menuObj.SetActive(true);
        }
    }

    public void Jump(){
        
        if(onGround == true){
            m_rigidbody.AddForceAtPosition(new Vector3(0, 5f, 0), Vector3.up, ForceMode.Impulse);
        }
        
    }

    private void OnCollisionStay(Collision collision){
        if(collision.gameObject.CompareTag("terrain")){
            onGround = true;
        }

    }

    private void OnCollisionExit(Collision collision)
    {
        if (collision.gameObject.CompareTag("terrain"))
        {
            onGround = false;
        }
    }

    private void FixedUpdate(){
        Walking();
        Rotating();
    }

    private void Walking(){
        m_rigidbody.MovePosition(m_rigidbody.position + transform.forward * m_moveAmt.y * walkSpeed * Time.deltaTime + 
        transform.right * m_moveAmt.x * walkSpeed * Time.deltaTime);

    }

    private void Rotating(){
            float rotationAmmount = m_lookAmt.x * rotateSpeed * Time.deltaTime;
            Quaternion deltaRotation = Quaternion.Euler(0, rotationAmmount, 0);
            m_rigidbody.MoveRotation(m_rigidbody.rotation * deltaRotation);   
    }
}
