using TMPro;
using UnityEngine;

public class DesappearingPopup : MonoBehaviour
{
    private TextMeshPro textMesh;
    private float dissappearTime;
    private Color textColor;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        textMesh = GetComponent<TextMeshPro>();
        dissappearTime = 1f;
    }

    // Update is called once per frame
    void Update()
    {
        dissappearTime-= Time.deltaTime;
        if(dissappearTime < 0)
        {
            //Start disappearing
            float disappearedSpeed = 3f;
            textColor.a -= disappearedSpeed * Time.deltaTime;
            textMesh.color = textColor;

            if(textColor.a < 0)
            {
                Destroy(gameObject);
            }
        }
    }
}
