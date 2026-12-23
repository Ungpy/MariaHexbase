using System;
using System.Collections;
using UnityEngine;

public class BaseUI : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public event Action OnShowing;
    public event Action OnHiding;

    public void Toggle_UI(bool active)
    {
        Toggle_UI(active, 0f);
    }

    public void Toggle_UI(bool active, float fadeoutDuration)
    {
        Debug.Log(active);

        if (active)
        {
            gameObject.SetActive(true);
            OnShowing?.Invoke();
            StartCoroutine(Fade(fadeoutDuration, active));
        }
        else
        {
            OnHiding?.Invoke();
            StartCoroutine(Fade(fadeoutDuration, active));
            gameObject.SetActive(false);
        }
        return;
    }

    public IEnumerator Fade(float fadeoutDuration, bool isActive)
    {
        float elapsedTime = 0f;
        float start = 0f;
        float end = 1f;

        if (isActive)
        {
            start = 0f;
            end = 1f;
        }
        else
        {
            start = 1f;
            end = 0f;
        }

        //ถ้าอยากให้เปิดต้อง set active แล้วค่อยเพิ่ม opacity ---- ผมเสียเวลากับตรงนี้นานมากนะ TT 
        if (isActive)
        {
            gameObject.SetActive(true);
        }

        while (elapsedTime < fadeoutDuration)
        {
            //Debug.Log("elapsedTime : " + elapsedTime + "fadeoutDuration :" + fadeoutDuration);
            elapsedTime += Time.deltaTime;
            float progress = elapsedTime / fadeoutDuration;
            float fade = Mathf.Lerp(start, end, progress);
            //Debug.Log("fade : " + fade + "start : " + start + "end :" + end + "progress :" + progress);
            gameObject.GetComponent<CanvasGroup>().alpha = fade;

            yield return null;
        }

        //ถ้าปิดต้องค่อยๆลด opacity แล้วปิด set active
        if (!isActive)
        {
            gameObject.SetActive(false);
        }

    }
}
