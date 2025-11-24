using System.Collections;
using System.Collections.Generic;
using Unity.XR.CoreUtils;
using UnityEngine;

public class ChurchController : MonoBehaviour
{
    [SerializeField] private AudioSource bells;
    //[SerializeField] private GameObject[] lights;
    [SerializeField] private Renderer _renderer;
    [SerializeField] private Animator bellringerAnim;


    private void Start()
    {
        Debug.Log($"ChurchController на старте работает");
    }
    public void StartAction()
    {
        Debug.Log($"StartAction запустился");
        bells.Play();
        this.GetComponent<Animator>().SetBool("BellRinging", true);
        bellringerAnim.SetBool("Action", true);
        StopAllCoroutines();
        StartCoroutine(TurnOnEmission(_renderer));
        /*foreach (var light in lights)
        {
            StartCoroutine(TurnOnLights(light));
        }*/
    }

    /*private IEnumerator TurnOnLights(GameObject lightsParent)
    {
        List<GameObject> list = new List<GameObject>();
        lightsParent.GetChildGameObjects(list);
        for (float currentIntensity = list[0].GetComponent<Light>().intensity; currentIntensity <= 100f; currentIntensity += 0.5f)
        {
            foreach (var obj in list)
            {
                obj.GetComponent<Light>().intensity = currentIntensity;
            }
            yield return new WaitForSeconds(0.05f);
        }  
    }*/
    private IEnumerator TurnOnEmission(Renderer renderer)
    {
        Debug.Log("Запустился TurnOnEmission");
        Material material = renderer.material;
        float counter = 0.4f;
        for (float intensity = 0; intensity < 0.008f; intensity += 0.0001f)
        {
            counter += 0.015f;
            material.SetColor("_EmissionColor", new Color(191, 145, 59) * intensity);
            material.color = new Color(counter, counter, counter);
            RendererExtensions.UpdateGIMaterials(renderer);
            DynamicGI.SetEmissive(renderer, material.GetColor("_EmissionColor"));
            DynamicGI.UpdateEnvironment();
            yield return new WaitForSeconds(0.1f);
        }
        StartCoroutine(BlinkingEmission(renderer));
    }
    private IEnumerator BlinkingEmission(Renderer renderer)
    {
        Debug.Log("BlinkingEmission запустился");
        Material material = renderer.material;
        float intensity = 0.008f;
        while (true)
        {
            material.SetColor("_EmissionColor", new Color(191, 145, 59) * (intensity + UnityEngine.Random.Range(-0.0002f, 0.0002f)));
            RendererExtensions.UpdateGIMaterials(renderer);
            DynamicGI.SetEmissive(renderer, material.GetColor("_EmissionColor"));
            DynamicGI.UpdateEnvironment();
            yield return new WaitForSeconds(0.1f);
        }
    }
}