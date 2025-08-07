#pragma strict

function OnTriggerEnter (other : Collider)
{
    if (other.tag == "Player") 
    {
    tag = "dead"
    }
}
