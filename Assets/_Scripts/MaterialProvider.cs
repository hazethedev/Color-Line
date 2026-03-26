using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MaterialProvider : Singleton<MaterialProvider>
{
    public Gradient gradient;
    [SerializeField] private Material[] _materialsToUse;
    [SerializeField] private Material[] _stickmanMaterials;

    protected override void Awake()
    {
        base.Awake();

        inGameMaterials = new List<InGameMaterial>();

        for (int i = 0; i < _materialsToUse.Length; i++)
        {
            //float time = i / (_materialsToUse.Length - 1f);
            //_materialsToUse[i].color = gradient.Evaluate(time);
            InGameMaterial inGameMaterial = new InGameMaterial(i, _materialsToUse[i], _stickmanMaterials[i]);
            inGameMaterials.Insert(i, inGameMaterial);
        }
    }

    public List<InGameMaterial> inGameMaterials { get; private set; }

    public InGameMaterial GetMaterial(int id)
    {
        return inGameMaterials.Find(mat => mat.id.Equals(id));
    }
}

[System.Serializable]
public class InGameMaterial
{
    public int id;
    public Material material;
    public Material stickmanMaterial;

    public InGameMaterial(int id, Material material, Material stickmanMaterial)
    {
        this.id = id;
        this.material = material;
        this.stickmanMaterial = stickmanMaterial;
    }
}
