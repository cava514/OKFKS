// Метод Казиски

var text = File.ReadAllText("ШИФРОТЕКСТ.txt");

//var sequences = new Dictionary<string, List<int>>();

//const int length = 3;

//for (int i = 0; i < text.Length - 2; i++)
//{
//    string sequence = text.Substring(i, length);
//    if (!sequences.ContainsKey(sequence))
//    {
//        sequences[sequence] = new List<int>();
//    }
//    sequences[sequence].Add(i);
//}

//foreach (var sequence in
//    sequences.OrderByDescending(x => x.Value.Count))
//{
//    Console.WriteLine(sequence.Key);
//    foreach (var item in sequence.Value)
//    {
//        Console.WriteLine(item);
//    }
//}

//var distances = new List<int>();

//foreach (var sequence in sequences)
//{
//    var indices = sequence.Value;
//    if(indices.Count > 1)
//    {
//        for (int i = 1; i < indices.Count; i++)
//        {
//            distances.Add(indices[i] - indices[i - 1]);
//        }
//    }
//}

//foreach (var distance in distances)
//{
//    Console.WriteLine(distance);
//}


var frequences = new Dictionary<char, int>();

for (int i = 0; i < text.Length; i+=5)
{
    if (!frequences.ContainsKey(text[i]))
    {
        frequences[text[i]] = 0;
    }

    frequences[text[i]]++;
}

foreach (var frequence in frequences.OrderByDescending(x => x.Value).Take(5))
{
    Console.WriteLine($"{frequence.Key}:{frequence.Value}");
}