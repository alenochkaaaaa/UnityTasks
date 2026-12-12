using UnityEngine;

namespace Methods
{
    public class Task5_SumCost : MonoBehaviour
    {
        public int[] lodCosts = { 100, 50, 20 };

        void Start()
        {
            int total1 = SumCost(100, 50, 20);
            Debug.Log("Total cost: " + total1);

            int total2 = SumCost(lodCosts);
            Debug.Log("Total cost from Inspector: " + total2);
        }

        int SumCost(params int[] costs)
        {
            int sum = 0;

            foreach (int cost in costs)
            {
                sum += cost;
            }

            return sum;
        }
    }
}
