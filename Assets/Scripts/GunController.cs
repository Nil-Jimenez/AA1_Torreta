using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class GunController : MonoBehaviour
{
    private InputSystem_Actions input;
    [SerializeField] private Transform baseRotation;
    [SerializeField] private Transform canoRotation;
    [SerializeField] private float Sensibilitat;

    private float cursorX;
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
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;
    }

    // Update is called once per frame
    void Update()
    {
        //vector 3 de la posicio actual del ratoli
        Vector3 CursorPosition = Mouse.current.delta.ReadValue();
    
        //posicio x i y del cursor
        cursorX += CursorPosition.x * Sensibilitat;
        cursorY -= CursorPosition.y * Sensibilitat;

        //mathf clamp dona un un numero entre un rang, es el limit per el gir del cano adal i abaix
        cursorY = Mathf.Clamp(cursorY, -90, 40);
        cursorX = Mathf.Clamp(cursorX, -0, 180);

        //es modifiquen les rotacions de la base i el cano cambiant la y per el cursorY i la z per el cursorY
        baseRotation.localEulerAngles = new Vector3(0f, cursorX, 0f);
        canoRotation.localEulerAngles = new Vector3(cursorY, 0f, 0f);

        if (input.Player.Jump.WasPressedThisFrame())
        {
            Disparo();
        }


    }


    private void Disparo()
    {
        if (laser != null) laser.Play();
        //es fa un clon del prefab bala, a la posicio i rotacio de la boquilla
        GameObject bala = Instantiate(balaPrefab, boquilla.position, boquilla.rotation);
        GameObject bala2 = Instantiate(balaPrefab, boquilla2.position, boquilla2.rotation);

        //s'agafa el rigidbody del fill (ja que l'objecta pare es el que es fa servir per rotar la bala)
        Rigidbody rb = bala.GetComponentInChildren<Rigidbody>();
        Rigidbody rb2 = bala2.GetComponentInChildren<Rigidbody>();

        //s'aplica un addforce de tipus impulse cap endavant amb una velocitat personalitzada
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
