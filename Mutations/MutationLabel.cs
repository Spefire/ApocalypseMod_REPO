using TMPro;
using UnityEngine;

internal class MutationLabel : MonoBehaviour
{
    private const float HeightOffset = 2f;
    private const float FontSize = 5f;

    private EnemyParent parent;
    private Transform anchor;
    private TextMeshPro text;

    public static MutationLabel Create(EnemyParent parent, MutationType type)
    {
        Enemy enemy = parent.GetComponentInChildren<Enemy>(true);

        GameObject labelObject = new GameObject("MutationLabel");
        MutationLabel label = labelObject.AddComponent<MutationLabel>();

        label.parent = parent;
        label.anchor = enemy != null && enemy.CenterTransform != null ? enemy.CenterTransform : parent.transform;

        label.text = labelObject.AddComponent<TextMeshPro>();
        label.text.text = MutationInfo.Label(type);
        label.text.color = MutationInfo.LabelColor(type);
        label.text.fontSize = FontSize;
        label.text.fontStyle = FontStyles.Bold;
        label.text.alignment = TextAlignmentOptions.Center;

        return label;
    }

    private void LateUpdate()
    {
        if (parent == null || anchor == null)
        {
            Destroy(gameObject);
            return;
        }

        bool visible = parent.EnableObject == null || parent.EnableObject.activeInHierarchy;

        text.enabled = visible;

        if (!visible)
            return;

        transform.position = anchor.position + Vector3.up * HeightOffset;

        Camera camera = Camera.main;

        if (camera != null)
            transform.rotation = camera.transform.rotation;
    }
}
