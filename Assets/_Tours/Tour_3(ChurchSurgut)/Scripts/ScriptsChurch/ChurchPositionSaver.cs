using UnityEngine;

public class ChurchPositionSaver : MonoBehaviour
{
    private Vector3 position;
    private Quaternion rotation;
    private Vector3 scale;

    private void Awake()
    {
        position = this.transform.position;
        rotation = this.transform.rotation;
        scale = this.transform.localScale;
    }
    private void Start()
    {
        Debug.Log("ChurchPositionSaver на старте запустился");
        if (PlayerPrefs.HasKey("ChurchPosX") && PlayerPrefs.HasKey("ChurchPosY") && PlayerPrefs.HasKey("ChurchPosZ"))
        {
            this.transform.position = new Vector3(PlayerPrefs.GetFloat("ChurchPosX"), PlayerPrefs.GetFloat("ChurchPosY"), PlayerPrefs.GetFloat("ChurchPosZ"));
        }
        if (PlayerPrefs.HasKey("ChurchRotX") && PlayerPrefs.HasKey("ChurchRotY") && PlayerPrefs.HasKey("ChurchRotZ"))
        {
            this.transform.rotation = Quaternion.Euler(PlayerPrefs.GetFloat("ChurchRotX"), PlayerPrefs.GetFloat("ChurchRotY"), PlayerPrefs.GetFloat("ChurchRotZ"));
        }
        if (PlayerPrefs.HasKey("ChurchScaleX") && PlayerPrefs.HasKey("ChurchScaleY") && PlayerPrefs.HasKey("ChurchScaleZ"))
        {
            this.transform.localScale = new Vector3(PlayerPrefs.GetFloat("ChurchScaleX"), PlayerPrefs.GetFloat("ChurchScaleY"), PlayerPrefs.GetFloat("ChurchScaleZ"));
        }
    }

    private void OnDestroy()
    {
        SaveTransform();
    }

    public void SaveTransform()
    {
        Debug.Log("SaveTransorm работает");
        Vector3 pos = this.transform.position;
        Vector3 rot = this.transform.rotation.eulerAngles;
        Vector3 scale = this.transform.localScale;

        PlayerPrefs.SetFloat("ChurchPosX", pos.x);
        PlayerPrefs.SetFloat("ChurchPosY", pos.y);
        PlayerPrefs.SetFloat("ChurchPosZ", pos.z);
        PlayerPrefs.SetFloat("ChurchRotX", rot.x);
        PlayerPrefs.SetFloat("ChurchRotY", rot.y);
        PlayerPrefs.SetFloat("ChurchRotZ", rot.z);
        PlayerPrefs.SetFloat("ChurchScaleX", scale.x);
        PlayerPrefs.SetFloat("ChurchScaleY", scale.y);
        PlayerPrefs.SetFloat("ChurchScaleZ", scale.z);
    }

    public void ResetTransform()
    {
        Debug.Log("ResetTransform работает");
        PlayerPrefs.DeleteKey("ChurchPosX");
        PlayerPrefs.DeleteKey("ChurchPosY");
        PlayerPrefs.DeleteKey("ChurchPosZ");
        PlayerPrefs.DeleteKey("ChurchRotX");
        PlayerPrefs.DeleteKey("ChurchRotY");
        PlayerPrefs.DeleteKey("ChurchRotZ");
        PlayerPrefs.DeleteKey("ChurchScaleX");
        PlayerPrefs.DeleteKey("ChurchScaleY");
        PlayerPrefs.DeleteKey("ChurchScaleZ");

        this.transform.position = position;
        this.transform.rotation = rotation;
        this.transform.localScale = scale;
    }
}
