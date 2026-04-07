using UnityEngine;
using System.Collections.Generic;

public class IntersectionController : MonoBehaviour
{
    // Ako ïaleko musí by auto od stredu kriovatky,
    // aby sa kriovatka povaovala za vo¾nú
    public float clearDistance = 6f;

    // Rad áut èakajúcich na prejazd kriovatkou
    private Queue<AICarController> queue = new Queue<AICarController>();

    // Auto, ktoré práve môe prechádza kriovatkou
    private AICarController current;

    public void RequestPass(AICarController car)
    {
        // Ak auto ešte nie je v rade, pridáme ho na koniec
        if (!queue.Contains(car))
            queue.Enqueue(car);
    }

    public bool CanGo(AICarController car, Vector3 carPosition)
    {
        // Ak momentálne iadne auto neprechádza kriovatkou
        if (current == null)
        {
            // Povolíme prejazd len tomu autu,
            // ktoré je prvé v rade
            if (queue.Count > 0 && queue.Peek() == car)
            {
                current = queue.Dequeue();
                return true;
            }

            // Ostatné autá musia èaka
            return false;
        }

        // Ak je toto práve aktuálne auto, ktoré u dostalo povolenie
        if (current == car)
        {
            // Keï je auto u dos ïaleko od kriovatky,
            // uvo¾níme kriovatku pre ïalšie auto
            if (Vector3.Distance(transform.position, carPosition) > clearDistance)
                current = null;

            return true;
        }

        // Iné auto zatia¾ nemôe ís
        return false;
    }
}