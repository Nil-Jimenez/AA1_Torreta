using UnityEngine;
using UnityEngine.InputSystem;


public class CameraController : MonoBehaviour
{
    private InputSystem_Actions controls;
    [SerializeField] private Transform cam;
    [SerializeField] private Transform camPivot;
    [SerializeField] private float sensibilidadX;
    [SerializeField] private float sensibilidadY;
    [SerializeField] private float dist;
    [SerializeField] private LayerMask hitLayers;
    
    private float xCam = 90;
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
   

    void Update()
    {
        //lectura de input y calculo de rotacion
        Vector2 input = controls.Player.Move.ReadValue<Vector2>();
        xCam -= input.x * sensibilidadX * Time.deltaTime;
        yCam += input.y * sensibilidadY * Time.deltaTime;

        transform.eulerAngles = new Vector3(yCam, xCam, 0f);

        //posicionar la camara detres del pivot segun la rotacion y distancia
        cam.position = transform.position - transform.forward * dist;
        cam.LookAt(transform.position);


        Ray ray = new Ray(camPivot.position, (cam.position - camPivot.position));

        //si hay obstaculo coloca la camara en el punto de impacto
        if (Physics.Raycast(ray, out hit, dist, hitLayers))
        {
        
            cam.position = hit.point;
            Debug.DrawLine(ray.origin, hit.point, Color.green);

        }
        else
        {
            Debug.DrawRay(ray.origin, ray.direction * dist, Color.red);

        }


    }
    
  

}
