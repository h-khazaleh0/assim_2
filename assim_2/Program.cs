//assim_2
string input = "successfully";

Dictionary<char, int> f = new Dictionary<char, int>();

foreach (var item in input)      
{
    if (f.ContainsKey(item))
    {
        f[item]++; 
    }
    else
    {
        f[item] = 1;
    }
}

foreach (var item in f)
{
    Console.WriteLine($"The char {item.Key} => {item.Value}");
}






