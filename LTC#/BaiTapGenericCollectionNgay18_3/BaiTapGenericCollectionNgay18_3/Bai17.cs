//using System;
//using System.Collections.Generic;

//class Bai17
//{
//    static void Main()
//    {
//        List<int> list = new List<int>() { 1, 2, 2, 3, 2, 1 };

//        Dictionary<int, int> dict = new Dictionary<int, int>();

//        foreach (int x in list)
//        {
//            if (dict.ContainsKey(x))
//                dict[x]++;
//            else
//                dict[x] = 1;
//        }

//        int maxKey = list[0], maxVal = 0;

//        foreach (var x in dict)
//        {
//            if (x.Value > maxVal)
//            {
//                maxVal = x.Value;
//                maxKey = x.Key;
//            }
//        }

//        Console.WriteLine("So xuat hien nhieu nhat: " + maxKey);
//    }
//}