using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class GunController : MonoBehaviour
{
    private InputSystem_Actions input;
    [SerializeField] private Transform baseRotation;
    [SerializeField] private Transform canoRotation;

    [SerializeField] private float Sensibilitat;
    [SerializeField] private float minAngl;
    [SerializeField] private float maxAngl;

    private float cursorX;
    private float cursorY;


    [SerializeField] private GameObject balaPrefab;
    [SerializeField] private Transform boquilla;
    [SerializeField] private float fuerzaDisparo = 20f;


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
        cursorX = cursorX - CursorPosition.x * Sensibilitat;
        cursorY = cursorY - CursorPosition.y * Sensibilitat;

        //mathf clamp dona un un numero entre un rang, es el limit per el gir del cano adal i abaix
        cursorY = Mathf.Clamp(cursorY, minAngl, maxAngl);
        cursorX = Mathf.Clamp(cursorX, -60, 60);

        //es modifiquen les rotacions de la base i el cano cambiant la y per el cursorY i la z per el cursorY
        baseRotation.localEulerAngles = new Vector3(0f, cursorX, 0f);
        canoRotation.localEulerAngles = new Vector3(0f, 0f, cursorY);

        if (input.Player.Jump.WasPressedThisFrame())
        {
            Disparo();
        }


    }


    private void Disparo()
    {
        //es fa un clon del prefab bala, a la posicio i rotacio de la boquilla
        GameObject bala = Instantiate(balaPrefab, boquilla.position, boquilla.rotation);

        //s'agafa el rigidbody del fill (ja que l'objecta pare es el que es fa servir per rotar la bala)
        Rigidbody rb = bala.GetComponentInChildren<Rigidbody>();

        //s'aplica un addforce de tipus impulse cap endavant amb una velocitat personalitzada
        rb.AddForce(boquilla.forward * fuerzaDisparo, ForceMode.Impulse);

        Destroy(bala, 3);
    }

    private void OnDisable()
    {
        input.Disable();
    }
}
