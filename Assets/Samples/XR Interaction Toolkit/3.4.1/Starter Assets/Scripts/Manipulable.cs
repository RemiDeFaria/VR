using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

[RequireComponent(typeof(XRGrabInteractable))]
public class Manipulable : MonoBehaviour
{
    public static Manipulable Selection { get; private set; }
    public static event System.Action<Manipulable> SelectionChangee;

    [Header("Surbrillance")]
    [SerializeField] private Material materialContour;
    [SerializeField] private float epaisseurContour = 1.08f;
    [SerializeField] private Color couleurLueur = new Color(0.2f, 0.2f, 0.2f);

    private Renderer rend;
    private GameObject contour;
    private Vector3 tailleInitiale;

    void Awake()
    {
        rend = GetComponent<Renderer>();   
        tailleInitiale = transform.localScale;

        rend.material.EnableKeyword("_EMISSION");
        CreerContour();
        SetSurbrillance(false);   

        var grab = GetComponent<XRGrabInteractable>();
        grab.selectEntered.AddListener(_ => Selectionner());
        grab.selectExited.AddListener(_ => { if (Selection == this) SelectionChangee?.Invoke(this); });
    }

    void CreerContour()
    {
        Transform existant = transform.Find("Contour");
        if (existant != null) { contour = existant.gameObject; return; }
        if (materialContour == null) return;

        contour = new GameObject("Contour");
        contour.transform.SetParent(transform, false);
        contour.transform.localScale = Vector3.one * epaisseurContour;

        contour.AddComponent<MeshFilter>().sharedMesh = GetComponent<MeshFilter>().sharedMesh;
        var r = contour.AddComponent<MeshRenderer>();
        r.sharedMaterial = materialContour;
        r.shadowCastingMode = ShadowCastingMode.Off;
    }

    public void Selectionner()
    {
        if (Selection != null && Selection != this)
            Selection.SetSurbrillance(false);

        Selection = this;
        SetSurbrillance(true);
        SelectionChangee?.Invoke(this);
    }

    void SetSurbrillance(bool active)
    {
        if (contour != null) contour.SetActive(active);
        rend.material.SetColor("_EmissionColor", active ? couleurLueur : Color.black);
    }

    public void CopierDepuis(Manipulable source)
    {
        tailleInitiale = source.tailleInitiale;
        transform.localScale = source.transform.localScale;
    }

    public float Taille => transform.localScale.x / tailleInitiale.x;
    public void SetTaille(float facteur) => transform.localScale = tailleInitiale * facteur;
    public void SetRotation(Vector3 euler) => transform.rotation = Quaternion.Euler(euler);
    public void SetPosition(Vector3 pos) => transform.position = pos;

    public Color Couleur => rend.material.color;
    public void SetCouleur(Color c) => rend.material.color = c;

    void OnDestroy()
    {
        if (Selection == this)
        {
            Selection = null;
            SelectionChangee?.Invoke(null);
        }
    }
}