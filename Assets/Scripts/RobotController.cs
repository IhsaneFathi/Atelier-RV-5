using System;
using UnityEngine;

public enum RobotState { Idle, Running, Emergency, Locked }

public class RobotController : MonoBehaviour
{
    public RobotState State { get; private set; } = RobotState.Idle;
    public event Action<RobotState> OnStateChanged;
    public float speed = 2f;

    void Update()
    {
        if (State == RobotState.Running)
            transform.Translate(Vector3.forward * speed * Time.deltaTime);
    }

    public void StartRobot() { if (State == RobotState.Idle) Set(RobotState.Running); }
    public void StopRobot() { if (State == RobotState.Running) Set(RobotState.Idle); }
    public void Emergency() { Set(RobotState.Emergency); }
    public void ResetRobot() { if (State == RobotState.Emergency || State == RobotState.Locked) Set(RobotState.Idle); }

    void OnCollisionEnter(Collision c)
    {
        if (State == RobotState.Running) Set(RobotState.Locked); // verrouillage sécurité
    }

    void Set(RobotState s) { State = s; OnStateChanged?.Invoke(s); }
}