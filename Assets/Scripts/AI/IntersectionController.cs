using UnityEngine;
using System.Collections.Generic;

public class IntersectionController : MonoBehaviour
{
    public float clearDistance = 6f;

    private Queue<AICarController> queue = new Queue<AICarController>();
    private AICarController current;

    public void RequestPass(AICarController car)
    {
        if (!queue.Contains(car))
            queue.Enqueue(car);
    }

    public bool CanGo(AICarController car, Vector3 carPosition)
    {
        if (current == null)
        {
            if (queue.Count > 0 && queue.Peek() == car)
            {
                current = queue.Dequeue();
                return true;
            }
            return false;
        }

        if (current == car)
        {
            if (Vector3.Distance(transform.position, carPosition) > clearDistance)
                current = null;
            return true;
        }

        return false;
    }
}
