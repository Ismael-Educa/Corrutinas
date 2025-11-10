using System.Collections;
using UnityEngine;

public class Coroutine3 : MonoBehaviour
{
   private Coroutine activeCoroutine;

    private void Start()
    {
        activeCoroutine = StartCoroutine(Count());
        Invoke(nameof(StopCounting), 3f);
    }

    IEnumerator Count()
    {
        int i = 0;
        while (true)
        {
            //al poner $ se pueden hacer calculos como i++( i + 1)
            Debug.Log($"Contador:{i++}");
            yield return new WaitForSeconds(1f);
        }
    }
    void StopCounting()
    {
        StopCoroutine(activeCoroutine);
        Debug.Log("Coroutine stooped");
    }
}
