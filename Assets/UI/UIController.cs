
using SkillNexus.Matching;
using SkillNexus.Models;
using UnityEngine;

namespace SkillNexus.UI
{
    public sealed class UIController : MonoBehaviour
    {
        // System controller and selected task
        private SkillNexusController controller;
        private ProjectTask selected;
        private MatchEvaluation evaluation;

        // Interface state
        private Vector2 scroll;
        private string testStatus = "Not run";

        // Interface styles
        private GUIStyle heading, subheading, body, button;

        // Initializes the system
        private void Awake()
        {
            controller = new SkillNexusController();

            controller.Tasks.Traverse(task =>
            {
                if (selected == null)
                {
                    selected = task;
                }
            });
        }

        // Runs tests when the scene starts
        private void Start()
        {
            RunTests();
        }

        // Executes automated checks
        private void RunTests()
        {
            testStatus = TaskMatcherTest.Run()
                ? "PASS"
                : "FAIL - see Console";
        }

        // Evaluates the selected task
        private void Evaluate()
        {
            evaluation = controller.Evaluate(selected);

            Debug.Log(
                "SkillNexus | " +
                selected.Title + " | " +
                evaluation.Status);

            evaluation.Results.Traverse(r =>
                Debug.Log(
                    r.Developer.Name + ": " +
                    r.Score.ToString("0.##") + "%"));

            if (evaluation.Recommended != null)
            {
                Debug.Log(
                    "Recommended: " +
                    evaluation.Recommended.Developer.Name);
            }
        }

