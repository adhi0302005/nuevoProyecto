using UnityEngine;
using System.Collections.Generic;
using UnityEngine.InputSystem;
using UnityEngine.XR.Interaction.Toolkit.AffordanceSystem.Theme.Primitives;

public class Flight : MonoBehaviour
{
    public float speed = 50f;
    public float rotationSpeed = 100f;
    public Transform cameraTransform;
    public Vector2 movementInput;

    //control de iteraciones
    public int turbulenceIterations = 1000000;

    //Lista de
    // lista e vectores de posicion calculado
    private List<Vector3> turbulenceForces = new List<Vector3>();

    //metodo pra mover la nave
    public void OnMovement(InputValue Value) 
    {
        movementInput = Value.Get<Vector2>();
    }


    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (cameraTransform == null) 
        {
            Debug.LogError("No hay camara asignada");
            return;        
        }
        // ACTIVIDAD 1: procesos pesados que consume recursos
        SimulateTurbulence();

        //mover la nave de forma lineal
        Vector3 moveDirection = cameraTransform.forward * movementInput.y * speed * Time.deltaTime;
        this.transform.position += moveDirection;

        // mover la nave en rotacion
        float yaw = movementInput.x * rotationSpeed * Time.deltaTime; 
        this.transform.Rotate(0,yaw,0);
    }

    public void SimulateTurbulence() 
    {
        turbulenceForces.Clear();
        //repeticiones
        for (int i = 0; i < turbulenceIterations; i++)
        {
            Vector3 force = new Vector3(
                Mathf.PerlinNoise(i * 0.001f, Time.time)*2-1,
                Mathf.PerlinNoise(i * 0.002f, Time.time)*2 -1,
                Mathf.PerlinNoise(i * 0.003f, Time.time) * 2 - 1
                );
            turbulenceForces.Add(force);
        }
    }
}
