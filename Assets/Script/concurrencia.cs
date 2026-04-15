using UnityEngine;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

public class concurrencia : MonoBehaviour {
    [Header("Activa los metodos")]
    public bool useSincrono;
    public bool useThread;
    public bool useTask;
    public bool useCuroutine;

    [Header("Esfera a mover")]
    public Transform sincronoSphere;
    public Transform threadSphere;
    public Transform taskSphere;
    public Transform coroutineSphere;
    public Transform mainCube;

    // acciones a ejecutar como hilo secundario

    private Queue<Action> mainThreadActions = new Queue<Action>();

    void Start() {
        if (useSincrono) MoveSincrono();
        if (useThread) MoveWithSincrono();
        if (useTask) MoveWithTask();
        if (useCuroutine) MoveWithCoroutine();

    }

    // Update is called once per frame
    void Update() { //Siempre gira el cubo de referencia
        mainCube.Rotate(Vector3.up, 50 * Time.deltaTime);

        //ejecuta las acciones en el hilo principal
        lock (mainThreadActions) {
            while (mainThreadActions.Count > 0) {
                mainThreadActions.Dequeue().Invoke();
            }
        }
    }
    //Metodos de herramientas de concurrencia
    void MoveSincrono() {
        for (int i = 0; i <= 100; i++) {
            sincronoSphere.position += Vector3.right * 0.05f;
        }
        Thread.Sleep(50);
    }
    //Movimiento de hilo secundario
    void MoveWithSincrono() {
        new Thread(() => {
            Thread.Sleep(50);
            lock (mainThreadActions) {
                mainThreadActions.Enqueue(() => {
                    threadSphere.position += Vector3.right * 0.05f;
                });
            }
            threadSphere.position += Vector3.right * 0.05f;
        }).Start();
    }
    //metodo con task asincrono
    async void MoveWithTask() {
        await Task.Run(() => {
            Thread.Sleep(50);
            lock (mainThreadActions) {
                mainThreadActions.Enqueue(() => {
                    taskSphere.position += Vector3.right * 0.05f;
                });
            }
        });
    }

    //Coroutine
    IEnumerator MoveWithCoroutine() {
        for (int i = 0; i <= 100; i++) {
            coroutineSphere.position += Vector3.right * 0.05f;
            yield return new WaitForSeconds(0.05f);
        }
    }

}
    
