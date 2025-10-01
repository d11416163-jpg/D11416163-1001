using System;

partial class Program
{
    static void Main()
    {
        // 1. int 型別
        int x = 10;
        Console.WriteLine($"int x = {x}");
        // 2. double 型別
        double y = 3.14;
        Console.WriteLine($"double y = {y}");
        // 3. float 型別
        float f = 2.5f;
        Console.WriteLine($"float f = {f}");
        // 4. decimal 型別
        decimal d = 100.5m;
        Console.WriteLine($"decimal d = {d}");
        // 5. long 型別
        long l = 1234567890L;
        Console.WriteLine($"long l = {l}");
        // 6. short 型別
        short s = 32000;
        Console.WriteLine($"short s = {s}");
        // 7. byte 型別
        byte b = 255;
        Console.WriteLine($"byte b = {b}");
        // 8. char 型別
        char c = 'A';
        Console.WriteLine($"char c = {c}");
        // 9. string 型別
        string str = "Hello";
        Console.WriteLine($"string str = {str}");
        // 10. bool 型別
        bool flag = true;
        Console.WriteLine($"bool flag = {flag}");
        // 11. 常數宣告
        const double PI = 3.14159;
        Console.WriteLine($"const double PI = {PI}");
        // 12. 變數初始化
        int a = 5, b2 = 7;
        Console.WriteLine($"a = {a}, b2 = {b2}");
        // 13. 加法運算
        int sum = a + b2;
        Console.WriteLine($"a + b2 = {sum}");
        // 14. 減法運算
        int diff = a - b2;
        Console.WriteLine($"a - b2 = {diff}");
        // 15. 乘法運算
        int prod = a * b2;
        Console.WriteLine($"a * b2 = {prod}");
        // 16. 除法運算
        double div = (double)a / b2;
        Console.WriteLine($"a / b2 = {div}");
        // 17. 餘數運算
        int mod = a % b2;
        Console.WriteLine($"a % b2 = {mod}");
        // 18. 遞增運算
        a++;
        Console.WriteLine($"a++ = {a}");
        // 19. 遞減運算
        b2--;
        Console.WriteLine($"b2-- = {b2}");
        // 20. 複合運算
        a += 2;
        Console.WriteLine($"a += 2 => {a}");
        // 21. 比較運算
        bool isGreater = a > b2;
        Console.WriteLine($"a > b2 = {isGreater}");
        // 22. 等於運算
        bool isEqual = a == b2;
        Console.WriteLine($"a == b2 = {isEqual}");
        // 23. 不等於運算
        bool notEqual = a != b2;
        Console.WriteLine($"a != b2 = {notEqual}");
        // 24. 小於等於運算
        bool lessOrEqual = a <= b2;
        Console.WriteLine($"a <= b2 = {lessOrEqual}");
        // 25. 大於等於運算
        bool greaterOrEqual = a >= b2;
        Console.WriteLine($"a >= b2 = {greaterOrEqual}");
        // 26. 邏輯 AND 運算
        bool andResult = (a > 0) && (b2 > 0);
        Console.WriteLine($"(a > 0) && (b2 > 0) = {andResult}");
        // 27. 邏輯 OR 運算
        bool orResult = (a > 0) || (b2 < 0);
        Console.WriteLine($"(a > 0) || (b2 < 0) = {orResult}");
        // 28. 邏輯 NOT 運算
        bool notResult = !(a > 0);
        Console.WriteLine($"!(a > 0) = {notResult}");
        // 29. 條件運算子
        string msg = (a > b2) ? "a大於b2" : "a不大於b2";
        Console.WriteLine($"條件運算子: {msg}");
        // 30. 型別轉換 int to double
        double aDouble = a;
        Console.WriteLine($"int 轉 double: {aDouble}");
        // 31. 型別轉換 double to int
        int yInt = (int)y;
        Console.WriteLine($"double 轉 int: {yInt}");
        // 32. Parse 字串轉 int
        int parsedInt = int.Parse("123");
        Console.WriteLine($"int.Parse: {parsedInt}");
        // 33. TryParse 字串轉 int
        bool parseSuccess = int.TryParse("456", out int tryInt);
        Console.WriteLine($"int.TryParse: {parseSuccess}, {tryInt}");
        // 34. ToString 轉字串
        string aStr = a.ToString();
        Console.WriteLine($"a.ToString(): {aStr}");
        // 35. 字串連接
        string name = "小明";
        string fullName = name + " Wang";
        Console.WriteLine($"字串連接: {fullName}");
        // 36. 字串插值
        int age = 25;
        string info = $"姓名:{name}, 年齡:{age}";
        Console.WriteLine($"字串插值: {info}");
        // 37. 字串長度
        int strLen = str.Length;
        Console.WriteLine($"str.Length: {strLen}");
        // 38. 字串分割
        string[] words = "apple,banana,cat".Split(',');
        Console.WriteLine($"字串分割: {string.Join("|", words)}");
        // 39. 字串取代
        string replaced = str.Replace("H", "h");
        Console.WriteLine($"字串取代: {replaced}");
        // 40. 字串包含
        bool contains = str.Contains("llo");
        Console.WriteLine($"str.Contains('llo'): {contains}");
        // 41. 陣列宣告
        int[] arr = {1,2,3,4,5};
        Console.WriteLine($"陣列 arr: {string.Join(",", arr)}");
        // 42. 陣列元素存取
        Console.WriteLine($"arr[2]: {arr[2]}");
        // 43. 陣列長度
        Console.WriteLine($"arr.Length: {arr.Length}");
        // 44. for 迴圈
        for(int i=0;i<3;i++) Console.WriteLine($"for迴圈i={i}");
        // 45. foreach 迴圈
        foreach(var item in arr) Console.WriteLine($"foreach item={item}");
        // 46. 物件型別 object
        object obj = "資管系";
        Console.WriteLine($"object obj: {obj}");
        // 47. var 型別推斷
        var autoInt = 99;
        var autoStr = "自動型別";
        Console.WriteLine($"var autoInt: {autoInt}, var autoStr: {autoStr}");
        // 48. null 值
        string nullStr = null;
        Console.WriteLine($"nullStr == null: {nullStr == null}");
        // 49. is 型別判斷
        bool isString = str is string;
        Console.WriteLine($"str is string: {isString}");
        // 50. as 型別轉換
        object objStr = "Hello";
        string asStr = objStr as string;
        Console.WriteLine($"objStr as string: {asStr}");
    }
}