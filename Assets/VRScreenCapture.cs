using System.IO;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;   

public class VRScreenCapture : MonoBehaviour
{
    [Header("Destination folder (Windows)")]
    public string targetFolder = @"C:\Users\Public\VRshots";

    [Header("Przycisk na kontrolerze")]
    public bool rightHand = true;   // 
    public bool usePrimary = true;  // true = A/X, false = B/Y

    private InputAction action;     // creatin in the fly

    [SerializeField] UnityEvent PictureTaken;

    void OnEnable()
    {
        //Directory.CreateDirectory(targetFolder);

        // Np. "<XRController>{RightHand}/primaryButton"
        var hand = rightHand ? "RightHand" : "LeftHand";
        var btn = usePrimary ? "primaryButton" : "secondaryButton";

        action = new InputAction(type: InputActionType.Button,
                                 binding: $"<XRController>{{{hand}}}/{btn}");
        action.performed += OnPerformed;
        action.Enable();
    }

    void OnDisable()
    {
        if (action != null)
        {
            action.performed -= OnPerformed;
            action.Disable();
            action.Dispose();
        }
    }

    void Update()
    {
        // Fallback: test with F12 in editor
        if (Keyboard.current != null && Keyboard.current.f12Key.wasPressedThisFrame)
            SaveShot("Keyboard F12");
    }

    private void OnPerformed(InputAction.CallbackContext _)
    {
        SaveShot("XRController button");


    }

    public void SaveShot(string source)
    {
        PictureTaken.Invoke();
        RaycastHit[] raycastHits = Physics.RaycastAll(new Ray(transform.position, transform.forward));

        foreach (RaycastHit hit in raycastHits)
        {
            if (hit.transform.GetComponent<RaycastableZone>())
            {
                print(hit.transform);
                hit.transform.GetComponent<RaycastableZone>().Hit();
            }
        }

        SaveRenderTextureAsJPG();
/*        var name = $"screenshot_{System.DateTime.Now:yyyy-MM-dd_HH-mm-ss}.png";
        var path = Path.Combine(targetFolder, name);
        ScreenCapture.CaptureScreenshot(path);
        Debug.Log($"[VRShot] Trigger: {source} → Saved: {Path.GetFullPath(path)}");*/
    }
    // Assign your RenderTexture in the Unity Inspector
    public RenderTexture targetRenderTexture;
    public int jpgQuality = 85; // Quality from 1 to 100

    public void SaveRenderTextureAsJPG()
    {
        if (targetRenderTexture == null)
        {
            Debug.LogError("Target RenderTexture is not assigned!");
            return;
        }

        // 1. Convert the RenderTexture to a Texture2D
        Texture2D tex2D = ConvertRenderTextureToTexture2D(targetRenderTexture);

        // 2. Encode the Texture2D into JPG format bytes
        byte[] bytes = tex2D.EncodeToJPG(jpgQuality);

        // Destroy the temporary Texture2D to free memory
        Destroy(tex2D);

        // 3. Write the bytes to a file
        var name = $"screenshot_{System.DateTime.Now:yyyy-MM-dd_HH-mm-ss}.png";
        var path = Path.Combine(targetFolder, name);
        File.WriteAllBytes(path, bytes);

        Debug.Log("Saved image to: " + path);
    }

    private Texture2D ConvertRenderTextureToTexture2D(RenderTexture rt)
    {
        // Remember the currently active RenderTexture
        RenderTexture currentActiveRT = RenderTexture.active;

        // Set the target RenderTexture as the active one
        RenderTexture.active = rt;

        // Create a new Texture2D and read the pixels from the active RenderTexture
        Texture2D tex = new Texture2D(rt.width, rt.height, TextureFormat.RGBA32, false);
        tex.ReadPixels(new Rect(0, 0, rt.width, rt.height), 0, 0);
        tex.Apply(); // Apply changes

        // Restore the original active RenderTexture
        RenderTexture.active = currentActiveRT;

        return tex;
    }
}
