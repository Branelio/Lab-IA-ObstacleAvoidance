using UnityEngine;
using Unity.MLAgents;
using Unity.MLAgents.Actuators;
using Unity.MLAgents.Sensors;

public class ObstacleAvoidanceAgent : Agent
{
    private Rigidbody rBody;
    public float moveSpeed = 10f; // Velocidad de movimiento del agente
    private Vector3 startPosition; // Posición inicial del agente

    // Método que se llama una vez al inicializar el agente
    public override void Initialize()
    {
        rBody = GetComponent<Rigidbody>();
        startPosition = transform.position;
    }

    // Método que se llama al inicio de cada episodio de entrenamiento
    public override void OnEpisodeBegin()
    {
        // Resetear la posición y velocidad del agente
        rBody.linearVelocity = Vector3.zero;
        rBody.angularVelocity = Vector3.zero;
        transform.position = startPosition;
    }

    // Método para recolectar las observaciones del entorno
    public override void CollectObservations(VectorSensor sensor)
    {
        // Observación 1: Posición del agente
        // Normalizamos la posición dividiéndola por un valor de referencia (por ejemplo, 10f)
        // para que los valores de entrada a la red neuronal estén en un rango manejable (-1 a 1).
        sensor.AddObservation(transform.position / 10f);

        // Observación 2: Velocidad del agente
        sensor.AddObservation(rBody.linearVelocity.x);
        sensor.AddObservation(rBody.linearVelocity.z);

        // Observación 3: Raycasts para detectar obstáculos
        // Usaremos un RayPerceptionSensor, que es un componente más robusto de ML-Agents.
        // Si no lo quieres usar, el código manual que tenías funciona, pero hay un problema
        // en tu script original (agregabas 3 observaciones en lugar de 4 o 5)

        // Código manual (si decides no usar el RayPerceptionSensor) - He añadido una cuarta dirección.
        float rayLength = 5f;
        RaycastHit hit;

        // Delante
        if (Physics.Raycast(transform.position, transform.forward, out hit, rayLength))
        {
            sensor.AddObservation(hit.distance);
        }
        else
        {
            sensor.AddObservation(rayLength); // No se detectó nada
        }

        // Atrás
        if (Physics.Raycast(transform.position, -transform.forward, out hit, rayLength))
        {
            sensor.AddObservation(hit.distance);
        }
        else
        {
            sensor.AddObservation(rayLength);
        }

        // Izquierda
        if (Physics.Raycast(transform.position, -transform.right, out hit, rayLength))
        {
            sensor.AddObservation(hit.distance);
        }
        else
        {
            sensor.AddObservation(rayLength);
        }

        // Derecha
        if (Physics.Raycast(transform.position, transform.right, out hit, rayLength))
        {
            sensor.AddObservation(hit.distance);
        }
        else
        {
            sensor.AddObservation(rayLength);
        }
    }

    // Método que se llama cuando la red neuronal toma una decisión
    public override void OnActionReceived(ActionBuffers actions)
    {
        // La red neuronal genera dos valores (acciones) continuas
        var moveX = actions.ContinuousActions[0]; // Movimiento en el eje X
        var moveZ = actions.ContinuousActions[1]; // Movimiento en el eje Z

        // Aplicar el movimiento al Rigidbody
        Vector3 controlSignal = Vector3.zero;
        controlSignal.x = moveX;
        controlSignal.z = moveZ;
        rBody.AddForce(controlSignal * moveSpeed, ForceMode.Force);

        // Recompensa por sobrevivir: una pequeña recompensa por cada paso de tiempo
        AddReward(0.001f);
    }

    // Método Heuristic para control manual del agente (usando teclado)
    // Esto es muy útil para probar el comportamiento sin entrenamiento.
    public override void Heuristic(in ActionBuffers actionsOut)
    {
        var continuousActionsOut = actionsOut.ContinuousActions;
        // Asignamos las entradas del teclado a las acciones
        continuousActionsOut[0] = Input.GetAxis("Horizontal"); // Por defecto: A/D o flechas izquierda/derecha
        continuousActionsOut[1] = Input.GetAxis("Vertical");   // Por defecto: W/S o flechas arriba/abajo
    }

    // Método que se llama cuando el agente colisiona con otro objeto
    private void OnCollisionEnter(Collision collision)
    {
        // Penalización y finalización del episodio si choca con un obstáculo
        if (collision.gameObject.CompareTag("Obstacle"))
        {
            SetReward(-1.0f);
            EndEpisode();
        }
    }
}