        // Builds and displays the graphical interface
        private void OnGUI()
        {
            if (controller == null)
            {
                return;
            }

            // Initialize interface styles
            if (heading == null)
            {
                heading = new GUIStyle(GUI.skin.label)
                {
                    fontSize = 32,
                    fontStyle = FontStyle.Bold
                };

                subheading = new GUIStyle(GUI.skin.label)
                {
                    fontSize = 19,
                    fontStyle = FontStyle.Bold,
                    wordWrap = true
                };

                body = new GUIStyle(GUI.skin.label)
                {
                    fontSize = 15,
                    wordWrap = true
                };

                button = new GUIStyle(GUI.skin.button)
                {
                    fontSize = 15,
                    wordWrap = true
                };
            }

            // Adjust the interface to the screen size
            Matrix4x4 previous = GUI.matrix;

            float scale = Mathf.Min(
                Screen.width / 1000f,
                Screen.height / 650f);

            if (scale <= 0)
            {
                return;
            }

            GUI.matrix = Matrix4x4.TRS(
                new Vector3(
                    (Screen.width - 1000 * scale) / 2,
                    (Screen.height - 650 * scale) / 2,
                    0),
                Quaternion.identity,
                new Vector3(scale, scale, 1));

            // Draw the background
            Color old = GUI.color;

            GUI.color = new Color(
                0.08f, 0.13f, 0.20f, 1);

            GUI.DrawTexture(
                new Rect(0, 0, 1000, 650),
                Texture2D.whiteTexture);

            GUI.color = old;

            // Main interface
            GUILayout.BeginArea(
                new Rect(24, 15, 952, 620));

            GUILayout.Label("SkillNexus", heading);

            GUILayout.Label(
                "Task-to-developer matching | Local academic prototype",
                body);

            GUILayout.Space(12);
            GUILayout.BeginHorizontal();

            // LEFT PANEL: Task selection
            GUILayout.BeginVertical(
                GUI.skin.box,
                GUILayout.Width(285));

            GUILayout.Label(
                "1. Select a task",
                subheading);

            controller.Tasks.Traverse(task =>
            {
                GUI.backgroundColor = task == selected
                    ? new Color(0.35f, 0.8f, 1f)
                    : Color.white;

                if (GUILayout.Button(
                    task.Title,
                    button,
                    GUILayout.Height(38)))
                {
                    selected = task;
                    evaluation = null;
                    scroll = Vector2.zero;
                }

                GUI.backgroundColor = Color.white;
            });

            GUILayout.Space(10);

            // Evaluation button
            if (GUILayout.Button(
                "Evaluate developers",
                button,
                GUILayout.Height(44)) && selected != null)
            {
                Evaluate();
            }

            GUILayout.Space(12);

            // Test results
            GUILayout.Label(
                "Algorithm checks: " + testStatus,
                body);

            if (GUILayout.Button(
                "Run checks again",
                button,
                GUILayout.Height(30)))
            {
                RunTests();
            }

            GUILayout.EndVertical();

            // RIGHT PANEL: Task details and results
            GUILayout.BeginVertical(
                GUI.skin.box,
                GUILayout.ExpandWidth(true));

            scroll = GUILayout.BeginScrollView(
                scroll,
                GUILayout.Height(490));

            // Selected task information
            if (selected != null)
            {
                GUILayout.Label(
                    selected.Title,
                    subheading);

                GUILayout.Label(
                    selected.Description,
                    body);

                GUILayout.Label(
                    "Required: " +
                    string.Join(", ", selected.RequiredSkills),
                    body);

                GUILayout.Space(10);
            }

            GUILayout.Label(
                "2. Developer compatibility",
                subheading);

            // Display developers before evaluation
            if (evaluation == null)
            {
                controller.Developers.Traverse(d =>
                    GUILayout.Label(
                        d.Name + " | " +
                        string.Join(", ", d.Skills),
                        body));

                GUILayout.Label(
                    "Click Evaluate developers to calculate scores.",
                    body);
            }
            else
            {
                // Display compatibility results
                evaluation.Results.Traverse(result =>
                {
                    GUILayout.BeginVertical(GUI.skin.box);

                    GUILayout.Label(
                        result.Developer.Name + "   " +
                        result.Score.ToString("0.##") + "%   " +
                        (result.IsSuitable
                            ? "Suitable"
                            : "Not suitable"),
                        subheading);

                    // Compatibility progress bar
                    Rect bar = GUILayoutUtility.GetRect(
                        10,
                        9,
                        GUILayout.ExpandWidth(true));

                    GUI.color = new Color(
                        0.25f, 0.30f, 0.38f);

                    GUI.DrawTexture(
                        bar,
                        Texture2D.whiteTexture);

                    GUI.color = result.IsSuitable
                        ? new Color(0.25f, 0.78f, 0.65f)
                        : new Color(0.9f, 0.45f, 0.35f);

                    GUI.DrawTexture(
                        new Rect(
                            bar.x,
                            bar.y,
                            bar.width * (float)(result.Score / 100),
                            bar.height),
                        Texture2D.whiteTexture);

                    GUI.color = old;

                    // Developer skills
                    GUILayout.Label(
                        "Skills: " +
                        string.Join(", ", result.Developer.Skills),
                        body);

                    // Matching skills
                    GUILayout.Label(
                        "Matched: " +
                        result.MatchedSkills.Count + "/" +
                        result.RequiredCount + " | " +
                        (result.MatchedSkills.Count == 0
                            ? "None"
                            : string.Join(", ", result.MatchedSkills)),
                        body);

                    GUILayout.EndVertical();
                });

                GUILayout.Space(8);

                // Recommendation section
                GUILayout.Label(
                    "3. Recommendation",
                    subheading);

                GUILayout.Label(
                    RecommendationText(evaluation),
                    body);
            }

            GUILayout.EndScrollView();
            GUILayout.EndVertical();
            GUILayout.EndHorizontal();

            // Display the recommendation rule
            GUILayout.Label(
                "Rule: unique highest score >= 50% | No automatic tie-break",
                body);

            GUILayout.EndArea();

            // Restore original GUI settings
            GUI.matrix = previous;
            GUI.color = old;
        }

        // Generates the recommendation message
        private static string RecommendationText(
            MatchEvaluation value)
        {
            switch (value.Status)
            {
                case RecommendationStatus.Recommended:
                    return "Recommended: " +
                        value.Recommended.Developer.Name +
                        " (" +
                        value.Recommended.Score.ToString("0.##") +
                        "%)";

                case RecommendationStatus.Tie:
                    return "No recommendation: multiple developers share the highest score.";

                case RecommendationStatus.BelowThreshold:
                    return "No recommendation: no developer reaches 50%.";

                case RecommendationStatus.NoDevelopers:
                    return "No recommendation: no developers available.";

                default:
                    return "No recommendation: task has no required skills.";
            }
        }
    }
}
