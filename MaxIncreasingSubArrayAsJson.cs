using System.Linq;
using System.Text.Json;
using System.Collections.Generic;
using System;

public class MaxIncreasingSubArray
{
    public static string MaxIncreasingSubArrayAsJson(List<int> numbers)
    {
        if (numbers.Count == 0 || numbers== null)
        {
            return JsonSerializer.Serialize(new List<int>());
        }
        List<int> currentSumList = new List<int> { numbers[0] };
        List<int> maxSumList = new List<int>();
        int maxSum = 0;
        int currentSum = numbers[0];

        for (int i = 1; i < numbers.Count; i++)
        {
            Console.WriteLine(i.ToString());
            if (numbers[i] > numbers[i - 1])
            {
                currentSum += numbers[i];
                currentSumList.Add(numbers[i]);
            }
            else
            {
                if (currentSum > maxSum)
                {
                    maxSum = currentSum;
                    currentSum = numbers[i];
                    maxSumList = currentSumList.ToList();
                    currentSumList.Clear();
                    currentSumList.Add(numbers[i]);
                }
                else
                {
                    currentSum = numbers[i];
                    currentSumList.Clear();
                    currentSumList.Add(numbers[i]);
                }
            }
        }
        return JsonSerializer.Serialize(maxSumList);
    }
}