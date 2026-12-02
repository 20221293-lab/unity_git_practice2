using UnityEngine;
using exampleNS;


namespace exampleNS
{
    class exampleClass
    { }
}
public class Practice3 : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {


        //Point_struct point1 = new Point_struct(1, 1);
        //Point_struct point2 = point1;

        //Debug.Log(point1.GetPoint());
        //Debug.Log(point2.GetPoint());

        Point_struct point1 = new Point_struct(1, 1);
        Point_struct point2 = point1;

        point2.x = 2;
        point2.y = 2;

        Debug.Log(point1.GetPoint());
        Debug.Log(point2.GetPoint());

        //ExampleClass obj = new ExampleClass();
        //using 사용
        exampleNS.exampleClass obj2 = new exampleNS.exampleClass();
        //using 비사용
    }


    //1,1
    //1,1

    // Update is called once per frame
    void Update()
    {
        
    }
}


struct Point_struct
{
    public int x;
    public int y;

    public Point_struct(int x, int y)
    {
        this.x = x;
        this.y = y;
    }

    public string GetPoint()
    {
        return $"{{x}},{y}}}";
    }
}
