using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class PopUpTextFx : MonoBehaviour
{
    [SerializeField]
    private TextMeshProUGUI myText;

    [SerializeField] private float speed;
    [SerializeField] private float desapearanceSpeed;
    [SerializeField] private float colorDesapearanceSpeed;

    [SerializeField] private float lifeTime;


    private float textTimer;

    void Start()
    {
        myText = GetComponentInChildren<TextMeshProUGUI>();
        textTimer = lifeTime;
    }

    // Update is called once per frame
    void Update()
    {
        transform.position = Vector3.MoveTowards(transform.position, new Vector3(transform.position.x, transform.position.y + 1, transform.position.z), speed * Time.deltaTime);
        textTimer -= Time.deltaTime;

        if (textTimer < 0)
        {
            float alpha = myText.color.a - colorDesapearanceSpeed * Time.deltaTime;
            myText.color = new Color(myText.color.r, myText.color.g, myText.color.b, alpha);


            if (myText.color.a < 50)
                speed = desapearanceSpeed;

            if (myText.color.a <= 0)
                Destroy(gameObject);
        }
    }
}
