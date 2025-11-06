using UnityEngine;

/// <summary>
/// Controls the portal camera and show the view through the other portal on the special shader
/// Provide the Camera Controller with the teleport matrix to move the camera to the other portal when
/// the main camera moves through this portal
/// </summary>
public class PortalController : MonoBehaviour
{
    [SerializeField] private Transform _portalCamera;
    [SerializeField] private PortalController _linkedPortal;
    [SerializeField] private Transform _portalTeleportAnchor;
    [SerializeField] private Transform _portalPlane;
    [SerializeField] private int _textureResolution = 1024;
    private Material _portalMaterial;
    private RenderTexture _portalRenderTexture;
    private Camera _portalCameraComponent;
    private Camera _mainCamera;
    private Transform _mainCameraTransform;
    private int _previousWidth;
    private int _previousHeight;

    void Start()
    {
        _mainCamera = Camera.main;
        _mainCameraTransform = _mainCamera.transform;
        _portalCameraComponent = _portalCamera.GetComponent<Camera>();
        _portalMaterial = _portalPlane.GetComponent<MeshRenderer>().material;
        InitTexture();
    }

    /// <summary>
    /// Initializes the portal texture
    /// </summary>
    private void InitTexture()
    {
        if (_portalRenderTexture != null)
        {
            _portalRenderTexture.Release();
            _portalRenderTexture = null;
        }
        var width = _textureResolution * _mainCamera.pixelWidth / _mainCamera.pixelHeight;
        _portalRenderTexture = new RenderTexture(width, _textureResolution, 24);
        _portalCameraComponent.targetTexture = _portalRenderTexture;        
        _portalMaterial.SetTexture("_PortalTexture", _portalRenderTexture);
    }

    void Update()
    {
        if (_linkedPortal != null && _mainCameraTransform != null)
        {
            if (_previousWidth != _mainCamera.pixelWidth || _previousHeight != _mainCamera.pixelHeight)
            {
                // If the screen size has changed, we need to re-initialize the texture
                InitTexture();
            }
            _previousWidth = _mainCamera.pixelWidth;
            _previousHeight = _mainCamera.pixelHeight;

            // Calculate the position of the portal camera to see through the other portal
            var cameraPosition = TeleportMatrix(_mainCameraTransform.localToWorldMatrix);

            // Set the position, rotation, and scale of the portal camera to the calculated position
            // Unity doesn't support setting the matrix directly, so we need to set the position, rotation, and scale separately
            _portalCamera.position = cameraPosition.GetPosition();
            _portalCamera.rotation = cameraPosition.rotation;
            _portalCamera.localScale = cameraPosition.lossyScale;

            // This is just a hack to make the portal camera not get obstructed by by objects behind the other portal
            var nearClipPlane = (_linkedPortal.GetTeleportAnchor().position - _portalCamera.position).magnitude;
            nearClipPlane -= 1;
            nearClipPlane = Mathf.Max(nearClipPlane, 0.01f);

            _portalCamera.GetComponent<Camera>().nearClipPlane = nearClipPlane;
        }
    }

    public Matrix4x4 TeleportMatrix(Matrix4x4 matrixToTeleport)
    {
        var otherPortalCameraAnchor = _linkedPortal.GetTeleportAnchor();
        // Calculate delta matrix from the portal to the main camera
        var portalToMatrix = transform.localToWorldMatrix.inverse * matrixToTeleport;

        // Apply the delta matrix to the other portal camera anchor to get the where the camera should be to see
        // through the other portal
        return otherPortalCameraAnchor.localToWorldMatrix * portalToMatrix;
    }

    public Transform GetTeleportAnchor()
    {
        return _portalTeleportAnchor;
    }
}
