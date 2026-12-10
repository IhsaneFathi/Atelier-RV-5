using UnityEngine;

public class FeedbackManager : MonoBehaviour
{
    public RobotController robot;
    public AudioSource motorSource, alarmSource;   // sur l'objet robot
    public Light beacon;                           // gyrophare (Point/Spot Light rouge)
    bool alarm;

    void Start()
    {
        foreach (var a in new[] { motorSource, alarmSource })
        {
            a.spatialBlend = 1f;                       // 100 % 3D
            a.rolloffMode = AudioRolloffMode.Logarithmic;
            a.minDistance = 1f; a.maxDistance = 20f;
            a.dopplerLevel = 1f;
        }
        motorSource.loop = true; alarmSource.loop = true;
        robot.OnStateChanged += OnState;
        beacon.enabled = false;
    }

    void OnState(RobotState s)
    {
        if (s == RobotState.Running) motorSource.Play(); else motorSource.Stop();
        alarm = (s == RobotState.Emergency || s == RobotState.Locked);
        if (alarm) alarmSource.Play(); else alarmSource.Stop();
        beacon.enabled = alarm;
    }

    void Update()
    {
        if (alarm) beacon.transform.Rotate(Vector3.up, 360f * Time.deltaTime); // effet gyrophare
    }
}