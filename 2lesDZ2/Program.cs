//1
//int[]arr= new int[10];
//Random random= new Random();

//int parni=0;
//int neParni=0;
//int unique=0;

//bool isUnique = true;
//for (int i=0; i<arr.Length; i++)
//{
//    arr[i] = random.Next(50, 100);
//    Console.Write(arr[i]+" ");
//    if(arr[i]%2==0)
//        parni++;
//    else
//        neParni++;
//    }
//for (int i = 0; i < arr.Length; i++)
//{
//    for (int j = i+1; j < arr.Length; j++)
//    {
//        if (arr[i] == arr[j])
//        isUnique = false;
            
//    }
//    if (isUnique)
//        unique++;
//   }
//Console.WriteLine();
//Console.WriteLine($"parni count: {parni}");
//Console.WriteLine($"neParni count: {neParni}");
//Console.WriteLine($"unique count: {unique}");

//2
Console.Write("enter index: ");
int e=int.Parse(Console.ReadLine());

int[] arr = new int[10];
Random random = new Random();

for (int i = 0; i < arr.Length; i++)
{
    arr[i] = random.Next(50, 100);
    Console.WriteLine(arr[i] + " ");
}

//3
// math.round(2)nextdouble






//for (int i = 0; i < arr.len; i++)
//{
//    arr[i]=random.Next(50, 100);
//    Console.WriteLine(Array[i]+" ");
//}
//Console.WriteLine();

















