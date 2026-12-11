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

//Console.Write("enter smaller than 11: ");
//int num=int.Parse(Console.ReadLine());
//if (num>10)
//{
//    Console.WriteLine("number is too big");
//    return;
//}
//else
//{
//    int[] arr = new int[10];
//    Random random = new Random();

//    for (int i = 0; i < arr.Length; i++)
//    {
//        arr[i] = random.Next(0, 11);
//        if (arr[i]<num)
//        {
//            Console.WriteLine(arr[i] + " ");
//        }
//    }
//}




//3
//    int[] a =new int[5];

//Console.Write("enter 5 elements of array: ");
//for (int i = 0; i < a.Length; i++)
//{
//   a[i]=int.Parse(Console.ReadLine()!);
//}

//for (int i = 0; i < a.Length; i++)
//    Console.Write(a[i]+" ");

//Console.WriteLine();
//Console.WriteLine();


//Random random= new Random();
//double[,] b = new double[3, 4];
//for (int i = 0; i < b.GetLength(0); i++)
//{
//    for (int j = 0; j < b.GetLength(1); j++)
//    {
//        b[i,j] =Math.Round(random.NextDouble(),2);
//        Console.Write(b[i,j]+" ");  
//    }
//    Console.WriteLine();
//}


//Console.WriteLine($"max el from 1 arr: {a.Max()}");

//Console.WriteLine($"max el from 2 arr: {b.Cast<double>().Max()}");

//Console.WriteLine($"min el from 1 arr: {a.Min()}");

//Console.WriteLine($"min el from 2 arr: {b.Cast<double>().Min()}");


//Console.WriteLine($"summ el from 1 arr: {a.Sum()}");
//Console.WriteLine($"summ el from 2 arr: {b.Cast<double>().Sum()}");

//Console.WriteLine($"dobutok el from 1 arr: {a.Aggregate((x,y)=>x*y)}");
//Console.WriteLine($"dobutok el from 2 arr: {Math.Round(b.Cast<double>().Aggregate((x, y) => x * y),6)}");

//int forsum = 0;
//for (int i = 0;i < a.Length; i++) {
//    if (a[i] % 2 == 0)
//    {
//        forsum += a[i];
//    }
//}
//Console.WriteLine("suma of parni el of 1 arr: "+forsum);


//double forsum2 = 0;
//for (int i = 0; i < b.GetLength(0); i++)
//{
//    for (int j = 0; j < b.GetLength(1); j++)
//    {
//        if (j % 2 == 0)
//        {
//            forsum2 += b[i,j];
//        }
//    }

//}
//Console.WriteLine("suma of neparni cols of els in 2 arr: " + forsum2);



//4



//Random random = new Random();
//int[,] b = new int[5, 5];
//for (int i = 0; i < b.GetLength(0); i++)
//{
//    for (int j = 0; j < b.GetLength(1); j++)
//    {
//        b[i, j] = random.Next(-100, 100);
//        Console.Write(b[i, j] + " ");
//    }
//    Console.WriteLine();
//   }

//int min = b.Cast<int>().Min();
//Console.WriteLine($"min el from  arr: {b.Cast<int>().Min()}");

//int max = b.Cast<int>().Max();
//Console.WriteLine($"max el from  arr: {b.Cast<int>().Max()}");

//int sum = 0;
//for (int i = min;i < max; i++)
//{
//    sum += i;
//}
//Console.WriteLine("suma from min to max: "+sum);


//5


Random random = new Random();
int[] b = new int[20];


for (int i = 0; i < b.Length; i++)
{
    b[i] = random.Next(0,30);
}
for (int i = 0; i < b.Length; i++)
{
    Console.Write(b[i]+" ");
}
Console.WriteLine();


int min = b.Min();
Console.WriteLine($"min el from  arr: {b.Min()}");

bool found=false;

for (int i = 0;i < b.Length; i++)
{
    if (b[i] == min + 5)
    {
        Console.WriteLine($"element bigger by 5 is: {b[i]}");
        found = true;
    }

}

if (!found)
    Console.WriteLine("there is no element bigger by 5");











