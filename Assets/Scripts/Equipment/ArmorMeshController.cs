using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// PlayerEquipment の装備変更イベントを受け取り、
/// P09_Human_Variant_Female/Mesh/Female 以下の対応メッシュを切り替える。
/// </summary>
public class ArmorMeshController : MonoBehaviour
{
    // Inspector から指定可能。未設定なら "Mesh/Female" を自動検索
    [SerializeField] private Transform meshRoot;

    private PlayerEquipment playerEquipment;
    private SkinnedMeshRenderer[] allMeshes;

    // スロットごとに現在有効化されているメッシュ GO を保持
    private readonly Dictionary<EquipmentSlot, GameObject> activeMeshes = new();

    private void Awake()
    {
        playerEquipment = GetComponent<PlayerEquipment>();

        if (meshRoot == null)
            meshRoot = transform.Find("Mesh/Female");

        if (meshRoot != null)
            allMeshes = meshRoot.GetComponentsInChildren<SkinnedMeshRenderer>(true);
        else
            Debug.LogWarning("[ArmorMeshController] meshRoot が見つかりません。");
    }

    private void OnEnable()
    {
        if (playerEquipment != null)
            playerEquipment.OnEquipmentChanged += HandleEquipmentChanged;
    }

    private void OnDisable()
    {
        if (playerEquipment != null)
            playerEquipment.OnEquipmentChanged -= HandleEquipmentChanged;
    }

    private void HandleEquipmentChanged(EquipmentSlot slot, EquipmentData data)
    {
        // 元のメッシュを無効化
        if (activeMeshes.TryGetValue(slot, out var prev) && prev != null)
            prev.SetActive(false);
        activeMeshes.Remove(slot);

        if (data == null || string.IsNullOrEmpty(data.EquipmentMesh))
            return;

        // EquipmentData の typo（Armer → Armor）を正規化して検索
        var targetName = data.EquipmentMesh.Replace("Armer", "Armor");

        if (allMeshes == null) return;

        foreach (var smr in allMeshes)
        {
            if (smr.gameObject.name == targetName)
            {
                smr.gameObject.SetActive(true);
                activeMeshes[slot] = smr.gameObject;
                return;
            }
        }

        Debug.LogWarning($"[ArmorMeshController] メッシュが見つかりません: {data.EquipmentMesh} (検索名: {targetName})");
    }
}
