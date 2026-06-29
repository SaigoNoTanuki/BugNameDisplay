using BepInEx;
using HarmonyLib;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace BugNameDisplay
{
    [BepInPlugin("io.github.saigonotanuki.bugnamedisplay", "Bug Name Display", "1.0.0")]
    public partial class BugNameDisplayPlugin : BaseUnityPlugin
    {
        List<string> displayNames = new List<string>();
        private void Awake()
        {
            var harmony = new Harmony("io.github.saigonotanuki.bugnamedisplay");
            harmony.PatchAll();

            SceneManager.sceneLoaded += OnSceneLoaded;

            Logger.LogInfo($"Plugin has loaded!");
            
        }

        private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            StartCoroutine(LogEnemiesDelayed());
        }

        private IEnumerator LogEnemiesDelayed()
        {
            displayNames.Clear();
            yield return new WaitForSeconds(2f);
            var seen = new HashSet<string>();
            foreach (HealthManager enemy in HealthManager.EnumerateActiveEnemies())
            {
                string key = System.Text.RegularExpressions.Regex.Replace(
                    enemy.gameObject.name.Replace("(Clone)", ""),
                    @"\s*\(\d+\)$", ""
                ).Trim();

                if (!seen.Add(key)) continue;

                EnemyJournalRecord record = EnemyJournalManager.GetRecord(key);
                if (record != null)
                {
                    displayNames.Add(record.DisplayName);
                }
            }
        }
        private void OnGUI()
        {
            GUIStyle style = new GUIStyle(GUI.skin.label);
            style.fontSize = 20;

            GUILayout.BeginArea(new Rect(10, 10, 300, 500));
            foreach (var name in displayNames)
                GUILayout.Label(name, style);
            GUILayout.EndArea();
        }
    }
}