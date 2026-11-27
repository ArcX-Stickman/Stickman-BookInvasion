using UnityEngine;

public class CullAreaOrRender : MonoBehaviour
{
    [SerializeField] private GameObject group;
    private Transform[] children;
    private bool visible = true;

    private void Awake()
    {
        children = new Transform[group.transform.childCount];
        for (int i = 0; i < children.Length; i++)
            children[i] = group.transform.GetChild(i);
    }

    private void Start()
    {
        var col = GetComponent<BoxCollider2D>();
        bool playerInside = Physics2D.OverlapBox(col.bounds.center, col.bounds.size, 0f)
            is Collider2D hit && hit.CompareTag("Player");
        SetVisible(playerInside);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player")) SetVisible(true);
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player")) SetVisible(false);
    }

    private void SetVisible(bool on)
    {
        if (on == visible) return; 
        visible = on;
        foreach (var t in children) t.gameObject.SetActive(on);
    }
}