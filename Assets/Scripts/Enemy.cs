using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    [SerializeField] private float _speed;
    private Target _target = null;
    
    public void SetTarget(Target target)
    {
        _target = target;
    }
    
    private void Update()
    {
		if (_target != null)
		{
        	transform.position = Vector3.Lerp(transform.position, _target.transform.position, _speed * Time.deltaTime);
    	}
	}
}
