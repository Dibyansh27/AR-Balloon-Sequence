using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BalloonScript : MonoBehaviour
{
    public List<Transform>balloons = new List<Transform>();
    public List<int> target = new List<int>();
    public static int selectedNumber=1;
    // Start is called before the first frame update
    void Start()
    {
        StartCoroutine(DestroyBalloons());
        initializenolist(target);
    }

    // Update is called once per frame
    void Update()
    {
        transform.Translate(Vector3.up * Time.deltaTime * 0.2f );
    }

    IEnumerator DestroyBalloons(){
        yield return new WaitForSeconds(10);
        Destroy(gameObject);
    }
    public void initializenolist(List<int>target)
    {
        for(int i=1; i<11; i++)
        {
            target.Add(i);
        }
    }
}
