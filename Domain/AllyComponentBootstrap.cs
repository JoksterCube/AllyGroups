using JoksterCube.AllyGroups.Monobehaviors;
using JoksterCube.AllyGroups.MonoBehaviours;
using UnityEngine;
using UnityEngine.UI;
using static JoksterCube.AllyGroups.Settings.Constants;

namespace JoksterCube.AllyGroups.Domain
{
    internal static class AllyComponentBootstrap
    {
        private static AllyTrackerComponent _tracker;
        private static AllyInterfaceComponent _interface;

        internal static void Ensure(Hud hud)
        {
            EnsureTracker();
            EnsureInterface(hud);
        }

        private static void EnsureTracker()
        {
            if (_tracker) return;
            var go = new GameObject(GameObjectNames.AllyTracker);
            Object.DontDestroyOnLoad(go);
            _tracker = go.AddComponent<AllyTrackerComponent>();
        }

        private static void EnsureInterface(Hud hud)
        {
            if (_interface) return;

            Plugin.ModLogger.LogInfo("Test");

            var go = new GameObject(GameObjectNames.AllyInterface, typeof(RectTransform), typeof(Image));
            Object.DontDestroyOnLoad(go);

            var rect = (RectTransform)go.transform;
            rect.sizeDelta = new Vector2(320f, 40f);
            rect.anchorMin = new Vector2(0.5f, 0.5f);
            rect.anchorMax = new Vector2(0.5f, 0.5f);
            rect.pivot = new Vector2(0.5f, 0.5f);

            var image = go.GetComponent<Image>();
            image.color = new Color(1, 0, 0, .25f);

            var canvas = Object.FindFirstObjectByType<Canvas>();
            go.transform.SetParent(canvas.transform, false);

            Plugin.ModLogger.LogInfo("Order 1");
            _interface = go.AddComponent<AllyInterfaceComponent>();
            Plugin.ModLogger.LogInfo("Order 2");
            _interface.SetHud(hud);
            Plugin.ModLogger.LogInfo("Order 3");
        }

        internal static void Clear()
        {
            ClearTracker();
            ClearInterface();
        }

        private static void ClearTracker()
        {
            if (!_tracker) return;
            Object.Destroy(_tracker);
            _tracker = null;
        }

        private static void ClearInterface()
        {
            if (!_interface) return;
            Object.Destroy(_interface.gameObject);
            _interface = null;
        }
    }
}
