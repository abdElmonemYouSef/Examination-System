Search task (Delegates)
Delegates is a methoud pointer whithout any emplementation when the following condition are exist : 
1- the same methoud signature for the same return type 
2- using the keyword of Delegate to declare the delegate methoud , whoever it's prefered to declare it out of the class scope (best practice)
for example : 
instead of create for methoud of main calculator function like add , subtract , multiply and divide 
we will declate a delegate methoud 
public Delegate calculate int (int x , int y  ) ; (whith out any emplementation )

public int add (int x , int y) 
{
    return x + y 
}


public int mulitiply (int x , int y) 
{
    return x  * y 
}

public int subtract (int x , int y) 
{
    return x  - y 

    
}public int divide (int x , int y) 
{
    return x / y 
}
