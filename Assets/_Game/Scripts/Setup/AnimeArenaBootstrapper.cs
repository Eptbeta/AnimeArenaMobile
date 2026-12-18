using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using AnimeArena.Core;
using AnimeArena.UI;

namespace AnimeArena.Setup
{
    /// <summary>
    /// Tek başına boş bir sahneye eklenip Play'e basıldığında bile tüm Anime Arena Mobile
    /// sahnesini (Kamera, 9:16 Mobil Canvas, EventSystem, AudioManager, GameManager, Joystick)
    /// otomatik olarak kuran başlangıç bileşeni.
    /// </summary>
    public class AnimeArenaBootstrapper : MonoBehaviour
    {
        [Tooltip("Oluşturduğun AssetRegistry ScriptableObject'i buraya sürükle (boş kalırsa HD prosedürel yedek çalışır).")]
        public AssetRegistry assetRegistry;

        private void Start()
        {
            Application.targetFrameRate = 60;
            Screen.orientation = ScreenOrientation.Portrait;

            // 1. Kamera
            Camera cam = Camera.main;
            if (cam == null)
            {
                var camGo = new GameObject("Main Camera");
                camGo.tag = "MainCamera";
                cam = camGo.AddComponent<Camera>();
                camGo.AddComponent<AudioListener>();
            }
            cam.orthographic = true;
            cam.orthographicSize = 8.2f;
            cam.backgroundColor = new Color(0.043f, 0.051f, 0.098f);
            cam.transform.position = new Vector3(0f, 0f, -10f);

            // 2. EventSystem
            if (FindObjectOfType<EventSystem>() == null)
            {
                var esGo = new GameObject("EventSystem");
                esGo.AddComponent<EventSystem>();
                esGo.AddComponent<StandaloneInputModule>();
            }

            // 3. 9:16 Portre Mobil Canvas
            var canvasGo = new GameObject("MobileCanvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            var canvas = canvasGo.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = canvasGo.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1080f, 1920f);
            scaler.matchWidthOrHeight = 0.5f;

            // 4. Yöneticiler
            if (AudioManager.Instance == null)
            {
                var audGo = new GameObject("AudioManager");
                audGo.AddComponent<AudioManager>();
            }

            var uiMgr = canvasGo.AddComponent<UIManager>();
            FloatingJoystick joystick = uiMgr.BuildMobileUI(canvas);

            var gmGo = new GameObject("GameManager");
            var gm = gmGo.AddComponent<GameManager>();
            AssetRegistry reg = assetRegistry != null ? assetRegistry : Resources.Load<AssetRegistry>("AnimeArenaAssets");
            gm.BindSystems(uiMgr, joystick, cam, reg);
        }
    }
}
