using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class ItemCollection : MonoBehaviour
{
    public int item = 0;

    [SerializeField] private TextMeshProUGUI itemText;

    // Track if text has been initialized to avoid issues during scene load
    private bool textInitialized = false;
    // Track if we've already performed the replacement to avoid doing it every frame
    private bool replacementDone = false;

    public List<GameObject> collectables = new List<GameObject>();

    private void Awake()
    {
        // Initialize text safely in Awake on main thread
        UpdateItemText();
    }

    private void UpdateItemText()
    {
        if (itemText != null)
        {
            itemText.text = "Materials Collected: " + item.ToString();
            textInitialized = true;
        }
    }

    private void Update()
    {
        // Replace the first collected object with collectables[1] in the scene
        if (item >= 1 && collectables.Count > 1 && !replacementDone)
        {
            // Find the first collected object that still exists in the scene
            foreach (GameObject collected in collectables)
            {
                if (collected != null)
                {
                    // Get position and rotation of the existing object
                    Vector3 position = collected.transform.position;
                    Quaternion rotation = collected.transform.rotation;

                    // Destroy the old object
                    Destroy(collected);

                    // Instantiate the new prefab at the same position/rotation
                    GameObject newObject = Instantiate(collectables[1], position, rotation);

                    // Mark replacement as done so we don't do it again
                    replacementDone = true;

                    // Update the collectables list
                    collectables[0] = newObject;
                    break;
                }
            }
        }


    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("item"))
        {
            item++;
            UpdateItemText();
            Debug.Log(item);

            collectables.Add(other.gameObject);
            Destroy(other.gameObject);
        }
    }
}
