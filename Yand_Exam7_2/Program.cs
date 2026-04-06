string In1 = Console.ReadLine();
In1 = In1.Trim();
In1 = In1.Replace("  ", " ");

int N = int.Parse(In1);

In1 = Console.ReadLine();

In1 = In1.Trim();
In1 = In1.Replace("  ", " ");

int[] Data = Array.ConvertAll(In1.Split(' '), int.Parse);

var counts = new Dictionary<int, int>();

int j = 0;
int maxLen = 0;

for (int i = 0; i < N; i++)
{
    int Cand = Data[i];


    if (!counts.ContainsKey(Cand))
    {  
        counts[Cand] = 0; 
    }
    counts[Cand]++;
  


    while (counts.Count > 2)
    {
        int jCand = Data[j];

        counts[jCand]--;

        if (counts[jCand] == 0)
        {
            counts.Remove(jCand);
        }
        j++;
    }


    int Len = i - j + 1;
    if (counts.Count == 2)
    {
        maxLen = Math.Max(maxLen,Len);
    }
}

Console.WriteLine(maxLen);