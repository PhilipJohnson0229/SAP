using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class EntityFX : MonoBehaviour
{
    protected Player player;
    protected SpriteRenderer sr;

    [SerializeField]
    protected SkinnedMeshRenderer[] mr;

    [Header("Pop Up Text")]
    [SerializeField] private GameObject popUpTextPrefab;

    [Header("Flash Effects")]
    [SerializeField] private Material hitMat;
    [SerializeField] private Dictionary<SkinnedMeshRenderer, Material> originalMats = new Dictionary<SkinnedMeshRenderer, Material>();
    [SerializeField] private float flashDuration;

    [Header("Ailment colors")]
    [SerializeField] private Color[] igniteColor;
    [SerializeField] private Color[] chillColor;
    [SerializeField] private Color[] shockColor;

    [Header("Ailment particles")]
    [SerializeField] private ParticleSystem igniteFx;
    [SerializeField] private ParticleSystem chillFx;
    [SerializeField] private ParticleSystem shockFx;

    [Header("Hit FX")]
    [SerializeField] private GameObject hitFx;
    [SerializeField] private GameObject criticalHitFx;

    [SerializeField] private GameObject myHealthBar;

    protected virtual void Start()
    {
        mr = GetComponentsInChildren<SkinnedMeshRenderer>();

        if(mr.Length > 0)
        {
            foreach (var renderer in mr)
            {
                originalMats.Add(renderer, renderer.material);
            }
        }
    }

    public void CreatePopUpText(string _text)
    {
        float randomX = Random.Range(-1, 1);
        float randomY = Random.Range(1.5f, 3);
        float randomZ = Random.Range(-1, 1);

        Vector3 positionOffset = new Vector3(randomX, randomY, randomZ);

        GameObject newText = Instantiate(popUpTextPrefab, transform.position + positionOffset, Quaternion.identity);

        newText.GetComponentInChildren<TextMeshProUGUI>().text = _text;
    }

    public void IgniteFxFor(float _seconds)
    {
        igniteFx.Play();

        InvokeRepeating("IgniteColorFx", 0, .3f);
        Invoke("CancelColorChange", _seconds);
    }

    public void ChillFxFor(float _seconds)
    {
        chillFx.Play();
        InvokeRepeating("ChillColorFx", 0, .3f);
        Invoke("CancelColorChange", _seconds);
    }


    public void ShockFxFor(float _seconds)
    {
        shockFx.Play();
        InvokeRepeating("ShockColorFx", 0, .3f);
        Invoke("CancelColorChange", _seconds);
    }

    private void IgniteColorFx()
    {
        foreach (var renderer in mr)
        {
            if (renderer.material.color != igniteColor[0])
                renderer.material.color = igniteColor[0];
            else
                renderer.material.color = igniteColor[1];
        }
    }
    private void ChillColorFx()
    {
        foreach (var renderer in mr)
        {
            if (renderer.material.color != chillColor[0])
                renderer.material.color = chillColor[0];
            else
                renderer.material.color = chillColor[1];
        }
    }

    private void ShockColorFx()
    {
        foreach (var renderer in mr)
        {
            if (renderer.material.color != shockColor[0])
                renderer.material.color = shockColor[0];
            else
                renderer.material.color = shockColor[1];
        }
    }

    private IEnumerator FlashFx()
    {
        /* Color currentColor = Color.white;

         foreach (var renderer in mr)
         {
             renderer.material = hitMat;
             currentColor = renderer.material.color;
             renderer.material.color = Color.white;
         }

         yield return new WaitForSeconds(flashDuration);

         foreach (var renderer in mr)
         {
             renderer.material.color = currentColor;

             renderer.material = originalMats.GetValueOrDefault(renderer);
         }*/
        yield return new WaitForSeconds(flashDuration);
    }

    private void RedColorBlink()
    {
        
        foreach (var renderer in mr)
        {
            if (renderer.material.color != Color.white)
                renderer.material.color = Color.white;
            else
                renderer.material.color = Color.red;
        }
    }

    private void CancelColorChange()
    {
        CancelInvoke();
       
        foreach (var renderer in mr)
        {
            renderer.material.color = Color.white;
        }
        igniteFx.Stop();
        chillFx.Stop();
        shockFx.Stop();
    }

    public void CreateHitFx(Transform _target, bool _critical)
    {


        float zRotation = Random.Range(-90, 90);
        /*float xPosition = Random.Range(-.5f, .5f);
        float yPosition = Random.Range(-.5f, .5f);*/

        Vector3 hitFxRotaion = new Vector3(0, 0, zRotation);

        GameObject hitPrefab = hitFx;

        if (_critical)
        {
            hitPrefab = criticalHitFx;

            float yRotation = 0;
            zRotation = Random.Range(-45, 45);

            if (GetComponent<Entity>().facingDir == -1)
                yRotation = 180;

            hitFxRotaion = new Vector3(0, yRotation, zRotation);

        }

        GameObject newHitFx = Instantiate(hitPrefab, _target.position + new Vector3(0,1,0), Quaternion.identity); // uncomment this if you want particle to follow target ,_target);
        newHitFx.transform.Rotate(hitFxRotaion);
        Destroy(newHitFx, .5f);
    }

    public void MakeTransprent(bool _transprent)
    {
        if (_transprent)
        {
            myHealthBar.SetActive(false);
            foreach (var renderer in mr)
            {
                renderer.material.color = Color.clear;
            }
        }
        else
        {
            myHealthBar.SetActive(true);
            foreach (var renderer in mr)
            {
                renderer.material.color = Color.white;
            }
        }
    }

    public void HideHealthBar()
    {
        myHealthBar.SetActive(false );
    }

    public void ShowHealthBar()
    {
        myHealthBar.SetActive(true);
    }
}
