#pragma strict

var waterLevel : float;
var isUnderwater : boolean;
private var normalColor : Color;
private var underwaterColor : Color;
var chMo : CharacterMotor;

function Start () 
{
	normalColor = new Color (0.5f, 0.5f, 0.5f, 0.5f); 
	underwaterColor = new Color (0.22f, 0.65f, 0.77f, 0.5f);
	chMo = GetComponent(CharacterMotor);
}

function Update () 
{
	if(transform.position.y < waterLevel)
	{
		isUnderwater = true;		
	}
	else if(transform.position.y > waterLevel)
	{
		isUnderwater = false;	
	} 
	if (isUnderwater)
	{
		SetUnderwater ();
	}
	else
	{
		SetNormal ();
	}


}

function SetNormal ()
{
	RenderSettings.fogColor = normalColor;
	RenderSettings.fogDensity = 0.002f;
	chMo.movement.gravity = 20;
	chMo.movement.maxFallSpeed = 20;
	chMo.movement.maxForwardSpeed = 20;
	chMo.movement.maxSidewaysSpeed = 20;
}

function SetUnderwater ()
{
	RenderSettings.fogColor = underwaterColor;
	RenderSettings.fogDensity = 0.05f;
	RenderSettings.fogStartDistance = 0.05f;
	chMo.movement.gravity = 2;
	chMo.movement.maxFallSpeed = 5;
	chMo.movement.maxForwardSpeed = 4;
	chMo.movement.maxSidewaysSpeed = 4;
	
}
