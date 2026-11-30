using UnityEngine;

public class EnvAnimScript() : MonoBehaviour
{   
    public _animator = this.gameobject.GetComponent<Animator>();
    public int timer;
    public string EnvIdle = EnvAnimGrass1;

     // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        timer = Random.Range(0,10);
        if(timer<0){
            _animator.Play(EnvAnimGrass1);
        } else {
            _animator.Play("Base");
        }
    }
}
