using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class HUDController : MonoBehaviour
{
    public RobotController robot;
    public Button btnStart, btnStop, btnEmergency, btnReset;
    public TMP_Text stateText, latencyText;
    public Slider speedSlider;

    void Start()
    {
        btnStart.onClick.AddListener(robot.StartRobot);
        btnStop.onClick.AddListener(robot.StopRobot);
        btnEmergency.onClick.AddListener(robot.Emergency);
        btnReset.onClick.AddListener(robot.ResetRobot);
        speedSlider.onValueChanged.AddListener(v => robot.speed = v);
        robot.OnStateChanged += s => stateText.text = $"État : {s}";
        stateText.text = "État : Idle";
    }
}