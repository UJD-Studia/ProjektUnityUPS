using UnityEngine;
using UcieczkaPrzedSesja.Player;

namespace UcieczkaPrzedSesja.UI
{
    /// <summary>
    /// Minimalny tekstowy podgląd debugowy dla sceny Sandbox_Mechanics.unity (Greybox).
    /// Pokazuje liczbę kaw, poziom Stresu oraz aktywność boostu kofeinowego.
    /// </summary>
    public class SandboxDebugHUD : MonoBehaviour
    {
        [SerializeField] private CaffeineSystem caffeineSystem;
        [SerializeField] private PlayerController playerController;

        private GUIStyle panelStyle;
        private GUIStyle textStyle;
        private GUIStyle warningStyle;

        private void Awake()
        {
            if (caffeineSystem == null)
            {
                caffeineSystem = FindAnyObjectByType<CaffeineSystem>();
            }

            if (playerController == null)
            {
                playerController = FindAnyObjectByType<PlayerController>();
            }
        }

        private void OnGUI()
        {
            if (caffeineSystem == null)
            {
                return;
            }

            EnsureStyles();

            Rect boxRect = new Rect(14f, 14f, 310f, 130f);
            GUI.Box(boxRect, GUIContent.none, panelStyle);

            GUILayout.BeginArea(new Rect(24f, 22f, 290f, 114f));
            GUILayout.Label($"KAWA: {caffeineSystem.CurrentCoffee} / {caffeineSystem.MaxCoffee}", textStyle);
            GUILayout.Label($"STRES: {caffeineSystem.CurrentStress:F0} / {caffeineSystem.MaxStress:F0} ({caffeineSystem.StressNormalized * 100f:F0}%)",
                caffeineSystem.IsOverdosed ? warningStyle : textStyle);

            string boostText = caffeineSystem.IsBoostActive
                ? $"BOOST: AKTYWNY ({caffeineSystem.BoostRemainingTime:F1} s)"
                : "BOOST: NIEAKTYWNY";
            GUILayout.Label(boostText, textStyle);

            if (caffeineSystem.IsOverdosed)
            {
                GUILayout.Label("STAN: PRZEDAWKOWANIE!", warningStyle);
            }

            GUILayout.Space(4f);
            GUILayout.Label("WASD: ruch | LPM: rzut | PPM/Spacja: pij | E: automat", textStyle);
            GUILayout.EndArea();
        }

        private void EnsureStyles()
        {
            if (panelStyle != null)
            {
                return;
            }

            panelStyle = new GUIStyle(GUI.skin.box);
            textStyle = new GUIStyle(GUI.skin.label)
            {
                fontSize = 13,
                normal = { textColor = Color.white }
            };
            warningStyle = new GUIStyle(textStyle)
            {
                fontStyle = FontStyle.Bold,
                normal = { textColor = new Color(1f, 0.35f, 0.25f) }
            };
        }
    }
}
