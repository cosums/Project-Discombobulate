using UnityEngine;

public class StayBehavior : IEntityBehavior
{
    private Vector3 pos;
    public StayBehavior(Vector3 positionToStayAt)
    {
        pos = new Vector3(positionToStayAt.x, positionToStayAt.y, positionToStayAt.z);
    }

    public void Enter(EntityController entity)
    {
        //entity.Freeze();
    }

    public void Exit(EntityController entity)
    {
        Debug.Log("======= exiting stay behavior");
    }

    public void Tick(EntityController entity)
    {
        entity.transform.position = pos; 
    }
}
