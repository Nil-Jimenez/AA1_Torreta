using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class TurretController : MonoBehaviour
{
    private InputSystem_Actions input;

    [SerializeField] private Transform baseRotation;
    [SerializeField] private Transform canoRotation;
    [SerializeField] private float Sensibilitat;

    private float cursorX = 90;
    private float cursorY;

    [SerializeField] private GameObject balaPrefab;
    [SerializeField] private Transform boquilla;
    [SerializeField] private Transform boquilla2;
    [SerializeField] private float fuerzaDisparo = 20f;
    [SerializeField] private AudioSource laser;


    private void Awake()
    {
        input = new InputSystem_Actions();

    }
    private void OnEnable()
    {
        input.Enable();

    }

    void Start()
    {
        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;
    }

    void Update()
    {
        Vector2 CursorPosition = Mouse.current.delta.ReadValue();
    
        cursorX += CursorPosition.x * Sensibilitat;
        cursorY -= CursorPosition.y * Sensibilitat;

        //limitar angulos de giro
        cursorY = Mathf.Clamp(cursorY, -90, 40);
        cursorX = Mathf.Clamp(cursorX, -0, 180);

        //aplicar la rotacion a la base y el torso
        baseRotation.localEulerAngles = new Vector2(0f, cursorX);
        canoRotation.localEulerAngles = new Vector2(cursorY, 0f);

        if (input.Player.Jump.WasPressedThisFrame())
        {
            Disparo();
        }

        
    }


    private void Disparo()
    {
        if (laser != null) laser.Play();

        //spawnar las balas 
        GameObject bala = Instantiate(balaPrefab, boquilla.position, boquilla.rotation);
        GameObject bala2 = Instantiate(balaPrefab, boquilla2.position, boquilla2.rotation);


        //leer rigidbody y aplicar fuerza de disparo
        Rigidbody rb = bala.GetComponent<Rigidbody>();
        Rigidbody rb2 = bala2.GetComponent<Rigidbody>();

        rb.AddForce(boquilla.forward * fuerzaDisparo, ForceMode.Impulse);
        rb2.AddForce(boquilla.forward * fuerzaDisparo, ForceMode.Impulse);

        Destroy(bala, 3);
        Destroy(bala2, 3);
    }

    private void OnDisable()
    {
        input.Disable();
    }
}
