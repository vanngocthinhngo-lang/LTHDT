//using System;
//using System.Collections.Generic;

//class Bai16
//{
//    static void Main()
//    {
//        string s = Console.ReadLine();
//        Dictionary<char, int> dict = new Dictionary<char, int>();

//        foreach (char c in s)
//        {
//            if (dict.ContainsKey(c))
//                dict[c]++;
//            else
//                dict[c] = 1;
//        }

//        foreach (var x in dict)
//            Console.WriteLine(x.Key + " : " + x.Value);
//    }
//}