using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class PanneauEdition : MonoBehaviour
{
    [SerializeField] private TMP_Text titre;
    [SerializeField] private Slider posX, posY, posZ;
    [SerializeField] private Slider taille, rotX, rotY, rotZ, rouge, vert, bleu;
    [SerializeField] private Button boutonSupprimer;
    private Slider[] tous;

    private Vector3 positionDeBase;

    void Awake()
    {
        tous = new[] { posX, posY, posZ, taille, rotX, rotY, rotZ, rouge, vert, bleu };
    }

    void OnEnable()  { Manipulable.SelectionChangee += MajSliders; }
    void OnDisable() { Manipulable.SelectionChangee -= MajSliders; }

    void Start()
    {
        taille.onValueChanged.AddListener(_ => AppliquerTaille());
        rotX.onValueChanged.AddListener(_ => AppliquerRotation());
        rotY.onValueChanged.AddListener(_ => AppliquerRotation());
        rotZ.onValueChanged.AddListener(_ => AppliquerRotation());
        rouge.onValueChanged.AddListener(_ => AppliquerCouleur());
        vert.onValueChanged.AddListener(_ => AppliquerCouleur());
        bleu.onValueChanged.AddListener(_ => AppliquerCouleur());
        posX.onValueChanged.AddListener(_ => AppliquerPosition());
        posY.onValueChanged.AddListener(_ => AppliquerPosition());
        posZ.onValueChanged.AddListener(_ => AppliquerPosition());

        MajSliders(Manipulable.Selection);
    }

    // recopie l'état de l'objet sélectionné dans les sliders
    void MajSliders(Manipulable m)
    {
        bool actif = m != null;
        foreach (var s in tous) s.interactable = actif;
        titre.text = actif ? "Édition : " + m.name.Replace("(Clone)", "")
                           : "Attrape un objet pour l'éditer";
        if (!actif) return;
        positionDeBase = m.transform.position;
        posX.SetValueWithoutNotify(0);
        posY.SetValueWithoutNotify(0);
        posZ.SetValueWithoutNotify(0);

        taille.SetValueWithoutNotify(m.Taille);

        Vector3 r = m.transform.eulerAngles;
        rotX.SetValueWithoutNotify(r.x);
        rotY.SetValueWithoutNotify(r.y);
        rotZ.SetValueWithoutNotify(r.z);

        Color c = m.Couleur;
        rouge.SetValueWithoutNotify(c.r);
        vert.SetValueWithoutNotify(c.g);
        bleu.SetValueWithoutNotify(c.b);
    }

    void AppliquerTaille()
    {
        if (Manipulable.Selection != null)
            Manipulable.Selection.SetTaille(taille.value);
    }

    void AppliquerRotation()
    {
        if (Manipulable.Selection != null)
            Manipulable.Selection.SetRotation(new Vector3(rotX.value, rotY.value, rotZ.value));
    }

    void AppliquerCouleur()
    {
        if (Manipulable.Selection != null)
            Manipulable.Selection.SetCouleur(new Color(rouge.value, vert.value, bleu.value));
    }

    public void SupprimerSelection()
    {
        if (Manipulable.Selection != null)
            Destroy(Manipulable.Selection.gameObject);
    }

    void AppliquerPosition()
    {
        if (Manipulable.Selection != null)
            Manipulable.Selection.SetPosition(positionDeBase + new Vector3(posX.value, posY.value, posZ.value));
    }

    public void DupliquerSelection()
    {
        var m = Manipulable.Selection;
        if (m == null) return;

        Vector3 decalage = new Vector3(0.3f, 0f, 0f);  
        GameObject copie = Instantiate(m.gameObject, m.transform.position + decalage, m.transform.rotation);
        copie.name = m.name; 

        var mCopie = copie.GetComponent<Manipulable>();
        mCopie.CopierDepuis(m);
        mCopie.Selectionner();  
    }
}