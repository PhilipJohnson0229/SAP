using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AfterImageFX : MonoBehaviour
{
    private SkinnedMeshRenderer sr;
    private float colorLooseRate;


    public void SetupAfterImage(float _loosingSpeed, Texture _spriteImage)
    {
        sr = GetComponent<SkinnedMeshRenderer>();

        sr.material.mainTexture = _spriteImage;
        colorLooseRate = _loosingSpeed;


    }

    private void Update()
    {
        float alpha = sr.material.color.a - colorLooseRate * Time.deltaTime;
        sr.material.color = new Color(sr.material.color.r, sr.material.color.g, sr.material.color.b, alpha);


        if (sr.material.color.a <= 0)
            Destroy(gameObject);
    }
}
