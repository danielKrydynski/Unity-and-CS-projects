#pragma strict

function OnTriggerEnter (other : Collider)
{
    if (other.tag == "Player") 
    {
    other.transform.position.x =1144.104 ;
    other.transform.position.y =474.2551 ;
    other.transform.position.z =1747.234;
    }
}

