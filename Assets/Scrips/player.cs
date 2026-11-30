using UnityEngine;

public struct player
{
    public string Name {get; set;}
    public Vector3 position{get; set;}
    public Vector3 Angles{get; set;}
    public Vector3 Scale{get; set;}
    public GameObject Shape{get; set;}

    private Rigidbody rb;
    
    public player(string name)
    {
        Name = name;
        position = Vector3.zero;
        Angles = Vector3.zero;
        Scale = Vector3.zero;
        Shape = null;
        rb = null;
    }

    public void CreateShape()
    {
        Shape = GameObject.CreatePrimitive(PrimitiveType.Cube);
        Shape.transform.position = position;
        Shape.transform.eulerAngles = Angles;
        Shape.transform.localScale = Scale;
        Shape.name = Name;
        rb = Shape.GetComponent<Rigidbody>();
    }

    public void Update()
    {
        Shape.transform.position = position + rb.linearVelocity;
        Shape.transform.eulerAngles = Angles;
        Shape.transform.localScale = Scale;
    }
}
