using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

public class DropZone : MonoBehaviour
{
    [SerializeField] private GameObject[] formes;   // 0 = cube, 1 = sphère, 2 = capsule
    [SerializeField] private Transform spawnPoint;
    [SerializeField] private TMP_Text scoreText;

    private readonly string[] noms = { "Cubes", "Sphères", "Capsules" };
    private HashSet<FormeInfo> dansLaZone = new HashSet<FormeInfo>();

    void Start()
    {
        MajTexte();
    }

    void OnTriggerStay(Collider other)
    {
        var info = other.GetComponentInParent<FormeInfo>();
        if (info == null) return;

        var grab = info.GetComponent<XRGrabInteractable>();
        if (grab != null && grab.isSelected) return;   

        if (dansLaZone.Add(info)) MajTexte();          
    }

    void OnTriggerExit(Collider other)
    {
        var info = other.GetComponentInParent<FormeInfo>();
        if (info != null && dansLaZone.Remove(info)) MajTexte();
    }

    void Update()
    {
        if (dansLaZone.RemoveWhere(f => f == null) > 0) MajTexte();
    }

    public void SpawnForme(int index)
    {
        if (index < 0 || index >= formes.Length) return;
        Instantiate(formes[index], spawnPoint.position, spawnPoint.rotation);
    }

    void MajTexte()
    {
        int[] compteurs = new int[noms.Length];
        foreach (var f in dansLaZone)
            if (f != null && f.index >= 0 && f.index < compteurs.Length)
                compteurs[f.index]++;

        string t = "Objets dans la zone\n";
        for (int i = 0; i < noms.Length; i++)
            t += noms[i] + " : " + compteurs[i] + "\n";
        scoreText.text = t;
    }
}