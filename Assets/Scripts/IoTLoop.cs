using System.Collections;
using UnityEngine;

public class IoTLoop : MonoBehaviour
{
    public RobotController robot;
    public HUDController hud;
    [Range(0f, 0.5f)] public float networkLatency = 0.1f;
    int seq;

    void Start() { StartCoroutine(Telemetry()); }

    IEnumerator Telemetry()
    {
        while (true)
        {
            int id = ++seq;
            float sent = Time.time;
            var snapshot = robot.State;                        // lecture "capteur"
            yield return new WaitForSeconds(networkLatency);   // latence simulée
            if (id == seq)                                      // cohérence : on ignore les paquets périmés
                hud.latencyText.text = $"Latence : {(Time.time - sent) * 1000f:F0} ms | #{id} | {snapshot}";
            yield return new WaitForSeconds(0.2f);
        }
    }
}