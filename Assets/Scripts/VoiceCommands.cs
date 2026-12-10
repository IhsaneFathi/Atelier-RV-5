using UnityEngine;
using UnityEngine.Windows.Speech;

public class VoiceCommands : MonoBehaviour
{
    public RobotController robot;
    KeywordRecognizer recognizer;

    void Start()
    {
        var keywords = new[] { "démarrer", "arrêter", "urgence", "réinitialiser" };
        recognizer = new KeywordRecognizer(keywords, ConfidenceLevel.Medium);
        recognizer.OnPhraseRecognized += args =>
        {
            Debug.Log($"Voix : {args.text} ({args.confidence})");
            switch (args.text)
            {
                case "démarrer": robot.StartRobot(); break;
                case "arrêter": robot.StopRobot(); break;
                case "urgence": robot.Emergency(); break;
                case "réinitialiser": robot.ResetRobot(); break;
            }
        };
        recognizer.Start();
    }

    void OnDestroy() { if (recognizer != null) { recognizer.Stop(); recognizer.Dispose(); } }
}