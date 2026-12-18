using PEProtocol;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class CreateWnd : WindowRoot {
    private const int PreviewLayer = 28;
    private const float DragDegreesPerPixel = 0.45f;

    public InputField iptName;
    [SerializeField] private Image previewArtwork;

    private GameObject previewStage;
    private Transform previewActor;
    private RawImage previewView;
    private RenderTexture previewTexture;
    private Canvas previewCanvas;

    protected override void InitWnd() {
        base.InitWnd();

        iptName.text = resSvc.GetRDNameData(false);
        ShowCharacterPreview();
    }

    protected override void ClearWnd() {
        CloseCharacterPreview();
        base.ClearWnd();
    }

    private void ShowCharacterPreview() {
        if (previewStage != null || previewArtwork == null) {
            return;
        }

        var prefab = Resources.Load<GameObject>(PathDefine.AssissnCityPlayerPrefab);
        if (prefab == null) {
            return;
        }

        previewStage = new GameObject("Character Preview");
        previewStage.transform.SetPositionAndRotation(new Vector3(0f, -1000f, 0f), Quaternion.identity);
        previewStage.SetActive(false);

        var actor = Instantiate(prefab, previewStage.transform, false);
        previewActor = actor.transform;
        previewActor.SetLocalPositionAndRotation(Vector3.zero, Quaternion.Euler(0f, 165f, 0f));
        previewActor.localScale = Vector3.one;

        foreach (Transform part in actor.GetComponentsInChildren<Transform>(true)) {
            part.gameObject.layer = PreviewLayer;
        }
        foreach (Behaviour behaviour in actor.GetComponentsInChildren<Behaviour>(true)) {
            if (behaviour is Animator animator) {
                animator.applyRootMotion = false;
                animator.cullingMode = AnimatorCullingMode.AlwaysAnimate;
            }
            else {
                behaviour.enabled = false;
            }
        }
        foreach (Collider collider in actor.GetComponentsInChildren<Collider>(true)) {
            collider.enabled = false;
        }

        previewTexture = new RenderTexture(640, 768, 24, RenderTextureFormat.ARGB32) {
            name = "Character Preview",
            antiAliasing = 2,
        };

        var camera = new GameObject("Preview Camera").AddComponent<Camera>();
        camera.transform.SetParent(previewStage.transform, false);
        camera.clearFlags = CameraClearFlags.SolidColor;
        camera.backgroundColor = Color.clear;
        camera.cullingMask = 1 << PreviewLayer;
        camera.orthographic = true;
        camera.nearClipPlane = 0.1f;
        camera.farClipPlane = 20f;
        camera.allowHDR = false;
        camera.targetTexture = previewTexture;

        AddPreviewLight("Key Light", new Vector3(32f, -26f, 0f), new Color(1f, 0.86f, 0.67f), 0.95f);
        AddPreviewLight("Fill Light", new Vector3(20f, 125f, 0f), new Color(0.55f, 0.72f, 1f), 0.55f);
        previewStage.SetActive(true);
        FramePreview(camera, actor);

        previewCanvas = previewArtwork.canvas;
        previewView = new GameObject("Character View", typeof(RectTransform), typeof(RawImage)).GetComponent<RawImage>();
        var viewRect = previewView.rectTransform;
        viewRect.SetParent(previewArtwork.rectTransform, false);
        viewRect.anchorMin = Vector2.zero;
        viewRect.anchorMax = Vector2.one;
        viewRect.offsetMin = Vector2.zero;
        viewRect.offsetMax = Vector2.zero;
        previewView.texture = previewTexture;
        previewArtwork.enabled = false;

        OnDrag(previewView.gameObject, evt => {
            if (evt.button == PointerEventData.InputButton.Left && previewActor != null) {
                float scale = previewCanvas != null ? previewCanvas.scaleFactor : 1f;
                previewActor.Rotate(Vector3.up, -evt.delta.x * DragDegreesPerPixel / Mathf.Max(scale, 0.01f), Space.World);
            }
        });
    }

    private void AddPreviewLight(string lightName, Vector3 angles, Color color, float intensity) {
        var light = new GameObject(lightName).AddComponent<Light>();
        light.transform.SetParent(previewStage.transform, false);
        light.transform.localRotation = Quaternion.Euler(angles);
        light.type = LightType.Directional;
        light.color = color;
        light.intensity = intensity;
        light.cullingMask = 1 << PreviewLayer;
        light.shadows = LightShadows.None;
    }

    private static void FramePreview(Camera camera, GameObject actor) {
        foreach (var animator in actor.GetComponentsInChildren<Animator>()) {
            if (animator.runtimeAnimatorController != null) {
                animator.Update(0f);
            }
        }
        Bounds bounds = new Bounds(actor.transform.position + Vector3.up, new Vector3(1f, 2f, 1f));
        bool measured = false;
        var baked = new Mesh();
        foreach (var renderer in actor.GetComponentsInChildren<SkinnedMeshRenderer>()) {
            renderer.BakeMesh(baked);
            foreach (Vector3 vertex in baked.vertices) {
                Vector3 point = renderer.transform.TransformPoint(vertex);
                if (measured) {
                    bounds.Encapsulate(point);
                }
                else {
                    bounds = new Bounds(point, Vector3.zero);
                    measured = true;
                }
            }
        }
        Destroy(baked);

        camera.transform.position = bounds.center + Vector3.up * (bounds.extents.y * 0.07f) + Vector3.back * 5f;
        camera.transform.rotation = Quaternion.identity;
        camera.orthographicSize = Mathf.Max(bounds.extents.y * 1.33f,
            Mathf.Max(bounds.extents.x, bounds.extents.z) * 1.2f / camera.aspect);
    }

    private void OnDestroy() {
        CloseCharacterPreview();
    }

    private void CloseCharacterPreview() {
        if (previewView != null) {
            Destroy(previewView.gameObject);
        }
        if (previewStage != null) {
            Destroy(previewStage);
        }
        if (previewTexture != null) {
            previewTexture.Release();
            Destroy(previewTexture);
        }
        if (previewArtwork != null) {
            previewArtwork.enabled = true;
        }
        previewStage = null;
        previewActor = null;
        previewView = null;
        previewTexture = null;
    }

    public void ClickRandBtn() {
        audioSvc.PlayUIAudio(Constants.UIClickBtn);

        string rdName = resSvc.GetRDNameData(false);
        iptName.text = rdName;
    }

    public void ClickEnterBtn() {
        audioSvc.PlayUIAudio(Constants.UIClickBtn);

        if (iptName.text != "") {
            GameMsg msg = new GameMsg {
                cmd = (int)CMD.ReqRename,
                reqRename = new ReqRename {
                    name = iptName.text
                }
            };
            netSvc.SendMsg(msg);
        }
        else {
            GameRoot.AddTips("当前名字不符合规范");
        }
    }
}
