


//void ShowOddNumbers(int[] arr)
//{
//    for (int i = 0; i < arr.Length; i++)
//    {
//        if (arr[i]%2==0)
//        {
//            Console.WriteLine(arr[i]);
//        }
//    }
//}

//ShowOddNumbers([1,2,4,6,5,9,8]);


//void SquareOfNumbers(int[] arr)
//{
//    int result = 1;
//    foreach (var item in arr)
//    {
//        result = item * item;
//        Console.WriteLine(result);
//    }

//}
//int[] nums = [2, 3, 4, 6];

//SquareOfNumbers(nums);

//void PrintBiggestAndSmallestNumber(int[] arr)
//{
//    int min = arr[0];
//    int max = arr[0];
//    for (int i = 0; i < arr.Length; i++)
//    {
//        if (arr[i] > max)
//        {
//            max = arr[i];
//        }
//        else
//        {
//            if (arr[i] < min)
//                min = arr[i];
//        }
//    }
//    Console.WriteLine($"en boyuk {max},en kicik {min}");
//}

//int[] nums = [4, 0, 100, 1, 18, 300];

//PrintBiggestAndSmallestNumber(nums);


//void CountOfOddNumbers(int[] arr)
//{
//    int count = 0;
//    for (int i = 0; i < arr.Length; i++)
//    {
//        if (arr[i] > 0)
//        {
//            count++;
//        }
//    }
//    Console.WriteLine(count);
//}

//CountOfOddNumbers([1, 8, -5, 0, -3, 35]);

//void MultiplyByTwo(int[] arr)
//{
//    int result = 1;
//    for (int i = 0; i < arr.Length; i++)
//    {
//        result = arr[i] * 2;
//        Console.WriteLine(result);
//    }
//}

//MultiplyByTwo([1, 5, 8, 12]);

//int MultiplyOfNumbers (int[] arr)
//{
//    int result = 1;
//    for (int i = 0; i < arr.Length; i++)
//    {
//        result *= arr[i];
//    }
//    return result;
//}

//Console.WriteLine(MultiplyOfNumbers([1,5,3,8]));





//int ReturnSumOfOddNumbers(int[] arr)
//{
//    int sum = 0;
//    for (int i = 0; i < arr.Length; i++)
//    {
//        if (arr[i]%2==0)
//        {
//            sum += arr[i];
//        }
//    }
//    return sum;
//}
//Console.WriteLine(ReturnSumOfOddNumbers([1,5,16,4,23,10]));


//int ReturnIndexOfMinNumber(int[] arr)
//{
//    int min = arr[0];
//    int index = 0;
//    for (int i = 1; i < arr.Length; i++)
//    {
//        if (arr[i] < min)
//        {
//            min = arr[i];
//            index = i;
//        }
//    }
//    return index;
//}


//Console.WriteLine(ReturnIndexOfMinNumber([1, -2, -7, 3, 0]));


//int AverageOfNumbers(int[] arr)
//{
//    int sum = 0;
//    int result = 0;
//    for (int i = 0; i < arr.Length; i++)
//    {
//        sum += arr[i];
//        result = sum / arr.Length;
//    }
//    return result;
//}

//Console.WriteLine(AverageOfNumbers([0,5,3,8,4]));



//int ReturnMaxNum(int[] arr)
//{
//    int max = arr[0];
//    for (int i = 0; i < arr.Length; i++)
//    {
//        if (arr[i]> max)
//        {
//            max = arr[i];
//        }
//    }
//    return max;
//}

//int m = ReturnMaxNum([1, 5, 81, 9]); 

//void PrintMaxNumber(int m)
//{
//    Console.WriteLine(m);
//}

//PrintMaxNumber(ReturnMaxNum([1, 5, 8, 9]));

//int ReturnMinNumber(int[] arr)
//{
//    int min = arr[0];
//    for (int i = 1; i < arr.Length; i++)
//    {
//        if (arr[i]<min)
//        {
//            min = arr[i];
//        }
//    }
//    return min;
//}

//int m = ReturnMinNumber([2, -5, 55, -9, 12]);

//void PrintMinNumber(int m)
//{
//    Console.WriteLine(m);
//}

//PrintMinNumber(ReturnMinNumber([2, -5, 55, -9, 12]));

//int CountOfOddNumbers(int[] arr)
//{
//    int count = 0;
//    foreach (var item in arr)
//    {
//        if (item%2==0)
//        {
//            count ++;
//        }
//    }
//    return count;
//}

//int m = CountOfOddNumbers([1, 6, 5, 8, 4]);

//void PrintCountOfOddNumbers(int m)
//{
//    Console.WriteLine(m);
//}

//PrintCountOfOddNumbers(CountOfOddNumbers([1, 6, 5, 8, 4]));



//int ReturnSubstractOfMaxAndMinNumbers(int[] arr)
//{
//    int max = arr[0];
//    int min = arr[0];
//    int result = 0;
//    for (int i = 1; i < arr.Length; i++)
//    {
//        if (arr[i] > max)
//        {
//            max = arr[i];
//        }
//        else
//        {
//            if (arr[i] < min)
//                min = arr[i];
//        }
//    }
//    result = max - min;
//    return result;
//}

//int m = ReturnSubstractOfMaxAndMinNumbers([4, 3, 1, 8, 14, 5]);

//void PrintSubstractOfMaxAndMinNumbers(int m)
//{
//    Console.WriteLine(m);
//}

//PrintSubstractOfMaxAndMinNumbers(ReturnSubstractOfMaxAndMinNumbers([4, 3, 1, 8, 14, 5]));