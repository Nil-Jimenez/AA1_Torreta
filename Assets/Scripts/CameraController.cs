using UnityEngine;
using UnityEngine.InputSystem;


public class CameraController : MonoBehaviour
{
    InputSystem_Actions controls;
    [SerializeField] private Transform cam;
    [SerializeField] private Transform camPivot;
    [SerializeField] private float sensibilidadX;
    [SerializeField] private float sensibilidadY;
    [SerializeField] private float dist;
    [SerializeField]
    private LayerMask hitLayers;
    private float xCam;
    private float yCam;

    RaycastHit hit;

    private void Awake()
    {
        controls = new InputSystem_Actions();

    }
    private void OnEnable()
    {
        controls.Player.Enable();

    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {

        Vector2 input = controls.Player.Move.ReadValue<Vector2>();
        xCam += input.x * sensibilidadX * Time.deltaTime;
        yCam += input.y * sensibilidadY * Time.deltaTime;


        //yCam = Mathf.Clamp(yCam - input.y * sensibilidadY * Time.deltaTime, -30f, 60f);

        transform.rotation = Quaternion.Euler(yCam, xCam, 0f);


        cam.position = transform.position - transform.forward * dist;


        Ray ray = new Ray(camPivot.position, (cam.position - camPivot.position) * dist);


        if (Physics.Raycast(ray, out hit, dist, hitLayers))
        {
        
            cam.position = hit.point;
            Debug.DrawLine(ray.origin, hit.point, Color.green);

        }
        else
        {
            Debug.DrawRay(ray.origin, ray.direction * dist, Color.red);

        }


        cam.LookAt(transform.position);
    }
    
  

}
