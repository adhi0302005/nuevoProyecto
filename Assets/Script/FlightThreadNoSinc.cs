using UnityEngine;
using System.Collections.Generic;
using UnityEngine.InputSystem;
using UnityEngine.XR.Interaction.Toolkit.AffordanceSystem.Theme.Primitives;
using System.Threading;
using Unity.VisualScripting;
using System.IO;

public class FlightThreadNoSinc : MonoBehaviour {
    public float speed = 50f;
    public float rotationSpeed = 100f;
    public Transform cameraTransform;
    public Vector2 movementInput;

    //control de iteraciones
    public int turbulenceIterations = 1000000;


    // lista e vectores de posicion calculado
    private List<Vector3> turbulenceForces = new List<Vector3>();

    //Variables para manipular el hilo secundario
    private Thread turbulenceThread; // instancia del hilo secundario
    private bool isTurbulenceRunning = false; // bandera para saber si sigue el calculo
    private bool stopTurbulenceThread = false; // bandera para saber si el hilo  termino
    private float capturedTime; // variable para alamcenar el tiempo transcurrido

    //Bandera de control sobre lectura
    public bool read = false;
    // ruta de almacenamiento de archivo
    string filepath;


    //metodo pra mover la nave
    public void OnMovement(InputValue Value) {
        movementInput = Value.Get<Vector2>();
    }


    void Start() 
    {
        filepath = Application.dataPath + "/TurbulenceData.txt";
        Debug.Log("Ruta al archivo:" + filepath);
    }

    // Update is called once per frame
    void Update() {
        if (cameraTransform == null) {
            Debug.LogError("No hay camara asignada");
            return;
        }
        // ACTIVIDAD 1: procesos en hilo secundario

        //tiempo transcurrido
        capturedTime = Time.time;

        //proceso pesado en hilo secundario
        if (!isTurbulenceRunning) {
            isTurbulenceRunning = true;
            stopTurbulenceThread = false;

            turbulenceThread = new Thread(() =>
            SimulateTurbulence(capturedTime));
            turbulenceThread.Start();
        }


        //mover la nave de forma lineal
        Vector3 moveDirection = cameraTransform.forward * movementInput.y * speed * Time.deltaTime;
        this.transform.position += moveDirection;

        // mover la nave en rotacion
        float yaw = movementInput.x * rotationSpeed * Time.deltaTime;
        this.transform.Rotate(0, yaw, 0);
    }

    public void SimulateTurbulence(float time) {
        turbulenceForces.Clear();
        //repeticiones
        for (int i = 0; i < turbulenceIterations; i++) {
            // verificar si se debe detener el hilo
            if (stopTurbulenceThread) {
                break;
            }
            Vector3 force = new Vector3(
                Mathf.PerlinNoise(i * 0.001f, time) * 2 - 1,
                Mathf.PerlinNoise(i * 0.002f, time) * 2 - 1,
                Mathf.PerlinNoise(i * 0.003f, time) * 2 - 1
                );
            turbulenceForces.Add(force);
        }

        //señal en consola de inicio del hilo
        Debug.Log("iniciando simulacion de turbulencia");
        //Simulacion completa
        isTurbulenceRunning = false;
    }
    private void OnDestroy() {
        // indicar el cierre de hilo secundario
        stopTurbulenceThread = true;

        //verificamos si el hilo existe y se esta ejecutando
        if (turbulenceForces != null && turbulenceThread.IsAlive) {
            //lo unimos al hilo principal y cerramos ejecucion
            turbulenceThread.Join();
        }

    }
}
